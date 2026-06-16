using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashscreenManager : MonoBehaviour
{
	private void Start()
	{
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		StartCoroutine(LoadMainMenu());
	}

	private IEnumerator LoadMainMenu()
	{
		yield return new WaitForSeconds(10f);
		SceneManager.LoadScene("MenuScene");
	}
}
