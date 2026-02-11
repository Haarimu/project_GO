using UnityEngine;
using UnityEngine.SceneManagement; 

public class SceneChanger : MonoBehaviour
{
    // 이동하고 싶은 씬의 이름을 입력받을 변수
    public string sceneName;

    // 버튼에 연결할 함수
    public void ChangeScene()
    {
        // 입력한 이름의 씬으로 이동합니다.
        SceneManager.LoadScene(sceneName);
    }

}