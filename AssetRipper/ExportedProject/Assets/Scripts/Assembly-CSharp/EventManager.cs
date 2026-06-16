using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EventManager : MonoBehaviour
{
	[Header("UI Elements")]
	[SerializeField]
	private GameObject dialogBox;

	[SerializeField]
	private GameObject crosshiar;

	[SerializeField]
	private Text speakerText;

	[SerializeField]
	private Text dialogText;

	[SerializeField]
	private Text objectiveText;

	[SerializeField]
	private GameObject introUI;

	[SerializeField]
	private GameObject timeSkipUI;

	[SerializeField]
	private GameObject choiceUI;

	[SerializeField]
	private Button choiceAccept;

	[SerializeField]
	private Button choiceRefuse;

	[SerializeField]
	private Text timeText;

	[SerializeField]
	private Text budgetText;

	[SerializeField]
	private Text costText;

	[SerializeField]
	private GameObject endingBlack;

	[SerializeField]
	private GameObject startingBlack;

	[SerializeField]
	private GameObject goodEndingUI;

	[SerializeField]
	private GameObject badEndingUI;

	public GameObject failedGoodEndingUI;

	[Header("Dialog Settings")]
	[SerializeField]
	private float typingSpeed = 0.05f;

	private Coroutine typingCoroutine;

	private bool isTyping;

	public bool dialogActive;

	private bool isStoryInteraction = true;

	private Queue<DialogLine> dialogQueue = new Queue<DialogLine>();

	private DialogLine currentLine;

	[SerializeField]
	private AudioSource blipAudioSource;

	[SerializeField]
	private AudioClip blipSound;

	[Header("Objective Settings")]
	[SerializeField]
	private float objectiveTypingSpeed = 0.05f;

	private Coroutine objectiveCoroutine;

	[Header("Events")]
	[SerializeField]
	private int eventIndex;

	[SerializeField]
	private float budget = 150f;

	[SerializeField]
	private float cost = 60f;

	[SerializeField]
	private bool skipIntro;

	public bool acceptedChoice;

	private bool isRinging;

	public bool wasKilledByRunningKiller;

	private bool canActivateCheats;

	[Header("Game Objects")]
	[SerializeField]
	private Transform gameStartPlayerTranform;

	[SerializeField]
	private Transform employeeFinalDestination;

	[SerializeField]
	private Transform counterTransform;

	[SerializeField]
	private Transform counterDestination;

	[SerializeField]
	private Transform customer1FinalDestination;

	[SerializeField]
	private Transform customer2FinalDestination;

	[SerializeField]
	private Transform couchTransform;

	[SerializeField]
	private Transform couchStandingTransform;

	[SerializeField]
	private Transform oldManJumpscareEndTransform;

	[SerializeField]
	private Transform employeeJumpscareEndTransform;

	[SerializeField]
	private Transform lurkingKillerRoadFinalDestination;

	[SerializeField]
	private Transform policemanFinalDestination;

	[SerializeField]
	private Transform killerNPCCutsceneFinalDestination;

	[SerializeField]
	private Transform finaleDoorTransform;

	[SerializeField]
	private GameObject lurkingKillerBarrier;

	[SerializeField]
	private GameObject bus;

	[SerializeField]
	private GameObject employee;

	[SerializeField]
	private GameObject customer1;

	[SerializeField]
	private GameObject trapdoor;

	[SerializeField]
	private GameObject broom;

	[SerializeField]
	private GameObject broomInHand;

	[SerializeField]
	private GameObject broomIndicator;

	[SerializeField]
	private GameObject car1;

	[SerializeField]
	private AudioSource car1LeaveAudio;

	[SerializeField]
	private GameObject playerOnCounter;

	[SerializeField]
	private GameObject playerInHand;

	[SerializeField]
	private GameObject playerOnTV;

	[SerializeField]
	private GameObject playerOnDisplay;

	[SerializeField]
	private GameObject oldPlayerOnDisplay;

	[SerializeField]
	private GameObject TV;

	[SerializeField]
	private GameObject caseOhScreen;

	[SerializeField]
	private GameObject caseOhScreen2;

	[SerializeField]
	private GameObject tapeOnCounter;

	[SerializeField]
	private GameObject tapeInHand;

	[SerializeField]
	private GameObject register;

	[SerializeField]
	private GameObject dollar60;

	[SerializeField]
	private GameObject dollar25;

	[SerializeField]
	private GameObject dollar70;

	[SerializeField]
	private GameObject dollar30;

	[SerializeField]
	private GameObject moneyOnCounter;

	[SerializeField]
	private GameObject computers;

	[SerializeField]
	private GameObject phoneInHand;

	[SerializeField]
	private GameObject vendingMachine;

	[SerializeField]
	private GameObject foodInHand;

	[SerializeField]
	private GameObject foodOnTable;

	[SerializeField]
	private GameObject table;

	[SerializeField]
	private GameObject oldMan;

	[SerializeField]
	private GameObject oldManGuitar;

	[SerializeField]
	private GameObject oldManFootsteps;

	[SerializeField]
	private GameObject lights;

	[SerializeField]
	private GameObject fuseBox;

	[SerializeField]
	private GameObject fuseBoxDoor;

	[SerializeField]
	private GameObject fuseBoxLever;

	[SerializeField]
	private GameObject lurkingEmployeeLeft;

	[SerializeField]
	private GameObject lurkingEmployeeRight;

	[SerializeField]
	private GameObject jumpscareEmployeeVisual;

	[SerializeField]
	private GameObject jumpscareEmployee;

	[SerializeField]
	private GameObject note;

	[SerializeField]
	private GameObject sponge;

	[SerializeField]
	private GameObject spongeInHand;

	[SerializeField]
	private GameObject spongeIndicator;

	[SerializeField]
	private GameObject car2;

	[SerializeField]
	private AudioSource car2LeaveAudio;

	[SerializeField]
	private GameObject customer2;

	[SerializeField]
	private GameObject cameraOnCounter;

	[SerializeField]
	private GameObject cameraInHand;

	[SerializeField]
	private GameObject cameraOnRack;

	[SerializeField]
	private GameObject cameraOnRackIndicator;

	[SerializeField]
	private GameObject lurkingKillerRoad;

	[SerializeField]
	private GameObject policeCar;

	[SerializeField]
	private AudioSource policeCarLeaveAudio;

	[SerializeField]
	private GameObject policeman;

	[SerializeField]
	private GameObject killerCustomer;

	[SerializeField]
	private GameObject handSawOnCounter;

	[SerializeField]
	private GameObject handSawInHand;

	[SerializeField]
	private GameObject handSawNearDoor;

	[SerializeField]
	private GameObject handSawNearDoorIndicator;

	[SerializeField]
	private GameObject deadDan;

	[SerializeField]
	private GameObject cutsceneKiller;

	[SerializeField]
	private GameObject runningKiller;

	[SerializeField]
	private GameObject jumpscareKiller;

	[SerializeField]
	private GameObject padLock;

	[SerializeField]
	private GameObject cutsceneBackDoor;

	[SerializeField]
	private GameObject endingKiller;

	[SerializeField]
	private GameObject frontDoor;

	[SerializeField]
	private GameObject gun1;

	[SerializeField]
	private GameObject gun2;

	[SerializeField]
	private GameObject creepyKnocking;

	[SerializeField]
	private GameObject creepyAudio;

	public GameObject sawActivationTrigger;

	public GameObject guitarIndicator;

	public GameObject hammerIndicator;

	public GameObject bengalIndicator;

	public GameObject axeIndicator;

	public GameObject flashlightIndicator;

	public GameObject guitarOnDisplay;

	public GameObject hammerOnDisplay;

	public GameObject bengalOnDisplay;

	public GameObject axeOnDisplay;

	public GameObject flashlightOnDisplay;

	public GameObject guitarOnFloor;

	public GameObject hammerOnFloor;

	public GameObject bengalOnFloor;

	public GameObject axeOnFloor;

	public GameObject flashlightOnFloor;

	public GameObject guitarInHand;

	public GameObject hammerInHand;

	public GameObject bengalInHand;

	public GameObject axeInHand;

	public GameObject flashlightInHand;

	public GameObject lurkingKillerRoadTrigger;

	public GameObject[] stains;

	public GameObject[] windowStains;

	public GameObject backDoor;

	public GameObject counterTrigger;

	public GameObject lurkingKillerTrigger;

	public GameObject lurkingKiller;

	public GameObject oldManTrigger;

	public GameObject employeeJumpscareTrigger;

	public Text flashlightText;

	public GameObject lurkingEmployeeTrigger;

	public GameObject lurkingEmployeeTrigger2;

	public GameObject lurkingEmployeeTrigger3;

	public GameObject lurkingEmployeeTrigger4;

	public Transform jumpscareLookAtPoint;

	public GameObject bushTrigger;

	[Header("Car Pool")]
	[SerializeField]
	private GameObject[] cars;

	[SerializeField]
	private float spawnInterval = 90f;

	[SerializeField]
	private float despawnTime = 15f;

	public bool civilliansActive = true;

	[Header("One Shot Audio Clips")]
	public bool isPowerOn = true;

	public AudioSource oneShotAudioSource;

	[SerializeField]
	private AudioClip powerOutage;

	public AudioClip objectGrab;

	public AudioClip objectPlace;

	[SerializeField]
	private AudioClip insertTape;

	[SerializeField]
	private AudioClip carLeave;

	[SerializeField]
	private AudioClip phoneDial;

	[SerializeField]
	private AudioClip phoneHangUp;

	[SerializeField]
	private AudioClip phoneRing;

	[SerializeField]
	private AudioClip timeSkipFast;

	[SerializeField]
	private AudioClip timeSkipSlow;

	[SerializeField]
	private AudioClip stinger;

	[SerializeField]
	private AudioClip chaseMusic;

	[SerializeField]
	private AudioClip metalDoorOpen;

	public AudioClip jumpscare;

	public static EventManager Instance { get; private set; }

	private void HandleEventProgression()
	{
		switch (eventIndex)
		{
		case 0:
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			TeleportPlayerAtTransform(gameStartPlayerTranform);
			ClearObjective();
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.canMove = false;
			if (!skipIntro)
			{
				introUI.SetActive(value: true);
				bus.SetActive(value: true);
				AdvanceGameProgressInSeconds(17f);
			}
			else if (skipIntro)
			{
				introUI.SetActive(value: false);
				AdvanceGameProgressInSeconds(2f);
			}
			break;
		case 1:
			bus.SetActive(value: false);
			introUI.SetActive(value: false);
			IntroDialog();
			break;
		case 2:
			trapdoor.GetComponent<Door>().isLocked = true;
			employee.tag = "Advance";
			employee.gameObject.SetActive(value: true);
			SetObjective("Talk to the daytime employee");
			break;
		case 3:
			trapdoor.GetComponent<Door>().isLocked = false;
			employee.tag = "Untagged";
			ClearObjective();
			EmployeeDialog();
			break;
		case 4:
			employee.GetComponent<NPC>().GoToDestination(employeeFinalDestination);
			AdvanceGameProgressInSeconds(15f);
			break;
		case 5:
			AfterEmployeeDialog();
			break;
		case 6:
			ActivateCounterTrigger();
			break;
		case 7:
			Invoke("WaitingForCustomersDialog", 3f);
			break;
		case 8:
			Invoke("SweepFloorDialog", 10f);
			break;
		case 9:
			SetObjective("Sweep the floors with the broom");
			broom.tag = "Advance";
			break;
		case 10:
			oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			broom.SetActive(value: false);
			broomInHand.SetActive(value: true);
			ActivateStains();
			break;
		case 11:
			SetObjective("Return the broom");
			broomIndicator.SetActive(value: true);
			break;
		case 12:
			oneShotAudioSource.PlayOneShot(objectPlace, 0.5f);
			broomIndicator.SetActive(value: false);
			broomInHand.SetActive(value: false);
			broom.SetActive(value: true);
			broom.tag = "Untagged";
			ActivateCounterTrigger();
			break;
		case 13:
			Invoke("WaitingForCustomersDialog2", 3f);
			break;
		case 14:
			StartCoroutine(FadeOutAmbience(1f));
			civilliansActive = false;
			oneShotAudioSource.PlayOneShot(timeSkipSlow);
			timeText.text = "01:00 AM";
			timeSkipUI.SetActive(value: true);
			timeSkipUI.GetComponent<Animator>().SetTrigger("skip");
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.canMove = false;
			AdvanceGameProgressInSeconds(7f);
			break;
		case 15:
			TeleportPlayerAtTransform(counterTransform);
			RotatePlayerAtTransform(counterTransform);
			StartCoroutine(FadeInAmbience(0.5f, 3f));
			AdvanceGameProgressInSeconds(8f);
			break;
		case 16:
			BoredDialog();
			break;
		case 17:
			Invoke("Customer1SpottedDialog", 4f);
			break;
		case 18:
			car1.SetActive(value: true);
			AdvanceGameProgressInSeconds(13f);
			break;
		case 19:
			customer1.SetActive(value: true);
			customer1.GetComponent<NPC>().GoToDestination(counterDestination);
			break;
		case 20:
			civilliansActive = true;
			playerOnCounter.SetActive(value: true);
			tapeOnCounter.SetActive(value: true);
			oneShotAudioSource.PlayOneShot(objectPlace, 0.5f);
			customer1.tag = "Advance";
			SetObjective("Get to the counter and talk to the customer");
			break;
		case 21:
			customer1.tag = "Untagged";
			ClearObjective();
			Customer1Dialog();
			break;
		case 22:
			cost = 60f;
			budgetText.text = "Budget:$" + budget;
			costText.text = "(-$" + cost + ")";
			if (cost > budget)
			{
				choiceAccept.interactable = false;
			}
			choiceUI.SetActive(value: true);
			crosshiar.SetActive(value: false);
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.canMove = false;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			break;
		case 23:
			if (acceptedChoice)
			{
				choiceUI.SetActive(value: false);
				crosshiar.SetActive(value: true);
				budget -= cost;
				cost = 0f;
				PlayerMovement.Instance.canLook = true;
				PlayerMovement.Instance.canMove = true;
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				Customer1AcceptDialog();
			}
			else if (!acceptedChoice)
			{
				choiceUI.SetActive(value: false);
				crosshiar.SetActive(value: true);
				cost = 0f;
				PlayerMovement.Instance.canLook = true;
				PlayerMovement.Instance.canMove = true;
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				SkipToGameProgress(33);
			}
			break;
		case 24:
			playerOnCounter.tag = "Advance";
			SetObjective("Grab the VHS Player from the counter");
			break;
		case 25:
			oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			playerOnCounter.SetActive(value: false);
			playerInHand.SetActive(value: true);
			TV.tag = "Advance";
			SetObjective("Plug the VHS Player into the TV");
			break;
		case 26:
			oneShotAudioSource.PlayOneShot(objectPlace, 0.5f);
			TV.tag = "Untagged";
			playerInHand.SetActive(value: false);
			playerOnTV.SetActive(value: true);
			tapeOnCounter.tag = "Advance";
			SetObjective("Grab the tape from the counter and insert it into the VHS Player");
			break;
		case 27:
			oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			tapeOnCounter.SetActive(value: false);
			tapeInHand.SetActive(value: true);
			playerOnTV.tag = "Advance";
			break;
		case 28:
			oneShotAudioSource.PlayOneShot(insertTape);
			tapeInHand.SetActive(value: false);
			playerOnTV.tag = "Untagged";
			SetObjective("Watch the tape");
			AdvanceGameProgressInSeconds(5f);
			break;
		case 29:
			caseOhScreen.SetActive(value: true);
			AdvanceGameProgressInSeconds(18f);
			break;
		case 30:
			caseOhScreen.SetActive(value: false);
			SetObjective("Get to the register and pay the customer");
			register.tag = "Advance";
			break;
		case 31:
			oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			register.tag = "Untagged";
			dollar60.SetActive(value: true);
			customer1.tag = "Advance";
			break;
		case 32:
			customer1.tag = "Untagged";
			dollar60.SetActive(value: false);
			ClearObjective();
			Customer1AcceptDialogEnd();
			break;
		case 33:
			if (!acceptedChoice)
			{
				Customer1RefuseDialog();
			}
			else
			{
				AdvanceGameProgress();
			}
			break;
		case 34:
		{
			civilliansActive = false;
			if (!acceptedChoice)
			{
				playerOnCounter.SetActive(value: false);
				tapeOnCounter.SetActive(value: false);
				oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			}
			NPC component = customer1.GetComponent<NPC>();
			component.GoToDestination(customer1FinalDestination);
			component.despawnOnArrival = true;
			break;
		}
		case 35:
			car1.GetComponent<Animator>().SetTrigger("leave");
			car1LeaveAudio.clip = carLeave;
			car1LeaveAudio.Play();
			car1.GetComponent<Collider>().enabled = false;
			AdvanceGameProgressInSeconds(23f);
			break;
		case 36:
			car1.SetActive(value: false);
			if (acceptedChoice)
			{
				Customer1DialogEnd();
			}
			else
			{
				SkipToGameProgress(40);
			}
			break;
		case 37:
			civilliansActive = true;
			SetObjective("Unplug the VHS Player and put it next to the computers");
			playerOnTV.tag = "Advance";
			break;
		case 38:
			oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			creepyKnocking.SetActive(value: true);
			playerOnTV.SetActive(value: false);
			playerInHand.SetActive(value: true);
			computers.tag = "Advance";
			break;
		case 39:
			oneShotAudioSource.PlayOneShot(objectPlace, 0.5f);
			computers.tag = "Untagged";
			playerOnDisplay.SetActive(value: true);
			playerInHand.SetActive(value: false);
			ClearObjective();
			AdvanceGameProgressInSeconds(5f);
			break;
		case 40:
			CallingDanDialog();
			break;
		case 41:
			phoneInHand.SetActive(value: true);
			oneShotAudioSource.PlayOneShot(phoneDial);
			Invoke("DanPhoneCall", 10f);
			break;
		case 42:
			oneShotAudioSource.PlayOneShot(phoneHangUp);
			oneShotAudioSource.PlayOneShot(timeSkipSlow);
			StartCoroutine(FadeOutAmbience(1f));
			civilliansActive = false;
			phoneInHand.SetActive(value: false);
			timeText.text = "02:00 AM";
			timeSkipUI.SetActive(value: true);
			timeSkipUI.GetComponent<Animator>().SetTrigger("skip");
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.canMove = false;
			AdvanceGameProgressInSeconds(7f);
			break;
		case 43:
			if (acceptedChoice)
			{
				playerOnDisplay.SetActive(value: false);
			}
			else
			{
				oldPlayerOnDisplay.SetActive(value: false);
			}
			caseOhScreen2.SetActive(value: true);
			playerOnTV.SetActive(value: true);
			playerOnTV.tag = "Untagged";
			TeleportPlayerAtTransform(couchTransform);
			RotatePlayerAtTransform(couchTransform);
			StartCoroutine(FadeInAmbience(0.5f, 3f));
			AdvanceGameProgressInSeconds(15f);
			break;
		case 44:
			civilliansActive = true;
			WatchingCaseOhDialog();
			break;
		case 45:
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.canMove = false;
			Invoke("HungryDialog", 5f);
			break;
		case 46:
			TeleportPlayerAtTransform(couchStandingTransform);
			RotatePlayerAtTransform(couchStandingTransform);
			SetObjective("Get some money from the register");
			register.tag = "Advance";
			break;
		case 47:
			oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			register.tag = "Untagged";
			dollar25.SetActive(value: true);
			vendingMachine.tag = "Advance";
			SetObjective("Get food from the vending machine outside");
			lurkingKillerBarrier.SetActive(value: true);
			lurkingKillerTrigger.SetActive(value: true);
			lurkingKiller.SetActive(value: true);
			break;
		case 48:
			caseOhScreen2.SetActive(value: false);
			ActivateLurkingKiller();
			ClearObjective();
			vendingMachine.tag = "Untagged";
			dollar25.SetActive(value: false);
			Invoke("VendingMachineDialog", 1f);
			AdvanceGameProgressInSeconds(3f);
			break;
		case 49:
			oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			foodInHand.SetActive(value: true);
			table.tag = "Advance";
			SetObjective("Place the food on the table");
			break;
		case 50:
			oneShotAudioSource.PlayOneShot(objectPlace, 0.5f);
			oldManFootsteps.SetActive(value: true);
			foodOnTable.SetActive(value: true);
			foodInHand.SetActive(value: false);
			table.tag = "Untagged";
			oldManTrigger.SetActive(value: true);
			ClearObjective();
			break;
		case 51:
			oldManTrigger.SetActive(value: false);
			oldMan.SetActive(value: true);
			oldManFootsteps.SetActive(value: false);
			oldMan.tag = "Advance";
			oneShotAudioSource.PlayOneShot(stinger);
			TeleportPlayerAtTransform(oldManTrigger.transform);
			RotatePlayerAtTransform(oldManTrigger.transform);
			SlerpPlayerAtTransform(oldManJumpscareEndTransform, 10f, canMove: false);
			break;
		case 52:
			oldMan.tag = "Untagged";
			OldManJumpscareDialog();
			break;
		case 53:
		{
			NPC component9 = oldMan.GetComponent<NPC>();
			component9.advanceGameProgressOnArrival = false;
			component9.GoToDestination(counterDestination);
			SetObjective("Grab the first guitar from the display and hand it to the customer");
			oldManGuitar.tag = "Advance";
			break;
		}
		case 54:
			oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			oldManGuitar.SetActive(value: false);
			guitarInHand.SetActive(value: true);
			oldMan.tag = "Advance";
			break;
		case 55:
			guitarInHand.SetActive(value: false);
			ClearObjective();
			oldMan.tag = "Untagged";
			OldManMoneyDialog();
			break;
		case 56:
			SetObjective("Grab the money from the counter");
			moneyOnCounter.SetActive(value: true);
			moneyOnCounter.tag = "Advance";
			break;
		case 57:
			oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			ClearObjective();
			moneyOnCounter.SetActive(value: false);
			oldMan.tag = "Advance";
			break;
		case 58:
			oldMan.tag = "Untagged";
			OldManGoodbyeDialog();
			break;
		case 59:
		{
			civilliansActive = false;
			NPC component8 = oldMan.GetComponent<NPC>();
			component8.despawnOnArrival = true;
			component8.advanceGameProgressOnArrival = false;
			component8.GoToDestination(employeeFinalDestination);
			Invoke("AfterOldManDialog", 23f);
			break;
		}
		case 60:
			sponge.tag = "Advance";
			SetObjective("Grab the sponge from the table");
			break;
		case 61:
			creepyAudio.SetActive(value: true);
			sponge.SetActive(value: false);
			spongeInHand.SetActive(value: true);
			ActivateWindowStains();
			SetObjective("Clean the windows with the sponge");
			break;
		case 62:
			civilliansActive = true;
			spongeIndicator.SetActive(value: true);
			spongeIndicator.tag = "Advance";
			SetObjective("Return the sponge");
			break;
		case 63:
			spongeIndicator.tag = "Untagged";
			spongeIndicator.SetActive(value: false);
			spongeInHand.SetActive(value: false);
			sponge.SetActive(value: true);
			sponge.tag = "Untagged";
			ClearObjective();
			Invoke("AfterWindowDialog", 5f);
			break;
		case 64:
			StartCoroutine(FadeOutAmbience(1f));
			civilliansActive = false;
			oneShotAudioSource.PlayOneShot(timeSkipSlow);
			timeText.text = "03:00 AM";
			timeSkipUI.SetActive(value: true);
			timeSkipUI.GetComponent<Animator>().SetTrigger("skip");
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.canMove = false;
			AdvanceGameProgressInSeconds(7f);
			break;
		case 65:
			oldMan.SetActive(value: false);
			TeleportPlayerAtTransform(counterTransform);
			RotatePlayerAtTransform(counterTransform);
			StartCoroutine(FadeInAmbience(0.5f, 3f));
			AdvanceGameProgressInSeconds(8f);
			break;
		case 66:
			ThreeAMDialog();
			break;
		case 67:
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.canMove = false;
			AdvanceGameProgressInSeconds(5f);
			break;
		case 68:
			fuseBoxDoor.GetComponent<Door>().OpenDoor(includeSound: true);
			fuseBoxLever.GetComponent<Door>().OpenDoor(includeSound: true);
			bushTrigger.SetActive(value: true);
			isPowerOn = false;
			oneShotAudioSource.PlayOneShot(powerOutage);
			lights.SetActive(value: false);
			note.SetActive(value: true);
			PlayerMovement.Instance.ChangeAmbience(PlayerMovement.Instance.ambienceSilent);
			AdvanceGameProgressInSeconds(4f);
			break;
		case 69:
			PowerOutageDialog();
			break;
		case 70:
			SetObjective("Turn the power back on");
			flashlightText.gameObject.SetActive(value: true);
			PlayerInteraction.Instance.canUseFlashlight = true;
			fuseBox.tag = "Advance";
			break;
		case 71:
			isPowerOn = true;
			ClearObjective();
			lights.SetActive(value: true);
			flashlightText.gameObject.SetActive(value: false);
			fuseBox.tag = "Untagged";
			fuseBoxDoor.tag = "Door";
			fuseBoxLever.GetComponent<Door>().OpenDoor(includeSound: true);
			AdvanceGameProgressInSeconds(2f);
			break;
		case 72:
			AdvanceGameProgress();
			break;
		case 73:
			PlayerMovement.Instance.SetScaryAmbience(value: true);
			SetObjective("Run back to the counter");
			lurkingEmployeeLeft.SetActive(value: true);
			lurkingEmployeeRight.SetActive(value: true);
			lurkingEmployeeTrigger.SetActive(value: true);
			lurkingEmployeeTrigger2.SetActive(value: true);
			lurkingEmployeeTrigger3.SetActive(value: true);
			lurkingEmployeeTrigger4.SetActive(value: true);
			employeeJumpscareTrigger.SetActive(value: true);
			PlayerInteraction.Instance.flashlightActive = true;
			PlayerInteraction.Instance.ToggleFlashlight();
			PlayerInteraction.Instance.canUseFlashlight = false;
			break;
		case 74:
			ClearObjective();
			employeeJumpscareTrigger.SetActive(value: false);
			jumpscareEmployeeVisual.SetActive(value: true);
			SlerpPlayerAtTransform(employeeJumpscareEndTransform.transform, 8f, canMove: false);
			Invoke("DanJumpscareDialog", 1f);
			oneShotAudioSource.PlayOneShot(stinger, 1.5f);
			PlayerMovement.Instance.SetScaryAmbience(value: false);
			break;
		case 75:
		{
			jumpscareEmployeeVisual.SetActive(value: false);
			jumpscareEmployee.SetActive(value: true);
			NPC component7 = jumpscareEmployee.GetComponent<NPC>();
			component7.despawnOnArrival = true;
			component7.advanceGameProgressOnArrival = false;
			component7.GoToDestination(employeeFinalDestination);
			AdvanceGameProgressInSeconds(20f);
			break;
		}
		case 76:
			AfterDanJumpscareDialog();
			break;
		case 77:
			ActivateCounterTrigger();
			break;
		case 78:
			car2.SetActive(value: true);
			Invoke("Customer2ComingDialog", 5f);
			AdvanceGameProgressInSeconds(13f);
			break;
		case 79:
			customer2.SetActive(value: true);
			customer2.GetComponent<NPC>().GoToDestination(counterDestination);
			break;
		case 80:
			civilliansActive = true;
			customer2.tag = "Advance";
			cameraOnCounter.SetActive(value: true);
			SetObjective("Go to the counter and talk to the customer");
			break;
		case 81:
			ClearObjective();
			customer2.tag = "Untagged";
			Customer2Dialog();
			break;
		case 82:
			cost = 70f;
			budgetText.text = "Budget:$" + budget;
			costText.text = "(-$" + cost + ")";
			if (cost > budget)
			{
				choiceAccept.interactable = false;
			}
			choiceUI.SetActive(value: true);
			crosshiar.SetActive(value: false);
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.canMove = false;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			break;
		case 83:
			if (acceptedChoice)
			{
				choiceUI.SetActive(value: false);
				crosshiar.SetActive(value: true);
				budget -= cost;
				cost = 0f;
				PlayerMovement.Instance.canLook = true;
				PlayerMovement.Instance.canMove = true;
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				Customer2AcceptDialog();
			}
			else if (!acceptedChoice)
			{
				choiceUI.SetActive(value: false);
				crosshiar.SetActive(value: true);
				cost = 0f;
				PlayerMovement.Instance.canLook = true;
				PlayerMovement.Instance.canMove = true;
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				SkipToGameProgress(89);
			}
			break;
		case 84:
			cameraOnCounter.tag = "Advance";
			SetObjective("Grab the camera and put it on the display shelf");
			break;
		case 85:
			oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			cameraOnCounter.SetActive(value: false);
			cameraInHand.SetActive(value: true);
			cameraOnRackIndicator.SetActive(value: true);
			cameraOnRackIndicator.tag = "Advance";
			break;
		case 86:
			oneShotAudioSource.PlayOneShot(objectPlace, 0.5f);
			cameraInHand.SetActive(value: false);
			cameraOnRackIndicator.SetActive(value: false);
			cameraOnRack.SetActive(value: true);
			register.tag = "Advance";
			SetObjective("Pay the customer from the register");
			break;
		case 87:
			oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			register.tag = "Untagged";
			customer2.tag = "Advance";
			dollar70.SetActive(value: true);
			break;
		case 88:
			ClearObjective();
			dollar70.SetActive(value: false);
			customer2.tag = "Untagged";
			Customer2AcceptDialogEnd();
			break;
		case 89:
			if (acceptedChoice)
			{
				AdvanceGameProgress();
			}
			else if (!acceptedChoice)
			{
				Customer2RefuseDialog();
			}
			break;
		case 90:
		{
			civilliansActive = false;
			if (!acceptedChoice)
			{
				cameraOnCounter.SetActive(value: false);
			}
			NPC component6 = customer2.GetComponent<NPC>();
			component6.GoToDestination(customer2FinalDestination);
			component6.despawnOnArrival = true;
			break;
		}
		case 91:
			car2.GetComponent<Animator>().SetTrigger("leave");
			car2LeaveAudio.clip = carLeave;
			car2LeaveAudio.Play();
			car2.GetComponent<Collider>().enabled = false;
			AdvanceGameProgressInSeconds(10f);
			break;
		case 92:
			civilliansActive = true;
			ActivateCounterTrigger();
			break;
		case 93:
			car2.SetActive(value: false);
			AdvanceGameProgressInSeconds(5f);
			break;
		case 94:
			civilliansActive = false;
			isPowerOn = false;
			oneShotAudioSource.PlayOneShot(powerOutage);
			PlayerMovement.Instance.ChangeAmbience(PlayerMovement.Instance.ambienceSilent);
			lights.SetActive(value: false);
			note.SetActive(value: false);
			Invoke("SecondPowerOutageDialog", 3f);
			break;
		case 95:
			PlayerMovement.Instance.SetScaryAmbience(value: true);
			SetObjective("Turn the power back on");
			PlayerInteraction.Instance.canUseFlashlight = true;
			fuseBox.tag = "Advance";
			fuseBoxDoor.GetComponent<Door>().OpenDoor(includeSound: false);
			fuseBoxLever.GetComponent<Door>().OpenDoor(includeSound: false);
			break;
		case 96:
			isPowerOn = true;
			fuseBoxLever.GetComponent<Door>().OpenDoor(includeSound: true);
			fuseBox.tag = "Untagged";
			lurkingKillerRoad.SetActive(value: true);
			lurkingKillerRoadTrigger.SetActive(value: true);
			ActivateCounterTrigger();
			PlayerInteraction.Instance.flashlightActive = true;
			PlayerInteraction.Instance.ToggleFlashlight();
			PlayerInteraction.Instance.canUseFlashlight = false;
			lights.SetActive(value: true);
			SetObjective("Go back to the counter and call 911");
			break;
		case 97:
			PlayerMovement.Instance.SetScaryAmbience(value: false);
			civilliansActive = true;
			phoneInHand.SetActive(value: true);
			oneShotAudioSource.PlayOneShot(phoneDial);
			Invoke("PoliceCall", 10f);
			break;
		case 98:
			StartCoroutine(FadeOutAmbience(1f));
			oneShotAudioSource.PlayOneShot(phoneHangUp);
			oneShotAudioSource.PlayOneShot(timeSkipFast);
			phoneInHand.SetActive(value: false);
			timeText.text = "04:00 AM";
			timeSkipUI.SetActive(value: true);
			timeSkipUI.GetComponent<Animator>().SetTrigger("fastSkip");
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.canMove = false;
			AdvanceGameProgressInSeconds(4f);
			break;
		case 99:
		{
			foodOnTable.SetActive(value: false);
			StartCoroutine(FadeInAmbience(0.5f, 3f));
			TeleportPlayerAtTransform(counterTransform);
			RotatePlayerAtTransform(counterTransform);
			policeCar.SetActive(value: true);
			policeman.SetActive(value: true);
			NPC component5 = policeman.GetComponent<NPC>();
			component5.advanceGameProgressOnArrival = true;
			component5.despawnOnArrival = false;
			component5.GoToDestination(counterDestination);
			break;
		}
		case 100:
			policeman.tag = "Advance";
			SetObjective("Talk to the policeman");
			break;
		case 101:
			ClearObjective();
			policeman.tag = "Untagged";
			PoliceDialog();
			break;
		case 102:
		{
			civilliansActive = false;
			NPC component4 = policeman.GetComponent<NPC>();
			component4.advanceGameProgressOnArrival = true;
			component4.despawnOnArrival = true;
			component4.GoToDestination(policemanFinalDestination);
			break;
		}
		case 103:
			policeCar.GetComponent<Animator>().SetTrigger("drive");
			policeCarLeaveAudio.clip = carLeave;
			policeCarLeaveAudio.Play();
			policeCar.GetComponent<Collider>().enabled = false;
			AdvanceGameProgressInSeconds(25f);
			break;
		case 104:
			policeCar.SetActive(value: false);
			AfterPoliceDialog();
			break;
		case 105:
			ActivateCounterTrigger();
			break;
		case 106:
		{
			Invoke("Customer2ComingDialog", 5f);
			killerCustomer.SetActive(value: true);
			NPC component3 = killerCustomer.GetComponent<NPC>();
			component3.advanceGameProgressOnArrival = true;
			component3.despawnOnArrival = false;
			component3.GoToDestination(counterDestination);
			break;
		}
		case 107:
			civilliansActive = true;
			killerCustomer.tag = "Advance";
			handSawOnCounter.SetActive(value: true);
			SetObjective("Go to the counter and talk to the customer");
			break;
		case 108:
			killerCustomer.tag = "Untagged";
			ClearObjective();
			KillerCustomerDialog();
			break;
		case 109:
			cost = 30f;
			budgetText.text = "Budget:$" + budget;
			costText.text = "(-$" + cost + ")";
			if (cost > budget)
			{
				choiceAccept.interactable = false;
			}
			choiceUI.SetActive(value: true);
			crosshiar.SetActive(value: false);
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.canMove = false;
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			break;
		case 110:
			if (acceptedChoice)
			{
				PlayerPrefs.SetInt("AcceptedChoice", 1);
				PlayerPrefs.Save();
				choiceUI.SetActive(value: false);
				crosshiar.SetActive(value: true);
				budget -= cost;
				PlayerMovement.Instance.canLook = true;
				PlayerMovement.Instance.canMove = true;
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				KillerCustomerAcceptDialog();
			}
			else if (!acceptedChoice)
			{
				PlayerPrefs.SetInt("AcceptedChoice", 0);
				PlayerPrefs.Save();
				choiceUI.SetActive(value: false);
				crosshiar.SetActive(value: true);
				PlayerMovement.Instance.canLook = true;
				PlayerMovement.Instance.canMove = true;
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				SkipToGameProgress(117);
			}
			break;
		case 111:
			Invoke("HandSawPlacementDialog", 1f);
			break;
		case 112:
			handSawOnCounter.tag = "Advance";
			SetObjective("Grab the Hand Saw and put it by the back door.");
			break;
		case 113:
			oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			handSawOnCounter.SetActive(value: false);
			handSawInHand.SetActive(value: true);
			handSawNearDoorIndicator.SetActive(value: true);
			handSawNearDoorIndicator.tag = "Advance";
			break;
		case 114:
			oneShotAudioSource.PlayOneShot(objectPlace, 0.5f);
			handSawInHand.SetActive(value: false);
			handSawNearDoorIndicator.SetActive(value: false);
			handSawNearDoor.SetActive(value: true);
			register.tag = "Advance";
			SetObjective("Pay the customer from the register");
			break;
		case 115:
			oneShotAudioSource.PlayOneShot(objectGrab, 0.35f);
			dollar30.SetActive(value: true);
			register.tag = "Untagged";
			killerCustomer.tag = "Advance";
			break;
		case 116:
			killerCustomer.tag = "Untagged";
			dollar30.SetActive(value: false);
			KillerCustomerAcceptDialogEnd();
			ClearObjective();
			break;
		case 117:
			if (acceptedChoice)
			{
				AdvanceGameProgress();
			}
			else if (!acceptedChoice)
			{
				if (cost > budget)
				{
					KillerCustomerRefuseDialogBudget();
				}
				else if (cost < budget)
				{
					KillerCustomerRefuseDialogWillful();
				}
			}
			break;
		case 118:
		{
			civilliansActive = false;
			if (!acceptedChoice)
			{
				handSawOnCounter.SetActive(value: false);
			}
			NPC component2 = killerCustomer.GetComponent<NPC>();
			component2.GoToDestination(employeeFinalDestination);
			component2.despawnOnArrival = true;
			component2.advanceGameProgressOnArrival = false;
			AdvanceGameProgressInSeconds(23f);
			break;
		}
		case 119:
			AfterKillerCustomerDialog();
			break;
		case 120:
			civilliansActive = true;
			SetObjective("Pick up scattered items and put the back on the shelf");
			guitarIndicator.SetActive(value: true);
			hammerIndicator.SetActive(value: true);
			flashlightIndicator.SetActive(value: true);
			bengalIndicator.SetActive(value: true);
			axeIndicator.SetActive(value: true);
			guitarOnFloor.tag = "Guitar";
			flashlightOnFloor.tag = "Flashlight";
			bengalOnFloor.tag = "Bengal";
			axeOnFloor.tag = "Axe";
			hammerOnFloor.tag = "Hammer";
			break;
		case 121:
			ClearObjective();
			Invoke("AfterScatteredItemsDialog", 3f);
			break;
		case 122:
			ActivateCounterTrigger();
			break;
		case 123:
			AdvanceGameProgressInSeconds(2f);
			break;
		case 124:
			PlayerPrefs.SetInt("Checkpoint", 1);
			PlayerPrefs.Save();
			canActivateCheats = true;
			civilliansActive = false;
			crosshiar.SetActive(value: false);
			TeleportPlayerAtTransform(counterTransform);
			RotatePlayerAtTransform(counterTransform);
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.canMove = false;
			AdvanceGameProgressInSeconds(2f);
			break;
		case 125:
			FallingAsleepDialog();
			break;
		case 126:
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.canMove = false;
			AdvanceGameProgressInSeconds(4f);
			break;
		case 127:
			AdvanceGameProgressInSeconds(41f);
			Invoke("DeadDanRevealSoundEffect", 36.5f);
			Invoke("ActivateSleepCutscene", 22f);
			PlayerMovement.Instance.GetComponent<Animator>().enabled = true;
			PlayerMovement.Instance.GetComponent<Animator>().SetTrigger("sleep");
			break;
		case 128:
			WakingUpDialog();
			break;
		case 129:
			PlayerMovement.Instance.canLook = false;
			PlayerMovement.Instance.canMove = false;
			AdvanceGameProgressInSeconds(3f);
			break;
		case 130:
			oneShotAudioSource.clip = phoneRing;
			oneShotAudioSource.Play();
			SetObjective("Answer the phone (F)");
			isRinging = true;
			break;
		case 131:
			oneShotAudioSource.Stop();
			isRinging = false;
			phoneInHand.SetActive(value: true);
			ClearObjective();
			AdvanceGameProgressInSeconds(2f);
			break;
		case 132:
			PhoneCall();
			break;
		case 133:
			Invoke("ActivateKillerCutscene", 2f);
			break;
		case 134:
			Invoke("PhoneCallEnd", 3f);
			break;
		case 135:
			oneShotAudioSource.PlayOneShot(phoneHangUp);
			PlayerMovement.Instance.ambienceAudioSource.clip = chaseMusic;
			PlayerMovement.Instance.ambienceAudioSource.Play();
			SetObjective("Run to the backdoor");
			sawActivationTrigger.SetActive(value: true);
			crosshiar.SetActive(value: true);
			phoneInHand.SetActive(value: false);
			backDoor.tag = "Advance";
			cutsceneKiller.SetActive(value: false);
			runningKiller.SetActive(value: true);
			runningKiller.GetComponent<KillerNPC>().isChasing = true;
			runningKiller.GetComponent<Animator>().SetBool("run", value: true);
			PlayerMovement.Instance.GetComponent<Animator>().enabled = false;
			PlayerMovement.Instance.canMove = true;
			PlayerMovement.Instance.canLook = true;
			PlayerMovement.Instance.moveSpeed = 3.5f;
			break;
		case 136:
			sawActivationTrigger.SetActive(value: false);
			crosshiar.SetActive(value: false);
			ClearObjective();
			runningKiller.SetActive(value: false);
			backDoor.tag = "Untagged";
			TeleportPlayerAtTransform(finaleDoorTransform);
			RotatePlayerAtTransform(finaleDoorTransform);
			PlayerMovement.Instance.canMove = false;
			PlayerMovement.Instance.canLook = false;
			Invoke("FinaleDoorDialog", 1f);
			break;
		case 137:
			if (!acceptedChoice)
			{
				SkipToGameProgress(139);
			}
			else if (acceptedChoice)
			{
				PlayerMovement.Instance.canMove = false;
				PlayerMovement.Instance.canLook = false;
				PlayerInteraction.Instance.StartSawQTE();
			}
			break;
		case 138:
			oneShotAudioSource.PlayOneShot(metalDoorOpen, 0.4f);
			crosshiar.SetActive(value: false);
			padLock.SetActive(value: false);
			backDoor.SetActive(value: false);
			cutsceneBackDoor.SetActive(value: true);
			Invoke("ActivateEndingKiller", 15f);
			PlayerMovement.Instance.GetComponent<Animator>().enabled = true;
			PlayerMovement.Instance.GetComponent<Animator>().SetTrigger("run");
			Invoke("ShowGoodEnding", 22f);
			break;
		case 139:
			PlayerMovement.Instance.canMove = false;
			PlayerMovement.Instance.canLook = false;
			jumpscareKiller.SetActive(value: true);
			jumpscareKiller.GetComponent<Animator>().SetTrigger("run");
			SlerpPlayerAtTransform(jumpscareLookAtPoint, 15f, canMove: false);
			PlayerInteraction.Instance.TriggerJumpScareShake();
			oneShotAudioSource.PlayOneShot(jumpscare, 2f);
			AdvanceGameProgressInSeconds(1f);
			break;
		case 140:
			if (PlayerMovement.Instance.ambienceFadeCoroutine != null)
			{
				PlayerMovement.Instance.StopCoroutine(PlayerMovement.Instance.ambienceFadeCoroutine);
			}
			PlayerMovement.Instance.ambienceAudioSource.Stop();
			PlayerMovement.Instance.ambienceAudioSource.enabled = false;
			if (acceptedChoice || wasKilledByRunningKiller)
			{
				crosshiar.SetActive(value: false);
				endingBlack.SetActive(value: true);
				ShowFailedGoodEnding();
			}
			else if (!acceptedChoice)
			{
				crosshiar.SetActive(value: false);
				endingBlack.SetActive(value: true);
				ShowBadEnding();
			}
			break;
		}
	}

	public void BackDoorDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = false;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "The back door is broken, so they locked it with a padlock?", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Wow. There doesn't seem to be a key for this anywhere either.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "What am I supposed to do if a robber breaks in or something?", Color.green));
		ShowNextLine();
	}

	private void IntroDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Here goes the bus.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "It won't come back till 6 AM, so I can't leave even if I finish my shift early.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I still don't understand why a pawn shop needs to be open all night.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Well... I gotta go talk to the daytime employee now. I'm late and he's not gonna like that.", Color.green));
		ShowNextLine();
	}

	private void EmployeeDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Hey there...", Color.green));
		dialogQueue.Enqueue(new DialogLine("Dan:", "Hello! How are you doing? Name's Dan.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "You're a bit late, but that's alright.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("You:", "Yeah, sorry about that.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "It's my first day on the job. I could barely find this place.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "You seem a little too happy for a guy who has to stay here all day.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Dan:", "I'm just happy we got a new member in the family.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "Well, I gotta head out now. You know what to do.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "If you have any questions, call me and I'll do my best.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "Just make sure the Cinderfall Killer doesn't get ya.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("You:", "The... who?", Color.green));
		dialogQueue.Enqueue(new DialogLine("Dan:", "The Cinderfall Killer, you know...", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "It's a guy in a yellow shirt who pretends to be an employee and kills night shift workers on their first day on the job.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("You:", "...", Color.green));
		dialogQueue.Enqueue(new DialogLine("Dan:", "Ha! Got you.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "You should've seen the look on your face.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("You:", "Oh! Cool...", Color.green));
		dialogQueue.Enqueue(new DialogLine("Dan:", "Well... I won't bother you any longer.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "I'll see you tomorrow...", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "Or will I?", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("You:", "You might not.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Dan:", "Ok, I'm sorry. Bye for real.", Color.lightYellow));
		ShowNextLine();
	}

	private void AfterEmployeeDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "What is wrong with that dude...", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Anyway, time to start my shift, I guess.", Color.green));
		ShowNextLine();
	}

	private void WaitingForCustomersDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Alright, time to wait for customers.", Color.green));
		ShowNextLine();
	}

	private void SweepFloorDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "What did I expect?", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Ain't no one coming to a pawn shop this late.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I guess I'm supposed to sweep the floor now, get the place ready for the morning.", Color.green));
		ShowNextLine();
	}

	private void WaitingForCustomersDialog2()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Man, that was very tiring.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I think I deserve a break after all that while I wait for customers.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Not like anyone's gonna show up anyway.", Color.green));
		ShowNextLine();
	}

	private void BoredDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "So, this will be my life now...", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "At least give me a chair. Why do I have to stand here all night?", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Nah, who am I to complain? It's money for literally doing nothing...", Color.green));
		ShowNextLine();
	}

	private void Customer1SpottedDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Wait a minute... someone's coming!", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Okay, I need to get ready.", Color.green));
		ShowNextLine();
	}

	private void Customer1Dialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Welcome to Lucky Finds Pawn Shop. How can I help you today?", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Hello, I would like to pawn this VHS player, please.", Color.white));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Decided to get rid of it now that DVD's are slowly taking over.", Color.white));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Not too old or damaged.", Color.white));
		dialogQueue.Enqueue(new DialogLine("Customer:", "I brought my own tape with it too, in case you want to test it.", Color.white));
		dialogQueue.Enqueue(new DialogLine("Customer:", "What will you give me for it?", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "Interesting...", Color.green));
		ShowNextLine();
	}

	private void Customer1AcceptDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Hmm... Not bad at all.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I'm gonna test it real quick, and if it works I can give you 60 bucks for it.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "That's alright with me. Go ahead!", Color.white));
		ShowNextLine();
	}

	private void Customer1AcceptDialogEnd()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Looks like everything is fine. Here is your money.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Thanks!", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "Make sure to close the door on your way out.", Color.green));
		ShowNextLine();
	}

	private void Customer1RefuseDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Ahh... I don't think we can take this in, sorry.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "It's too damaged and old. It's not gonna have any resale value.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Aww man, you really can't give me anything?", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "No, I'm sorry.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Okay, guess it's going in the trash then. Thanks.", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "No problem. Have a good night.", Color.green));
		ShowNextLine();
	}

	private void Customer1DialogEnd()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "That went better than I expected.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I better unplug the VHS player and put it on display like the rest of the items.", Color.green));
		ShowNextLine();
	}

	private void CallingDanDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Okay, so that's done. I should take a break.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "But before that, I am a bit confused about the budget thing I saw on the register.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Maybe I should call Dan and see if I did something wrong.", Color.green));
		ShowNextLine();
	}

	private void DanPhoneCall()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("Dan:", "Hey, new guy! What's up?", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("You:", "Uh, hello, Dan. Sorry if I woke you up.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Dan:", "Oh, no problem.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("You:", "I wanted to ask about the budget thing that I saw on the register. I don't know if I'm doing anything wrong.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I got my first customer just now, and he asked for 60 dollars.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "But that is almost half of the budget, so I just wanted to ask if that would be too much money to give away.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Dan:", "Oh, well it depends on the item the customer was pawning in.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "Our shop isn't in the best financial state right now, so the owner set a limit on how much we could spend on new items every day.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "It is your job to correctly set the prices of everything so that the shop actually profits.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "Only accept items that could have real resale value for the price you are offering.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "It is very important to know what you are spending the budget on and how useful it's going to be.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "60 dollars for a VHS player, for example, isn't a bad price for now, but DVD's will get cheaper soon and replace them.", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("You:", "Oh, that's what I needed to hear to calm down.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Thanks.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Dan:", "You're welcome. Bye!", Color.lightYellow));
		ShowNextLine();
	}

	private void WatchingCaseOhDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Wow, this guy is really funny. Now I understand why so many people watch him.", Color.green));
		ShowNextLine();
	}

	private void HungryDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "I'm getting kinda hungry. Maybe I should get something from the vending machine outside.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "But I didn't bring any money with me...", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I'll just take some from the register. Who's gonna know?", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I know the business is failing, but it can't be that bad...", Color.green));
		ShowNextLine();
	}

	public void VendingMachineDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = false;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "These look disgusting.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I'll just pocket the rest.", Color.green));
		ShowNextLine();
	}

	private void OldManJumpscareDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Whoa, old man, you scared me!", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Oh, sorry. I didn't mean to.", Color.white));
		dialogQueue.Enqueue(new DialogLine("Customer:", "I was just trying to buy one of those guitars over there as a birthday gift for my grandson.", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "Why so late?", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Oh, I just got here from a long road trip. This is the first place I went to.", Color.white));
		dialogQueue.Enqueue(new DialogLine("Customer:", "So how much do those guitars cost?", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "Uh... 20 dollars each.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Great, I would like to buy one, please.", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "Sure.", Color.green));
		ShowNextLine();
	}

	private void OldManMoneyDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Here you go, sir.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Thanks, here is the money.", Color.white));
		ShowNextLine();
	}

	private void OldManGoodbyeDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Have a great night. Make sure to close the door on the way out.", Color.green));
		ShowNextLine();
	}

	private void AfterOldManDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "I sure hope i charged the right amount for that guitar.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Can't be more then 20 bucks, right?", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I noticed that the windows aren't exactly in the best shape.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Maybe I should clean those up since I'm actually getting some customers.", Color.green));
		ShowNextLine();
	}

	private void AfterWindowDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "I'm doing stuff they didn't even ask me to do. They better be grateful.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Time to wait for more customers, I guess.", Color.green));
		ShowNextLine();
	}

	private void ThreeAMDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "I never imagined the night shift to be so boring.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I keep hearing strange noises too. This place is making me go insane.", Color.green));
		ShowNextLine();
	}

	private void PowerOutageDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Damn it, what now?", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "The power box is outside, on the back wall.", Color.green));
		ShowNextLine();
	}

	private void DanJumpscareDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("Dan:", "Boo! Ha ha ha!", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("You:", "DAN!? WHAT THE HELL?", Color.green));
		dialogQueue.Enqueue(new DialogLine("Dan:", "That was awesome!", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "You should have seen the look on your face!", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("You:", "It was you??", Color.green));
		dialogQueue.Enqueue(new DialogLine("Dan:", "Yeah, all of it was me!", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("You:", "That was not cool, man!", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Get out of here before I call the police!", Color.green));
		dialogQueue.Enqueue(new DialogLine("Dan:", "Ok, ok...", Color.lightYellow));
		dialogQueue.Enqueue(new DialogLine("Dan:", "I promise I'm done for tonight.", Color.lightYellow));
		ShowNextLine();
	}

	private void AfterDanJumpscareDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "I knew that guy was up to something...", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I'm gonna talk to the owner about him and get him fired!", Color.green));
		ShowNextLine();
	}

	private void Customer2ComingDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = false;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Looks like a customer is coming.", Color.green));
		ShowNextLine();
	}

	private void Customer2Dialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Welcome to Lucky Finds Pawn Shop. How can I help you?", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Sorry to bother you so late, but I would like to pawn this video camera.", Color.white));
		dialogQueue.Enqueue(new DialogLine("Customer:", "I heard it might be worth a lot.", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "Okay, depends on the quality. Does it work right?", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "I checked, everything works fine.", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "How old is it? Is it used?", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "I've had it for 3 years, didn't use it too much.", Color.white));
		dialogQueue.Enqueue(new DialogLine("Customer:", "I believe I can get around 70–80 dollars for it. What do you think?", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "The best I can do is $70. I'm not sure if it's worth it.", Color.green));
		ShowNextLine();
	}

	private void Customer2AcceptDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Looks good to me. Would you take $70 for it?", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Yeah, I guess.", Color.white));
		ShowNextLine();
	}

	private void Customer2AcceptDialogEnd()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Here is your money.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Thanks!", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "Please close the door on your way out.", Color.green));
		ShowNextLine();
	}

	private void Customer2RefuseDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Ahh... Unfortunately, I think $70 for this is too much.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Can you go any lower?", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Umm... No, I don't think it's worth it for me.", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "It's okay. Have a great night.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Thanks. You too.", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "Please close the door on your way out.", Color.green));
		ShowNextLine();
	}

	private void SecondPowerOutageDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Damn it, again???", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "He said he would leave me alone!", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I'll get the power back on, and then I'll actually call the police on him!", Color.green));
		ShowNextLine();
	}

	private void PoliceCall()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("Operator:", "911, what's your emergency?", Color.lightBlue));
		dialogQueue.Enqueue(new DialogLine("You:", "Hey, uh... I'm currently on the night shift at Lucky Finds Pawn Shop, and this guy, the daytime employee that I replaced, is pulling pranks on me.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "He cut the power to the building multiple times and threatened me as a 'joke', but I'm beginning to think that he wasn't joking.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I asked him to leave, but he's still lurking around.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Can you send someone to get this guy out of here?", Color.green));
		dialogQueue.Enqueue(new DialogLine("Operator:", "No problem. A unit has been sent to your address.", Color.lightBlue));
		dialogQueue.Enqueue(new DialogLine("You:", "Thanks.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "*Hangs up*", Color.green));
		dialogQueue.Enqueue(new DialogLine("", "...", Color.red));
		dialogQueue.Enqueue(new DialogLine("???:", "You shouldn't have done that...", Color.red));
		dialogQueue.Enqueue(new DialogLine("You:", "What?", Color.green));
		ShowNextLine();
	}

	private void PoliceDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Did you find him, officer?", Color.green));
		dialogQueue.Enqueue(new DialogLine("Officer:", "I searched the entire forest around the building, but I couldn't find anyone.", Color.lightBlue));
		dialogQueue.Enqueue(new DialogLine("Officer:", "Looks like whoever was bothering you has left. You'll be safe for the rest of the night.", Color.lightBlue));
		dialogQueue.Enqueue(new DialogLine("Officer:", "If you see him again, call us and we will come in no time.", Color.lightBlue));
		dialogQueue.Enqueue(new DialogLine("You:", "Thanks for the help.", Color.green));
		ShowNextLine();
	}

	private void AfterPoliceDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Finally, he left me alone.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "Now I can finish my shift in peace.", Color.green));
		ShowNextLine();
	}

	private void KillerCustomerDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Welcome to Lucky Finds Pawn Shop. How can I help you?", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Hello. I wanna pawn this hand saw.", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "Thanks, sir, but we have enough tools in storage...", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "No, this is not like other tools.", Color.white));
		dialogQueue.Enqueue(new DialogLine("Customer:", "It can cut through solid metal with ease.", Color.white));
		dialogQueue.Enqueue(new DialogLine("Customer:", "My grandfather made it around 70 years ago, but it looks brand new.", Color.white));
		dialogQueue.Enqueue(new DialogLine("Customer:", "The lowest I can go is 50 dollars.", Color.white));
		dialogQueue.Enqueue(new DialogLine("You:", "50 dollars???", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "That is way too much for a hand saw.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "The best I can give you is 10.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "I can offer it to you for 30 dollars, but that's my final offer.", Color.white));
		dialogQueue.Enqueue(new DialogLine("Customer:", "What do you think?", Color.white));
		ShowNextLine();
	}

	private void KillerCustomerAcceptDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Fine. I will take it.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Great. This is for your own good.", Color.white));
		ShowNextLine();
	}

	private void KillerCustomerAcceptDialogEnd()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Here is your money. Make sure to close the door on your way out.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Thanks, you won't regret this.", Color.white));
		ShowNextLine();
	}

	private void KillerCustomerRefuseDialogBudget()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "I'm sorry, but I'm not allowed to spend more than 20 dollars tonight. I can't afford it.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "I thought they would teach you to be more resourceful.", Color.white));
		dialogQueue.Enqueue(new DialogLine("Customer:", "It's your loss.", Color.white));
		ShowNextLine();
	}

	private void KillerCustomerRefuseDialogWillful()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "I'm sorry, I don't think this is worth 30 dollars.", Color.green));
		dialogQueue.Enqueue(new DialogLine("Customer:", "Your loss.", Color.white));
		ShowNextLine();
	}

	private void HandSawPlacementDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "I'll just put this in the back for now, I'm too tired to set it up for display.", Color.green));
		ShowNextLine();
	}

	private void AfterKillerCustomerDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "I'm finally getting closer to finishing my shift.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I need to tidy up the shelves before I leave.", Color.green));
		ShowNextLine();
	}

	private void AfterScatteredItemsDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Does Dan do anything around here? Why do I have to clean the entire building myself?", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "At least it's fully clean now. I can just rest until my shift is over.", Color.green));
		ShowNextLine();
	}

	private void FallingAsleepDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Finally, I can rest till the end of the shift.", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "I'm so exhausted and sleepy...", Color.green));
		ShowNextLine();
	}

	private void WakingUpDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Oh my goodness... DAN!!", Color.green));
		dialogQueue.Enqueue(new DialogLine("You:", "...What the hell is going on...", Color.green));
		ShowNextLine();
	}

	private void PhoneCall()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "... Hello?", Color.green));
		dialogQueue.Enqueue(new DialogLine("???:", "...", Color.red));
		dialogQueue.Enqueue(new DialogLine("???:", "Do you want to play a little game?", Color.red));
		dialogQueue.Enqueue(new DialogLine("You:", "...Who is this...", Color.green));
		dialogQueue.Enqueue(new DialogLine("???:", "I'm the one you called the police on...", Color.red));
		dialogQueue.Enqueue(new DialogLine("???:", "Rather an interesting turn of events, right?", Color.red));
		dialogQueue.Enqueue(new DialogLine("You:", "...Did you do this?", Color.green));
		dialogQueue.Enqueue(new DialogLine("???:", "...", Color.red));
		dialogQueue.Enqueue(new DialogLine("???:", "You thought it was Dan this whole time?", Color.red));
		dialogQueue.Enqueue(new DialogLine("???:", "You should have seen the look on his face when he saw me...", Color.red));
		dialogQueue.Enqueue(new DialogLine("You:", "...", Color.green));
		dialogQueue.Enqueue(new DialogLine("???:", "Dan was telling you how to be resourceful.", Color.red));
		dialogQueue.Enqueue(new DialogLine("???:", "Were you resourceful?", Color.red));
		dialogQueue.Enqueue(new DialogLine("You:", "I... don't know...", Color.green));
		dialogQueue.Enqueue(new DialogLine("???:", "...", Color.red));
		ShowNextLine();
	}

	private void PhoneCallEnd()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("???:", "I'm gonna give you five seconds to escape...", Color.red));
		ShowNextLine();
	}

	private void FinaleDoorDialog()
	{
		PlayerMovement.Instance.canMove = false;
		PlayerMovement.Instance.canLook = false;
		isStoryInteraction = true;
		dialogQueue.Clear();
		dialogQueue.Enqueue(new DialogLine("You:", "Damn it, it's padlocked...", Color.green));
		if (acceptedChoice)
		{
			dialogQueue.Enqueue(new DialogLine("You:", "The Hand Saw!!!", Color.green));
		}
		else
		{
			dialogQueue.Enqueue(new DialogLine("You:", "If only I had accepted that damn Hand Saw...", Color.green));
		}
		ShowNextLine();
	}

	private void Awake()
	{
		Instance = this;
		choiceAccept.onClick.AddListener(delegate
		{
			acceptedChoice = true;
			AdvanceGameProgress();
		});
		choiceRefuse.onClick.AddListener(delegate
		{
			acceptedChoice = false;
			AdvanceGameProgress();
		});
	}

	private void Start()
	{
		if (dialogBox != null)
		{
			dialogBox.SetActive(value: false);
		}
		ClearObjective();
		cost = 0f;
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		if (PlayerPrefs.GetInt("Checkpoint", 0) == 1)
		{
			HideEarlyGameplayObjects();
			RetryFadeOut();
			SkipToGameProgress(124);
		}
		else
		{
			HandleEventProgression();
		}
		acceptedChoice = PlayerPrefs.GetInt("AcceptedChoice", 0) == 1;
		if (acceptedChoice)
		{
			handSawNearDoor.SetActive(value: true);
		}
		StartCoroutine(CarSpawnLoop());
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Space) && dialogActive)
		{
			if (isTyping)
			{
				FinishTyping();
			}
			else if (dialogQueue.Count > 0)
			{
				ShowNextLine();
			}
			else
			{
				CloseDialog();
			}
		}
		if (Input.GetKeyDown(KeyCode.F) & isRinging)
		{
			AdvanceGameProgress();
		}
		if (canActivateCheats && Input.GetKeyDown(KeyCode.P))
		{
			acceptedChoice = true;
			oneShotAudioSource.PlayOneShot(blipSound);
			canActivateCheats = false;
		}
	}

	private void SetObjective(string text)
	{
		if (objectiveCoroutine != null)
		{
			StopCoroutine(objectiveCoroutine);
		}
		objectiveCoroutine = StartCoroutine(TypeObjective(text));
	}

	private IEnumerator TypeObjective(string text)
	{
		objectiveText.text = "";
		foreach (char c in text)
		{
			objectiveText.text += c;
			yield return new WaitForSeconds(objectiveTypingSpeed);
		}
	}

	public void ClearObjective()
	{
		SetObjective("");
	}

	private void StartDialog(string speaker, string dialog, Color textColor)
	{
		if (typingCoroutine != null)
		{
			StopCoroutine(typingCoroutine);
		}
		dialogBox.SetActive(value: true);
		dialogActive = true;
		speakerText.text = speaker;
		speakerText.color = textColor;
		dialogText.text = "";
		dialogText.color = textColor;
		typingCoroutine = StartCoroutine(TypeDialog(dialog));
	}

	private IEnumerator TypeDialog(string dialog)
	{
		isTyping = true;
		dialogText.text = "";
		char[] array = dialog.ToCharArray();
		foreach (char c in array)
		{
			dialogText.text += c;
			blipAudioSource.PlayOneShot(blipSound);
			yield return new WaitForSeconds(typingSpeed);
		}
		isTyping = false;
		typingCoroutine = null;
	}

	private void ShowNextLine()
	{
		if (dialogQueue.Count == 0)
		{
			CloseDialog();
			return;
		}
		currentLine = dialogQueue.Dequeue();
		StartDialog(currentLine.speaker, currentLine.dialog, currentLine.color);
	}

	private void FinishTyping()
	{
		if (typingCoroutine != null)
		{
			StopCoroutine(typingCoroutine);
			dialogText.text = currentLine.dialog;
			isTyping = false;
			typingCoroutine = null;
		}
	}

	private void CloseDialog()
	{
		dialogBox.SetActive(value: false);
		dialogQueue.Clear();
		speakerText.text = "";
		dialogText.text = "";
		isTyping = false;
		dialogActive = false;
		PlayerMovement.Instance.canMove = true;
		PlayerMovement.Instance.canLook = true;
		if (isStoryInteraction)
		{
			AdvanceGameProgress();
		}
		isStoryInteraction = true;
	}

	public void AdvanceGameProgress()
	{
		eventIndex++;
		HandleEventProgression();
	}

	public void AdvanceGameProgressInSeconds(float seconds)
	{
		StartCoroutine(AdvanceGameProgressInSecondsCoroutine(seconds));
	}

	private IEnumerator AdvanceGameProgressInSecondsCoroutine(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		AdvanceGameProgress();
	}

	public void SkipToGameProgress(int index)
	{
		eventIndex = index;
		HandleEventProgression();
	}

	public void SkipToGameProgressInSeconds(int index, float seconds)
	{
		StartCoroutine(SkipToGameProgressInSecondsCoroutine(seconds, index));
	}

	private IEnumerator SkipToGameProgressInSecondsCoroutine(float seconds, int index)
	{
		yield return new WaitForSeconds(seconds);
		SkipToGameProgress(index);
	}

	private void TeleportPlayerAtTransform(Transform transform)
	{
		PlayerMovement.Instance.controller.enabled = false;
		PlayerMovement.Instance.transform.position = transform.position;
		PlayerMovement.Instance.controller.enabled = true;
	}

	private void RotatePlayerAtTransform(Transform transform)
	{
		PlayerMovement.Instance.controller.enabled = false;
		PlayerMovement.Instance.transform.rotation = transform.rotation;
		PlayerMovement.Instance.playerCamera.rotation = transform.rotation;
		PlayerMovement.Instance.controller.enabled = true;
	}

	public void SlerpPlayerAtTransform(Transform target, float speed, bool canMove)
	{
		StartCoroutine(SlerpPlayerAtTransformCoroutine(target, speed, canMove));
	}

	private IEnumerator SlerpPlayerAtTransformCoroutine(Transform target, float speed, bool restoreControl)
	{
		PlayerMovement player = PlayerMovement.Instance;
		player.controller.enabled = false;
		player.canMove = false;
		player.canLook = false;
		float startPlayerY = player.transform.eulerAngles.y;
		float startCameraX = player.playerCamera.localEulerAngles.x;
		if (startCameraX > 180f)
		{
			startCameraX -= 360f;
		}
		Vector3 vector = target.position - player.playerCamera.position;
		float targetPlayerY = Quaternion.LookRotation(new Vector3(vector.x, 0f, vector.z)).eulerAngles.y;
		float magnitude = new Vector2(vector.x, vector.z).magnitude;
		float targetCameraX = (0f - Mathf.Atan2(vector.y, magnitude)) * 57.29578f;
		float t = 0f;
		while (t < 1f)
		{
			t += Time.deltaTime * speed;
			float y = Mathf.LerpAngle(startPlayerY, targetPlayerY, t);
			float x = Mathf.LerpAngle(startCameraX, targetCameraX, t);
			player.transform.rotation = Quaternion.Euler(0f, y, 0f);
			player.playerCamera.localRotation = Quaternion.Euler(x, 0f, 0f);
			yield return null;
		}
		player.transform.rotation = Quaternion.Euler(0f, targetPlayerY, 0f);
		player.playerCamera.localRotation = Quaternion.Euler(targetCameraX, 0f, 0f);
		player.SetCameraPitch(targetCameraX);
		player.controller.enabled = true;
		if (restoreControl)
		{
			player.canMove = true;
			player.canLook = true;
		}
	}

	private void ActivateCounterTrigger()
	{
		SetObjective("Go to the counter and wait for customers");
		counterTrigger.SetActive(value: true);
	}

	private void ActivateStains()
	{
		GameObject[] array = stains;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].tag = "Stain";
		}
	}

	private void ActivateWindowStains()
	{
		GameObject[] array = windowStains;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].tag = "Window";
		}
	}

	public void ActivateLurkingKiller()
	{
		lurkingKillerTrigger.gameObject.SetActive(value: false);
		lurkingKillerBarrier.gameObject.SetActive(value: false);
		lurkingKiller.GetComponent<Animator>().SetTrigger("hide");
		StartCoroutine(HideLurkingKillerCoroutine());
	}

	private IEnumerator HideLurkingKillerCoroutine()
	{
		yield return new WaitForSeconds(2f);
		lurkingKiller.SetActive(value: false);
	}

	public void ActivateLurkingEmployees()
	{
		lurkingEmployeeTrigger.gameObject.SetActive(value: false);
		lurkingEmployeeTrigger2.gameObject.SetActive(value: false);
		lurkingEmployeeTrigger3.gameObject.SetActive(value: false);
		lurkingEmployeeTrigger4.gameObject.SetActive(value: false);
		lurkingEmployeeLeft.GetComponent<Animator>().SetTrigger("activate");
		lurkingEmployeeRight.GetComponent<Animator>().SetTrigger("activate");
		StartCoroutine(HideLurkingEmployees());
	}

	private IEnumerator HideLurkingEmployees()
	{
		yield return new WaitForSeconds(1f);
		lurkingEmployeeLeft.SetActive(value: false);
		lurkingEmployeeRight.SetActive(value: false);
	}

	public void ActivateLurkingKillerRoad()
	{
		lurkingKillerRoadTrigger.SetActive(value: false);
		NPC component = lurkingKillerRoad.GetComponent<NPC>();
		component.advanceGameProgressOnArrival = false;
		component.despawnOnArrival = true;
		component.GoToDestination(lurkingKillerRoadFinalDestination);
	}

	private void ActivateSleepCutscene()
	{
		deadDan.SetActive(value: true);
		cutsceneKiller.SetActive(value: true);
		gun1.SetActive(value: false);
		gun2.SetActive(value: false);
		PlayerMovement.Instance.SetScaryAmbience(value: true);
		if (frontDoor.GetComponent<Door>().isOpen)
		{
			frontDoor.GetComponent<Door>().OpenDoor(includeSound: false);
		}
	}

	private void DeadDanRevealSoundEffect()
	{
		oneShotAudioSource.PlayOneShot(stinger);
	}

	private void ActivateKillerCutscene()
	{
		NPC component = cutsceneKiller.GetComponent<NPC>();
		component.advanceGameProgressOnArrival = true;
		component.GoToDestination(killerNPCCutsceneFinalDestination);
		component.GetComponent<Animator>().SetBool("walk", value: true);
	}

	private void ActivateEndingKiller()
	{
		endingKiller.SetActive(value: true);
	}

	private void ShowGoodEnding()
	{
		endingBlack.SetActive(value: true);
		StartCoroutine(ShowGoodEndingCoroutine());
	}

	private IEnumerator ShowGoodEndingCoroutine()
	{
		if (PlayerMovement.Instance.ambienceFadeCoroutine != null)
		{
			PlayerMovement.Instance.StopCoroutine(PlayerMovement.Instance.ambienceFadeCoroutine);
		}
		PlayerMovement.Instance.ChangeAmbience(PlayerMovement.Instance.ambienceSilent);
		oneShotAudioSource.PlayOneShot(stinger);
		yield return new WaitForSeconds(3f);
		goodEndingUI.SetActive(value: true);
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
	}

	private void ShowFailedGoodEnding()
	{
		endingBlack.SetActive(value: true);
		StartCoroutine(ShowFailedGoodEndingCoroutine());
	}

	private IEnumerator ShowFailedGoodEndingCoroutine()
	{
		yield return new WaitForSeconds(3f);
		failedGoodEndingUI.SetActive(value: true);
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
	}

	private void ShowBadEnding()
	{
		endingBlack.SetActive(value: true);
		StartCoroutine(ShowBadEndingCoroutine());
	}

	private IEnumerator ShowBadEndingCoroutine()
	{
		yield return new WaitForSeconds(3f);
		badEndingUI.SetActive(value: true);
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
	}

	private void RetryFadeOut()
	{
		startingBlack.SetActive(value: true);
		startingBlack.GetComponent<Animator>().SetTrigger("fade");
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		StartCoroutine(RetryFadeOutCoroutine());
	}

	private IEnumerator RetryFadeOutCoroutine()
	{
		yield return new WaitForSeconds(1f);
		startingBlack.SetActive(value: false);
	}

	private void HideEarlyGameplayObjects()
	{
		GameObject[] array = stains;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
		array = windowStains;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
		guitarOnFloor.SetActive(value: false);
		hammerOnFloor.SetActive(value: false);
		bengalOnFloor.SetActive(value: false);
		axeOnFloor.SetActive(value: false);
		flashlightOnFloor.SetActive(value: false);
		guitarOnDisplay.SetActive(value: true);
		hammerOnDisplay.SetActive(value: true);
		bengalOnDisplay.SetActive(value: true);
		axeOnDisplay.SetActive(value: true);
		flashlightOnDisplay.SetActive(value: true);
	}

	private IEnumerator CarSpawnLoop()
	{
		while (true)
		{
			yield return new WaitForSeconds(spawnInterval);
			SpawnRandomCar();
		}
	}

	private void SpawnRandomCar()
	{
		if (cars.Length == 0 || !civilliansActive)
		{
			return;
		}
		GameObject gameObject = cars[Random.Range(0, cars.Length)];
		gameObject.SetActive(value: true);
		Animator component = gameObject.GetComponent<Animator>();
		if (component != null)
		{
			if (Random.value > 0.5f)
			{
				component.SetTrigger("left");
			}
			else
			{
				component.SetTrigger("right");
			}
		}
		StartCoroutine(DespawnCar(gameObject));
	}

	private IEnumerator DespawnCar(GameObject car)
	{
		yield return new WaitForSeconds(despawnTime);
		car.SetActive(value: false);
	}

	private IEnumerator FadeOutAmbience(float fadeDuration)
	{
		float startVolume = PlayerMovement.Instance.ambienceAudioSource.volume;
		float t = 0f;
		while (t < fadeDuration)
		{
			t += Time.deltaTime;
			PlayerMovement.Instance.ambienceAudioSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
			yield return null;
		}
	}

	private IEnumerator FadeInAmbience(float finalVolume, float fadeDuration)
	{
		float t = 0f;
		while (t < fadeDuration)
		{
			t += Time.deltaTime;
			PlayerMovement.Instance.ambienceAudioSource.volume = Mathf.Lerp(0f, finalVolume, t / fadeDuration);
			yield return null;
		}
	}
}
