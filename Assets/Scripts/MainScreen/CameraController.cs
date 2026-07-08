using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CameraController : MonoBehaviour
{
    float directionForceReduceRate = 0.8f; // 감속 비율
    float directionForceMin = 0.001f; // 설정치 이하일 경우 정지

    bool _userMoveInput; // 현재 조작 하고있는지 아닌지
    Vector3 _startPosition; // 조작 시작 위치
    Vector3 _directionForce; // 조작을 멈췄을 때 서서히 감속하면서 이동

    Camera myCamera;
    GameObject fridge;
    SpriteRenderer background;

    float minX, maxX, minY, maxY;
    float cameraHalfWidth, cameraHalfHeight;

    //줌 속도 변수
    private float perspectiveZoomSpeed = 0.005f;
    private float orthoZoomSpeed = 0.005f;

    

    // Start is called before the first frame update
    void Start()
    {
        myCamera = GetComponent<Camera>();
        fridge = GameObject.FindWithTag("fridge");
        background = GameObject.FindWithTag("background").GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        cameraHalfHeight = myCamera.orthographicSize;
        cameraHalfWidth = cameraHalfHeight * myCamera.aspect;

        var bgBounds = background.bounds;

        minX = bgBounds.min.x + cameraHalfWidth;
        maxX = bgBounds.max.x - cameraHalfWidth;
        minY = bgBounds.min.y + cameraHalfHeight;
        maxY = bgBounds.max.y - cameraHalfHeight;

        if (fridge != null)
        {
            if (fridge.GetComponent<SpriteRenderer>().enabled)  // 냉장고 창 열면 카메라 이동, 확대 축소 안 됨
            {
                ControlCameraPosition(); // 카메라 위치 이동
                ReduceDirectionForce(); // 조작 멈췄을 때 감속
                UpdateCameraPosition(); // 카메라 위치 업데이트

                if (Input.touchCount == 2) // 두 손가락으로 터치했을 때 줌 인/아웃
                {
                    Zoom();
                }
            }
            else  // 냉장고 창 열면 창이 UI처럼 화면 가운데에 오도록
            {
                transform.position = new Vector3(0, 0, transform.position.z);
            }
        }
        else
        {
            fridge = GameObject.FindWithTag("fridge");
        }
    }

    void ControlCameraPosition()
    {
        var mouseWorldPosition = myCamera.ScreenToWorldPoint(Input.mousePosition);
        
        if (Input.GetMouseButtonDown(0)) // 터치하면 이동 시작
        {
            CameraPositionMoveStart(mouseWorldPosition);
        }
        else if (Input.GetMouseButton(0)) // 드래그 하면 이동 중
        {
            CameraPositionMoveProgress(mouseWorldPosition);
        }
        else // 이동 중지
        {
            CameraPositionMoveEnd();
        }
    }

    void CameraPositionMoveStart(Vector3 startPosition)
    {
        _userMoveInput = true;
        _startPosition = startPosition;
        _directionForce = Vector2.zero; // (0, 0)
    }

    void CameraPositionMoveProgress(Vector3 targetPosition)
    {
        if (!_userMoveInput)
        {
            CameraPositionMoveStart(targetPosition);
            return;
        }

        _directionForce = _startPosition - targetPosition;
    }

    void CameraPositionMoveEnd()
    {
        _userMoveInput = false;
    }

    void ReduceDirectionForce()
    {
        if (_userMoveInput)
        {
            return;
        }

        _directionForce *= directionForceReduceRate;

        if (_directionForce.magnitude < directionForceMin)
        {
            _directionForce = Vector3.zero;
        }
    }

    void UpdateCameraPosition()
    {
        if (_directionForce == Vector3.zero)
        {
            return;
        }

        var currentPosition = transform.position;
        var targetPosition = currentPosition + _directionForce;

        // 카메라가 배경 이미지 밖을 비추지 않도록 범위 제한
        targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);

        transform.position = Vector3.Lerp(currentPosition, targetPosition, 0.5f);
    }

    void Zoom()
    {
        //첫 번째 터치 정보 저장
        Touch touchZero = Input.GetTouch(0);
        //두 번째 터치 정보 저장
        Touch touchOne = Input.GetTouch(1);

        //각각 터치의 이전 위치를 계산
        Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
        Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

        //(목적지-현재위치).magnitude : 남은 거리
        //이전 위치와 현재 위치간의 거리를 계산
        float prevTouchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;
        float touchDeltaMag = (touchZero.position - touchOne.position).magnitude;

        //두 손가락 간의 거리를 계산
        float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

        //orthographic모드일 때
        if (GetComponent<Camera>().orthographic)
        {
            GetComponent<Camera>().orthographicSize += deltaMagnitudeDiff * orthoZoomSpeed;
            
            // 최소, 최대 범위 제한
            GetComponent<Camera>().orthographicSize = Mathf.Max(GetComponent<Camera>().orthographicSize, 2f);
            GetComponent<Camera>().orthographicSize = Mathf.Min(GetComponent<Camera>().orthographicSize, 5f);
        }
        //fieldOfView모드일 때
        else
        {
            GetComponent<Camera>().fieldOfView += deltaMagnitudeDiff * perspectiveZoomSpeed;
            GetComponent<Camera>().fieldOfView = Mathf.Clamp(GetComponent<Camera>().fieldOfView, 0.1f, 179.9f);
        }

        
    }
}
