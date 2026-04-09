using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GachaManager : MonoBehaviour
{
    public GameObject resultPanel;
    public Transform gridParent;
    public GameObject cardPrefab;
    public List<CharacterData> characters;

    public GameObject fiveStarCutscene;
    public TMP_Text mileageText;

    private int mileage = 0;
    private int fourStarStack = 0;
    private int fiveStarStack = 0;
    public TMP_Text ticketText;   
    private int ticket = 0;
   private HashSet<string> ownedCharacters = new HashSet<string>();
    void UpdateMileageUI()
    {
        if (mileageText != null)
            mileageText.text = "Mileage : " + mileage;
    }
   void CheckDuplicate(CharacterData character)
    {
        if (character == null)
            return;

        string name = character.characterName;

        if (ownedCharacters.Contains(name))
        {
            int add = 0;

            if (character.rarity == 3) add = 1;
            else if (character.rarity == 4) add = 3;
            else if (character.rarity == 5) add = 10;

            mileage += add;
            PlayerPrefs.SetInt("Mileage", mileage);
            PlayerPrefs.Save();

            Debug.Log($"중복! {character.rarity}성 → 마일리지 +{add}");

            UpdateMileageUI();
        }
        else
        {
            ownedCharacters.Add(name);
        }
    }
    void Start()
    {
        Debug.Log("가챠 시스템 시작");
        mileage = PlayerPrefs.GetInt("Mileage", 0);
        UpdateMileageUI();
        ticket = PlayerPrefs.GetInt("Ticket", 100); 
        UpdateTicketUI();
    }
    void UpdateTicketUI()
    {
        if (ticketText != null)
            ticketText.text = "Ticket : " + ticket;
    }
    bool UseTicket(int amount)
    {
        if (ticket < amount)
        {
            Debug.Log("티켓 부족!");
            return false;
        }

        ticket -= amount;

        PlayerPrefs.SetInt("Ticket", ticket);
        PlayerPrefs.Save();

        UpdateTicketUI();

        return true;
    }
    void CreateCard(CharacterData data)
    {
        GameObject card = Instantiate(cardPrefab, gridParent);

        TMP_Text text = card.GetComponentInChildren<TMP_Text>();

        text.text = $"{data.characterName}\n{data.rarity}★";
    }
    void ClearCards()
    {
        foreach (Transform child in gridParent)
        {
            Destroy(child.gameObject);
        }
    }

    // 단챠
    public void DrawOne()
    {
        if (!UseTicket(1)) return;
        CharacterData result = GetRandomCharacter();
        CheckDuplicate(result);

        if (result == null)
        {
            Debug.LogError("해당 등급 캐릭터가 없습니다.");
            return;
        }

        // ⭐ 5성이면 컷신 먼저
        if (result.rarity == 5 && fiveStarCutscene != null)
        {
            fiveStarCutscene.SetActive(true);
            StartCoroutine(ShowOneAfterCutscene(result));
            return;
        }

        // ⭐ 여기로 이동
        ClearCards();
        resultPanel.SetActive(true);
        CreateCard(result);

        Debug.Log($"[{result.rarity}성] {result.characterName}");
    }
    public void CloseResult()
    {
        resultPanel.SetActive(false);
    }
    public void GoToMileageScene()
    {
        SceneManager.LoadScene("MileStore");
    }

    // 10연차
    public void DrawTen()
    {
        if (!UseTicket(10)) return;
        List<CharacterData> results = new List<CharacterData>();

        bool hasFourStar = false;
        bool hasFiveStar = false;

        string resultLog = "===== 10연차 결과 =====\n";

        for (int i = 0; i < 10; i++)
        {
            CharacterData result = GetRandomCharacter();
            CheckDuplicate(result);

            if (result == null)
                continue;

            
            results.Add(result);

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

            
            results.Add(guaranteed);
        }

        resultLog += "====================";
        Debug.Log(resultLog);

        // ⭐ 5성 있으면 컷신 먼저
        if (hasFiveStar && fiveStarCutscene != null)
        {
            fiveStarCutscene.SetActive(true);
            StartCoroutine(ShowTenAfterCutscene(results));
            return;
        }

        // ⭐ 여기서 UI 출력
        ClearCards();
        resultPanel.SetActive(true);

        foreach (var r in results)
        {
            CreateCard(r);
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
    IEnumerator ShowOneAfterCutscene(CharacterData result)
    {
        yield return new WaitForSeconds(3f);

        fiveStarCutscene.SetActive(false);

        ClearCards();
        resultPanel.SetActive(true);
        CreateCard(result);
    }
    IEnumerator ShowTenAfterCutscene(List<CharacterData> results)
    {
        yield return new WaitForSeconds(3f);

        fiveStarCutscene.SetActive(false);

        ClearCards();
        resultPanel.SetActive(true);

        foreach (var r in results)
            CreateCard(r);
    }
    public void AddTickets()
    {
        ticket += 10; // 10개씩 충전
        PlayerPrefs.SetInt("Ticket", ticket);
        PlayerPrefs.Save();
        UpdateTicketUI();
    }
}