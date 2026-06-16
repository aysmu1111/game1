using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
	[SerializeField]
	private float range = 3f;

	[SerializeField]
	private LayerMask interactableLayer;

	[SerializeField]
	private Camera playerCamera;

	[SerializeField]
	private Text pressEText;

	[SerializeField]
	private Text holdEText;

	private string defaultHoldText = "Hold E";

	[SerializeField]
	private GameObject flashlight;

	public bool canUseFlashlight;

	public bool flashlightActive;

	[SerializeField]
	private float cleanDuration = 2f;

	[SerializeField]
	private int progressSteps = 5;

	[SerializeField]
	private GameObject lurkingEmployeeBushes;

	private float holdTimer;

	private GameObject currentCleaningObject;

	private bool isCleaning;

	private bool isHoldingItem;

	private int scatteredItemsCount = 5;

	private int stainCount;

	private int windowStainCount;

	[SerializeField]
	private float shakeDuration = 0.35f;

	[SerializeField]
	private float shakeMagnitude = 0.25f;

	[SerializeField]
	private float shakeSpeed = 60f;

	private Vector3 cameraOriginalPos;

	[SerializeField]
	private AudioClip broomSweep;

	[SerializeField]
	private AudioClip spongeClean;

	[SerializeField]
	private AudioClip flashlightAudio;

	[SerializeField]
	private AudioSource oneShotAudioSource;

	private int lastStarCount;

	[Header("Saw QTE")]
	[SerializeField]
	private GameObject sawUI;

	[SerializeField]
	private Transform sawHandle;

	[SerializeField]
	private Image qteTimerBar;

	[SerializeField]
	private Image qteProgressBar;

	[SerializeField]
	private float qteDuration = 3f;

	[SerializeField]
	private int pressesRequired = 20;

	[SerializeField]
	private float sawMoveDistance = 80f;

	[SerializeField]
	private float sawLerpSpeed = 12f;

	[SerializeField]
	private ParticleSystem sawSparkParticles;

	[SerializeField]
	private int sparkAmount = 10;

	private Vector3 sawTargetPos;

	private float qteTimer;

	private int currentPresses;

	private bool qteActive;

	private bool sawDirection;

	private Vector3 sawStartPos;

	[SerializeField]
	private Button goodMenuButton;

	[SerializeField]
	private Button badMenuButton;

	[SerializeField]
	private Button retryButton;

	[Header("Pause Settings")]
	[SerializeField]
	private GameObject pausePanel;

	[SerializeField]
	private GameObject menuBlack;

	[SerializeField]
	private Button resumeButton;

	[SerializeField]
	private Button menuButton;

	private bool isPaused;

	public bool canPause = true;

	public static PlayerInteraction Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		goodMenuButton.onClick.AddListener(delegate
		{
			LoadMenu();
		});
		badMenuButton.onClick.AddListener(delegate
		{
			LoadMenu();
		});
		retryButton.onClick.AddListener(delegate
		{
			EventManager.Instance.failedGoodEndingUI.SetActive(value: false);
			Invoke("ReloadScene", 2f);
		});
		resumeButton.onClick.AddListener(delegate
		{
			TogglePause();
		});
		menuButton.onClick.AddListener(delegate
		{
			LoadMenu();
		});
	}

	private void ReloadScene()
	{
		SceneManager.LoadScene("GameScene");
	}

	private void Start()
	{
		pressEText.gameObject.SetActive(value: false);
		stainCount = EventManager.Instance.stains.Length;
		windowStainCount = EventManager.Instance.windowStains.Length;
	}

	private void Update()
	{
		HandleRaycast();
		if (Input.GetKeyDown(KeyCode.F) && canUseFlashlight)
		{
			EventManager.Instance.flashlightText.gameObject.SetActive(value: false);
			ToggleFlashlight();
		}
		if (qteActive)
		{
			UpdateSawQTE();
			UpdateSawMovement();
		}
		if (canPause && Input.GetKeyDown(KeyCode.Escape))
		{
			TogglePause();
		}
	}

	private void TogglePause()
	{
		isPaused = !isPaused;
		if (isPaused)
		{
			pausePanel.SetActive(value: true);
			Time.timeScale = 0f;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			AudioListener.pause = true;
		}
		else if (!isPaused)
		{
			pausePanel.SetActive(value: false);
			Time.timeScale = 1f;
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			AudioListener.pause = false;
		}
	}

	private void LoadMenu()
	{
		StartCoroutine(LoadMenuCoroutine());
	}

	private IEnumerator LoadMenuCoroutine()
	{
		menuBlack.SetActive(value: true);
		yield return new WaitForSecondsRealtime(2f);
		SceneManager.LoadScene("MenuScene");
	}

	public void TriggerJumpScareShake()
	{
		StopAllCoroutines();
		StartCoroutine(CameraShake());
	}

	private IEnumerator CameraShake()
	{
		float elapsed = 0f;
		cameraOriginalPos = playerCamera.transform.localPosition;
		while (elapsed < shakeDuration)
		{
			float x = (Mathf.PerlinNoise(Time.time * shakeSpeed, 0f) - 0.5f) * 2f * shakeMagnitude;
			float y = (Mathf.PerlinNoise(0f, Time.time * shakeSpeed) - 0.5f) * 2f * shakeMagnitude;
			playerCamera.transform.localPosition = cameraOriginalPos + new Vector3(x, y, 0f);
			elapsed += Time.deltaTime;
			yield return null;
		}
		playerCamera.transform.localPosition = cameraOriginalPos;
	}

	public void ToggleFlashlight()
	{
		flashlightActive = !flashlightActive;
		oneShotAudioSource.PlayOneShot(flashlightAudio);
		if (flashlightActive)
		{
			flashlight.SetActive(value: true);
		}
		else if (!flashlightActive)
		{
			flashlight.SetActive(value: false);
		}
	}

	private void FinishCleaning(GameObject obj, bool isWindow)
	{
		obj.SetActive(value: false);
		if (isWindow)
		{
			windowStainCount--;
			if (windowStainCount == 0)
			{
				EventManager.Instance.AdvanceGameProgress();
			}
			else if (windowStainCount == 5)
			{
				ActivateLurkingEmployeeBushes();
			}
		}
		else
		{
			stainCount--;
			if (stainCount == 0)
			{
				EventManager.Instance.AdvanceGameProgress();
			}
		}
		ResetCleaning();
	}

	private void ResetCleaning()
	{
		isCleaning = false;
		holdTimer = 0f;
		currentCleaningObject = null;
		holdEText.text = "";
		lastStarCount = 0;
	}

	private void ActivateLurkingEmployeeBushes()
	{
		StartCoroutine(ActivateLurkingEmployeeBushesCoroutine(8f));
	}

	private IEnumerator ActivateLurkingEmployeeBushesCoroutine(float time)
	{
		lurkingEmployeeBushes.SetActive(value: true);
		yield return new WaitForSeconds(time);
		lurkingEmployeeBushes.SetActive(value: false);
	}

	public void StartSawQTE()
	{
		qteActive = true;
		sawUI.SetActive(value: true);
		sawHandle.gameObject.SetActive(value: true);
		sawStartPos = sawHandle.localPosition;
		sawTargetPos = sawStartPos;
		qteTimer = qteDuration;
		currentPresses = 0;
		qteTimerBar.fillAmount = 1f;
		qteProgressBar.fillAmount = 0f;
	}

	private void UpdateSawQTE()
	{
		qteTimer -= Time.deltaTime;
		qteTimerBar.fillAmount = qteTimer / qteDuration;
		if (Input.GetKeyDown(KeyCode.E))
		{
			currentPresses++;
			qteProgressBar.fillAmount = (float)currentPresses / (float)pressesRequired;
			MoveSaw();
		}
		if (currentPresses >= pressesRequired)
		{
			FinishQTE(success: true);
		}
		else if (qteTimer <= 0f)
		{
			FinishQTE(success: false);
		}
	}

	private void FinishQTE(bool success)
	{
		qteActive = false;
		sawHandle.localPosition = sawStartPos;
		sawHandle.gameObject.SetActive(value: false);
		sawUI.SetActive(value: false);
		if (success)
		{
			EventManager.Instance.AdvanceGameProgress();
		}
		else
		{
			EventManager.Instance.SkipToGameProgress(139);
		}
	}

	private void MoveSaw()
	{
		sawDirection = !sawDirection;
		if (sawDirection)
		{
			sawTargetPos = sawStartPos + new Vector3(sawMoveDistance, 0f, 0f);
		}
		else
		{
			sawTargetPos = sawStartPos - new Vector3(sawMoveDistance, 0f, 0f);
		}
		sawSparkParticles.Emit(sparkAmount);
	}

	private void UpdateSawMovement()
	{
		sawHandle.localPosition = Vector3.Lerp(sawHandle.localPosition, sawTargetPos, Time.deltaTime * sawLerpSpeed);
	}

	private void HandleRaycast()
	{
		pressEText.gameObject.SetActive(value: false);
		holdEText.gameObject.SetActive(value: false);
		if (!Physics.Raycast(new Ray(playerCamera.transform.position, playerCamera.transform.forward), out var hitInfo, range, interactableLayer))
		{
			return;
		}
		if (hitInfo.collider.CompareTag("Door"))
		{
			pressEText.gameObject.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.E))
			{
				hitInfo.collider.gameObject.GetComponent<Door>().OpenDoor(includeSound: true);
			}
		}
		else if (hitInfo.collider.CompareTag("Advance"))
		{
			pressEText.gameObject.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.E))
			{
				EventManager.Instance.AdvanceGameProgress();
			}
		}
		else if (hitInfo.collider.CompareTag("BackDoor") && !EventManager.Instance.dialogActive)
		{
			pressEText.gameObject.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.E))
			{
				EventManager.Instance.BackDoorDialog();
			}
		}
		else if (hitInfo.collider.gameObject.CompareTag("Guitar") && !isHoldingItem)
		{
			pressEText.gameObject.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.E))
			{
				isHoldingItem = true;
				EventManager.Instance.guitarOnFloor.SetActive(value: false);
				EventManager.Instance.guitarInHand.SetActive(value: true);
				EventManager.Instance.guitarIndicator.tag = "GuitarIndicator";
				EventManager.Instance.oneShotAudioSource.PlayOneShot(EventManager.Instance.objectGrab, 0.35f);
			}
		}
		else if (hitInfo.collider.gameObject.CompareTag("GuitarIndicator") && isHoldingItem)
		{
			pressEText.gameObject.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.E))
			{
				isHoldingItem = false;
				EventManager.Instance.guitarOnDisplay.SetActive(value: true);
				EventManager.Instance.guitarInHand.SetActive(value: false);
				EventManager.Instance.guitarIndicator.SetActive(value: false);
				EventManager.Instance.oneShotAudioSource.PlayOneShot(EventManager.Instance.objectPlace, 0.5f);
				scatteredItemsCount--;
				if (scatteredItemsCount == 0)
				{
					EventManager.Instance.AdvanceGameProgress();
				}
			}
		}
		else if (hitInfo.collider.gameObject.CompareTag("Hammer") && !isHoldingItem)
		{
			pressEText.gameObject.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.E))
			{
				isHoldingItem = true;
				EventManager.Instance.hammerOnFloor.SetActive(value: false);
				EventManager.Instance.hammerInHand.SetActive(value: true);
				EventManager.Instance.hammerIndicator.tag = "HammerIndicator";
				EventManager.Instance.oneShotAudioSource.PlayOneShot(EventManager.Instance.objectGrab, 0.35f);
			}
		}
		else if (hitInfo.collider.gameObject.CompareTag("HammerIndicator") && isHoldingItem)
		{
			pressEText.gameObject.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.E))
			{
				isHoldingItem = false;
				EventManager.Instance.hammerOnDisplay.SetActive(value: true);
				EventManager.Instance.hammerInHand.SetActive(value: false);
				EventManager.Instance.hammerIndicator.SetActive(value: false);
				EventManager.Instance.oneShotAudioSource.PlayOneShot(EventManager.Instance.objectPlace, 0.5f);
				scatteredItemsCount--;
				if (scatteredItemsCount == 0)
				{
					EventManager.Instance.AdvanceGameProgress();
				}
			}
		}
		else if (hitInfo.collider.gameObject.CompareTag("Bengal") && !isHoldingItem)
		{
			pressEText.gameObject.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.E))
			{
				isHoldingItem = true;
				EventManager.Instance.bengalOnFloor.SetActive(value: false);
				EventManager.Instance.bengalInHand.SetActive(value: true);
				EventManager.Instance.bengalIndicator.tag = "BengalIndicator";
				EventManager.Instance.oneShotAudioSource.PlayOneShot(EventManager.Instance.objectGrab, 0.35f);
			}
		}
		else if (hitInfo.collider.gameObject.CompareTag("BengalIndicator") && isHoldingItem)
		{
			pressEText.gameObject.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.E))
			{
				isHoldingItem = false;
				EventManager.Instance.bengalOnDisplay.SetActive(value: true);
				EventManager.Instance.bengalInHand.SetActive(value: false);
				EventManager.Instance.bengalIndicator.SetActive(value: false);
				EventManager.Instance.oneShotAudioSource.PlayOneShot(EventManager.Instance.objectPlace, 0.5f);
				scatteredItemsCount--;
				if (scatteredItemsCount == 0)
				{
					EventManager.Instance.AdvanceGameProgress();
				}
			}
		}
		else if (hitInfo.collider.gameObject.CompareTag("Axe") && !isHoldingItem)
		{
			pressEText.gameObject.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.E))
			{
				isHoldingItem = true;
				EventManager.Instance.axeOnFloor.SetActive(value: false);
				EventManager.Instance.axeInHand.SetActive(value: true);
				EventManager.Instance.axeIndicator.tag = "AxeIndicator";
				EventManager.Instance.oneShotAudioSource.PlayOneShot(EventManager.Instance.objectGrab, 0.35f);
			}
		}
		else if (hitInfo.collider.gameObject.CompareTag("AxeIndicator") && isHoldingItem)
		{
			pressEText.gameObject.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.E))
			{
				isHoldingItem = false;
				EventManager.Instance.axeOnDisplay.SetActive(value: true);
				EventManager.Instance.axeInHand.SetActive(value: false);
				EventManager.Instance.axeIndicator.SetActive(value: false);
				EventManager.Instance.oneShotAudioSource.PlayOneShot(EventManager.Instance.objectPlace, 0.5f);
				scatteredItemsCount--;
				if (scatteredItemsCount == 0)
				{
					EventManager.Instance.AdvanceGameProgress();
				}
			}
		}
		else if (hitInfo.collider.gameObject.CompareTag("Flashlight") && !isHoldingItem)
		{
			pressEText.gameObject.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.E))
			{
				isHoldingItem = true;
				EventManager.Instance.flashlightOnFloor.SetActive(value: false);
				EventManager.Instance.flashlightInHand.SetActive(value: true);
				EventManager.Instance.flashlightIndicator.tag = "FlashlightIndicator";
				EventManager.Instance.oneShotAudioSource.PlayOneShot(EventManager.Instance.objectGrab, 0.35f);
			}
		}
		else if (hitInfo.collider.gameObject.CompareTag("FlashlightIndicator") && isHoldingItem)
		{
			pressEText.gameObject.SetActive(value: true);
			if (Input.GetKeyDown(KeyCode.E))
			{
				isHoldingItem = false;
				EventManager.Instance.flashlightOnDisplay.SetActive(value: true);
				EventManager.Instance.flashlightInHand.SetActive(value: false);
				EventManager.Instance.flashlightIndicator.SetActive(value: false);
				EventManager.Instance.oneShotAudioSource.PlayOneShot(EventManager.Instance.objectPlace, 0.5f);
				scatteredItemsCount--;
				if (scatteredItemsCount == 0)
				{
					EventManager.Instance.AdvanceGameProgress();
				}
			}
		}
		else if (hitInfo.collider.CompareTag("Stain") || hitInfo.collider.CompareTag("Window"))
		{
			holdEText.gameObject.SetActive(value: true);
			if (!isCleaning)
			{
				holdEText.text = defaultHoldText;
			}
			if (Input.GetKey(KeyCode.E))
			{
				if (!isCleaning)
				{
					isCleaning = true;
					currentCleaningObject = hitInfo.collider.gameObject;
					holdTimer = 0f;
				}
				if (!(currentCleaningObject == hitInfo.collider.gameObject))
				{
					return;
				}
				holdTimer += Time.deltaTime;
				float num = cleanDuration / (float)progressSteps;
				int num2 = Mathf.Clamp(Mathf.FloorToInt(holdTimer / num) + 1, 1, progressSteps);
				holdEText.text = new string('*', num2);
				if (num2 > lastStarCount)
				{
					if (hitInfo.collider.CompareTag("Window"))
					{
						oneShotAudioSource.PlayOneShot(spongeClean, 0.4f);
					}
					else
					{
						oneShotAudioSource.PlayOneShot(broomSweep, 0.4f);
					}
					lastStarCount = num2;
				}
				if (holdTimer >= cleanDuration)
				{
					FinishCleaning(hitInfo.collider.gameObject, hitInfo.collider.CompareTag("Window"));
				}
			}
			else if (isCleaning)
			{
				ResetCleaning();
				holdEText.text = defaultHoldText;
			}
		}
		else
		{
			pressEText.gameObject.SetActive(value: false);
			holdEText.gameObject.SetActive(value: false);
		}
	}
}
