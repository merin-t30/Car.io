using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelLoader : MonoBehaviour
{
    public Slider slider;
    private void Start()
    {
        StartCoroutine(SceneLoadDelay());
    }
    IEnumerator SceneLoadDelay()
    {
        for (int i = 0; i < 180; i++)
        {
            yield return new WaitForEndOfFrame();
            slider.value = 0.5f / 180 * i;
        }
        AsyncOperation operation = SceneManager.LoadSceneAsync("Mainmenu");
        while((!operation.isDone)&&NamePicker.namesPicked)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            // slider.value = progress; prince
            slider.value = 0.5f + progress / 2;
            yield return null;
        }
    }
}
