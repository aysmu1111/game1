using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
	private Animator fadeAnimator;

	[SerializeField]
	private GameObject fadeScreen;

	[SerializeField]
	private Button playButton;

	[SerializeField]
	private Button quitButton;

	[SerializeField]
	private Button discordButton;

	[SerializeField]
	private Button youtubeButton;

	[SerializeField]
	private Button resetButton;

	[SerializeField]
	private Button pabloButton;

	private bool hasBooted;

	private bool isOnWarningScreen;

	[SerializeField]
	private GameObject warningUI;

	[SerializeField]
	private Animator cinemachineCameraAnimator;

	[SerializeField]
	private CinemachineBasicMultiChannelPerlin cameraShake;

	[SerializeField]
	private GameObject mainMenu;

	[SerializeField]
	private AudioSource ambience;

	[SerializeField]
	private AudioClip outside;

	[SerializeField]
	private AudioClip silence;

	[SerializeField]
	private AudioClip music;

	private Animator warningUIAnimator;

	private void Awake()
	{
		playButton.onClick.AddListener(delegate
		{
			LoadGameScene();
		});
		quitButton.onClick.AddListener(delegate
		{
			QuitGame();
		});
		discordButton.onClick.AddListener(delegate
		{
			Application.OpenURL("https://discord.gg/vJDjZAF6");
		});
		youtubeButton.onClick.AddListener(delegate
		{
			Application.OpenURL("https://www.youtube.com/@ColourplayGames");
		});
		resetButton.onClick.AddListener(delegate
		{
			PlayerPrefs.DeleteAll();
			PlayerPrefs.Save();
		});
		pabloButton.onClick.AddListener(delegate
		{
			Application.OpenURL("https://linktr.ee/PabloAlegria_");
		});
		fadeAnimator = fadeScreen.GetComponent<Animator>();
		warningUIAnimator = warningUI.GetComponent<Animator>();
	}

	private void Start()
	{
		Time.timeScale = 1f;
		AudioListener.pause = false;
		hasBooted = PlayerPrefs.GetInt("Booted", 0) == 1;
		if (!hasBooted)
		{
			PlayerPrefs.SetInt("Booted", 1);
			PlayerPrefs.Save();
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			cameraShake.FrequencyGain = 0f;
			warningUI.SetActive(value: true);
			isOnWarningScreen = true;
		}
		else
		{
			fadeScreen.SetActive(value: true);
			mainMenu.SetActive(value: true);
			ambience.clip = music;
			ambience.Play();
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
	}

	private void Update()
	{
		if (isOnWarningScreen && Input.anyKeyDown)
		{
			StartCoroutine(ContinueFirstBoot());
			isOnWarningScreen = false;
		}
	}

	private IEnumerator ContinueFirstBoot()
	{
		warningUIAnimator.SetTrigger("fadeOut");
		yield return new WaitForSeconds(3f);
		warningUI.SetActive(value: false);
		fadeScreen.SetActive(value: true);
		cinemachineCameraAnimator.enabled = true;
		cinemachineCameraAnimator.SetTrigger("intro");
		yield return new WaitForSeconds(21f);
		StartCoroutine(FadeAmbience(music, 1f));
		yield return new WaitForSeconds(1f);
		cinemachineCameraAnimator.enabled = false;
		cameraShake.FrequencyGain = 0.5f;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		mainMenu.SetActive(value: true);
	}

	private void LoadGameScene()
	{
		StartCoroutine(LoadGameSceneCoroutine());
	}

	private IEnumerator LoadGameSceneCoroutine()
	{
		fadeAnimator.SetTrigger("fadeIn");
		StartCoroutine(FadeAmbience(silence, 4f));
		yield return new WaitForSeconds(4f);
		SceneManager.LoadScene("GameScene");
	}

	private void QuitGame()
	{
		StartCoroutine(QuitGameCoroutine());
	}

	private IEnumerator QuitGameCoroutine()
	{
		fadeAnimator.SetTrigger("fadeIn");
		yield return new WaitForSeconds(4f);
		Application.Quit();
	}

	private IEnumerator FadeAmbience(AudioClip newClip, float fadeDuration)
	{
		float startVolume = ambience.volume;
		float t = 0f;
		while (t < fadeDuration)
		{
			t += Time.deltaTime;
			ambience.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
			yield return null;
		}
		ambience.clip = newClip;
		ambience.Play();
		t = 0f;
		while (t < fadeDuration)
		{
			t += Time.deltaTime;
			ambience.volume = Mathf.Lerp(0f, startVolume, t / fadeDuration);
			yield return null;
		}
		ambience.volume = startVolume;
	}
}
