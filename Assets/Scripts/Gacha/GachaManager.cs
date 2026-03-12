using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GachaManager : MonoBehaviour
{
    public List<CharacterData> characters;

    public GameObject fiveStarCutscene;
    public TMP_Text mileageText;

    private int mileage = 0;
    private int fourStarStack = 0;
    private int fiveStarStack = 0;
    private HashSet<string> ownedFiveStars = new HashSet<string>();
    void UpdateMileageUI()
    {
        if (mileageText != null)
            mileageText.text = "Mileage : " + mileage;
    }
    void CheckFiveStarDuplicate(CharacterData character)
    {
        if (character.rarity != 5)
            return;

        if (ownedFiveStars.Contains(character.characterName))
        {
            mileage += 1;
            Debug.Log("5성 중복! 마일리지 +1");

            UpdateMileageUI();
        }
        else
        {
            ownedFiveStars.Add(character.characterName);
        }
    }
    void Start()
    {
        Debug.Log("가챠 시스템 시작");
    }

    // 단챠
    public void DrawOne()
    {
        CharacterData result = GetRandomCharacter();
        CheckFiveStarDuplicate(result);

        if (result == null)
        {
            Debug.LogError("해당 등급 캐릭터가 없습니다.");
            return;
        }

        Debug.Log($"[{result.rarity}성] {result.characterName} | 4★Stack:{fourStarStack} | 5★Stack:{fiveStarStack}");

        if (result.rarity == 5)
        {
            Debug.Log("⭐⭐⭐⭐⭐ 5성 캐릭터 획득!");

            if (fiveStarCutscene != null)
            {
                fiveStarCutscene.SetActive(true);
                StartCoroutine(HideCutscene());
            }
        }
    }

    // 10연차
    public void DrawTen()
    {
        bool hasFourStar = false;
        bool hasFiveStar = false;

        string resultLog = "===== 10연차 결과 =====\n";

        for (int i = 0; i < 10; i++)
        {
            CharacterData result = GetRandomCharacter();
            CheckFiveStarDuplicate(result);

            if (result == null)
                continue;

            resultLog += $"{i + 1}번째: {result.rarity}성 {result.characterName} | 4★:{fourStarStack} | 5★:{fiveStarStack}\n";

            if (result.rarity >= 4)
                hasFourStar = true;

            if (result.rarity == 5)
                hasFiveStar = true;
        }

        // 10연차 4성 보장
        if (!hasFourStar)
        {
            CharacterData guaranteed = GetRandomCharacterByRarity(4);

            resultLog += ">> 4성 보장 발동!\n";
            resultLog += $"보장 캐릭터: {guaranteed.characterName}\n";
        }

        resultLog += "====================";
        Debug.Log(resultLog);

        if (hasFiveStar && fiveStarCutscene != null)
        {
            fiveStarCutscene.SetActive(true);
            StartCoroutine(HideCutscene());
        }
    }

    // 가챠 로직
    CharacterData GetRandomCharacter()
    {
        fiveStarStack++;
        fourStarStack++;

        int targetRarity = 3;

        // 5성 천장
        if (fiveStarStack >= 80)
        {
            targetRarity = 5;
            Debug.Log(" 5성 천장 발동!");
        }
        // 4성 천장
        else if (fourStarStack >= 10)
        {
            targetRarity = 4;
            //Debug.Log(" 4성 천장 발동!");
        }
        else
        {
            int rand = Random.Range(0, 100);

            if (rand < 2)
                targetRarity = 5;
            else if (rand < 20)
                targetRarity = 4;
            else
                targetRarity = 3;
        }

        // 스택 리셋
        if (targetRarity == 5)
        {
            fiveStarStack = 0;
            fourStarStack = 0;
        }
        else if (targetRarity == 4)
        {
            fourStarStack = 0;
        }

        return GetRandomCharacterByRarity(targetRarity);
    }

    // 특정 등급 캐릭터 선택
    CharacterData GetRandomCharacterByRarity(int rarity)
    {
        List<CharacterData> candidates = new List<CharacterData>();

        foreach (var c in characters)
        {
            if (c.rarity == rarity)
                candidates.Add(c);
        }

        if (candidates.Count == 0)
        {
            Debug.LogError($"{rarity}성 캐릭터가 없습니다!");
            return null;
        }

        return candidates[Random.Range(0, candidates.Count)];
    }

    IEnumerator HideCutscene()
    {
        yield return new WaitForSeconds(3f);

        if (fiveStarCutscene != null)
            fiveStarCutscene.SetActive(false);
    }
}