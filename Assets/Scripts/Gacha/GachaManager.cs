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

    [Header("결과 화면 배경 영상")]
    public VideoClip clip_ResultBackground;

    [Header("더미/기본 이미지")]
    public Sprite defaultIcon;

    [Header("컷신 및 마일리지")]
    public GameObject fiveStarCutscene;
    public TMP_Text mileageText;
    public TMP_Text ticketText;

    [Header("새로 추가된 영상 설정")]
    public VideoPlayer gachaVideoPlayer; 
    public RawImage videoDisplay;     

    [Header("대기 영상 클립들 (3가지)")]
    public VideoClip clip_Wait_3Star;    // 3성 결과일 때의 안 열린 박스 무한루프
    public VideoClip clip_Wait_4Star;    // 4성 결과일 때의 안 열린 박스 무한루프
    public VideoClip clip_Wait_5Star;    // 5성 결과일 때의 안 열린 박스 무한루프

    [Header("박스 열리는 연출 영상 클립들 (3가지)")]
    public VideoClip clip_Open_3Star;    // 3성 박스가 열리는 연출 영상 (1회 재생)
    public VideoClip clip_Open_4Star;    // 4성 박스가 열리는 연출 영상 (1회 재생)
    public VideoClip clip_Open_5Star;    // 5성 박스가 열리는 연출 영상 (1회 재생)

    [Header("오디오 설정 (단일 소스)")]
    public AudioSource audioSource;       // 효과음을 재생할 오디오 소스
    public AudioClip sound_BoxOpen;       // 모든 등급 공통 박스 열기 효과음 (한 가지)

    private int mileage = 0;
    private int fourStarStack = 0;
    private int fiveStarStack = 0;
    private int ticket = 0;
    private HashSet<string> ownedCharacters = new HashSet<string>();

    // 스와이프 및 연출 상태 제어용 변수
    private Vector2 touchStartPos;
    private Vector2 touchEndPos;
    private bool isWaitingForSwipe = false;
    private bool isSoundPlayed = false;
    private bool isTenDraw = false;
    private CharacterData singleResult;
    private bool singleIsNew = false;          // 단챠 신규 여부 저장
    private List<CharacterData> tenResults;
    private List<bool> tenIsNewList;           // 10연차 각 카드별 신규 여부 저장
    private string savedResultLog;
    private float lastClickTime = 0f;
    private const float DOUBLE_CLICK_TIME = 0.3f; 
    private bool isSkipTriggered = false;

    // --- 1단계: 대기 영상 무한 루프 재생 코루틴 ---
    IEnumerator PlayGachaWaitVideo(VideoClip clip, int rarity, System.Action onSwipeSuccess)
    {
        if (clip == null)
        {
            onSwipeSuccess?.Invoke();
            yield break;
        }

        isSkipTriggered = false;
        isSoundPlayed = false;

        videoDisplay.gameObject.SetActive(false); 
        gachaVideoPlayer.clip = clip;
        gachaVideoPlayer.isLooping = true; 
        gachaVideoPlayer.Prepare();

        while (!gachaVideoPlayer.isPrepared) yield return null;

        gachaVideoPlayer.Play();
        yield return null;
        videoDisplay.gameObject.SetActive(true);

        isWaitingForSwipe = true;

        while (isWaitingForSwipe && !isSkipTriggered)
        {
            yield return null;
        }

        isWaitingForSwipe = false;

        if (isSkipTriggered)
        {
            gachaVideoPlayer.Stop();
            videoDisplay.gameObject.SetActive(false);
            SkipToFinalResult();
        }
        else
        {
            VideoClip openClip = clip_Open_3Star;
            if (rarity == 4)       openClip = clip_Open_4Star;
            else if (rarity == 5)  openClip = clip_Open_5Star;

            if (sound_BoxOpen != null)
            {
                float waitDelay = sound_BoxOpen.length * 0.7f; 
                yield return new WaitForSeconds(waitDelay); 
            }

            StartCoroutine(PlayGachaOpenVideo(openClip, onSwipeSuccess));
        }
    }

    // --- 2단계: 박스 열리는 연출 영상 1회 재생 코루틴 ---
    IEnumerator PlayGachaOpenVideo(VideoClip openClip, System.Action onOpenComplete)
    {
        if (openClip == null)
        {
            onOpenComplete?.Invoke();
            yield break;
        }

        gachaVideoPlayer.clip = openClip;
        gachaVideoPlayer.isLooping = false; 

        if (audioSource != null)
        {
            gachaVideoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
            gachaVideoPlayer.EnableAudioTrack(0, true);
            gachaVideoPlayer.SetTargetAudioSource(0, audioSource);
        }

        gachaVideoPlayer.Prepare();
        while (!gachaVideoPlayer.isPrepared) yield return null;

        gachaVideoPlayer.Play();
        yield return null;

        while (gachaVideoPlayer.isPlaying && !isSkipTriggered)
        {
            yield return null;
        }

        gachaVideoPlayer.Stop();
        videoDisplay.gameObject.SetActive(false);

        if (isSkipTriggered)
        {
            SkipToFinalResult();
        }
        else
        {
            onOpenComplete?.Invoke(); 
        }
    }

    void UpdateMileageUI()
    {
        if (mileageText != null)
            mileageText.text = "Mileage : " + mileage;
    }

    void PlayResultBackgroundVideo()
    {
        if (clip_ResultBackground == null || gachaVideoPlayer == null) return;

        videoDisplay.gameObject.SetActive(true);
        gachaVideoPlayer.clip = clip_ResultBackground;
        gachaVideoPlayer.isLooping = true;
        gachaVideoPlayer.Play();
    }

    // 신규 획득 시 true, 이미 보유 중(중복)일 시 false 반환
    bool CheckDuplicate(CharacterData character)
    {
        if (character == null) return false;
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

            return false;
        }
        else
        {
            ownedCharacters.Add(name);

            if (CharacterStorageManager.Instance != null)
            {
                CharacterStorageManager.Instance.AddCharacter(character);
            }

            return true;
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

    void CreateCard(CharacterData data, bool isNew)
    {
        if (data == null || cardPrefab == null || gridParent == null) return;

        GameObject newCard = Instantiate(cardPrefab, gridParent);

        // [방식 A] GachaCard 스크립트가 프리팹에 붙어있는 경우
        GachaCard cardScript = newCard.GetComponent<GachaCard>();
        if (cardScript != null)
        {
            cardScript.SetupCard(data, isNew, defaultIcon);
            return;
        }

        // [방식 B] GachaCard 스크립트가 없을 때 실행되는 예비(Fallback) 로직
        TMP_Text cardText = newCard.GetComponentInChildren<TMP_Text>();
        if (cardText != null)
        {
            cardText.text = $"{data.characterName}\n{data.rarity}★";
        }

        Image cardImage = null;
        Image[] images = newCard.GetComponentsInChildren<Image>();

        foreach (Image img in images)
        {
            if (img.gameObject != newCard)
            {
                cardImage = img;
                break;
            }
        }

        if (cardImage != null)
        {
            if (data.characterIcon != null)
            {
                cardImage.sprite = data.characterIcon;
            }
            else if (defaultIcon != null)
            {
                cardImage.sprite = defaultIcon;
            }

            cardImage.gameObject.SetActive(true);
        }

        Image bgImage = newCard.GetComponent<Image>();
        if (bgImage != null)
        {
            switch (data.rarity)
            {
                case 3: bgImage.color = new Color32(75, 140, 255, 255); break;
                case 4: bgImage.color = new Color32(180, 70, 255, 255); break;
                case 5: bgImage.color = new Color32(255, 200, 50, 255); break;
            }
        }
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

        if (singleResult == null)
        {
            Debug.LogError("해당 등급 캐릭터가 없습니다.");
            return;
        }

        singleIsNew = CheckDuplicate(singleResult);

        VideoClip targetClip = clip_Wait_3Star;
        if (singleResult.rarity == 4) targetClip = clip_Wait_4Star;
        else if (singleResult.rarity == 5) targetClip = clip_Wait_5Star;

        isTenDraw = false;
        tenResults = null;
        tenIsNewList = null;

        StartCoroutine(PlayGachaWaitVideo(targetClip, singleResult.rarity, () => {
            Debug.Log($"[{singleResult.rarity}성] {singleResult.characterName}");

            if (singleResult.rarity == 5 && fiveStarCutscene != null)
            {
                fiveStarCutscene.SetActive(true);
                StartCoroutine(ShowOneAfterCutscene(singleResult, singleIsNew));
            }
            else
            {
                ClearCards();
                resultPanel.SetActive(true);
                CreateCard(singleResult, singleIsNew);
                PlayResultBackgroundVideo();
            }
        }));
    }

    public void DrawTen()
    {
        if (!UseTicket(10)) return;
        tenResults = new List<CharacterData>();
        tenIsNewList = new List<bool>();
        bool hasFourStar = false;
        bool hasFiveStar = false;
        savedResultLog = "===== 10연차 결과 =====\n";

        for (int i = 0; i < 10; i++)
        {
            CharacterData result = GetRandomCharacter();
            if (result == null) continue;

            bool isNew = CheckDuplicate(result);
            tenResults.Add(result);
            tenIsNewList.Add(isNew);

            savedResultLog += $"{i + 1}번째: {result.rarity}성 {result.characterName} | 4★:{fourStarStack} | 5★:{fiveStarStack}\n";

            if (result.rarity >= 4) hasFourStar = true;
            if (result.rarity == 5) hasFiveStar = true;
        }

        if (!hasFourStar)
        {
            CharacterData guaranteed = GetRandomCharacterByRarity(4);
            if (guaranteed != null)
            {
                bool isNewGuaranteed = CheckDuplicate(guaranteed);
                savedResultLog += ">> 4성 보장 발동!\n";
                savedResultLog += $"보장 캐릭터: {guaranteed.characterName}\n";
                tenResults.Add(guaranteed);
                tenIsNewList.Add(isNewGuaranteed);
                if (guaranteed.rarity == 5) hasFiveStar = true;
            }
        }
        savedResultLog += "====================";

        VideoClip targetClip = hasFiveStar ? clip_Wait_5Star : clip_Wait_4Star;
        int highestRarity = hasFiveStar ? 5 : 4;

        isTenDraw = true;

        StartCoroutine(PlayGachaWaitVideo(targetClip, highestRarity, () => {
            Debug.Log(savedResultLog);

            if (hasFiveStar && fiveStarCutscene != null)
            {
                fiveStarCutscene.SetActive(true);
                StartCoroutine(ShowTenAfterCutscene(tenResults, tenIsNewList));
            }
            else
            {
                ClearCards();
                resultPanel.SetActive(true);
                PlayResultBackgroundVideo();
                for (int i = 0; i < tenResults.Count; i++)
                {
                    CreateCard(tenResults[i], tenIsNewList[i]);
                }
            }
        }));
    }

    void Update()
    {
        if (!isWaitingForSwipe && !gachaVideoPlayer.isPlaying && (fiveStarCutscene == null || !fiveStarCutscene.activeSelf)) return;

        // 더블 탭 스킵 처리
        if (Input.GetMouseButtonDown(0))
        {
            float timeSinceLastClick = Time.time - lastClickTime;
            if (timeSinceLastClick <= DOUBLE_CLICK_TIME)
            {
                isSkipTriggered = true;
                if (audioSource != null) audioSource.Stop();
                SkipToFinalResult();
                return;
            }
            lastClickTime = Time.time;
        }
        
        if (!isWaitingForSwipe) return;

        // 마우스 입력 처리
        if (Input.GetMouseButtonDown(0))
        {
            touchStartPos = Input.mousePosition;
            
            if (audioSource != null && sound_BoxOpen != null && !isSoundPlayed)
            {
                isSoundPlayed = true;
                audioSource.PlayOneShot(sound_BoxOpen);
            }
        }
        if (Input.GetMouseButton(0)) 
        {
            touchEndPos = Input.mousePosition;
            CheckSwipeGestureRealtime(); 
        }

        // 모바일 터치 입력 처리
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            
            if (touch.phase == TouchPhase.Began)
            {
                touchStartPos = touch.position;
                
                if (audioSource != null && sound_BoxOpen != null && !isSoundPlayed)
                {
                    isSoundPlayed = true;
                    audioSource.PlayOneShot(sound_BoxOpen);
                }
            }
            if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Ended)
            {
                touchEndPos = touch.position;
                CheckSwipeGestureRealtime();
            }
        }
    }

    void SkipToFinalResult()
    {
        isWaitingForSwipe = false;
        StopAllCoroutines();
        
        if (audioSource != null) audioSource.Stop();

        ClearCards();
        resultPanel.SetActive(true);
        PlayResultBackgroundVideo();

        if (tenResults != null && tenResults.Count > 0)
        {
            for (int i = 0; i < tenResults.Count; i++)
            {
                CreateCard(tenResults[i], tenIsNewList[i]);
            }
        }
        else if (singleResult != null)
        {
            CreateCard(singleResult, singleIsNew);
        }
    }

    void CheckSwipeGestureRealtime()
    {
        if (!isWaitingForSwipe) return;

        Vector2 swipeData = touchEndPos - touchStartPos;

        if (swipeData.magnitude > 80f)
        {
            if (swipeData.y > 40f || swipeData.x > 40f)
            {
                isWaitingForSwipe = false;
            }
        }
    }

    public void CloseResult()
    {
        resultPanel.SetActive(false);
        if (gachaVideoPlayer != null) gachaVideoPlayer.Stop();
        if (videoDisplay != null) videoDisplay.gameObject.SetActive(false);
    }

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

    IEnumerator ShowOneAfterCutscene(CharacterData result, bool isNew)
    {
        yield return new WaitForSeconds(3f);
        fiveStarCutscene.SetActive(false);
        ClearCards();
        resultPanel.SetActive(true);
        PlayResultBackgroundVideo();
        CreateCard(result, isNew);
    }

    IEnumerator ShowTenAfterCutscene(List<CharacterData> results, List<bool> isNewList)
    {
        yield return new WaitForSeconds(3f);
        fiveStarCutscene.SetActive(false);
        ClearCards();
        resultPanel.SetActive(true);
        PlayResultBackgroundVideo();
        for (int i = 0; i < results.Count; i++)
        {
            CreateCard(results[i], isNewList[i]);
        }
    }

    public void AddTickets()
    {
        ticket += 10;
        PlayerPrefs.SetInt("Ticket", ticket);
        PlayerPrefs.Save();
        UpdateTicketUI();
    }
}