using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
	private enum NPCState
	{
		Idle = 0,
		Walking = 1,
		FacingDestination = 2
	}

	[SerializeField]
	private float rotationSpeed = 5f;

	public bool advanceGameProgressOnArrival = true;

	public bool despawnOnArrival;

	private NavMeshAgent agent;

	private Animator animator;

	private Transform destination;

	private NPCState state;

	private void Awake()
	{
		agent = GetComponent<NavMeshAgent>();
		animator = GetComponent<Animator>();
	}

	private void Update()
	{
		switch (state)
		{
		case NPCState.Idle:
			UpdateIdle();
			break;
		case NPCState.Walking:
			UpdateWalking();
			break;
		case NPCState.FacingDestination:
			UpdateFacingDestination();
			break;
		}
	}

	private void UpdateIdle()
	{
	}

	private void UpdateWalking()
	{
		if (!(destination == null) && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance && (!agent.hasPath || agent.velocity.sqrMagnitude == 0f))
		{
			EnterFacingDestinationState();
		}
	}

	private void UpdateFacingDestination()
	{
		Quaternion rotation = destination.rotation;
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, rotation, rotationSpeed * Time.deltaTime);
		if (Quaternion.Angle(base.transform.rotation, rotation) < 1f)
		{
			base.transform.rotation = rotation;
			EnterIdleState();
		}
	}

	private void EnterIdleState()
	{
		state = NPCState.Idle;
		agent.isStopped = true;
		animator.SetBool("walk", value: false);
		destination = null;
	}

	private void EnterWalkingState()
	{
		state = NPCState.Walking;
		agent.isStopped = false;
		agent.SetDestination(destination.position);
		animator.SetBool("walk", value: true);
	}

	private void EnterFacingDestinationState()
	{
		state = NPCState.FacingDestination;
		agent.isStopped = true;
		animator.SetBool("walk", value: false);
		if (advanceGameProgressOnArrival && EventManager.Instance != null)
		{
			EventManager.Instance.AdvanceGameProgress();
		}
		if (despawnOnArrival)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	public void GoToDestination(Transform newDestination)
	{
		destination = newDestination;
		EnterWalkingState();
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
	}
}
