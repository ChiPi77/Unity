using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnTitle : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnReturnTitle()
    {
        // "TitleScene" は実際のタイトルシーンの名前に変えてね
        SceneManager.LoadScene("TitleScene");
    }

}
