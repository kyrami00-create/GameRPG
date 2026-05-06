using UnityEngine;
using UnityEngine.SceneManagement;
public class Scene_Manage : MonoBehaviour
{
    public void _Scene_Manager(int SceneNum)
    {
        SceneManager.LoadScene(SceneNum);
    }
}
