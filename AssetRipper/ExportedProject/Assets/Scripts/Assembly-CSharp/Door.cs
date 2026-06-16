using UnityEngine;

public class Door : MonoBehaviour
{
	[Header("Door Settings")]
	[SerializeField]
	private Quaternion openDoorRotation;

	[SerializeField]
	private Quaternion closedDoorRotation;

	[SerializeField]
	private float smooth = 1f;

	[Header("Player Blocking Settings")]
	[SerializeField]
	private bool preventClosingOnPlayer = true;

	[SerializeField]
	private LayerMask playerLayer;

	[SerializeField]
	private Collider doorCollider;

	[Header("Sound Settings")]
	[SerializeField]
	private AudioSource doorAudioSource;

	[SerializeField]
	private AudioClip openDoorClip;

	[SerializeField]
	private AudioClip closeDoorClip;

	public bool isOpen;

	public bool isLocked;

	public bool hasSound = true;

	private void Update()
	{
		if (isOpen)
		{
			base.transform.localRotation = Quaternion.Slerp(base.transform.localRotation, openDoorRotation, smooth * Time.deltaTime * 5f);
		}
		else if (!preventClosingOnPlayer || !IsTouchingPlayer())
		{
			base.transform.localRotation = Quaternion.Slerp(base.transform.localRotation, closedDoorRotation, smooth * Time.deltaTime * 5f);
		}
	}

	public void OpenDoor(bool includeSound)
	{
		if (isLocked)
		{
			return;
		}
		isOpen = !isOpen;
		if (includeSound && hasSound)
		{
			if (isOpen)
			{
				doorAudioSource.clip = openDoorClip;
			}
			else
			{
				doorAudioSource.clip = closeDoorClip;
			}
			doorAudioSource.Play();
		}
	}

	private bool IsTouchingPlayer()
	{
		if (doorCollider == null)
		{
			return false;
		}
		Bounds bounds = doorCollider.bounds;
		return Physics.OverlapBox(bounds.center, bounds.extents, base.transform.rotation, playerLayer).Length != 0;
	}
}
