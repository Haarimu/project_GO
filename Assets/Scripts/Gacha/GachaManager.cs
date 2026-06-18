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
    private bool isTenDraw = false;
    private CharacterData singleResult;
    private List<CharacterData> tenResults;
    private string savedResultLog;
    private float lastClickTime = 0f;
    private const float DOUBLE_CLICK_TIME = 0.3f; 
    private bool isSkipTriggered = false;

    // --- 1단계: 등급별 대기 영상 무한 루프 재생 코루틴 ---
    IEnumerator PlayGachaWaitVideo(VideoClip clip, int rarity, System.Action onSwipeSuccess)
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

        // 유저가 밀어서 상자를 열 때까지 대기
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
            // [포인트] 영상을 멈추거나 끄지 않습니다! 대기 영상은 이 아래에서도 계속 무한루프로 움직이고 있습니다.

            // 등급에 맞는 '열리는 영상' 매칭
            VideoClip openClip = clip_Open_3Star;
            if (rarity == 4)       openClip = clip_Open_4Star;
            else if (rarity == 5)  openClip = clip_Open_5Star;

            // 영상이 계속 흘러가는 상태 그대로 위에 효과음을 얹어서 재생합니다.
            if (audioSource != null && sound_BoxOpen != null)
            {
                audioSource.PlayOneShot(sound_BoxOpen);
                
                // 효과음이 끝날 때까지 대기 영상 상태를 그대로 유지하며 기다립니다.
                float soundLength = sound_BoxOpen.length;
                yield return new WaitForSeconds(soundLength); 
            }

            // 효과음이 완벽히 끝난 바로 지금! 첫 번째 영상을 끄고 두 번째 영상으로 넘어갑니다.
            gachaVideoPlayer.Stop();
            videoDisplay.gameObject.SetActive(false);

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

        videoDisplay.gameObject.SetActive(false);
        gachaVideoPlayer.clip = openClip;
        gachaVideoPlayer.isLooping = false; 

        // === 비디오 오디오를 GachaManager의 AudioSource로 전달하도록 설정 ===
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
        videoDisplay.gameObject.SetActive(true);

        // [수정] 억지 대기 시간(elapsed)을 삭제하고, 영상이 정상 재생 중일 때만 대기합니다.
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
                foreach (var r in tenResults) CreateCard(r);
            }
        }));
    }

    void Update()
    {
        // 비디오 대기 상태나 5성 컷신 연출 중이 아닐 때는 입력을 처리하지 않음
        if (!isWaitingForSwipe && !gachaVideoPlayer.isPlaying && (fiveStarCutscene == null || !fiveStarCutscene.activeSelf)) return;

        // --- 실시간 더블 탭 스킵 감지 ---
        if (Input.GetMouseButtonDown(0))
        {
            float timeSinceLastClick = Time.time - lastClickTime;
            if (timeSinceLastClick <= DOUBLE_CLICK_TIME)
            {
                Debug.Log("더블 탭 감지! 즉시 스킵 실행");
                isSkipTriggered = true;
                
                // 대기 영상 루프나 연출 영상, 혹은 5성 컷신이 켜져 있을 때 더블 탭하면 일괄 즉시 스킵 처리
                SkipToFinalResult();
                return;
            }
            lastClickTime = Time.time;
        }
        
        // 스와이프 제스처는 '대기 영상 루프 상태'일 때만 체크합니다.
        if (!isWaitingForSwipe) return;

        // PC 마우스 입력 감지
        if (Input.GetMouseButtonDown(0))
        {
            touchStartPos = Input.mousePosition;
        }
        if (Input.GetMouseButtonUp(0))
        {
            touchEndPos = Input.mousePosition;
            CheckSwipeGesture(); 
        }

        // 모바일 터치 입력 감지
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

    // --- 모든 연출을 완전 생략하고 결과창만 바로 세팅하는 스키퍼 함수 ---
    void SkipToFinalResult()
    {
        isWaitingForSwipe = false;
        StopAllCoroutines(); // 현재 돌고 있는 모든 연출 코루틴 중지
        
        gachaVideoPlayer.Stop();
        videoDisplay.gameObject.SetActive(false);
        if (fiveStarCutscene != null) fiveStarCutscene.SetActive(false);

        ClearCards();
        resultPanel.SetActive(true);

        // 연차 리스트 데이터가 있으면 10개 빌드, 없으면 단챠 빌드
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