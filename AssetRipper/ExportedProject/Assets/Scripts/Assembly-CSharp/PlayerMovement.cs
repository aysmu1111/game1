using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
	[Header("Movement")]
	public float moveSpeed = 6f;

	[SerializeField]
	private float gravity = -9.81f;

	public bool canMove = true;

	[Header("Mouse Look")]
	[SerializeField]
	private float mouseSensitivity = 100f;

	public Transform playerCamera;

	public bool canLook = true;

	[Header("Footsteps")]
	public AudioClip[] footstepClips;

	public AudioSource footstepSource;

	public float footstepInterval = 1f;

	public CharacterController controller;

	private Vector3 velocity;

	private float xRotation;

	private float footstepTimer;

	private Vector3 currentMoveInput;

	private int lastFootstepIndex = -1;

	[SerializeField]
	private GameObject bush;

	[Header("Ambience Fade")]
	[SerializeField]
	private float fadeDuration = 1f;

	[SerializeField]
	private GameObject ambianceTrigger;

	public AudioSource ambienceAudioSource;

	public AudioClip ambienceOutdoor;

	public AudioClip ambienceIndoor;

	public AudioClip ambienceSilent;

	public Coroutine ambienceFadeCoroutine;

	[Header("Scary Ambience Override")]
	public bool isScary;

	[SerializeField]
	private AudioClip ambienceScary;

	private bool isInsideAmbienceTrigger;

	public static PlayerMovement Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 0.5f);
	}

	private void Update()
	{
		HandleMouseLook();
		HandleMovement();
		HandleFootsteps();
	}

	private void HandleMovement()
	{
		if (canMove)
		{
			if (controller.isGrounded && velocity.y < 0f)
			{
				velocity.y = -2f;
			}
			float axisRaw = Input.GetAxisRaw("Horizontal");
			float axisRaw2 = Input.GetAxisRaw("Vertical");
			currentMoveInput = base.transform.right * axisRaw + base.transform.forward * axisRaw2;
			currentMoveInput.Normalize();
			controller.Move(currentMoveInput * moveSpeed * Time.deltaTime);
			velocity.y += gravity * Time.deltaTime;
			controller.Move(velocity * Time.deltaTime);
		}
	}

	private void HandleMouseLook()
	{
		if (canLook && !(Time.timeScale <= 0f))
		{
			float num = Input.GetAxis("Mouse X") * mouseSensitivity;
			float num2 = Input.GetAxis("Mouse Y") * mouseSensitivity;
			xRotation -= num2;
			xRotation = Mathf.Clamp(xRotation, -90f, 90f);
			playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
			base.transform.Rotate(Vector3.up * num);
		}
	}

	private void HandleFootsteps()
	{
		if (!canMove || footstepClips.Length == 0 || footstepSource == null)
		{
			return;
		}
		if (currentMoveInput.magnitude > 0.1f && controller.isGrounded)
		{
			footstepTimer += Time.deltaTime;
			if (footstepTimer >= footstepInterval)
			{
				PlayRandomFootstep();
				footstepTimer = 0f;
			}
		}
		else
		{
			footstepTimer = footstepInterval;
		}
	}

	private void PlayRandomFootstep()
	{
		if (footstepClips.Length != 0)
		{
			int num;
			do
			{
				num = Random.Range(0, footstepClips.Length);
			}
			while (footstepClips.Length > 1 && num == lastFootstepIndex);
			footstepSource.PlayOneShot(footstepClips[num]);
			lastFootstepIndex = num;
		}
	}

	public void SetCameraPitch(float value)
	{
		xRotation = value;
	}

	public void SetMouseSensitivity(float value)
	{
		mouseSensitivity = value;
		PlayerPrefs.SetFloat("MouseSensitivity", value);
		PlayerPrefs.Save();
	}

	private void OnTriggerEnter(Collider collision)
	{
		if (collision.gameObject == EventManager.Instance.counterTrigger)
		{
			collision.gameObject.SetActive(value: false);
			EventManager.Instance.ClearObjective();
			EventManager.Instance.AdvanceGameProgress();
		}
		else if (collision.gameObject == EventManager.Instance.lurkingKillerTrigger)
		{
			EventManager.Instance.ActivateLurkingKiller();
		}
		else if (collision.gameObject == EventManager.Instance.oldManTrigger)
		{
			EventManager.Instance.AdvanceGameProgress();
		}
		else if (collision.gameObject == EventManager.Instance.employeeJumpscareTrigger)
		{
			EventManager.Instance.AdvanceGameProgress();
		}
		else if (collision.gameObject.CompareTag("LurkingEmployeeTrigger"))
		{
			EventManager.Instance.ActivateLurkingEmployees();
		}
		else if (collision.gameObject == EventManager.Instance.lurkingKillerRoadTrigger)
		{
			EventManager.Instance.ActivateLurkingKillerRoad();
		}
		else if (collision.gameObject == EventManager.Instance.bushTrigger)
		{
			collision.gameObject.SetActive(value: false);
			bush.SetActive(value: true);
		}
		else
		{
			if (!(collision.gameObject == ambianceTrigger))
			{
				return;
			}
			isInsideAmbienceTrigger = true;
			if (!isScary)
			{
				if (EventManager.Instance.isPowerOn)
				{
					ChangeAmbience(ambienceIndoor);
				}
				else
				{
					ChangeAmbience(ambienceSilent);
				}
			}
		}
	}

	private void OnTriggerExit(Collider collision)
	{
		if (collision.gameObject == ambianceTrigger)
		{
			isInsideAmbienceTrigger = false;
			if (!isScary)
			{
				ChangeAmbience(ambienceOutdoor);
			}
		}
	}

	public void SetScaryAmbience(bool value)
	{
		isScary = value;
		if (isScary)
		{
			ChangeAmbience(ambienceScary);
		}
		else if (isInsideAmbienceTrigger)
		{
			if (EventManager.Instance.isPowerOn)
			{
				ChangeAmbience(ambienceIndoor);
			}
			else
			{
				ChangeAmbience(ambienceSilent);
			}
		}
		else
		{
			ChangeAmbience(ambienceOutdoor);
		}
	}

	public void ChangeAmbience(AudioClip newClip)
	{
		if (ambienceFadeCoroutine != null)
		{
			StopCoroutine(ambienceFadeCoroutine);
		}
		ambienceFadeCoroutine = StartCoroutine(FadeAmbience(newClip));
	}

	private IEnumerator FadeAmbience(AudioClip newClip)
	{
		float startVolume = ambienceAudioSource.volume;
		float t = 0f;
		while (t < fadeDuration)
		{
			t += Time.deltaTime;
			ambienceAudioSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
			yield return null;
		}
		ambienceAudioSource.clip = newClip;
		ambienceAudioSource.Play();
		t = 0f;
		while (t < fadeDuration)
		{
			t += Time.deltaTime;
			ambienceAudioSource.volume = Mathf.Lerp(0f, startVolume, t / fadeDuration);
			yield return null;
		}
		ambienceAudioSource.volume = startVolume;
	}
}
