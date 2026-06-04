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

    [Header("대기 영상 클립들 (3가지)")]
    public VideoClip clip_Wait_3Star;    // 3성 결과일 때의 안 열린 박스
    public VideoClip clip_Wait_4Star;    // 4성 결과일 때의 안 열린 박스
    public VideoClip clip_Wait_5Star;    // 5성 결과일 때의 안 열린 박스

    private int mileage = 0;
    private int fourStarStack = 0;
    private int fiveStarStack = 0;
    private int ticket = 0;
    private HashSet<string> ownedCharacters = new HashSet<string>();

    // 스와이프 및 연출 상태 제어용 변수
    private Vector2 touchStartPos;
    private Vector2 touchEndPos;
    private bool isWaitingForSwipe = false;
    private bool isTenDraw = false;
    private CharacterData singleResult;
    private List<CharacterData> tenResults;
    private string savedResultLog;
    private float lastClickTime = 0f;
    private const float DOUBLE_CLICK_TIME = 0.3f; 
    private bool isSkipTriggered = false;

   
    IEnumerator PlayGachaWaitVideo(VideoClip clip, System.Action onSwipeSuccess)
    {
        if (clip == null)
        {
            onSwipeSuccess?.Invoke();
            yield break;
        }

    
        isSkipTriggered = false;

        videoDisplay.gameObject.SetActive(false); 
        gachaVideoPlayer.clip = clip;
        gachaVideoPlayer.isLooping = true; 
        gachaVideoPlayer.Prepare();

        while (!gachaVideoPlayer.isPrepared) yield return null;

        gachaVideoPlayer.Play();
        yield return null;
        videoDisplay.gameObject.SetActive(true);

        isWaitingForSwipe = true;
        isSkipTriggered = false;

    
        while (isWaitingForSwipe && !isSkipTriggered)
        {
            yield return null;
        }

        isWaitingForSwipe = false;

        gachaVideoPlayer.Stop();
        videoDisplay.gameObject.SetActive(false);
        
     
        if (isSkipTriggered)
        {
            SkipToFinalResult();
        }
        else
        {
            onSwipeSuccess?.Invoke(); 
        }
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
        singleResult = GetRandomCharacter();
        CheckDuplicate(singleResult);

        if (singleResult == null)
        {
            Debug.LogError("해당 등급 캐릭터가 없습니다.");
            return;
        }

      
        VideoClip targetClip = clip_Wait_3Star;
        if (singleResult.rarity == 4) targetClip = clip_Wait_4Star;
        else if (singleResult.rarity == 5) targetClip = clip_Wait_5Star;

        isTenDraw = false;

        
        StartCoroutine(PlayGachaWaitVideo(targetClip, () => {
          
            Debug.Log($"[{singleResult.rarity}성] {singleResult.characterName}");

            if (singleResult.rarity == 5 && fiveStarCutscene != null)
            {
                fiveStarCutscene.SetActive(true);
                StartCoroutine(ShowOneAfterCutscene(singleResult));
            }
            else
            {
                ClearCards();
                resultPanel.SetActive(true);
                CreateCard(singleResult);
            }
        }));
    }

    public void DrawTen()
    {
        if (!UseTicket(10)) return;
        tenResults = new List<CharacterData>();
        bool hasFourStar = false;
        bool hasFiveStar = false;
        savedResultLog = "===== 10연차 결과 =====\n";

        for (int i = 0; i < 10; i++)
        {
            CharacterData result = GetRandomCharacter();
            CheckDuplicate(result);
            if (result == null) continue;

            tenResults.Add(result);
            savedResultLog += $"{i + 1}번째: {result.rarity}성 {result.characterName} | 4★:{fourStarStack} | 5★:{fiveStarStack}\n";

            if (result.rarity >= 4) hasFourStar = true;
            if (result.rarity == 5) hasFiveStar = true;
        }

        if (!hasFourStar)
        {
            CharacterData guaranteed = GetRandomCharacterByRarity(4);
            savedResultLog += ">> 4성 보장 발동!\n";
            savedResultLog += $"보장 캐릭터: {guaranteed.characterName}\n";
            tenResults.Add(guaranteed);
            if (guaranteed.rarity == 5) hasFiveStar = true;
        }
        savedResultLog += "====================";

    
        VideoClip targetClip = hasFiveStar ? clip_Wait_5Star : clip_Wait_4Star;

        isTenDraw = true;

        
        StartCoroutine(PlayGachaWaitVideo(targetClip, () => {
          
            Debug.Log(savedResultLog);

            if (hasFiveStar && fiveStarCutscene != null)
            {
                fiveStarCutscene.SetActive(true);
                StartCoroutine(ShowTenAfterCutscene(tenResults));
            }
            else
            {
                ClearCards();
                resultPanel.SetActive(true);
                foreach (var r in tenResults) CreateCard(r);
            }
        }));
    }

   
    void Update()
    {
        if (!isWaitingForSwipe && (fiveStarCutscene == null || !fiveStarCutscene.activeSelf)) return;

        if (Input.GetMouseButtonDown(0))
        {
            float timeSinceLastClick = Time.time - lastClickTime;
            if (timeSinceLastClick <= DOUBLE_CLICK_TIME)
            {
                Debug.Log("더블 탭 감지! 즉시 스킵 실행");
                isSkipTriggered = true;
                
                if (fiveStarCutscene != null && fiveStarCutscene.activeSelf)
                {
                    SkipToFinalResult();
                }
                return;
            }
            lastClickTime = Time.time;
        }
        
        if (!isWaitingForSwipe) return;

        if (Input.GetMouseButtonDown(0))
        {
            touchStartPos = Input.mousePosition;
        }
        if (Input.GetMouseButtonUp(0))
        {
            touchEndPos = Input.mousePosition;
            CheckSwipeGesture(); 
        }

   
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            
            if (touch.phase == TouchPhase.Began)
            {
                touchStartPos = touch.position;
            }
            if (touch.phase == TouchPhase.Ended)
            {
                touchEndPos = touch.position;
                CheckSwipeGesture();
            }
        }
    } 

  
    void SkipToFinalResult()
    {
        isWaitingForSwipe = false;
        StopAllCoroutines(); 
        
        gachaVideoPlayer.Stop();
        videoDisplay.gameObject.SetActive(false);
        if (fiveStarCutscene != null) fiveStarCutscene.SetActive(false);

        ClearCards();
        resultPanel.SetActive(true);

     
        if (tenResults != null && tenResults.Count > 0)
        {
            Debug.Log(savedResultLog);
            foreach (var r in tenResults) CreateCard(r);
        }
        else if (singleResult != null)
        {
            Debug.Log($"[{singleResult.rarity}성] {singleResult.characterName}");
            CreateCard(singleResult);
        }
    }

    
    void CheckSwipeGesture()
    {
        Vector2 swipeData = touchEndPos - touchStartPos;

     
        if (swipeData.magnitude < 100f) return;


        if (swipeData.y > 50f || swipeData.x > 50f)
        {
            isWaitingForSwipe = false; 
        }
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