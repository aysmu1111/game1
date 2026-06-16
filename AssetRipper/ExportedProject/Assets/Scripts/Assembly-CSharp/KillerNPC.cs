using UnityEngine;
using UnityEngine.AI;

public class KillerNPC : MonoBehaviour
{
	public bool isChasing;

	public bool jumpscared;

	[SerializeField]
	private Transform headTransform;

	private NavMeshAgent agent;

	private void Awake()
	{
		agent = GetComponent<NavMeshAgent>();
	}

	private void Update()
	{
		if (isChasing)
		{
			GetComponent<NavMeshAgent>().SetDestination(PlayerMovement.Instance.transform.position);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Door"))
		{
			Door component = other.GetComponent<Door>();
			if (component != null && !component.isOpen)
			{
				component.OpenDoor(includeSound: true);
			}
		}
		else if (other.CompareTag("Player") && !jumpscared)
		{
			jumpscared = true;
			isChasing = false;
			EventManager.Instance.wasKilledByRunningKiller = true;
			EventManager.Instance.ClearObjective();
			NavMeshAgent component2 = GetComponent<NavMeshAgent>();
			if (component2 != null)
			{
				component2.enabled = false;
			}
			Vector3 vector = other.transform.position - base.transform.position;
			vector.y = 0f;
			if (vector != Vector3.zero)
			{
				base.transform.rotation = Quaternion.LookRotation(vector);
			}
			EventManager.Instance.backDoor.tag = "Untagged";
			GetComponent<Animator>().SetBool("run", value: true);
			PlayerMovement.Instance.canMove = false;
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.GetComponent<CharacterController>().enabled = false;
			EventManager.Instance.SlerpPlayerAtTransform(headTransform, 15f, canMove: false);
			PlayerInteraction.Instance.TriggerJumpScareShake();
			EventManager.Instance.oneShotAudioSource.PlayOneShot(EventManager.Instance.jumpscare, 2f);
			EventManager.Instance.SkipToGameProgressInSeconds(140, 1f);
		}
	}
}
