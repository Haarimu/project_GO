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
    public AudioClip sound_BoxOpen;       // [수정] 모든 등급 공통 박스 열기 효과음 (한 가지)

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
    private List<CharacterData> tenResults;
    private string savedResultLog;
    private float lastClickTime = 0f;
    private const float DOUBLE_CLICK_TIME = 0.3f; 
    private bool isSkipTriggered = false;

    

// --- 1단계: 대기 영상 무한 루프 재생 코루틴 (오픈 타이밍 단축 버전) ---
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
            // 등급에 맞는 '열리는 영상' 매칭
            VideoClip openClip = clip_Open_3Star;
            if (rarity == 4)       openClip = clip_Open_4Star;
            else if (rarity == 5)  openClip = clip_Open_5Star;

            if (sound_BoxOpen != null)
            {
                // [수정] 소리가 끝나기 약간 전(0.7배속 지점)까지만 대기합니다.
                // 0.7f 값을 조절하여 타이밍을 더 당기거나 늘릴 수 있습니다. (예: 0.6f로 하면 더 빨라짐)
                float waitDelay = sound_BoxOpen.length * 0.7f; 
                yield return new WaitForSeconds(waitDelay); 
            }

            // 상자가 조금 더 칼박자에 맞춰 열리기 시작합니다.
            StartCoroutine(PlayGachaOpenVideo(openClip, onSwipeSuccess));
        }

    }

    // --- 2단계: 박스 열리는 연출 영상 1회 재생 코루틴 (깜빡임 완화 버전) ---
    IEnumerator PlayGachaOpenVideo(VideoClip openClip, System.Action onOpenComplete)
    {
        if (openClip == null)
        {
            onOpenComplete?.Invoke();
            yield break;
        }

        // [핵심 변경] 이전에는 여기서 화면을 한 번 껐다 켰기 때문에 메인 화면이 깜빡 보였습니다.
        // 이제 화면을 끄지 않고, 켜진 상태 그대로 뒤에서 다음 영상을 '준비'시킵니다.
        gachaVideoPlayer.clip = openClip;
        gachaVideoPlayer.isLooping = false; 

        // 비디오 오디오를 AudioSource 채널로 전달
        if (audioSource != null)
        {
            gachaVideoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
            gachaVideoPlayer.EnableAudioTrack(0, true);
            gachaVideoPlayer.SetTargetAudioSource(0, audioSource);
        }

        gachaVideoPlayer.Prepare();
        // 화면은 그대로 살아있는 채로, 다음 영상의 로딩(Prepare)을 백그라운드에서 조용히 기다립니다.
        while (!gachaVideoPlayer.isPrepared) yield return null;

        // 준비가 끝난 순간 바로 재생을 팍! 시작하므로 화면이 꺼지는 틈새가 전혀 발생하지 않습니다.
        gachaVideoPlayer.Play();
        yield return null;

        // 영상이 끝날 때까지 대기
        while (gachaVideoPlayer.isPlaying && !isSkipTriggered)
        {
            yield return null;
        }

        // 전체 가챠 시퀀스가 완전히 끝난 이 시점에만 비디오 오브젝트를 꺼줍니다.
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
            gachaVideoPlayer.isLooping = true; // 무한 반복
            gachaVideoPlayer.Play();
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

            //보관함에 추가
            if (CharacterStorageManager.Instance != null)
            {
                CharacterStorageManager.Instance.AddCharacter(character);
            }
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
    // 마일리지 UI 텍스트 갱신 함수
    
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
        if (data == null || cardPrefab == null || gridParent == null) return;

        // 카드 생성
        GameObject newCard = Instantiate(cardPrefab, gridParent);

        // ----------------------------------------------------
        // [방식 A] GachaCard 스크립트가 프리팹에 붙어있는 경우 (추천)
        // ----------------------------------------------------
        GachaCard cardScript = newCard.GetComponent<GachaCard>();
        if (cardScript != null)
        {
            // GachaCard 내부에서 텍스트, 캐릭터 이미지, 임시 이미지(defaultIcon), 성급 색상을 전부 세팅합니다.
            cardScript.SetupCard(data, defaultIcon);
            return;
        }

        // ----------------------------------------------------
        // [방식 B] GachaCard 스크립트가 없을 때 실행되는 예비(Fallback) 로직
        // ----------------------------------------------------
        // 1. 텍스트 설정
        TMP_Text cardText = newCard.GetComponentInChildren<TMP_Text>();
        if (cardText != null)
        {
            cardText.text = $"{data.characterName}\n{data.rarity}★";
        }

        // 2. 캐릭터 아이콘 이미지 설정 (진짜 이미지 없으면 임시 더미 이미지 사용)
        // 자식 오브젝트 중 "IconImage"라는 이름을 가진 Image를 먼저 찾거나, 없으면 첫 번째 Image를 사용
        Image cardImage = null;
        Image[] images = newCard.GetComponentsInChildren<Image>();

        foreach (Image img in images)
        {
            // 배경(card 본체)이 아닌 아이콘용 자식 Image를 지정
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
                cardImage.sprite = data.characterIcon; // 1순위: 진짜 이미지
            }
            else if (defaultIcon != null)
            {
                cardImage.sprite = defaultIcon; // 2순위: 임시 더미 이미지
            }

            cardImage.gameObject.SetActive(true);
        }

        // 3. 성급별 카드 테두리/배경 색상 처리
        Image bgImage = newCard.GetComponent<Image>();
        if (bgImage != null)
        {
            switch (data.rarity)
            {
                case 3: bgImage.color = new Color32(75, 140, 255, 255); break;  // 3성: 파랑
                case 4: bgImage.color = new Color32(180, 70, 255, 255); break;  // 4성: 보라
                case 5: bgImage.color = new Color32(255, 200, 50, 255); break;  // 5성: 노랑/골드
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
        tenResults = null; // 단챠일 때는 연차 결과 리스트 초기화

        // 두 번째 인자로 단챠 결과의 등급을 함께 전달합니다.
        StartCoroutine(PlayGachaWaitVideo(targetClip, singleResult.rarity, () => {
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
                PlayResultBackgroundVideo();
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
        int highestRarity = hasFiveStar ? 5 : 4;

        isTenDraw = true;

        // 두 번째 인자로 10연차 최고 결과 등급을 함께 전달합니다.
        StartCoroutine(PlayGachaWaitVideo(targetClip, highestRarity, () => {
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
                PlayResultBackgroundVideo();
                foreach (var r in tenResults) CreateCard(r);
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
                
                // [추가] 스킵이 발동하는 두 번째 클릭 순간에는 소리를 내지 않고 정지시킵니다.
                if (audioSource != null) audioSource.Stop();
                
                SkipToFinalResult();
                return;
            }
            lastClickTime = Time.time;
        }
        
        if (!isWaitingForSwipe) return;

        // --- 마우스 입력 처리 (첫 번째 클릭 시에만 소리 재생) ---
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

        // --- 모바일 터치 입력 처리 ---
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
    // --- 모든 연출을 완전 생략하고 결과창만 바로 세팅하는 스키퍼 함수 ---
    void SkipToFinalResult()
    {
        isWaitingForSwipe = false;
        StopAllCoroutines();
        
        if (audioSource != null) audioSource.Stop();

        ClearCards();
        resultPanel.SetActive(true);

        // [추가] 결과창 배경 영상 무한 재생 시작
        PlayResultBackgroundVideo();

        if (tenResults != null && tenResults.Count > 0)
        {
            foreach (var r in tenResults) CreateCard(r);
        }
        else if (singleResult != null)
        {
            CreateCard(singleResult);
        }
    }
    // 이제 이 함수는 실제 스와이프가 성공해 다음 연출로 넘어가는 판정만 담당합니다.
    void CheckSwipeGestureRealtime()
    {
        if (!isWaitingForSwipe) return;

        Vector2 swipeData = touchEndPos - touchStartPos;

        // 실제 대기 루프 탈출 판정 (80 픽셀 이상 시원하게 밀었을 때)
        if (swipeData.magnitude > 80f)
        {
            if (swipeData.y > 40f || swipeData.x > 40f)
            {
                isWaitingForSwipe = false; // 대기 루프 탈출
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

    IEnumerator ShowOneAfterCutscene(CharacterData result)
    {
        yield return new WaitForSeconds(3f);
        fiveStarCutscene.SetActive(false);
        ClearCards();
        resultPanel.SetActive(true);
        PlayResultBackgroundVideo();
        CreateCard(result);
    }

    IEnumerator ShowTenAfterCutscene(List<CharacterData> results)
    {
        yield return new WaitForSeconds(3f);
        fiveStarCutscene.SetActive(false);
        ClearCards();
        resultPanel.SetActive(true);
        PlayResultBackgroundVideo();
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