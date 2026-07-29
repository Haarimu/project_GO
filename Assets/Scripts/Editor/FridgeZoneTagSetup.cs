using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// 냉장고 레벨/칸 배치표를 기반으로 각 Fridge 프리팹의 Zone 오브젝트에
// FridgeZoneTag 컴포넌트를 부착하고 zoneTag 값을 세팅한다.
// 실행: 상단 메뉴 Tools > Fridge > Zone 태그 일괄 세팅
//
// 배치표가 바뀌면 아래 Layouts 만 수정 후 재실행하면 된다.
public static class FridgeZoneTagSetup
{
    const string PrefabDir = "Assets/Dummysprites/Fridge/Fridge Level {0}.prefab";

    // 각 배열의 index 0 = Zone 1. 값 = 해당 칸의 태그. (None = 칸은 있으나 태그 없음)
    // 해당 레벨에 없는 칸(✕)은 프리팹에도 없으므로 배열에서 생략.
    static readonly Dictionary<int, FridgeTagType[]> Layouts = new Dictionary<int, FridgeTagType[]>
    {
        [1] = new[] { FridgeTagType.None },
        [2] = new[] { FridgeTagType.None, FridgeTagType.None },
        [3] = new[] { FridgeTagType.None, FridgeTagType.None, FridgeTagType.Beverage },
        [4] = new[] { FridgeTagType.VegetableFruit, FridgeTagType.SideDish, FridgeTagType.Beverage, FridgeTagType.Frozen },
        [5] = new[] { FridgeTagType.VegetableFruit, FridgeTagType.SideDish, FridgeTagType.Beverage, FridgeTagType.None, FridgeTagType.Frozen },
        [6] = new[] { FridgeTagType.Meat, FridgeTagType.Frozen, FridgeTagType.Beverage, FridgeTagType.VegetableFruit, FridgeTagType.VegetableFruit, FridgeTagType.SideDish },
        [7] = new[] { FridgeTagType.Meat, FridgeTagType.Frozen, FridgeTagType.Dessert, FridgeTagType.VegetableFruit, FridgeTagType.VegetableFruit, FridgeTagType.SideDish, FridgeTagType.Beverage },
        [8] = new[] { FridgeTagType.Meat, FridgeTagType.Frozen, FridgeTagType.Grain, FridgeTagType.VegetableFruit, FridgeTagType.VegetableFruit, FridgeTagType.SideDish, FridgeTagType.Beverage, FridgeTagType.Dessert, FridgeTagType.None },
        [9] = new[] { FridgeTagType.Frozen, FridgeTagType.Frozen, FridgeTagType.Grain, FridgeTagType.VegetableFruit, FridgeTagType.SideDish, FridgeTagType.Jang, FridgeTagType.Beverage, FridgeTagType.None, FridgeTagType.Meat, FridgeTagType.Dessert, FridgeTagType.Seaweed, FridgeTagType.None, FridgeTagType.Sauce },
        [10] = new[] { FridgeTagType.Frozen, FridgeTagType.Frozen, FridgeTagType.Grain, FridgeTagType.VegetableFruit, FridgeTagType.SideDish, FridgeTagType.Jang, FridgeTagType.Beverage, FridgeTagType.None, FridgeTagType.Meat, FridgeTagType.Dessert, FridgeTagType.Seaweed, FridgeTagType.None, FridgeTagType.Sauce },
        [11] = new[] { FridgeTagType.Frozen, FridgeTagType.Frozen, FridgeTagType.Grain, FridgeTagType.VegetableFruit, FridgeTagType.SideDish, FridgeTagType.Jang, FridgeTagType.Beverage, FridgeTagType.None, FridgeTagType.Meat, FridgeTagType.Dessert, FridgeTagType.Seaweed, FridgeTagType.None, FridgeTagType.Sauce, FridgeTagType.None, FridgeTagType.Egg },
        [12] = new[] { FridgeTagType.Frozen, FridgeTagType.Frozen, FridgeTagType.Grain, FridgeTagType.VegetableFruit, FridgeTagType.SideDish, FridgeTagType.Jang, FridgeTagType.Beverage, FridgeTagType.None, FridgeTagType.Meat, FridgeTagType.Dessert, FridgeTagType.Seaweed, FridgeTagType.None, FridgeTagType.Sauce, FridgeTagType.None, FridgeTagType.Egg, FridgeTagType.None },
    };

    [MenuItem("Tools/Fridge/Zone 태그 일괄 세팅")]
    public static void SetupAll()
    {
        int totalZones = 0;
        int totalPrefabs = 0;

        for (int level = 1; level <= 12; level++)
        {
            string path = string.Format(PrefabDir, level);
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            if (root == null)
            {
                Debug.LogError($"[FridgeZoneTagSetup] 프리팹을 열 수 없음: {path}");
                continue;
            }

            FridgeTagType[] layout = Layouts[level];
            int zoneCount = 0;

            // 프리팹 계층 전체에서 "Zone N" 이름의 오브젝트를 찾아 태그 세팅
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (!t.name.StartsWith("Zone ")) continue;

                string numStr = t.name.Substring("Zone ".Length).Trim();
                if (!int.TryParse(numStr, out int zoneNum)) continue;

                int idx = zoneNum - 1;
                FridgeTagType tag = (idx >= 0 && idx < layout.Length) ? layout[idx] : FridgeTagType.None;

                var comp = t.GetComponent<FridgeZoneTag>();
                if (comp == null) comp = t.gameObject.AddComponent<FridgeZoneTag>();
                comp.zoneTag = tag;

                zoneCount++;
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);

            Debug.Log($"[FridgeZoneTagSetup] Level {level}: Zone {zoneCount}개 태그 세팅 완료");
            totalZones += zoneCount;
            totalPrefabs++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[FridgeZoneTagSetup] 완료 — 프리팹 {totalPrefabs}개, Zone {totalZones}개에 FridgeZoneTag 부착/세팅");
    }
}
