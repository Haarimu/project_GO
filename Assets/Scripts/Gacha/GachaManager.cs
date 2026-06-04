using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Video; 

public class GachaManager : MonoBehaviour
{
    [Header("기존 UI 설정")]
    public GameObject resultPanel;
    public Transform gridParent;
    public GameObject cardPrefab;
    public List<CharacterData> characters;

    [Header("컷신 및 마일리지")]
    public GameObject fiveStarCutscene;
    public TMP_Text mileageText;
    public TMP_Text ticketText;

    [Header("새로 추가된 영상 설정")]
    public VideoPlayer gachaVideoPlayer; 
    public RawImage videoDisplay;     
    
    [Header("영상 클립들 (5개)")]
    public VideoClip clip_1_3Star;    
    public VideoClip clip_1_4Star;      
    public VideoClip clip_1_5Star;      
    public VideoClip clip_10_4Star;     
    public VideoClip clip_10_5Star;     

    private int mileage = 0;
    private int fourStarStack = 0;
    private int fiveStarStack = 0;
    private int ticket = 0;
    private HashSet<string> ownedCharacters = new HashSet<string>();

    // --- 비디오 재생 공통 코루틴 ---
    IEnumerator PlayGachaVideo(VideoClip clip, System.Action onVideoEnd)
    {
        if (clip == null)
        {
            onVideoEnd?.Invoke();
            yield break;
        }

        videoDisplay.gameObject.SetActive(true);
        gachaVideoPlayer.clip = clip;
        gachaVideoPlayer.Prepare();

        while (!gachaVideoPlayer.isPrepared) yield return null;

        gachaVideoPlayer.Play();

        // 영상 재생 (클릭 시 스킵 가능)
        double duration = gachaVideoPlayer.length;
        double time = 0;
        while (time < duration)
        {
            time += Time.deltaTime;
            if (Input.GetMouseButtonDown(0)) break; // 클릭 시 스킵
            yield return null;
        }

        gachaVideoPlayer.Stop();
        videoDisplay.gameObject.SetActive(false);
        
        onVideoEnd?.Invoke(); // 영상 종료 후 다음 단계 실행
    }

    void UpdateMileageUI()
    {
        if (mileageText != null)
            mileageText.text = "Mileage : " + mileage;
    }

    void CheckDuplicate(CharacterData character)
    {
        if (character == null) return;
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

        // 1. 영상 결정
        VideoClip targetClip = clip_1_3Star;
        if (result.rarity == 4) targetClip = clip_1_4Star;
        else if (result.rarity == 5) targetClip = clip_1_5Star;

        // 2. 영상 먼저 재생
        StartCoroutine(PlayGachaVideo(targetClip, () => {
            // 3. 영상 끝난 후 로그 출력 및 컷신/결과 표시
            Debug.Log($"[{result.rarity}성] {result.characterName}");

            if (result.rarity == 5 && fiveStarCutscene != null)
            {
                fiveStarCutscene.SetActive(true);
                StartCoroutine(ShowOneAfterCutscene(result));
            }
            else
            {
                ClearCards();
                resultPanel.SetActive(true);
                CreateCard(result);
            }
        }));
    }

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
            if (result == null) continue;

            results.Add(result);
            resultLog += $"{i + 1}번째: {result.rarity}성 {result.characterName} | 4★:{fourStarStack} | 5★:{fiveStarStack}\n";

            if (result.rarity >= 4) hasFourStar = true;
            if (result.rarity == 5) hasFiveStar = true;
        }

        if (!hasFourStar)
        {
            CharacterData guaranteed = GetRandomCharacterByRarity(4);
            resultLog += ">> 4성 보장 발동!\n";
            resultLog += $"보장 캐릭터: {guaranteed.characterName}\n";
            results.Add(guaranteed);
        }
        resultLog += "====================";

        // 1. 영상 결정
        VideoClip targetClip = hasFiveStar ? clip_10_5Star : clip_10_4Star;

        // 2. 영상 먼저 재생
        StartCoroutine(PlayGachaVideo(targetClip, () => {
            // 3. 영상 끝난 후 로그 출력 및 컷신/결과 표시
            Debug.Log(resultLog);

            if (hasFiveStar && fiveStarCutscene != null)
            {
                fiveStarCutscene.SetActive(true);
                StartCoroutine(ShowTenAfterCutscene(results));
            }
            else
            {
                ClearCards();
                resultPanel.SetActive(true);
                foreach (var r in results) CreateCard(r);
            }
        }));
    }

    public void CloseResult() => resultPanel.SetActive(false);
    public void GoToMileageScene() => SceneManager.LoadScene("MileStore");

    CharacterData GetRandomCharacter()
    {
        fiveStarStack++;
        fourStarStack++;
        int targetRarity = 3;

        if (fiveStarStack >= 80) targetRarity = 5;
        else if (fourStarStack >= 10) targetRarity = 4;
        else
        {
            int rand = Random.Range(0, 100);
            if (rand < 2) targetRarity = 5;
            else if (rand < 20) targetRarity = 4;
            else targetRarity = 3;
        }

        if (targetRarity == 5) { fiveStarStack = 0; fourStarStack = 0; }
        else if (targetRarity == 4) { fourStarStack = 0; }

        return GetRandomCharacterByRarity(targetRarity);
    }

    CharacterData GetRandomCharacterByRarity(int rarity)
    {
        List<CharacterData> candidates = characters.FindAll(c => c.rarity == rarity);
        if (candidates.Count == 0) return null;
        return candidates[Random.Range(0, candidates.Count)];
    }

    // --- 기존 컷신 코루틴들 ---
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
        foreach (var r in results) CreateCard(r);
    }

    public void AddTickets()
    {
        ticket += 10;
        PlayerPrefs.SetInt("Ticket", ticket);
        PlayerPrefs.Save();
        UpdateTicketUI();
    }
}