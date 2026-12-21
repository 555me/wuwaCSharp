using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using AkiClient.Game.Aki.Character.Input.ControlMonster;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using AkiClient.Game.Aki.Character.Role.Common.Data.Structure;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class CharacterInputComponent : EntityComponent, IInputHandler, IStaticVariableResetter
{
	private const int ZERO_TIME = 0;

	private const int NULL_CONFIG_TIME = -1;

	private const int INVALID_PRIORITY = -1;

	private const int INVALID_PRIORITY_INDEX = -1;

	private const int INVALID_INPUT_TIME = -1;

	private const float MOVE_VECTOR_CACHE_TIME = 100f;

	private const float EXIT_CLIMB_BLOCK_ATTACK_RELEASE_TIME = 0.25f;

	public const int CAMERA_FOLLOW_FORWARD_ANGLE = 50;

	private const string FIRST_PERSON_CONFIG_MAP_PATH = "/Game/Aki/Character/Role/Common/Data/DA/DA_FirstPersonConfigMap.DA_FirstPersonConfigMap";

	private const float LOW_STRENGTH_EXIT_VALUE = 2200f;

	private const float STAND_INPUT_DELAY = 150f;

	private const float FACING_SHOULDER_STAND_INPUT_DELAY = 200f;

	private const float STAND_INPUT_TURN_THRESHOLD = 0.5f;

	private const float FACING_INPUT_THRESHOLD_IN_LOCK_MODE = 60f;

	private HashSet<EDisableInputReason> DisableReasonSet = new HashSet<EDisableInputReason>();

	[StaticVariableRuleIgnore]
	private static readonly HashSet<ECharPositionState> SPRINT_POSITION_STATES;

	[StaticVariableRuleIgnore]
	private static readonly ESkillGenre[] interruptAutoMoving;

	[StaticVariableRuleIgnore]
	private static readonly Stat GetCommandStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat ExecuteCommandStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat DispatchPressEventStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat DispatchReleaseEventStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat HandlePressStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat HandleReleaseStat;

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	private readonly Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TempQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private CharacterActorComponent? ActorComp;

	private CharacterAbilityComponent? AbilityComp;

	private BaseTagComponent? TagComp;

	private CharacterUnifiedStateComponent? StateComp;

	private CharacterSkillComponent? SkillComponent;

	private CharacterMoveComponent? MoveComp;

	private CharacterUnifiedStateComponent? UnifiedComp;

	private TsBaseCharacter? CharacterInternal;

	private BP_CharacterController_C? CharacterControllerInternal;

	private CharacterInputLayer? InputLayer;

	private ExtraInputLayer? ExtraInputLayer;

	private bool IsGameplayOverrideExtraInputLayer;

	private readonly List<InputEvent> InputEvents = new List<InputEvent>();

	private readonly HashSet<ICharacterInputObserver> InputObservers = new HashSet<ICharacterInputObserver>();

	private readonly List<InputCache> InputCaches = new List<InputCache>();

	private readonly Dictionary<EInputAxis, float> AxisValues = new Dictionary<EInputAxis, float>();

	private InputFilter? InputGroup;

	[StaticVariableRuleIgnore]
	private static readonly int[] PlayerAiControlTagIds;

	private bool IsPlayerAiInputActive;

	private PlayerAiControlInputLayer? PlayerAiInputLayer;

	public bool IsPlayerAiExitPressed;

	public float PlayerAiExitPressedTime = 1f;

	private readonly Vector MoveVectorCache = Vector.Create();

	private readonly Vector ProcessedMoveInput = Vector.Create();

	private InputAngleRange[]? InputAngleRanges;

	private int MoveInputOuterRingEnableCount;

	private readonly Vector MoveDirectionCache = Vector.Create();

	private readonly Vector WorldMoveDirectionCache = Vector.Create();

	private EInputDirectSpace InputDirectSpaceInternal;

	private bool IsOnlyAllowFightInputInternal;

	private double LastMovementInputTime = -1.0;

	private bool IsJumpPressingInternal;

	private bool IsDropPressingInternal;

	private int LastDropCommandFrame = -1;

	private bool LastDropCommandIsPressing;

	private static Dictionary<CSharpScript.Game.Input.EInputAction, bool> HoldPressMap;

	private readonly Dictionary<ECommandType, double> CommandTimeMap = new Dictionary<ECommandType, double>();

	private int? DisableHandle;

	private bool AutomaticFlightMode;

	private AutomaticFlightData? AutomaticFlightDataAsset;

	private float AutomaticFlightModeTimeCache;

	private bool CameraDrivenAutoFlightMode;

	private CameraDrivenAutoFlightData? CameraDrivenAutoFlightDataAsset;

	private bool IsInCameraDrivenAutoFlight;

	private bool IsStartCameraDrivenAutoFlightTick;

	private float CameraDrivenAutoFlightTime;

	private float MoveDirectionDistanceMin;

	private float MoveDirectionDistanceMax;

	private float MovementDirectionAngleThreshold;

	private float StandInputDelayCountDown;

	private bool NextFrameClear;

	private readonly HashSet<EInputAxis> NextFrameClearAxis = new HashSet<EInputAxis>();

	private bool LastShowMouseCursor;

	private readonly List<InputEvent> TestInputEvent = new List<InputEvent>();

	private readonly Quat CameraInputQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector PhotoMoveInput = Vector.Create();

	private readonly Vector CurrentMoveDirection = Vector.Create();

	private ITagTask? TagEventJump;

	private ITagTask? TagEventClimb;

	private ITagTask? TagEventAttack;

	private ITagTask? TagEventDodge;

	private ITagTask? TagEventSkill;

	private ITagTask? TagEventVision1;

	private ITagTask? TagEventUltimateSkill;

	private ITagTask? TagEventVision2;

	private ITagTask? TagEventChangeRoll1;

	private ITagTask? TagEventChangeRoll2;

	private ITagTask? TagEventChangeRoll3;

	private ITagTask? TagEventLock;

	private ITagTask? TagEventAim;

	private ITagTask? TagEventMove;

	private bool IsMoveAxisToButtonEnabled;

	private MoveInputSimButtonLogic? MoveAxisToButtonLogic;

	private SInputActive? CurrentMoveAxisToButtonConfig;

	private InputActiveCondition? MoveAxisToButtonActiveCondition;

	private bool InCameraFollowInput;

	private readonly List<ITagTask> CameraFollowInputTagTasks = new List<ITagTask>();

	private readonly Dictionary<int, string> TagToDaPathMap = new Dictionary<int, string>();

	private bool CameraFollowInputLockRunState;

	private bool CameraFollowInputInSprintState;

	private CameraFollowInputConfig? CameraFollowInputConfig;

	private bool UseActorRelativeMoveInput;

	private bool InvertMoveForward;

	private bool InvertMoveRight;

	private bool UseScreenRelativeMoveInput;

	private Vector screenRelativeVector = Vector.Create();

	private Vector ScreenRelativeRight = Vector.Create();

	private Quat ScreenRelativeQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector ScreenRelativeInputDirectionCache = Vector.Create();

	private readonly Vector ScreenRelativeCurrentInputDirection = Vector.Create();

	private bool IsInputCameraSpaceLocked;

	private InputContinuously? AutoMovingConfigInternal;

	private float AutoSprintTime;

	private float AutoSprintConfigTime;

	private bool IsOverShoulderMode;

	private bool IsOverShoulderSprint;

	private ITagTask? ChangeOverShoulderSprintMode;

	private OverShoulderModeConfig? OverShoulderConfig;

	private Vector LastCameraDir = Vector.Create();

	public override Type[] Dependencies => new Type[1] { typeof(CharacterActorComponent) };

	public bool HasPlayerAiExitInputLayer => PlayerAiInputLayer != null;

	public EInputDirectSpace InputDirectSpace
	{
		get
		{
			return InputDirectSpaceInternal;
		}
		set
		{
			InputDirectSpaceInternal = value;
		}
	}

	public bool IsJumpPressing => IsJumpPressingInternal;

	public bool IsDropPressing => IsDropPressingInternal;

	public BP_CharacterController_C CharacterController => CharacterControllerInternal;

	public TsBaseCharacter? Character => CharacterInternal;

	private InputContinuously AutoMovingConfig
	{
		get
		{
			if (AutoMovingConfigInternal == null)
			{
				BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
				BaseBuffComponent component2 = ((EntityComponent)this).Entity.GetComponent<BaseBuffComponent>();
				AutoMovingConfigInternal = new InputContinuously(component, component2);
				AutoMovingConfigInternal.InitConfig();
			}
			return AutoMovingConfigInternal;
		}
		set
		{
			AutoMovingConfigInternal = value;
		}
	}

	public QuadrupedControlLogic? QuadrupedControl { get; private set; }

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	static CharacterInputComponent()
	{
		SPRINT_POSITION_STATES = new HashSet<ECharPositionState>
		{
			ECharPositionState.Ground,
			ECharPositionState.Air,
			ECharPositionState.Water,
			ECharPositionState.MechAllTerrain
		};
		interruptAutoMoving = new ESkillGenre[9]
		{
			ESkillGenre.普攻0,
			ESkillGenre.蓄力1,
			ESkillGenre.E技能2,
			ESkillGenre.大招3,
			ESkillGenre.QTE4,
			ESkillGenre.极限闪避反击5,
			ESkillGenre.极限闪避7,
			ESkillGenre.被动技能8,
			ESkillGenre.战斗幻象技9
		};
		GetCommandStat = Stat.Create("CharacterInputComponent.GetCommand", "", "");
		ExecuteCommandStat = Stat.Create("CharacterInputComponent.ExecuteCommand", "", "");
		DispatchPressEventStat = Stat.Create("CharacterInputComponent.DispatchPressEvent", "", "");
		DispatchReleaseEventStat = Stat.Create("CharacterInputComponent.DispatchReleaseEvent", "", "");
		HandlePressStat = Stat.Create("CharacterInputComponent.HandlePress", "", "");
		HandleReleaseStat = Stat.Create("CharacterInputComponent.HandleRelease", "", "");
		PlayerAiControlTagIds = new int[1] { GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.AI控制"] };
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private void OnCharUseSkill(int charId, int skillId, bool isAutonomousProxy)
	{
		bool flag = false;
		if (SkillComponent != null)
		{
			for (int i = 0; i < interruptAutoMoving.Length; i++)
			{
				if (SkillComponent.HasSkillGenre(skillId, interruptAutoMoving[i]))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			InterruptAutoMoving("技能类型属于0/1/2/3/4/5/7/8/9");
		}
	}

	private void OnCharPossessed(Entity entity, AController? newController)
	{
		EndPlayerAiInput();
		SetCharacterController(newController as BP_CharacterController_C);
		InputController.Instance.AddInputHandler(this);
	}

	private void OnCharUnpossessed(Entity entity, AController? oldController)
	{
		EndPlayerAiInput();
		InputEvents.Clear();
		InputCaches.Clear();
		AxisValues.Clear();
		SetCharacterController(null);
		InputController.Instance.RemoveInputHandler(this);
	}

	private void OnPlayerAiRoleChanged(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		if (IsPlayerAiInputActive && newEntityHandle.Id != ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			EndPlayerAiInput();
		}
	}

	private void OnPositionStateChanged(ECharPositionState oldPositionState, ECharPositionState newPositionState)
	{
		UpdateCharacterInputDirectAndFacing(0f);
	}

	private void CharOnRoleDrownInjure(bool isTargetKilled)
	{
		ClearInputCaches("CharOnRoleDrownInjure");
	}

	private void OnCharacterMorphTypeChanged(Entity entity, EMorphType morphType, EMorphType oldMorphType)
	{
		if (InputLayer != null)
		{
			if (morphType != EMorphType.默认形态)
			{
				BP_InputBase_C bpInputComp = entity.GetComponent<CharacterMorphComponent>()?.GetMorphBpInputComp(morphType);
				InputLayer.SetBpInputComp(bpInputComp);
			}
			else
			{
				InputLayer.ResetBpInputComp();
			}
		}
		RefreshMorphExtraBpInput(morphType);
	}

	public void RefreshMorphExtraBpInput(EMorphType morphType)
	{
		if (IsGameplayOverrideExtraInputLayer)
		{
			return;
		}
		if (ExtraInputLayer == null)
		{
			AddExtraInputLayer();
			if (ExtraInputLayer == null)
			{
				return;
			}
		}
		if (morphType == EMorphType.默认形态)
		{
			ExtraInputLayer.ResetBpInputComp();
			return;
		}
		BP_InputBase_C bpInputComp = ((EntityComponent)this).Entity.GetComponent<CharacterMorphComponent>()?.GetMorphExtraBpInputComp(morphType);
		ExtraInputLayer.SetBpInputComp(bpInputComp);
	}

	private void OnStateInherit(Entity other, bool notInheritMoveAndAnim)
	{
		if (other != null && ((ObjectBase)other).Valid)
		{
			CharacterInputComponent component = other.GetComponent<CharacterInputComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				IsJumpPressingInternal = component.IsJumpPressing;
				IsDropPressingInternal = component.IsDropPressing;
			}
		}
	}

	public int GetPriority()
	{
		return 0;
	}

	public InputFilter GetInputFilter()
	{
		return InputGroup;
	}

	public void HandlePressEvent(CSharpScript.Game.Input.EInputAction action, float time)
	{
		if (!BattleInputModel.Instance.GetInputEnable(action))
		{
			return;
		}
		InputEvents.Add(new InputEvent(action, EInputState.Press, time));
		foreach (ICharacterInputObserver inputObserver in InputObservers)
		{
			try
			{
				inputObserver.OnInputPress(action, time);
			}
			catch (Exception ex)
			{
				Log.Instance.ErrorWithStack((ELogModule)31, (ELogAuthor)18, "角色输入按下观察器执行异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
			}
		}
	}

	public void ForcePushPressEvent(CSharpScript.Game.Input.EInputAction action, float time)
	{
		InputEvents.Add(new InputEvent(action, EInputState.Press, time));
	}

	public void HandleReleaseEvent(CSharpScript.Game.Input.EInputAction action, float time)
	{
		if (!BattleInputModel.Instance.GetInputEnable(action))
		{
			return;
		}
		InputEvents.Add(new InputEvent(action, EInputState.Release, time));
		if (HoldPressMap.ContainsKey(action))
		{
			HoldPressMap[action] = false;
		}
		foreach (ICharacterInputObserver inputObserver in InputObservers)
		{
			try
			{
				inputObserver.OnInputRelease(action, time);
			}
			catch (Exception ex)
			{
				Log.Instance.ErrorWithStack((ELogModule)31, (ELogAuthor)18, "角色输入抬起观察器执行异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
			}
		}
	}

	public void HandleHoldEvent(CSharpScript.Game.Input.EInputAction action, float time)
	{
		if (BattleInputModel.Instance.GetInputEnable(action))
		{
			InputEvents.Add(new InputEvent(action, EInputState.Hold, time));
		}
	}

	public void AddInputObserver(ICharacterInputObserver observer)
	{
		InputObservers.Add(observer);
	}

	public void RemoveInputObserver(ICharacterInputObserver observer)
	{
		InputObservers.Remove(observer);
	}

	public void HandleInputAxis(EInputAxis axis, float value)
	{
		float num = value;
		List<InputLayer> inputLayers = InputController.Instance.GetInputLayers(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (inputLayers != null)
		{
			for (int i = 0; i < inputLayers.Count; i++)
			{
				if (inputLayers[i].BlockAxis(axis))
				{
					AxisValues[axis] = 0f;
					return;
				}
			}
		}
		if (Info.Instance.IsInKeyBoard())
		{
			byte value2 = axis.Value;
			if ((uint)(value2 - 1) <= 1u || value2 == 5)
			{
				num /= Time.Instance.DeltaTimeSeconds;
			}
		}
		AxisValues[axis] = num;
	}

	public void ClearInputAxis(bool nextFrame)
	{
		ClearInputAxis(nextFrame, false);
	}

	public void ClearInputAxis(bool nextFrame, bool onlyMove = false)
	{
		if (!Info.Instance.AxisInputOptimize)
		{
			return;
		}
		if (!nextFrame)
		{
			if (onlyMove)
			{
				AxisValues.Remove(EInputAxis.MoveForward);
				AxisValues.Remove(EInputAxis.MoveRight);
			}
			else
			{
				AxisValues.Clear();
			}
		}
		NextFrameClear = nextFrame;
	}

	public void ClearSingleAxisInput(EInputAxis axis, bool nextFrame)
	{
		if (!Info.Instance.AxisInputOptimize)
		{
			return;
		}
		if (!nextFrame)
		{
			if (AxisValues.ContainsKey(axis))
			{
				AxisValues[axis] = 0f;
			}
		}
		else
		{
			NextFrameClearAxis.Add(axis);
		}
	}

	private void OnShowMouseCursor(bool value)
	{
		if (LastShowMouseCursor != value)
		{
			LastShowMouseCursor = value;
			if (value)
			{
				AxisValues.Clear();
			}
		}
	}

	public void PreProcessInput(float deltaTime, bool gamePaused)
	{
		if (!Info.Instance.AxisInputOptimize)
		{
			AxisValues.Clear();
			return;
		}
		if (NextFrameClear)
		{
			NextFrameClear = false;
			AxisValues.Clear();
		}
		if (NextFrameClearAxis.Count <= 0)
		{
			return;
		}
		foreach (EInputAxis item in NextFrameClearAxis)
		{
			if (AxisValues.ContainsKey(item))
			{
				AxisValues.Remove(item);
			}
		}
		NextFrameClearAxis.Clear();
	}

	public void PostProcessInput(float deltaTime, bool gamePaused)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		UpdateMoveCache();
		UpdateMoveAxisToButton();
		List<InputCommand> list = new List<InputCommand>();
		for (int i = 0; i < InputEvents.Count; i++)
		{
			InputEvent inputEvent = InputEvents[i];
			SInputCommand command = GetCommand(deltaTime, inputEvent);
			if ((UnrealScriptStructProxy)(object)command != (UnrealScriptStructProxy)null && command.CommandType != TEnumAsByte<ECommandType>.op_Implicit(ECommandType.None))
			{
				list.Add(inputEvent.Command = new InputCommand(inputEvent.Action, inputEvent.State, inputEvent.Time, command, i));
			}
			else
			{
				inputEvent.Command = null;
			}
		}
		if (TestInputEvent.Count > 0)
		{
			int num = InputEvents.Count;
			for (int j = 0; j < TestInputEvent.Count; j++)
			{
				InputEvent inputEvent2 = TestInputEvent[j];
				SInputCommand command2 = GetCommand(deltaTime, inputEvent2);
				if ((UnrealScriptStructProxy)(object)command2 != (UnrealScriptStructProxy)null)
				{
					list.Add(new InputCommand(inputEvent2.Action, inputEvent2.State, inputEvent2.Time, command2, num));
				}
				num++;
			}
			TestInputEvent.Clear();
		}
		InputCommand bestInputCommand = GetBestInputCommand(list);
		ValidateInputCaches();
		CacheInputs(bestInputCommand);
		InputEvents.Clear();
		if (bestInputCommand != null && bestInputCommand.State == EInputState.Hold)
		{
			HoldPressMap[bestInputCommand.Action] = true;
		}
		if (bestInputCommand != null)
		{
			_ = SundryModel.Instance.SceneCheckOn;
			ExecuteInputCommand(bestInputCommand, "PostProcessInput");
		}
		for (int k = 0; k < InputCaches.Count; k++)
		{
			InputCache inputCache = InputCaches[k];
			if (!inputCache.TimeOut || !IsForceCacheCommandType(inputCache.Command))
			{
				continue;
			}
			bool flag = false;
			for (int l = 0; l < k; l++)
			{
				SInputCommand command3 = InputCaches[l].Command;
				if ((UnrealScriptStructProxy)(object)command3 != (UnrealScriptStructProxy)null && command3.IntValue == 1 && command3.CommandType == inputCache.Command.CommandType)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				InputCaches.RemoveAt(k);
				ExecuteDiscardedRelease(inputCache.Command, "PostProcessInput.ExecuteDiscardedRelease");
				break;
			}
		}
	}

	public void TestActionInput(CSharpScript.Game.Input.EInputAction action, EInputState state, float time)
	{
		InputEvent item = new InputEvent(action, state, time);
		TestInputEvent.Add(item);
	}

	private SInputCommand? GetCommand(float deltaTime, IInputBase evt)
	{
		SInputCommand result = null;
		switch (evt.State)
		{
		case EInputState.Press:
			DispatchPressEvent(evt.Action, evt.Time, evt.MoveInputYaw);
			result = HandlePress(evt.Action, evt.Time, evt.MoveInputYaw);
			break;
		case EInputState.Release:
			DispatchReleaseEvent(evt.Action, evt.Time, evt.MoveInputYaw);
			result = HandleRelease(evt.Action, evt.Time, evt.MoveInputYaw);
			break;
		case EInputState.Hold:
			if (!ShouldTriggerHoldEvent(evt.Action, evt.Time, deltaTime))
			{
				evt.Action = CSharpScript.Game.Input.EInputAction.None;
				return null;
			}
			result = HandleHold(evt.Action, evt.Time, evt.MoveInputYaw);
			break;
		}
		return result;
	}

	private void CacheInputs(InputCommand? bestInputCommand)
	{
		float worldTime = GetWorldTime();
		int num = bestInputCommand?.Index ?? (-1);
		for (int i = 0; i < InputEvents.Count; i++)
		{
			InputEvent inputEvent = InputEvents[i];
			if (i == num || inputEvent.Action == CSharpScript.Game.Input.EInputAction.None)
			{
				continue;
			}
			float cacheTime = GetCacheTime(inputEvent.Action, inputEvent.State);
			bool timeOut = false;
			if (cacheTime == 0f)
			{
				if (!IsForceCacheCommandType(inputEvent.Command?.Command))
				{
					continue;
				}
				timeOut = true;
			}
			InputCaches.Add(new InputCache(inputEvent.Action, inputEvent.State, inputEvent.Time, worldTime, 0f, -1, inputEvent.MoveInputYaw, timeOut)
			{
				Command = inputEvent.Command?.Command
			});
		}
	}

	public void SetMoveVectorCache(Vector input, Vector worldInput)
	{
		MoveDirectionCache.DeepCopy(input);
		MoveDirectionCache.Normalize(9.99999993922529E-09);
		WorldMoveDirectionCache.DeepCopy(worldInput);
		WorldMoveDirectionCache.Normalize(9.99999993922529E-09);
	}

	public void ResetMoveVectorCache()
	{
		MoveDirectionCache.Reset();
		WorldMoveDirectionCache.Reset();
	}

	public void SetCharacterController(BP_CharacterController_C? controller)
	{
		CharacterControllerInternal = controller;
	}

	public void BeginPlayerAiInput(BP_CharacterController_C controller)
	{
		EndPlayerAiInput();
		if (((UnrealObject)controller).IsValid())
		{
			IsPlayerAiInputActive = true;
			SetCharacterController(controller);
			InputEvents.Clear();
			InputCaches.Clear();
			TestInputEvent.Clear();
			AxisValues.Clear();
			NextFrameClear = false;
			NextFrameClearAxis.Clear();
			ClearMoveVectorCache();
			InputController instance = InputController.Instance;
			if (instance.Model != null && instance.CreateInputLayer(EInputLayer.PlayerAiControl) is PlayerAiControlInputLayer playerAiControlInputLayer)
			{
				playerAiControlInputLayer.Init(this);
				instance.AddInputLayer(((ObjectBase)((EntityComponent)this).Entity).Id, playerAiControlInputLayer);
				PlayerAiInputLayer = playerAiControlInputLayer;
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharPlayerAiExitInputLayerChanged);
			}
			instance.AddInputHandler(this);
			int[] playerAiControlTagIds = PlayerAiControlTagIds;
			foreach (int value in playerAiControlTagIds)
			{
				TagComp?.AddTag(value);
			}
		}
	}

	public bool IsPlayerAiExitButton(ESkillButtonType buttonType, CSharpScript.Game.Input.EInputAction actionType)
	{
		if (buttonType == ESkillButtonType.技能1 && actionType == CSharpScript.Game.Input.EInputAction.技能1)
		{
			return HasPlayerAiExitInputLayer;
		}
		return false;
	}

	public void OnPlayerAiInputLayerCleared()
	{
		PlayerAiInputLayer = null;
		SetPlayerAiExitPressed(pressed: false);
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharPlayerAiExitInputLayerChanged);
	}

	public void SetPlayerAiExitPressed(bool pressed)
	{
		if (IsPlayerAiExitPressed != pressed)
		{
			IsPlayerAiExitPressed = pressed;
			EventSystem.Instance.Emit(pressed ? EEventName.SkillLongPressStart : EEventName.SkillLongPressEnd, CSharpScript.Game.Input.EInputAction.技能1);
		}
	}

	public void EndPlayerAiInput()
	{
		if (IsPlayerAiInputActive)
		{
			IsPlayerAiInputActive = false;
			PlayerAiControlInputLayer playerAiInputLayer = PlayerAiInputLayer;
			if (playerAiInputLayer != null)
			{
				InputController.Instance.RemoveInputLayer(playerAiInputLayer);
				playerAiInputLayer.Clear();
			}
			InputController.Instance.RemoveInputHandler(this);
			SetCharacterController(null);
			InputEvents.Clear();
			InputCaches.Clear();
			TestInputEvent.Clear();
			AxisValues.Clear();
			NextFrameClear = false;
			NextFrameClearAxis.Clear();
			ClearMoveVectorCache();
			int[] playerAiControlTagIds = PlayerAiControlTagIds;
			foreach (int value in playerAiControlTagIds)
			{
				TagComp?.RemoveTag(value);
			}
		}
	}

	public void SetCharacter(TsBaseCharacter character)
	{
		CharacterInternal = character;
		IsInputCameraSpaceLocked = false;
	}

	public Vector GetMoveVectorCache()
	{
		return MoveVectorCache;
	}

	public void SetMoveInputOuterRingEnabled(bool enabled)
	{
		if (enabled)
		{
			MoveInputOuterRingEnableCount++;
		}
		else
		{
			MoveInputOuterRingEnableCount = Math.Max(0, MoveInputOuterRingEnableCount - 1);
		}
		((EntityComponent)this).Entity.GetComponent<RoleGaitComponent>()?.SetMoveInputGaitSwitchEnabled(MoveInputOuterRingEnableCount == 0);
	}

	public bool IsMoveInputOuterRingEnabled()
	{
		return MoveInputOuterRingEnableCount > 0;
	}

	public Vector GetMoveDirectionCache()
	{
		return MoveDirectionCache;
	}

	public Vector GetWorldMoveDirectionCache(bool keepVerticalDirect = false)
	{
		if (!ActorComp.IsAutonomousProxy)
		{
			return WorldMoveDirectionCache;
		}
		ConvertMoveDirectionToWorld(MoveDirectionCache, WorldMoveDirectionCache, keepVerticalDirect);
		return WorldMoveDirectionCache;
	}

	public bool TryGetManualWorldMoveDirection(Vector @out)
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsAutonomousProxy && InputDirectSpaceInternal == EInputDirectSpace.World && !AutomaticFlightMode && !CameraDrivenAutoFlightMode)
		{
			CharacterMoveComponent? moveComp = MoveComp;
			if (moveComp == null || !moveComp.MoveController.IsMoving())
			{
				if (MoveVectorCache.IsNearlyZero(9.999999747378752E-05))
				{
					InputContinuously? autoMovingConfigInternal = AutoMovingConfigInternal;
					if (autoMovingConfigInternal == null || !autoMovingConfigInternal.GetAutoMovingState())
					{
						BaseTagComponent? tagComp = TagComp;
						if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为改变.保持输入"]))
						{
							goto IL_0099;
						}
					}
					return false;
				}
				goto IL_0099;
			}
		}
		return false;
		IL_0099:
		CurrentMoveDirection.DeepCopy(MoveVectorCache);
		if (CurrentMoveDirection.Normalize(9.99999993922529E-09))
		{
			CharacterMoveComponent? moveComp2 = MoveComp;
			if (moveComp2 == null || moveComp2.CanResponseInput())
			{
				ConvertMoveDirectionToWorld(CurrentMoveDirection, @out);
				return true;
			}
		}
		@out.Reset();
		return true;
	}

	private void ConvertMoveDirectionToWorld(Vector direction, Vector @out, bool keepVerticalDirect = false)
	{
		if (IsActorRelativeMove())
		{
			PhotoMoveInput.DeepCopy(direction);
			if (InvertMoveForward)
			{
				PhotoMoveInput.X = 0.0 - PhotoMoveInput.X;
			}
			if (InvertMoveRight)
			{
				PhotoMoveInput.Y = 0.0 - PhotoMoveInput.Y;
			}
			TempRotator.DeepCopy(ActorComp.ActorRotationProxy);
			GravityUtils.Instance.GetQuatFromRotatorAndGravityForActor(ActorComp, TempRotator, CameraInputQuat);
			CameraInputQuat.RotateVector(PhotoMoveInput, @out);
			return;
		}
		if (UseScreenRelativeMoveInput)
		{
			ScreenRelativeQuat.RotateVector(direction, @out);
			return;
		}
		CameraController.Instance.GetCameraRotation(TempRotator);
		if (keepVerticalDirect)
		{
			TempRotator.Quaternion(CameraInputQuat);
		}
		else
		{
			GravityUtils.Instance.GetQuatFromRotatorAndGravityForActor(ActorComp, TempRotator, CameraInputQuat);
		}
		CharacterUnifiedStateComponent? unifiedComp = UnifiedComp;
		if (unifiedComp != null && unifiedComp.DirectionState == ECharDirectionState.LockDirection)
		{
			FightCameraLogicComponent fightCameraLogicComponent = CameraModel.Instance?.MainModel.FightCamera?.LogicComponent;
			EntityHandle entityHandle = fightCameraLogicComponent?.TargetEntity;
			if (entityHandle != null)
			{
				GetNewQuatInLockMode(entityHandle, fightCameraLogicComponent.TargetSocketName, CameraInputQuat);
			}
		}
		CameraInputQuat.RotateVector(direction, @out);
	}

	public void GetMoveVector(Vector outVector)
	{
		if (AutomaticFlightMode)
		{
			outVector.Reset();
			return;
		}
		if (Info.Instance.IsInGamepad())
		{
			SkillButtonUiGamepadDataBase? gamepadData = SkillButtonUiModel.Instance.GamepadData;
			if (gamepadData != null && gamepadData.ControlCameraByMoveAxis)
			{
				outVector.Reset();
				return;
			}
		}
		outVector.X = QueryInputAxis(EInputAxis.MoveForward).GetValueOrDefault();
		outVector.Y = QueryInputAxis(EInputAxis.MoveRight).GetValueOrDefault();
		outVector.Z = 0.0;
	}

	public void GetMoveDirection(Vector outVector)
	{
		GetMoveVector(outVector);
		outVector.Normalize(9.99999993922529E-09);
	}

	public (float, float) GetCameraInput()
	{
		float num = QueryInputAxis(EInputAxis.Turn).GetValueOrDefault();
		float num2 = QueryInputAxis(EInputAxis.LookUp).GetValueOrDefault();
		if (num == 0f && num2 == 0f && Info.Instance.IsInGamepad())
		{
			SkillButtonUiGamepadDataBase gamepadData = SkillButtonUiModel.Instance.GamepadData;
			if (gamepadData != null && gamepadData.ControlCameraByMoveAxis)
			{
				num = gamepadData.GetInputAxis(in EInputAxis.MoveRight) * gamepadData.ControlCameraByMoveAxisScale;
				num2 = (0f - gamepadData.GetInputAxis(in EInputAxis.MoveForward)) * gamepadData.ControlCameraByMoveAxisScale;
				if (gamepadData.ControlCameraByMoveAxisXUseRevert)
				{
					num *= -1f;
				}
				if (gamepadData.ControlCameraByMoveAxisYUseRevert)
				{
					num2 *= -1f;
				}
			}
		}
		return (num, num2);
	}

	public bool HasCameraInput(float tolerance = 0.0001f)
	{
		if (!MathUtils.Instance.IsNearlyZero((double)QueryInputAxis(EInputAxis.Turn).GetValueOrDefault(), (double?)tolerance))
		{
			return true;
		}
		if (!MathUtils.Instance.IsNearlyZero((double)QueryInputAxis(EInputAxis.LookUp).GetValueOrDefault(), (double?)tolerance))
		{
			return true;
		}
		return false;
	}

	public float GetZoomInput()
	{
		return QueryInputAxis(EInputAxis.Zoom).GetValueOrDefault();
	}

	public float? QueryInputAxis(EInputAxis axis)
	{
		if (AxisValues.ContainsKey(axis))
		{
			return AxisValues[axis];
		}
		return null;
	}

	public void ClearMoveVectorCache()
	{
		IsInputCameraSpaceLocked = false;
		MoveVectorCache.Reset();
		MoveDirectionCache.Reset();
		WorldMoveDirectionCache.Reset();
		LastMovementInputTime = -1.0;
	}

	public void AnimBreakPoint()
	{
		if (QueryInputCaches())
		{
			ClearInputCaches("AnimBreakPoint");
		}
	}

	public void ClearInputCache(int action, EInputState state)
	{
		if (action == 0)
		{
			ClearInputCaches("ClearInputCache");
			return;
		}
		for (int num = InputCaches.Count - 1; num >= 0; num--)
		{
			InputCache inputCache = InputCaches[num];
			if (inputCache.Action == (CSharpScript.Game.Input.EInputAction)(byte)action && (inputCache.State == EInputState.None || inputCache.State == state))
			{
				InputCaches.RemoveAt(num);
				ExecuteDiscardedRelease(inputCache.Command, "ClearInputCache");
			}
		}
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		InputGroup = new InputFilter(InputFilterManager.CharacterActions, null, InputFilterManager.CharacterAxes, null);
		MoveVectorCache.Reset();
		MoveInputOuterRingEnableCount = 0;
		MoveDirectionCache.Reset();
		WorldMoveDirectionCache.Reset();
		MoveDirectionDistanceMin = ConfigCommonParamById.GetIntConfig("MovementDirectionDistanceMin").Value;
		MoveDirectionDistanceMax = ConfigCommonParamById.GetIntConfig("MovementDirectionDistanceMax").Value;
		MovementDirectionAngleThreshold = ConfigCommonParamById.GetIntConfig("MovementDirectionAngleThreshold").Value;
		TryGetTagDaPathMap();
		return true;
	}

	protected override bool OnClear()
	{
		DisableQuadrupedControl();
		IsInputCameraSpaceLocked = false;
		MoveInputOuterRingEnableCount = 0;
		LastDropCommandFrame = -1;
		LastDropCommandIsPressing = false;
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		TsBaseCharacter actor = ActorComp.Actor;
		SetCharacter(actor);
		if (CharacterControllerInternal != null)
		{
			InputController.Instance.AddInputHandler(this);
		}
		AbilityComp = ((EntityComponent)this).Entity.GetComponent<CharacterAbilityComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		StateComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		SkillComponent = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		UnifiedComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		AddCharacterInputLayer();
		AddExtraInputLayer();
		RefreshMoveAxisToButtonActiveCondition();
		EventSystem.Instance.Add(EEventName.CharAnimBreakPoint, (Delegate)new Action<int>(HandleAnimBreakPoint));
		EventSystem.Instance.AddWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnCharUseSkill);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharPossessed, (Delegate)new Action<Entity, AController>(OnCharPossessed));
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharUnpossessed, (Delegate)new Action<Entity, AController>(OnCharUnpossessed));
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnPlayerAiRoleChanged);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnPositionStateChanged));
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.Add<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, CameraModeChanged);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnViewShow);
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, OnSequenceNetworkStart);
		EventSystem.Instance.Add(EEventName.AutoMovingSettingChanged, (Delegate)new Action<bool>(AutoMovingSettingChanged));
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
		AddCameraFollowInputListener();
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnRoleDrownInjure, (Delegate)new Action<bool>(CharOnRoleDrownInjure));
		if (Info.Instance.AxisInputOptimize)
		{
			EventSystem.Instance.Add<bool>(EEventName.OnShowMouseCursor, OnShowMouseCursor);
		}
		EventSystem.Instance.AddWithTarget<Entity, EMorphType, EMorphType>(((EntityComponent)this).Entity, EEventName.OnCharacterMorphTypeChanged, OnCharacterMorphTypeChanged);
		AddBlockEvents();
		InputModel.Instance?.InitInputCommandTransformMap();
		return true;
	}

	protected override bool OnEnd()
	{
		DisableQuadrupedControl();
		RemoveCharacterInputLayer();
		RemoveExtraInputLayer();
		EndPlayerAiInput();
		InputController.Instance.RemoveInputHandler(this);
		EventSystem.Instance.Remove(EEventName.CharAnimBreakPoint, (Delegate)new Action<int>(HandleAnimBreakPoint));
		EventSystem.Instance.RemoveWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnCharUseSkill);
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharPossessed, (Delegate)new Action<Entity, AController>(OnCharPossessed));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharUnpossessed, (Delegate)new Action<Entity, AController>(OnCharUnpossessed));
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnPlayerAiRoleChanged);
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(OnPositionStateChanged));
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.Remove<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, CameraModeChanged);
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnViewShow));
		EventSystem.Instance.Remove(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(OnSequenceNetworkStart));
		EventSystem.Instance.Remove(EEventName.AutoMovingSettingChanged, (Delegate)new Action<bool>(AutoMovingSettingChanged));
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
		RemoveCameraFollowInputListener();
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnRoleDrownInjure, (Delegate)new Action<bool>(CharOnRoleDrownInjure));
		if (Info.Instance.AxisInputOptimize)
		{
			EventSystem.Instance.Remove(EEventName.OnShowMouseCursor, (Delegate)new Action<bool>(OnShowMouseCursor));
		}
		EventSystem.Instance.RemoveWithTarget<Entity, EMorphType, EMorphType>(((EntityComponent)this).Entity, EEventName.OnCharacterMorphTypeChanged, OnCharacterMorphTypeChanged);
		LastMovementInputTime = -1.0;
		InputEvents.Clear();
		InputCaches.Clear();
		AxisValues.Clear();
		foreach (ICharacterInputObserver inputObserver in InputObservers)
		{
			inputObserver.OnObserverCleared();
		}
		InputObservers.Clear();
		RemoveBlockActionEvents();
		RemoveMoveAxisToButton();
		InputAngleRanges = null;
		ProcessedMoveInput.Reset();
		return true;
	}

	protected override void OnEnable()
	{
		if (QuadrupedControl != null)
		{
			((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>()?.SetQuadrupedControl(QuadrupedControl);
		}
	}

	protected override void OnDisable(string reason)
	{
		if (QuadrupedControl != null)
		{
			QuadrupedControl.ResetRuntimeState();
			((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>()?.SetQuadrupedControl(null);
		}
	}

	protected override void OnTick(float deltaTime)
	{
		AccumulateCacheInputs(deltaTime);
		InputDirectSpaceInternal = EInputDirectSpace.World;
		QuadrupedControl?.BeginUpdate();
		if (AutomaticFlightMode)
		{
			UpdateCharacterInputDirectAndFacingAutomaticFlightMode(deltaTime);
			StandInputDelayCountDown = 0f;
		}
		else if (IsOverShoulderMode)
		{
			UpdateCharacterInputDirectAndFacingOverShoulderMode(deltaTime);
		}
		else
		{
			UpdateCharacterInputDirectAndFacing(deltaTime);
			if (CameraDrivenAutoFlightMode)
			{
				UpdateCharacterInputDirectInCameraDrivenAutoFlightMode(deltaTime);
			}
		}
		QuadrupedControl?.EndUpdate(deltaTime);
	}

	private void AccumulateCacheInputs(float deltaTime)
	{
		if (InputCaches.Count != 0)
		{
			double num = (double)deltaTime * TimeUtil.Instance.Millisecond;
			float num2 = CharacterModel.Instance?.InverseSelfCenteredTimeDilation ?? 1f;
			double num3 = num * (double)num2;
			for (int i = 0; i < InputCaches.Count; i++)
			{
				InputCaches[i].AccumulateTime += num3;
			}
		}
	}

	private void AddBlockEvents()
	{
		TagEventJump = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止跳跃"], CSharpScript.Game.Input.EInputAction.跳跃);
		TagEventClimb = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攀爬"], CSharpScript.Game.Input.EInputAction.攀爬);
		TagEventAttack = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攻击"], CSharpScript.Game.Input.EInputAction.攻击);
		TagEventDodge = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止闪避"], CSharpScript.Game.Input.EInputAction.闪避);
		TagEventSkill = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止技能"], CSharpScript.Game.Input.EInputAction.技能1);
		TagEventVision1 = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象1"], CSharpScript.Game.Input.EInputAction.幻象1);
		TagEventUltimateSkill = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止大招"], CSharpScript.Game.Input.EInputAction.大招);
		TagEventVision2 = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象2"], CSharpScript.Game.Input.EInputAction.幻象2);
		TagEventChangeRoll1 = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止切换角色1"], CSharpScript.Game.Input.EInputAction.切换角色1);
		TagEventChangeRoll2 = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止切换角色2"], CSharpScript.Game.Input.EInputAction.切换角色2);
		TagEventChangeRoll3 = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止切换角色3"], CSharpScript.Game.Input.EInputAction.切换角色3);
		TagEventLock = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止锁定目标"], CSharpScript.Game.Input.EInputAction.锁定目标);
		TagEventAim = AddBlockActionEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止瞄准开镜"], CSharpScript.Game.Input.EInputAction.瞄准);
		TagEventMove = AddBlockAxisEvent(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止移动"], new EInputAxis[2]
		{
			EInputAxis.MoveForward,
			EInputAxis.MoveRight
		});
	}

	private ITagTask AddBlockActionEvent(int tagNumber, CSharpScript.Game.Input.EInputAction inputAction)
	{
		return TagComp.ListenForTagAddOrRemove(tagNumber, (int tagId, bool tagExists) =>
		{
			if (tagExists)
			{
				InputGroup.BlockActions.Add(inputAction);
			}
			else
			{
				InputGroup.BlockActions.Remove(inputAction);
			}
		});
	}

	private ITagTask AddBlockAxisEvent(int tagNumber, EInputAxis[] axes)
	{
		return TagComp.ListenForTagAddOrRemove(tagNumber, (int tagId, bool tagExists) =>
		{
			foreach (EInputAxis item in axes)
			{
				if (tagExists)
				{
					InputGroup.BlockAxes.Add(item);
				}
				else
				{
					InputGroup.BlockAxes.Remove(item);
				}
			}
		});
	}

	private void RemoveBlockActionEvents()
	{
		TagEventJump.EndTask();
		TagEventClimb.EndTask();
		TagEventAttack.EndTask();
		TagEventDodge.EndTask();
		TagEventSkill.EndTask();
		TagEventVision1.EndTask();
		TagEventUltimateSkill.EndTask();
		TagEventVision2.EndTask();
		TagEventChangeRoll1.EndTask();
		TagEventChangeRoll2.EndTask();
		TagEventChangeRoll3.EndTask();
		TagEventLock.EndTask();
		TagEventAim.EndTask();
		TagEventMove.EndTask();
	}

	private bool LockInputRotator()
	{
		CharacterMoveComponent? moveComp = MoveComp;
		byte? b;
		if (moveComp == null)
		{
			b = null;
		}
		else
		{
			UCharacterMovementComponent? characterMovement = moveComp.CharacterMovement;
			b = ((characterMovement != null) ? new byte?(characterMovement.CustomMovementMode) : ((byte?)null));
		}
		if (b != 6)
		{
			return false;
		}
		return ((EntityComponent)this).Entity.GetComponent<CharacterCatapultComponent>()?.LockRotator ?? false;
	}

	public void SetInputAngleRanges(InputAngleRange[]? ranges)
	{
		InputAngleRanges = ((ranges != null && ranges.Length != 0) ? ranges : null);
	}

	public void ApplyInputAngleRanges(IVector direction, Vector @out)
	{
		@out.DeepCopy(direction);
		QuadrupedControlLogic? quadrupedControl = QuadrupedControl;
		InputAngleRange[] array = ((quadrupedControl != null && quadrupedControl.ControlsInputRanges) ? QuadrupedControl.InputRanges : InputAngleRanges);
		if (ActorComp != null && array != null && !@out.IsNearlyZero(9.999999747378752E-05))
		{
			ClampInputByAngleRanges(direction, @out, array);
		}
	}

	private static bool IsAngleInRange(float angle, float start, float end)
	{
		if (start <= end)
		{
			if (angle >= start)
			{
				return angle <= end;
			}
			return false;
		}
		if (!(angle >= start))
		{
			return angle <= end;
		}
		return true;
	}

	private static float CircularDist(float a, float b)
	{
		float num = Math.Abs(a - b);
		return Math.Min(num, 360f - num);
	}

	private void ClampInputByAngleRanges(IVector direction, Vector @out, InputAngleRange[] ranges)
	{
		Vector actorForwardProxy = ActorComp.ActorForwardProxy;
		Vector actorUpProxy = ActorComp.ActorUpProxy;
		float num = ((float)MathUtils.Instance.SignedAngleOnPlaneDeg((IVector)(object)actorForwardProxy, direction, (IVector)(object)actorUpProxy) % 360f + 360f) % 360f;
		for (int i = 0; i < ranges.Length; i++)
		{
			InputAngleRange inputAngleRange = ranges[i];
			if (IsAngleInRange(num, inputAngleRange.PassRangeStart, inputAngleRange.PassRangeEnd))
			{
				if (!IsAngleInRange(num, inputAngleRange.ClampRangeStart, inputAngleRange.ClampRangeEnd))
				{
					float num2 = CircularDist(num, inputAngleRange.ClampRangeStart);
					float num3 = CircularDist(num, inputAngleRange.ClampRangeEnd);
					float num4 = ((num2 <= num3) ? inputAngleRange.ClampRangeStart : inputAngleRange.ClampRangeEnd);
					float num5 = ((num4 <= 180f) ? num4 : (num4 - 360f));
					actorForwardProxy.RotateAngleAxis((double)num5, actorUpProxy, @out);
				}
				break;
			}
		}
	}

	private void CommitMoveInput(Vector direction, bool clearGravityDirect, EInputDirectSpace space = EInputDirectSpace.World)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		QuadrupedControlLogic? quadrupedControl = QuadrupedControl;
		if (quadrupedControl != null && quadrupedControl.ControlsInputRanges && space == EInputDirectSpace.World)
		{
			CaptureQuadrupedInput(direction, space);
		}
		if (space != EInputDirectSpace.World)
		{
			ProcessedMoveInput.DeepCopy(direction);
		}
		else
		{
			ApplyInputAngleRanges((IVector)(object)direction, ProcessedMoveInput);
		}
		ActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(ProcessedMoveInput), clearGravityDirect, space);
	}

	private void UpdateCharacterInputDirectAndFacing(float delta)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		Vector zeroVectorProxy = Vector.ZeroVectorProxy;
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !((EntityComponent)tagComp).Valid || !((EntityComponent)StateComp).Valid)
		{
			zeroVectorProxy = GetWorldMoveDirectionCache();
			CommitMoveInput(zeroVectorProxy, clearGravityDirect: true);
			SetInputFacingFromInputDirect();
			return;
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中.全身动作"]))
		{
			zeroVectorProxy = GetWorldMoveDirectionCache();
			if (zeroVectorProxy.IsNearlyZero(9.999999747378752E-05) && (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为改变.保持输入"]) || AutoMovingConfig.GetAutoMovingState()))
			{
				zeroVectorProxy = ActorComp.InputDirectProxy;
				if (zeroVectorProxy.IsNearlyZero(9.999999747378752E-05))
				{
					zeroVectorProxy = ActorComp.ActorForwardProxy;
				}
			}
			CommitMoveInput(zeroVectorProxy, clearGravityDirect: true);
			if (LockInputRotator())
			{
				ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorComp.ActorForwardProxy));
			}
			else
			{
				SetInputFacingFromInputDirect();
			}
			return;
		}
		CharacterUnifiedStateComponent? unifiedComp = UnifiedComp;
		bool autoMovingState;
		if (unifiedComp != null && unifiedComp.PositionState == ECharPositionState.Climb)
		{
			InputDirectSpaceInternal = EInputDirectSpace.Relative;
			zeroVectorProxy = GetMoveDirectionCache();
			UpdateAutoMovingCheck(zeroVectorProxy, delta);
			if (AutoMovingConfig.GetAutoMovingState())
			{
				zeroVectorProxy = Vector.ForwardVectorProxy;
			}
		}
		else
		{
			CharacterUnifiedStateComponent? unifiedComp2 = UnifiedComp;
			if (unifiedComp2 != null && unifiedComp2.MoveState == ECharMoveState.MechJetFlight)
			{
				InputDirectSpaceInternal = EInputDirectSpace.Relative;
				zeroVectorProxy = GetMoveDirectionCache();
				if (GameSettingsManager.Instance.GetCurrentValue(EFunction.MechaFlyVerticalInputRevert, isLog: false) == 1)
				{
					TempVector.DeepCopy(zeroVectorProxy);
					TempVector.X = 0.0 - TempVector.X;
					zeroVectorProxy = TempVector;
				}
			}
			else
			{
				CharacterUnifiedStateComponent? unifiedComp3 = UnifiedComp;
				if (unifiedComp3 != null && unifiedComp3.MoveState == ECharMoveState.Soar)
				{
					InputDirectSpaceInternal = EInputDirectSpace.Relative;
					TempVector.DeepCopy(GetMoveVectorCache());
					if (GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.FlyControlMode) == 0)
					{
						TempVector.X = 0.0 - TempVector.X;
					}
					double num = zeroVectorProxy.SizeSquared();
					if (num > 1.0)
					{
						TempVector.DivisionEqual(Math.Sqrt(num));
					}
					zeroVectorProxy = TempVector;
					InterruptAutoMoving("翱翔状态");
				}
				else
				{
					CharacterUnifiedStateComponent? unifiedComp4 = UnifiedComp;
					if (unifiedComp4 != null && unifiedComp4.MoveState == ECharMoveState.Diving)
					{
						InputDirectSpaceInternal = EInputDirectSpace.World3D;
						zeroVectorProxy = GetWorldMoveDirectionCache(keepVerticalDirect: true);
					}
					else
					{
						CharacterUnifiedStateComponent? unifiedComp5 = UnifiedComp;
						if (unifiedComp5 == null || unifiedComp5.MoveState != ECharMoveState.FlowerFlying)
						{
							zeroVectorProxy = GetWorldMoveDirectionCache();
							UpdateAutoMovingCheck(zeroVectorProxy, delta);
							autoMovingState = AutoMovingConfig.GetAutoMovingState();
							if (zeroVectorProxy.IsNearlyZero(9.999999747378752E-05) && (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为改变.保持输入"]) | autoMovingState))
							{
								zeroVectorProxy = ActorComp.InputDirectProxy;
								if (zeroVectorProxy.IsNearlyZero(9.999999747378752E-05))
								{
									zeroVectorProxy = ActorComp.ActorForwardProxy;
								}
								if (autoMovingState)
								{
									CalculateMoveDirection(TempVector2);
									if (!TempVector2.IsNearlyZero(9.999999747378752E-05))
									{
										TempVector2.Normalize(9.99999993922529E-09);
										zeroVectorProxy.DeepCopy(TempVector2);
									}
								}
							}
							if (!zeroVectorProxy.IsNearlyZero(9.999999747378752E-05))
							{
								if (FormationDataController.Instance.GlobalIsInFight)
								{
									goto IL_040f;
								}
								if (!autoMovingState)
								{
									BattleUiFormationData? formationData = BattleUiModel.Instance.FormationData;
									if (formationData == null || !formationData.AutoSprintSettingEnable)
									{
										goto IL_040f;
									}
								}
								goto IL_0417;
							}
							goto IL_0422;
						}
						InputDirectSpaceInternal = EInputDirectSpace.Relative;
						TempVector.DeepCopy(GetMoveVectorCache());
						if (GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.FlyControlMode) != 0)
						{
							TempVector.X = 0.0 - TempVector.X;
						}
						double num2 = TempVector.SizeSquared();
						if (num2 > 1.0)
						{
							TempVector.DivisionEqual(Math.Sqrt(num2));
						}
						zeroVectorProxy = TempVector;
					}
				}
			}
		}
		goto IL_042d;
		IL_0422:
		AutoSprintTime = 0f;
		goto IL_042d;
		IL_040f:
		if (CheckAutoSprintTag())
		{
			goto IL_0417;
		}
		goto IL_0422;
		IL_042d:
		QuadrupedControlLogic? quadrupedControl = QuadrupedControl;
		if (quadrupedControl == null || !quadrupedControl.ControlsInputRanges)
		{
			CharacterUnifiedStateComponent? unifiedComp6 = UnifiedComp;
			if (unifiedComp6 != null && unifiedComp6.MoveState == ECharMoveState.Stand)
			{
				CharacterUnifiedStateComponent? unifiedComp7 = UnifiedComp;
				if (unifiedComp7 != null && unifiedComp7.IsWalkMode)
				{
					if (zeroVectorProxy.IsNearlyZero(9.999999747378752E-05))
					{
						StandInputDelayCountDown = 150f;
					}
					else if (StandInputDelayCountDown > 0f)
					{
						StandInputDelayCountDown -= delta;
						if (!zeroVectorProxy.IsNearlyZero(9.999999747378752E-05) && Vector.DotProduct(ActorComp.ActorForwardProxy, zeroVectorProxy) < 0.5)
						{
							ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)zeroVectorProxy));
							return;
						}
					}
				}
			}
		}
		CommitMoveInput(zeroVectorProxy, InputDirectSpaceInternal == EInputDirectSpace.World, InputDirectSpaceInternal);
		if (ActorComp.UseControllerRotation)
		{
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit(((AActor)((APawn)ActorComp.Actor).Controller).GetActorForwardVector()), clearGravityDirect: true);
			return;
		}
		switch (StateComp.PositionState)
		{
		case ECharPositionState.Ground:
			SetInputFacingOnGround();
			break;
		case ECharPositionState.Air:
			if (StateComp.MoveState == ECharMoveState.WalkOnAir)
			{
				SetInputFacingOnGround();
			}
			else
			{
				SetInputFacingFromInputDirect();
			}
			break;
		case ECharPositionState.Water:
			SetInputFacingFromInputDirect();
			break;
		case ECharPositionState.Floating:
		case ECharPositionState.MechAllTerrain:
		case ECharPositionState.FlowerAllTerrain:
			SetInputFacingOnGround();
			break;
		case ECharPositionState.Climb:
		case ECharPositionState.Ski:
		case ECharPositionState.Ride:
		case ECharPositionState.RailSlide:
			break;
		}
		return;
		IL_0417:
		UpdateAutoSprint(autoMovingState, delta);
		goto IL_042d;
	}

	public bool CheckAutoSprintTag()
	{
		return TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.自动进入疾跑"]) ?? false;
	}

	public bool CheckAutoSprintTagImmediately()
	{
		return TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.自动进入疾跑.瞬间起步"]) ?? false;
	}

	private void UpdateCharacterInputDirectAndFacingAutomaticFlightMode(float deltaTime)
	{
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !((EntityComponent)tagComp).Valid)
		{
			return;
		}
		CharacterAbilityComponent? abilityComp = AbilityComp;
		if (abilityComp == null || !((EntityComponent)abilityComp).Valid || TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止移动"]))
		{
			return;
		}
		if (StateComp.PositionState != ECharPositionState.Air)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)30, "错误的位置状态", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (AutomaticFlightDataAsset == null)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)30, "自动飞行模式配置无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (AutomaticFlightDataAsset != null)
		{
			float? num = QueryInputAxis(EInputAxis.MoveForward);
			if (num > AutomaticFlightDataAsset.ForwardAxisResponseValue)
			{
				AutomaticFlightDataAsset.CurrentState = EAutomaticFlightState.Max;
				AutomaticFlightDataAsset.LastFlySpeed = AutomaticFlightDataAsset.TargetFlySpeed;
				AutomaticFlightDataAsset.TargetFlySpeed = AutomaticFlightDataAsset.MaxFlySpeed;
				MoveComp.SetMaxSpeed(AutomaticFlightDataAsset.MaxFlySpeed.Value);
				if (AutomaticFlightDataAsset.ForwardSkill > 0 && SkillComponent.BeginSkill(AutomaticFlightDataAsset.ForwardSkill.Value, new SkillParam
				{
					Target = ((EntityComponent)this).Entity,
					Reason = "EAutomaticFlightState.Max"
				}))
				{
					AutomaticFlightDataAsset.CurrentSkill = AutomaticFlightDataAsset.ForwardSkill;
				}
			}
			else if (num < AutomaticFlightDataAsset.BackwardAxisResponseValue)
			{
				AutomaticFlightDataAsset.CurrentState = EAutomaticFlightState.Min;
				AutomaticFlightDataAsset.LastFlySpeed = AutomaticFlightDataAsset.TargetFlySpeed;
				AutomaticFlightDataAsset.TargetFlySpeed = AutomaticFlightDataAsset.MinFlySpeed;
				MoveComp.SetMaxSpeed(AutomaticFlightDataAsset.MinFlySpeed.Value);
				if (AutomaticFlightDataAsset.BackwardSkill > 0 && SkillComponent.BeginSkill(AutomaticFlightDataAsset.BackwardSkill.Value, new SkillParam
				{
					Target = ((EntityComponent)this).Entity,
					Reason = "EAutomaticFlightState.Min"
				}))
				{
					AutomaticFlightDataAsset.CurrentSkill = AutomaticFlightDataAsset.BackwardSkill;
				}
			}
			else
			{
				AutomaticFlightDataAsset.CurrentState = EAutomaticFlightState.Normal;
				AutomaticFlightDataAsset.LastFlySpeed = AutomaticFlightDataAsset.TargetFlySpeed;
				AutomaticFlightDataAsset.TargetFlySpeed = AutomaticFlightDataAsset.NormalFlySpeed;
				MoveComp.SetMaxSpeed(AutomaticFlightDataAsset.NormalFlySpeed.Value);
				if (AutomaticFlightDataAsset.CurrentSkill.HasValue)
				{
					SkillComponent.EndSkill(AutomaticFlightDataAsset.CurrentSkill.Value, "EAutomaticFlightState.Normal");
					AutomaticFlightDataAsset.CurrentSkill = null;
				}
			}
		}
		if (AutomaticFlightDataAsset.LastState != AutomaticFlightDataAsset.CurrentState)
		{
			AutomaticFlightModeTimeCache = 0f;
		}
		AutomaticFlightDataAsset.LastState = AutomaticFlightDataAsset.CurrentState;
		AutomaticFlightModeTimeCache += deltaTime * 0.001f;
		float x = AutomaticFlightDataAsset.SpeedTransitionCurve.GetVectorValue(AutomaticFlightModeTimeCache).X;
		AutomaticFlightDataAsset.FlySpeed = MathUtils.Instance.Lerp(AutomaticFlightDataAsset.LastFlySpeed.Value, AutomaticFlightDataAsset.TargetFlySpeed.Value, x);
		ActorComp.ActorForwardProxy.Multiply((double)AutomaticFlightDataAsset.FlySpeed.Value, TempVector);
		MoveComp.SetForceSpeed((IVector)(object)TempVector);
	}

	private void UpdateCharacterInputDirectInCameraDrivenAutoFlightMode(float deltaTime)
	{
		IsInCameraDrivenAutoFlight = false;
		if (CameraDrivenAutoFlightDataAsset == null)
		{
			return;
		}
		if (!ActorComp.InputDirectProxy.IsNearlyZero(0.0001))
		{
			CameraDrivenAutoFlightTime = 0f;
			IsStartCameraDrivenAutoFlightTick = false;
			return;
		}
		float valueOrDefault = QueryInputAxis(EInputAxis.Turn).GetValueOrDefault();
		if (!MathUtils.Instance.IsNearlyZero((double)valueOrDefault, (double?)CameraDrivenAutoFlightDataAsset.AutoFlightStartAngleTolerance) && !IsStartCameraDrivenAutoFlightTick)
		{
			IsStartCameraDrivenAutoFlightTick = true;
		}
		if (!IsStartCameraDrivenAutoFlightTick)
		{
			return;
		}
		float yawInGravity = CameraUtility.GetYawInGravity(ActorComp.ActorRotationProxy);
		float yawInGravity2 = CameraUtility.GetYawInGravity(CameraController.Instance.MainModel.FightCamera.LogicComponent.DesiredCamera.ArmRotation);
		float num = MathUtils.Instance.WrapAngle(yawInGravity - yawInGravity2);
		if (MathUtils.Instance.IsNearlyZero((double)num, (double?)CameraDrivenAutoFlightDataAsset.AutoFlightFinishAngleTolerance))
		{
			CameraDrivenAutoFlightTime = 0f;
			IsStartCameraDrivenAutoFlightTick = false;
			return;
		}
		CameraDrivenAutoFlightTime += deltaTime;
		if (!(CameraDrivenAutoFlightTime < CameraDrivenAutoFlightDataAsset.AutoFlightEnableTime))
		{
			IsInCameraDrivenAutoFlight = true;
			float num2 = MathUtils.Instance.RangeClamp(Math.Abs(num), CameraDrivenAutoFlightDataAsset.AutoFlightInputAngleMin, CameraDrivenAutoFlightDataAsset.AutoFlightInputAngleMax, CameraDrivenAutoFlightDataAsset.AutoFlightInputMin, CameraDrivenAutoFlightDataAsset.AutoFlightInputMax);
			ActorComp.SetInputDirectByNumber(ActorComp.InputDirectProxy.X, num2 * (float)((!(num > 0f)) ? 1 : (-1)), 0.0, EInputDirectSpace.Relative);
		}
	}

	private void SetInputFacingOnGround()
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (StateComp.DirectionState == ECharDirectionState.LockDirection)
		{
			FightCameraLogicComponent component = ((Entity)CameraController.Instance.MainModel.FightCamera).GetComponent<FightCameraLogicComponent>();
			if (StateComp.MoveState != ECharMoveState.Sprint && component?.TargetEntity != null && component.IsTargetLocationValid && !TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不受锁定面向旋转"]))
			{
				component.TargetLocation.Subtraction(ActorComp.ActorLocationProxy, TempVector);
				if (UnifiedComp != null && UnifiedComp.MoveState == ECharMoveState.Stand)
				{
					if (GravityUtils.Instance.GetAngleOffsetInGravityAbsForActor(ActorComp, ActorComp.ActorForwardProxy, TempVector) > 60f)
					{
						ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TempVector), clearGravityDirect: true);
					}
					else
					{
						ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorComp.ActorForwardProxy), clearGravityDirect: true);
					}
				}
				else
				{
					ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TempVector), clearGravityDirect: true);
				}
			}
			else
			{
				SetInputFacingFromInputDirect(clearWhenNoInput: false);
			}
		}
		else
		{
			SetInputFacingFromInputDirect(clearWhenNoInput: false);
		}
	}

	private void SetInputFacingFromInputDirect(bool clearWhenNoInput = true)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (IsActorRelativeMove())
		{
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorComp.ActorForwardProxy), clearWhenNoInput);
		}
		else if (InCameraFollowInput)
		{
			CameraFollowInputCompensate();
		}
		else if (InputDirectSpaceInternal == EInputDirectSpace.Relative)
		{
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorComp.ActorForwardProxy), clearWhenNoInput);
		}
		else if (GravityUtils.Instance.GetPlanarSizeSquared2dForActor(ActorComp, ActorComp.InputDirectProxy) > 1E-08)
		{
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorComp.InputDirectProxy), clearWhenNoInput);
		}
		else if (clearWhenNoInput)
		{
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorComp.ActorForwardProxy), clearWhenNoInput);
		}
	}

	private bool ShouldTriggerHoldEvent(CSharpScript.Game.Input.EInputAction action, double holdTime, float deltaTime)
	{
		var (flag, num) = GetHoldConfig(action);
		if (num == -1f)
		{
			return false;
		}
		if (holdTime < (double)num)
		{
			return false;
		}
		if (flag)
		{
			return true;
		}
		if (HoldPressMap.ContainsKey(action) && HoldPressMap[action])
		{
			return false;
		}
		float num2 = CharacterModel.Instance?.InverseSelfCenteredTimeDilation ?? 1f;
		float num3 = deltaTime * num2;
		return holdTime - (double)num3 > (double)num;
	}

	private void UpdateMoveCache()
	{
		GetMoveVector(MoveVectorCache);
		UpdateScreenRelativeInputRotation();
		if (MoveInputOuterRingEnableCount > 0 && !MoveVectorCache.IsNearlyZero(9.999999747378752E-05) && IsSmallInput(MoveVectorCache))
		{
			MoveVectorCache.Normalize(9.99999993922529E-09);
		}
		if (!IsSmallInput(MoveVectorCache))
		{
			MoveDirectionCache.DeepCopy(MoveVectorCache);
			MoveDirectionCache.Normalize(9.99999993922529E-09);
			LastMovementInputTime = Time.Instance.SystemNow;
		}
		else if (Time.Instance.SystemNow - LastMovementInputTime > 100.0)
		{
			MoveDirectionCache.DeepCopy(MoveVectorCache);
			MoveDirectionCache.Normalize(9.99999993922529E-09);
			LastMovementInputTime = -1.0;
		}
	}

	private void RefreshMoveAxisToButtonActiveCondition()
	{
		SInputActive moveAxisToButtonConfig = InputLayerQueryHelper.GetMoveAxisToButtonConfig(((ObjectBase)((EntityComponent)this).Entity).Id);
		if ((UnrealScriptStructProxy)(object)CurrentMoveAxisToButtonConfig == (UnrealScriptStructProxy)(object)moveAxisToButtonConfig)
		{
			return;
		}
		CurrentMoveAxisToButtonConfig = moveAxisToButtonConfig;
		if ((UnrealScriptStructProxy)(object)moveAxisToButtonConfig == (UnrealScriptStructProxy)null)
		{
			MoveAxisToButtonActiveCondition?.Clear();
			MoveAxisToButtonActiveCondition = null;
			IsMoveAxisToButtonEnabled = false;
			return;
		}
		if (MoveAxisToButtonActiveCondition == null)
		{
			MoveAxisToButtonActiveCondition = new InputActiveCondition(TagComp, ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>(), OnEnableMoveAxisToButton);
		}
		MoveAxisToButtonActiveCondition.SetActiveCondition(moveAxisToButtonConfig);
	}

	private MoveInputSimButtonLogic GetMoveAxisToButtonLogic()
	{
		if (MoveAxisToButtonLogic == null)
		{
			MoveAxisToButtonLogic = new MoveInputSimButtonLogic();
			MoveAxisToButtonLogic.Init(InputEvents);
		}
		return MoveAxisToButtonLogic;
	}

	private void RemoveMoveAxisToButton()
	{
		if (MoveAxisToButtonActiveCondition != null)
		{
			MoveAxisToButtonActiveCondition.Clear();
			MoveAxisToButtonActiveCondition = null;
		}
		CurrentMoveAxisToButtonConfig = null;
		IsMoveAxisToButtonEnabled = false;
		MoveAxisToButtonLogic = null;
	}

	public void OnEnableMoveAxisToButton(bool enable)
	{
		IsMoveAxisToButtonEnabled = enable;
	}

	private void UpdateMoveAxisToButton()
	{
		RefreshMoveAxisToButtonActiveCondition();
		if (IsMoveAxisToButtonEnabled)
		{
			GetMoveAxisToButtonLogic().EmitByAxisMap(AxisValues);
		}
	}

	protected void GetNewQuatInLockMode(EntityHandle targetEntity, Nullable targetSocketName, Quat inOutQuat)
	{
		CameraUtility.GetSocketLocation(null, targetSocketName, TempVector, targetEntity);
		TempVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		double planarSizeSquared2dForActor = GravityUtils.Instance.GetPlanarSizeSquared2dForActor(ActorComp, TempVector);
		if (!(planarSizeSquared2dForActor < (double)(MoveDirectionDistanceMin * MoveDirectionDistanceMin)))
		{
			inOutQuat.Inverse(TempQuat);
			TempQuat.RotateVector(TempVector, TempVector);
			double num = TempVector.HeadingAngle() * 57.295780181884766;
			if (!(Math.Abs(num) > (double)MovementDirectionAngleThreshold))
			{
				float num2 = (float)MathUtils.Instance.RangeClamp(Math.Sqrt(planarSizeSquared2dForActor), (double)MoveDirectionDistanceMin, (double)MoveDirectionDistanceMax, 0.0, num);
				TempRotator.Set(0f, num2, 0f);
				TempRotator.Quaternion(TempQuat);
				inOutQuat.Multiply(TempQuat, TempQuat2);
				inOutQuat.DeepCopy(TempQuat2);
			}
		}
	}

	private bool IsSmallInput(Vector moveVector)
	{
		if (Info.Instance.IsInKeyBoard())
		{
			return moveVector.IsNearlyZero(1E-08);
		}
		return moveVector.SizeSquared() <= MathUtils.Instance.Square((double)RoleGaitStatic.GetWalkOrRunRate());
	}

	private void ValidateInputCaches()
	{
		for (int num = InputCaches.Count - 1; num >= 0; num--)
		{
			InputCache inputCache = InputCaches[num];
			float cacheTime = GetCacheTime(inputCache.Action, inputCache.State);
			if (inputCache.AccumulateTime > (double)cacheTime)
			{
				if (IsForceCacheCommandType(inputCache.Command))
				{
					inputCache.TimeOut = true;
				}
				else
				{
					InputCaches.RemoveAt(num);
				}
			}
		}
	}

	private bool IsForceCacheCommandType(SInputCommand? command, int commandIntValue = 0)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)command != (UnrealScriptStructProxy)null && command.IntValue == commandIntValue && (command.CommandType == TEnumAsByte<ECommandType>.op_Implicit(ECommandType.Jump) || command.CommandType == TEnumAsByte<ECommandType>.op_Implicit(ECommandType.Drop)))
		{
			return true;
		}
		return false;
	}

	private void ClearInputCaches(string? reason = null)
	{
		if (InputCaches.Count > 0)
		{
			InputCache[] array = InputCaches.ToArray();
			InputCaches.Clear();
			InputCache[] array2 = array;
			foreach (InputCache inputCache in array2)
			{
				ExecuteDiscardedRelease(inputCache.Command, reason ?? "ClearInputCaches");
			}
		}
	}

	private void ExecuteDiscardedRelease(SInputCommand? command, string context)
	{
		if (IsForceCacheCommandType(command))
		{
			ExecuteInputCommandInternal(command, context);
		}
	}

	private bool QueryInputCaches()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (InputCaches.Count == 0)
		{
			return false;
		}
		List<InputCommand> list = new List<InputCommand>();
		for (int i = 0; i < InputCaches.Count; i++)
		{
			InputCache inputCache = InputCaches[i];
			SInputCommand sInputCommand = null;
			switch (inputCache.State)
			{
			case EInputState.Press:
				sInputCommand = HandlePress(inputCache.Action, inputCache.Time, inputCache.MoveInputYaw);
				break;
			case EInputState.Release:
				sInputCommand = HandleRelease(inputCache.Action, inputCache.Time, inputCache.MoveInputYaw);
				break;
			case EInputState.Hold:
				sInputCommand = HandleHold(inputCache.Action, inputCache.Time, inputCache.MoveInputYaw);
				break;
			}
			if ((UnrealScriptStructProxy)(object)sInputCommand != (UnrealScriptStructProxy)null && sInputCommand.CommandType != TEnumAsByte<ECommandType>.op_Implicit(ECommandType.None))
			{
				InputCommand inputCommand = new InputCommand(inputCache.Action, inputCache.State, inputCache.Time, sInputCommand, i);
				inputCache.Command = inputCommand.Command;
				list.Add(inputCommand);
			}
			else
			{
				inputCache.Command = null;
			}
		}
		InputCommand bestInputCommand = GetBestInputCommand(list);
		if (bestInputCommand == null)
		{
			return false;
		}
		if (bestInputCommand != null && bestInputCommand.State == EInputState.Hold)
		{
			HoldPressMap[bestInputCommand.Action] = true;
		}
		InputCaches[bestInputCommand.Index].Command = null;
		ExecuteInputCommand(bestInputCommand, "QueryInputCaches");
		return true;
	}

	private void HandleAnimBreakPoint(int entityId)
	{
		if (CharacterInternal != null && CharacterInternal.GetEntityIdNoBlueprint() == entityId && QueryInputCaches())
		{
			ClearInputCaches("HandleAnimBreakPoint");
		}
	}

	private InputCommand? GetBestInputCommand(List<InputCommand> commands)
	{
		if (commands.Count == 0)
		{
			return null;
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < commands.Count; i++)
		{
			InputCommand inputCommand = commands[i];
			int num3 = QueryInputPriority(inputCommand.Command);
			if (num3 > num)
			{
				num = num3;
				num2 = i;
			}
		}
		if (num2 == -1)
		{
			return null;
		}
		return commands[num2];
	}

	private int QueryInputPriority(SInputCommand command)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int? num = null;
		switch (TEnumAsByte<ECommandType>.op_Implicit(command.CommandType))
		{
		case ECommandType.Skill:
			num = QuerySkillPriority(command.IntValue);
			break;
		default:
			num = InputController.Instance.QueryCommandPriority(TEnumAsByte<ECommandType>.op_Implicit(command.CommandType));
			break;
		case ECommandType.None:
			break;
		}
		if (!num.HasValue)
		{
			num = -1;
		}
		return num.Value;
	}

	private int QuerySkillPriority(int skillId)
	{
		TsBaseCharacter? characterInternal = CharacterInternal;
		object obj;
		if (characterInternal == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = characterInternal.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<CharacterSkillComponent>() : null);
			}
		}
		return ((BaseSkillComponent)obj).GetPriority(skillId);
	}

	private void ExecuteInputCommand(InputCommand inputCommand, string context)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SInputCommand command = inputCommand.Command;
		if (TEnumAsByte<ECommandType>.op_Implicit(command.CommandType) == ECommandType.Skill && Info.Instance.IsInGamepad() && inputCommand.Action == CSharpScript.Game.Input.EInputAction.攻击 && inputCommand.State == EInputState.Release && GetCommandInterval(ECommandType.Climb) < 0.25f)
		{
			RemoveCommandInterval(ECommandType.Climb);
		}
		else
		{
			ExecuteInputCommandInternal(command, context);
		}
	}

	private void ExecuteInputCommandInternal(SInputCommand command, string context)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		ECommandType eCommandType = TEnumAsByte<ECommandType>.op_Implicit(command.CommandType);
		switch (eCommandType)
		{
		case ECommandType.Skill:
			ExecuteSkill(command.IntValue, context);
			break;
		case ECommandType.Jump:
			ExecuteJump(command);
			break;
		case ECommandType.Climb:
			ExecuteClimb(command);
			CommandTimeMap[eCommandType] = Time.Instance.WorldTimeSeconds;
			break;
		case ECommandType.Sprint:
			ExecuteSprint(command);
			break;
		case ECommandType.FastSwim:
			ExecuteFastSwim(command);
			break;
		case ECommandType.FastClimb:
			ExecuteFastClimb(command);
			break;
		case ECommandType.SwitchCharacter:
			ExecuteSwitchCharacter(command.IntValue);
			break;
		case ECommandType.SwitchWalk:
			ExecuteSwitchWalk(command);
			break;
		case ECommandType.SendGameplayEvent:
			AbilityComp.SendGameplayEventToActor(command.TagValue);
			break;
		case ECommandType.XaBoost:
			ExecuteXaBoost(command);
			break;
		case ECommandType.Drop:
			ExecuteDrop(command);
			break;
		case ECommandType.Swallow:
			break;
		}
	}

	public void ExecuteInputCommandDirectly(SInputCommand inputCommand, string context)
	{
		if (IsAllowExecuteDirectly(inputCommand))
		{
			ExecuteInputCommandInternal(inputCommand, context);
		}
	}

	protected bool IsAllowExecuteDirectly(SInputCommand command)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (command.CommandType == TEnumAsByte<ECommandType>.op_Implicit(ECommandType.Jump) || command.CommandType == TEnumAsByte<ECommandType>.op_Implicit(ECommandType.Drop))
		{
			return true;
		}
		return false;
	}

	private void ExecuteJump(SInputCommand command)
	{
		CharacterMoveComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		if (((EntityComponent)component).Valid)
		{
			if (command.IntValue == 1)
			{
				IsJumpPressingInternal = true;
				component.JumpPress();
			}
			else
			{
				IsJumpPressingInternal = false;
				component.JumpRelease();
			}
		}
	}

	internal void ReleaseVerticalMoveInput()
	{
		if (IsJumpPressingInternal)
		{
			IsJumpPressingInternal = false;
			MoveComp?.JumpRelease();
		}
		if (IsDropPressingInternal)
		{
			IsDropPressingInternal = false;
			MoveComp?.OnDropRelease();
		}
	}

	private void ExecuteClimb(SInputCommand command)
	{
		((EntityComponent)this).Entity.GetComponent<CharacterClimbComponent>()?.ClimbPress(command.IntValue == 1);
	}

	private void ExecuteSprint(SInputCommand command)
	{
		if (command.IntValue == 1)
		{
			((EntityComponent)this).Entity.CheckGetComponent<CharacterUnifiedStateComponent>().SprintPress();
		}
		else
		{
			((EntityComponent)this).Entity.CheckGetComponent<CharacterUnifiedStateComponent>().SprintRelease();
		}
	}

	private void ExecuteFastSwim(SInputCommand command)
	{
		((EntityComponent)this).Entity.CheckGetComponent<CharacterUnifiedStateComponent>().SwitchFastSwim(command.IntValue == 1);
	}

	private void ExecuteFastClimb(SInputCommand command)
	{
		((EntityComponent)this).Entity.CheckGetComponent<CharacterUnifiedStateComponent>().SwitchFastClimb(command.IntValue == 1);
	}

	private void ExecuteSwitchWalk(SInputCommand command)
	{
		((EntityComponent)this).Entity.CheckGetComponent<CharacterUnifiedStateComponent>().WalkPress();
	}

	private void ExecuteXaBoost(SInputCommand command)
	{
		((EntityComponent)this).Entity.CheckGetComponent<CharacterGlideComponent>()?.SetSoarBoostOn(command.IntValue > 0);
	}

	private void ExecuteDrop(SInputCommand command)
	{
		if (!(EntityComponent)(object)MoveComp)
		{
			return;
		}
		int frame = Time.Instance.Frame;
		bool flag = command.IntValue == 1;
		if (LastDropCommandFrame != frame || LastDropCommandIsPressing != flag)
		{
			LastDropCommandFrame = frame;
			LastDropCommandIsPressing = flag;
			if (flag)
			{
				IsDropPressingInternal = true;
				MoveComp.OnDropPress();
			}
			else
			{
				IsDropPressingInternal = false;
				MoveComp.OnDropRelease();
			}
		}
	}

	private void ExecuteSwitchCharacter(int index)
	{
	}

	private void ExecuteSkill(int skillId, string context)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>().BeginSkillAsync(skillId, new SkillParam
		{
			Reason = "CharacterInputComponent.ExecuteSkill." + context
		}));
	}

	private float GetWorldTime()
	{
		return UGameplayStatics.GetTimeSeconds((UObject)(object)GlobalData.World);
	}

	public bool IsDisableByReason(EDisableInputReason reason)
	{
		return DisableReasonSet.Contains(reason);
	}

	public void SetActive(bool value, EDisableInputReason reason = EDisableInputReason.Default)
	{
		if (value)
		{
			DisableReasonSet.Remove(reason);
			if (DisableHandle.HasValue && DisableReasonSet.Count <= 0)
			{
				((EntityComponent)this).Enable((int?)DisableHandle.Value, "[CharacterInputComponent.SetActive] this.DisableHandle=true");
				DisableHandle = null;
			}
		}
		else
		{
			DisableReasonSet.Add(reason);
			if (!DisableHandle.HasValue)
			{
				DisableHandle = ((EntityComponent)this).Disable("[CharacterInputComponent.SetActive] this.DisableHandle=false");
			}
		}
		MoveAxisToButtonLogic?.Reset();
	}

	private void DispatchPressEvent(CSharpScript.Game.Input.EInputAction action, double time, float moveInputYaw = 0f)
	{
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)6, "Entity Is End", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<InputLayer> inputLayers = InputController.Instance.GetInputLayers(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (inputLayers == null)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)68, "[CharacterInputComponent.DispatchPressEvent]输入层级为空", new ReadOnlySpan<(string, object)>(("entityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return;
		}
		for (int i = 0; i < inputLayers.Count && !inputLayers[i].DispatchPressEventEx(action, (float)time, moveInputYaw); i++)
		{
		}
	}

	private void DispatchReleaseEvent(CSharpScript.Game.Input.EInputAction action, double time, float moveInputYaw = 0f)
	{
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)6, "Entity Is End", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<InputLayer> inputLayers = InputController.Instance.GetInputLayers(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (inputLayers == null)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)68, "[CharacterInputComponent.DispatchReleaseEvent]输入层级为空", new ReadOnlySpan<(string, object)>(("entityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return;
		}
		for (int i = 0; i < inputLayers.Count && !inputLayers[i].DispatchReleaseEventEx(action, (float)time, moveInputYaw); i++)
		{
		}
	}

	private SInputCommand? HandlePress(CSharpScript.Game.Input.EInputAction action, float time, float moveInputYaw = 0f)
	{
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)6, "Entity Is End", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		List<InputLayer> inputLayers = InputController.Instance.GetInputLayers(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (inputLayers == null)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)29, "[CharacterInputComponent.HandlePress]输入层级为空", new ReadOnlySpan<(string, object)>(("entityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return null;
		}
		return InputLayerQueryHelper.FindLayerResult(inputLayers, (InputLayer layer) => layer.HandlePressEx(action, time, moveInputYaw), (SInputCommand command) =>
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return (UnrealScriptStructProxy)(object)command != (UnrealScriptStructProxy)null && command.CommandType != TEnumAsByte<ECommandType>.op_Implicit(ECommandType.None);
		})?.Result;
	}

	private SInputCommand? HandleRelease(CSharpScript.Game.Input.EInputAction action, double time, float moveInputYaw = 0f)
	{
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)6, "Entity Is End", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		List<InputLayer> inputLayers = InputController.Instance.GetInputLayers(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (inputLayers == null)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)29, "[CharacterInputComponent.HandleRelease]输入层级为空", new ReadOnlySpan<(string, object)>(("entityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return null;
		}
		return InputLayerQueryHelper.FindLayerResult(inputLayers, (InputLayer layer) => layer.HandleReleaseEx(action, (float)time, moveInputYaw), (SInputCommand command) =>
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return (UnrealScriptStructProxy)(object)command != (UnrealScriptStructProxy)null && command.CommandType != TEnumAsByte<ECommandType>.op_Implicit(ECommandType.None);
		})?.Result;
	}

	private SInputCommand? HandleHold(CSharpScript.Game.Input.EInputAction action, double time, float moveInputYaw = 0f)
	{
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)6, "Entity Is End", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		List<InputLayer> inputLayers = InputController.Instance.GetInputLayers(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (inputLayers == null)
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)29, "[CharacterInputComponent.HandleHold]输入层级为空", new ReadOnlySpan<(string, object)>(("entityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return null;
		}
		return InputLayerQueryHelper.FindLayerResult(inputLayers, (InputLayer layer) => layer.HandleHoldEx(action, (float)time, moveInputYaw), (SInputCommand command) =>
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return (UnrealScriptStructProxy)(object)command != (UnrealScriptStructProxy)null && command.CommandType != TEnumAsByte<ECommandType>.op_Implicit(ECommandType.None);
		})?.Result;
	}

	private float GetCacheTime(CSharpScript.Game.Input.EInputAction action, EInputState state)
	{
		SInputCaches? cacheConfig = InputLayerQueryHelper.GetCacheConfig(((ObjectBase)((EntityComponent)this).Entity).Id, action);
		if (!cacheConfig.HasValue)
		{
			return 0f;
		}
		switch (state)
		{
		case EInputState.Press:
			return cacheConfig.Value.按下;
		case EInputState.Hold:
			return cacheConfig.Value.长按;
		case EInputState.Release:
			return cacheConfig.Value.抬起;
		default:
			Log.Instance.Error((ELogModule)29, (ELogAuthor)14, "错误的输入状态 ", new ReadOnlySpan<(string, object)>(("state", (object)state)));
			return 0f;
		}
	}

	public (bool, float) GetHoldConfig(CSharpScript.Game.Input.EInputAction action)
	{
		SInputHoldConfig? holdConfig = InputLayerQueryHelper.GetHoldConfig(((ObjectBase)((EntityComponent)this).Entity).Id, action);
		if (!holdConfig.HasValue)
		{
			return (false, -1f);
		}
		return (holdConfig.Value.连续触发, holdConfig.Value.触发时间);
	}

	public void TurnOnAutomaticFlightMode(ICM_AutomaticFlight_DataBase_C dataAsset)
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((UnrealUObject)actorComp.Actor).GetName().Contains("Youyidie"))
		{
			Log instance = Log.Instance;
			CharacterActorComponent? actorComp2 = ActorComp;
			object item;
			if (actorComp2 == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = actorComp2.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			(string, object) reference = ("Actor", item);
			instance.Error((ELogModule)86, (ELogAuthor)6, "Error TurnOnAutomaticFlightMode", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			Log instance2 = Log.Instance;
			CharacterActorComponent? actorComp3 = ActorComp;
			object item2;
			if (actorComp3 == null)
			{
				item2 = null;
			}
			else
			{
				TsBaseCharacter actor2 = actorComp3.Actor;
				item2 = ((actor2 != null) ? ((UnrealUObject)actor2).GetName() : null);
			}
			(string, object) reference2 = ("Actor", item2);
			instance2.Info((ELogModule)86, (ELogAuthor)6, "TurnOnAutomaticFlightMode", new ReadOnlySpan<(string, object)>(in reference2));
		}
		AutomaticFlightMode = true;
		AutomaticFlightDataAsset = new AutomaticFlightData(dataAsset);
		CharacterMoveComponent? moveComp = MoveComp;
		if (moveComp != null && ((EntityComponent)moveComp).Valid)
		{
			AutomaticFlightDataAsset.LastFlySpeed = AutomaticFlightDataAsset.NormalFlySpeed;
			AutomaticFlightDataAsset.TargetFlySpeed = AutomaticFlightDataAsset.NormalFlySpeed;
			MoveComp.SetMaxSpeed(AutomaticFlightDataAsset.NormalFlySpeed.Value);
		}
	}

	public void TurnOffAutomaticFlightMode()
	{
		AutomaticFlightMode = false;
		AutomaticFlightDataAsset = null;
		CharacterMoveComponent? moveComp = MoveComp;
		if (moveComp != null && ((EntityComponent)moveComp).Valid)
		{
			StateComp.ResetCharState();
		}
	}

	public bool IsInAutomaticFlightMode()
	{
		return AutomaticFlightMode;
	}

	public void TurnOnCameraDrivenAutoFlightMode(BP_CameraDrivenAutoFlightData_C dataAsset)
	{
		if (dataAsset != null)
		{
			CameraDrivenAutoFlightMode = true;
			IsStartCameraDrivenAutoFlightTick = false;
			if (CameraDrivenAutoFlightDataAsset == null)
			{
				CameraDrivenAutoFlightDataAsset = new CameraDrivenAutoFlightData();
			}
			CameraDrivenAutoFlightDataAsset.AutoFlightEnableTime = dataAsset.自动驾驶开始时间;
			CameraDrivenAutoFlightDataAsset.AutoFlightStartAngleTolerance = dataAsset.自动驾驶启动输入;
			CameraDrivenAutoFlightDataAsset.AutoFlightFinishAngleTolerance = dataAsset.自动驾驶完成角度;
			CameraDrivenAutoFlightDataAsset.AutoFlightInputAngleMin = dataAsset.自动驾驶归正角度Min;
			CameraDrivenAutoFlightDataAsset.AutoFlightInputAngleMax = dataAsset.自动驾驶归正角度Max;
			CameraDrivenAutoFlightDataAsset.AutoFlightInputMin = dataAsset.自动驾驶归正角度模拟输入Min;
			CameraDrivenAutoFlightDataAsset.AutoFlightInputMax = dataAsset.自动驾驶归正角度模拟输入Max;
		}
	}

	public void TurnOffCameraDrivenAutoFlightMode()
	{
		CameraDrivenAutoFlightMode = false;
		IsStartCameraDrivenAutoFlightTick = false;
	}

	public bool IsInCameraDrivenAutoFlightMode()
	{
		if (CameraDrivenAutoFlightMode)
		{
			return IsInCameraDrivenAutoFlight;
		}
		return false;
	}

	private void AddCharacterInputLayer()
	{
		if (InputLayer != null)
		{
			RemoveCharacterInputLayer();
		}
		InputLayer = InputController.Instance.CreateInputLayer(EInputLayer.Character) as CharacterInputLayer;
		if (InputLayer != null)
		{
			EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity);
			if (handleByEntity != null)
			{
				InputLayer.Init(handleByEntity);
				InputController.Instance.AddInputLayer(((ObjectBase)((EntityComponent)this).Entity).Id, InputLayer);
			}
		}
	}

	private void RemoveCharacterInputLayer()
	{
		if (InputLayer != null)
		{
			InputController.Instance.RemoveInputLayer(InputLayer);
			InputLayer.Clear();
			InputLayer = null;
		}
	}

	private void AddExtraInputLayer()
	{
		EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity);
		if (handleByEntity == null)
		{
			return;
		}
		string bpInputClassPath = global::ExtraInputLayer.GetBpInputClassPath(handleByEntity);
		CharacterMorphComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterMorphComponent>();
		if (!string.IsNullOrEmpty(bpInputClassPath) || (component != null && component.HasAnyMorphExtraBpInput()))
		{
			BuildExtraInputLayer(handleByEntity, bpInputClassPath, isOverride: false);
			if (component != null && component.IsMorphing())
			{
				RefreshMorphExtraBpInput(component.GetMorphType());
			}
		}
	}

	private void BuildExtraInputLayer(EntityHandle entityHandle, string? bpInputClassPath, bool isOverride)
	{
		if (InputController.Instance.CreateInputLayer(EInputLayer.Extra) is ExtraInputLayer extraInputLayer)
		{
			extraInputLayer.Init(entityHandle, bpInputClassPath);
			if (ExtraInputLayer != null)
			{
				RemoveExtraInputLayer();
			}
			ExtraInputLayer = extraInputLayer;
			InputController.Instance.AddInputLayer(((ObjectBase)((EntityComponent)this).Entity).Id, ExtraInputLayer);
			IsGameplayOverrideExtraInputLayer = isOverride;
		}
	}

	private void RemoveExtraInputLayer()
	{
		if (ExtraInputLayer != null)
		{
			InputController.Instance.RemoveInputLayer(ExtraInputLayer);
			ExtraInputLayer.Clear();
			ExtraInputLayer = null;
		}
		IsGameplayOverrideExtraInputLayer = false;
	}

	public void AddGameplayOverrideExtraInputLayer(string classPath)
	{
		if (!string.IsNullOrEmpty(classPath))
		{
			EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity);
			if (handleByEntity != null)
			{
				BuildExtraInputLayer(handleByEntity, classPath, isOverride: true);
			}
		}
	}

	public void RemoveGameplayOverrideExtraInputLayer()
	{
		if (IsGameplayOverrideExtraInputLayer)
		{
			RemoveExtraInputLayer();
			AddExtraInputLayer();
		}
	}

	public BP_InputBase_C? GetBpInputComp()
	{
		return InputLayerQueryHelper.GetFirstBpInputComp(((ObjectBase)((EntityComponent)this).Entity).Id);
	}

	public void SetBpInputComp(BP_InputBase_C bpInputComp)
	{
		InputLayer?.SetBpInputComp(bpInputComp);
	}

	public float GetCommandInterval(ECommandType commandType)
	{
		double num = (CommandTimeMap.ContainsKey(commandType) ? CommandTimeMap[commandType] : 0.0);
		return (float)(Time.Instance.WorldTimeSeconds - num);
	}

	public void RemoveCommandInterval(ECommandType commandType)
	{
		CommandTimeMap.Remove(commandType);
	}

	public bool IsOnlyAllowFightInput()
	{
		return IsOnlyAllowFightInputInternal;
	}

	public void SetOnlyAllowFightInput(bool isOnlyAllowFightInput)
	{
		IsOnlyAllowFightInputInternal = isOnlyAllowFightInput;
		EventSystem.Instance.Emit(EEventName.OnOnlyAllowFightInputStateChanged);
	}

	private void TryGetTagDaPathMap()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		BP_FirstPersonConfigMap_C bP_FirstPersonConfigMap_C = ResourceSystem.Instance.Load<BP_FirstPersonConfigMap_C>("/Game/Aki/Character/Role/Common/Data/DA/DA_FirstPersonConfigMap.DA_FirstPersonConfigMap", "js_undefined");
		if (bP_FirstPersonConfigMap_C == null || !((UnrealObject)bP_FirstPersonConfigMap_C).IsValid())
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)104, "第一人称配置表加载失败, 无法获取TagToDaPathMap", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TMap<FGameplayTag, TSoftObjectPtr<BP_FirstPersonConfig_C>> tagToConfigMap = bP_FirstPersonConfigMap_C.TagToConfigMap;
		for (int i = 0; i < tagToConfigMap.Num(); i++)
		{
			int num = GameplayTagExtensions.TagId(tagToConfigMap.GetKey(i));
			TSoftObjectPtr<BP_FirstPersonConfig_C> val = tagToConfigMap.Get(tagToConfigMap.GetKey(i));
			string value = ((val != null) ? ((FSoftObjectPtr)val).ToAssetPathName() : null);
			if (!string.IsNullOrEmpty(value))
			{
				TagToDaPathMap[num] = value;
			}
			else
			{
				Log.Instance.Warn((ELogModule)31, (ELogAuthor)104, "第一人称配置表中触发Tag的软引用为空", new ReadOnlySpan<(string, object)>(("tagId", (object)num)));
			}
		}
	}

	private void AddCameraFollowInputListener()
	{
		foreach (KeyValuePair<int, string> item in TagToDaPathMap)
		{
			int key = item.Key;
			ITagTask tagTask = TagComp?.ListenForTagAddOrRemove(key, (int tagId, bool tagExists) =>
			{
				if (tagExists)
				{
					ActiveCameraFollowInput(tagId);
				}
				else
				{
					ClearCameraFollowInputState();
				}
			});
			if (tagTask != null)
			{
				CameraFollowInputTagTasks.Add(tagTask);
			}
		}
	}

	private void ActiveCameraFollowInput(int triggerTagId)
	{
		InCameraFollowInput = true;
		InitCameraFollowInputConfig(triggerTagId, (CameraFollowInputConfig config) =>
		{
			for (int i = 0; i < config.FirstPersonTagList.Count; i++)
			{
				int value = config.FirstPersonTagList[i];
				TagComp?.AddTag(value);
			}
		});
		StateComp?.SetDirectionState(ECharDirectionState.CameraDirection);
		Entity entity = ((EntityComponent)this).Entity;
		if (entity != null)
		{
			entity.GetComponent<BaseMoveComponent>()?.SetLockedRotation(@lock: true);
		}
	}

	private void ClearCameraFollowInputState()
	{
		InCameraFollowInput = false;
		UnifiedComp?.MarkWalkOrRun(isWalk: false, showUi: false, false);
		StateComp?.SetDirectionState(ECharDirectionState.FaceDirection);
		Entity entity = ((EntityComponent)this).Entity;
		if (entity != null)
		{
			entity.GetComponent<BaseMoveComponent>()?.SetLockedRotation(@lock: false);
		}
		if (CameraFollowInputConfig != null)
		{
			for (int i = 0; i < CameraFollowInputConfig.FirstPersonTagList.Count; i++)
			{
				int value = CameraFollowInputConfig.FirstPersonTagList[i];
				TagComp?.RemoveTag(value);
			}
		}
	}

	private void RemoveCameraFollowInputListener()
	{
		ClearCameraFollowInputState();
		CameraFollowInputLockRunState = false;
		CameraFollowInputInSprintState = false;
		CameraFollowInputConfig = null;
		for (int i = 0; i < CameraFollowInputTagTasks.Count; i++)
		{
			CameraFollowInputTagTasks[i].EndTask();
		}
		CameraFollowInputTagTasks.Clear();
	}

	private void InitCameraFollowInputConfig(int triggerTagId, Action<CameraFollowInputConfig> callback)
	{
		if (!CameraFollowInputLockRunState)
		{
			CameraFollowInputLockRunState = true;
			UnifiedComp?.MarkWalkOrRun(isWalk: false, showUi: false, true);
		}
		CameraFollowInputConfig? cameraFollowInputConfig = CameraFollowInputConfig;
		if (cameraFollowInputConfig != null && cameraFollowInputConfig.TriggerTagId == triggerTagId)
		{
			callback(CameraFollowInputConfig);
			return;
		}
		string configPath = FindFirstPersonConfigPath(triggerTagId);
		if (string.IsNullOrEmpty(configPath))
		{
			return;
		}
		ResourceSystem.Instance.LoadTypeAsync("BP_FirstPersonConfig_C", (Action)(() =>
		{
			ResourceSystem.Instance.LoadAsync<BP_FirstPersonConfig_C>(configPath, (Action<BP_FirstPersonConfig_C, string>)((BP_FirstPersonConfig_C? result, string _) =>
			{
				CameraFollowInputConfig cameraFollowInputConfig2 = new CameraFollowInputConfig();
				if (result != null && ((UnrealObject)result).IsValid())
				{
					cameraFollowInputConfig2.Init(result, triggerTagId);
				}
				CameraFollowInputConfig = cameraFollowInputConfig2;
				callback(cameraFollowInputConfig2);
			}), 100, "js_undefined");
		}), "js_undefined");
	}

	private string? FindFirstPersonConfigPath(int triggerTagId)
	{
		if (TagToDaPathMap.ContainsKey(triggerTagId))
		{
			return TagToDaPathMap[triggerTagId];
		}
		Log.Instance.Warn((ELogModule)31, (ELogAuthor)104, "第一人称配置表中未找到触发Tag对应的子DA", new ReadOnlySpan<(string, object)>(("triggerTagId", (object)triggerTagId)));
		return null;
	}

	private void SetMoveSprint(bool value)
	{
		if (value)
		{
			if (!CameraFollowInputInSprintState)
			{
				UnifiedComp?.SprintPress();
				CameraFollowInputInSprintState = true;
			}
		}
		else if (CameraFollowInputInSprintState)
		{
			UnifiedComp?.SprintRelease();
			CameraFollowInputInSprintState = false;
		}
	}

	private void CameraFollowInputCompensate()
	{
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		if (UnifiedComp == null || !SPRINT_POSITION_STATES.Contains(UnifiedComp.PositionState))
		{
			SetMoveSprint(value: false);
			return;
		}
		CharacterUnifiedStateComponent? unifiedComp = UnifiedComp;
		if (unifiedComp == null || unifiedComp.MoveState != ECharMoveState.Sprint)
		{
			SetMoveSprint(value: false);
		}
		if (StateComp.DirectionState != ECharDirectionState.CameraDirection)
		{
			StateComp?.SetDirectionState(ECharDirectionState.CameraDirection);
			Entity entity = ((EntityComponent)this).Entity;
			if (entity != null)
			{
				entity.GetComponent<BaseMoveComponent>()?.SetLockedRotation(@lock: true);
			}
		}
		CharacterUnifiedStateComponent? unifiedComp2 = UnifiedComp;
		if (unifiedComp2 != null && unifiedComp2.PositionState == ECharPositionState.Ground && !TempVector2.IsNearlyZero(9.999999747378752E-05) && SkillComponent?.CurrentSkill == null)
		{
			CameraFollowInputConfig? cameraFollowInputConfig = CameraFollowInputConfig;
			if (cameraFollowInputConfig != null && cameraFollowInputConfig.DashInForwardAngle)
			{
				if (Math.Abs(GravityUtils.Instance.GetAngleOffsetInGravityForActor(ActorComp, ActorComp.ActorForwardProxy, ActorComp.InputDirectProxy)) < (CameraFollowInputConfig?.ForwardAngle ?? 50f))
				{
					SetMoveSprint(value: true);
				}
				else
				{
					SetMoveSprint(value: false);
				}
				goto IL_0139;
			}
		}
		SetMoveSprint(value: false);
		goto IL_0139;
		IL_0139:
		if (CameraFollowInputConfig != null)
		{
			BaseTagComponent? tagComp = TagComp;
			if (tagComp != null && tagComp.HasAnyTag(CameraFollowInputConfig.ForbidRotationTagList))
			{
				return;
			}
		}
		CalculateMoveDirection(TempVector2);
		if (!TempVector2.IsNearlyZero(9.999999747378752E-05))
		{
			MathUtils.Instance.LookRotationForwardFirst(TempVector2, ActorComp.ActorUpProxy, (object)TempRotator);
			ActorComp.SetActorRotation(TempRotator.ToUeRotator(), "CameraFollowInput.CameraDirection", sweep: false);
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorComp.ActorForwardProxy));
		}
	}

	public void SetUseActorRelativeMoveInput(bool value)
	{
		UseActorRelativeMoveInput = value;
	}

	public bool GetUseActorRelativeMoveInput()
	{
		return UseActorRelativeMoveInput;
	}

	public void SetInvertMoveForward(bool value)
	{
		InvertMoveForward = value;
	}

	public void SetInvertMoveRight(bool value)
	{
		InvertMoveRight = value;
	}

	private bool IsActorRelativeMove()
	{
		return UseActorRelativeMoveInput;
	}

	public void SetUseScreenRelativeMoveInput(bool value)
	{
		UseScreenRelativeMoveInput = value;
		IsInputCameraSpaceLocked = false;
		if (value)
		{
			RefreshScreenRelativeInputRotation();
		}
	}

	private void UpdateScreenRelativeInputRotation()
	{
		if (!UseScreenRelativeMoveInput)
		{
			IsInputCameraSpaceLocked = false;
			return;
		}
		ScreenRelativeCurrentInputDirection.DeepCopy(MoveVectorCache);
		if (!ScreenRelativeCurrentInputDirection.Normalize(9.99999993922529E-09))
		{
			IsInputCameraSpaceLocked = false;
		}
		else if (!IsInputCameraSpaceLocked || !(MathUtils.Instance.ClampedAcos(Vector.DotProduct(ScreenRelativeCurrentInputDirection, ScreenRelativeInputDirectionCache)) < 0.08730000257492065))
		{
			RefreshScreenRelativeInputRotation();
			ScreenRelativeInputDirectionCache.DeepCopy(ScreenRelativeCurrentInputDirection);
			IsInputCameraSpaceLocked = true;
		}
	}

	private void RefreshScreenRelativeInputRotation()
	{
		CameraController.Instance.GetCameraRotation(TempRotator);
		TempRotator.Quaternion(ScreenRelativeQuat);
		Vector gravityUpForActor = GravityUtils.Instance.GetGravityUpForActor(ActorComp);
		ScreenRelativeQuat.RotateVector(Vector.RightVectorProxy, screenRelativeVector);
		Vector.VectorPlaneProject(screenRelativeVector, gravityUpForActor, ScreenRelativeRight);
		if (ScreenRelativeRight.Normalize(9.99999993922529E-09))
		{
			Vector.CrossProduct(ScreenRelativeRight, gravityUpForActor, screenRelativeVector);
			MathUtils.Instance.LookRotationUpFirst(screenRelativeVector, gravityUpForActor, (object)ScreenRelativeQuat);
		}
		else
		{
			Log.Instance.Warn((ELogModule)28, (ELogAuthor)104, "屏幕空间下的相机右向量无法归一化，使用完整相机旋转", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void UpdateAutoMovingCheck(Vector moveDirection, float delta)
	{
		BattleUiFormationData? formationData = BattleUiModel.Instance.FormationData;
		if (formationData == null || !formationData.AutoMovingSettingEnable)
		{
			return;
		}
		bool autoMovingState = AutoMovingConfig.GetAutoMovingState();
		bool flag = AutoMovingConfig.IsStartEnter();
		bool flag2 = moveDirection.IsNearlyZero(9.999999747378752E-05);
		if (autoMovingState && !flag && !flag2)
		{
			InterruptAutoMoving("玩家输入");
			return;
		}
		if (autoMovingState)
		{
			if (CheckOtherPositionState(delta))
			{
				return;
			}
			CharacterUnifiedStateComponent? unifiedComp = UnifiedComp;
			if (unifiedComp == null || unifiedComp.PositionState != ECharPositionState.Ground)
			{
				InterruptAutoMoving("处于其他移动状态");
				return;
			}
		}
		if (flag2)
		{
			if (!autoMovingState)
			{
				AutoMovingConfig.ClearTimeAccumulation();
			}
			else if (flag)
			{
				AutoMovingConfig.ClearStartEnter();
			}
		}
		if (autoMovingState)
		{
			return;
		}
		if (!flag2)
		{
			CharacterUnifiedStateComponent? unifiedComp2 = UnifiedComp;
			if (unifiedComp2 != null && unifiedComp2.MoveState == ECharMoveState.Sprint)
			{
				AutoMovingConfig.AddTimeAccumulation(delta);
				goto IL_00e3;
			}
		}
		AutoMovingConfig.ClearTimeAccumulation();
		goto IL_00e3;
		IL_00e3:
		if (AutoMovingConfig.CheckTimeDuration())
		{
			AutoMovingConfig.SetAutoMovingState(value: true, start: true);
		}
	}

	private bool CheckOtherPositionState(float delta)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		bool flag = FormationAttributeController.Instance.GetValue(EFormationAttributeId.Strength) < 2200f;
		if (flag && FormationDataController.Instance.GlobalIsInFight)
		{
			InterruptAutoMoving("进战下体力值太低自动结束");
			return true;
		}
		bool result = false;
		CharacterUnifiedStateComponent? unifiedComp = UnifiedComp;
		if (unifiedComp != null && unifiedComp.PositionState == ECharPositionState.Air)
		{
			result = true;
			AutoMovingConfig.InAirTime += delta;
			if (AutoMovingConfig.InAirTime > AutoMovingConfig.AutoGlideTime)
			{
				InterruptAutoMoving("空中太久");
				CharacterMoveComponent? moveComp = MoveComp;
				Nullable val;
				if (moveComp == null)
				{
					val = null;
				}
				else
				{
					UCharacterMovementComponent? characterMovement = moveComp.CharacterMovement;
					val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
				}
				Nullable val2 = val;
				TEnumAsByte<EMovementMode> val3 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)3);
				if (val2.HasValue && val2.GetValueOrDefault() == val3)
				{
					CharacterUnifiedStateComponent? unifiedComp2 = UnifiedComp;
					if (unifiedComp2 != null && unifiedComp2.MoveState == ECharMoveState.Other)
					{
						MoveComp?.TrySetGlide();
					}
				}
			}
		}
		else
		{
			AutoMovingConfig.InAirTime = 0f;
		}
		CharacterUnifiedStateComponent? unifiedComp3 = UnifiedComp;
		if (unifiedComp3 == null || unifiedComp3.PositionState != ECharPositionState.Water)
		{
			CharacterUnifiedStateComponent? unifiedComp4 = UnifiedComp;
			if (unifiedComp4 == null || unifiedComp4.PositionState != ECharPositionState.Climb)
			{
				AutoMovingConfig.InDelayExitTime = 0f;
				goto IL_020f;
			}
		}
		result = true;
		AutoMovingConfig.InDelayExitTime += delta;
		if (AutoMovingConfig.InDelayExitTime > AutoMovingConfig.DelayExitTime)
		{
			InterruptAutoMoving("处于攀爬/游泳状态太久");
		}
		else if (flag)
		{
			CharacterUnifiedStateComponent? unifiedComp5 = UnifiedComp;
			if (unifiedComp5 == null || unifiedComp5.MoveState != ECharMoveState.FastClimb)
			{
				CharacterUnifiedStateComponent? unifiedComp6 = UnifiedComp;
				if (unifiedComp6 == null || unifiedComp6.MoveState != ECharMoveState.NormalClimb)
				{
					CharacterUnifiedStateComponent? unifiedComp7 = UnifiedComp;
					if (unifiedComp7 == null || unifiedComp7.MoveState != ECharMoveState.NormalSwim)
					{
						CharacterUnifiedStateComponent? unifiedComp8 = UnifiedComp;
						if (unifiedComp8 == null || unifiedComp8.MoveState != ECharMoveState.FastSwim)
						{
							goto IL_020f;
						}
					}
				}
			}
			InterruptAutoMoving("体力值太低自动结束");
		}
		goto IL_020f;
		IL_020f:
		return result;
	}

	public bool InterruptAutoMoving(string context, bool clear = true)
	{
		if (((EntityComponent)this).Entity == null)
		{
			return true;
		}
		if (AutoMovingConfig.GetAutoMovingState())
		{
			AutoMovingConfig.ResetAutoMovingState(context);
			return true;
		}
		if (clear)
		{
			AutoMovingConfig.ClearTimeAccumulation();
		}
		return false;
	}

	public void SetAutoMovingConfig(InputContinuously value)
	{
		AutoMovingConfig.DeepCopy(value);
	}

	public InputContinuously GetAutoMovingConfig()
	{
		return AutoMovingConfig;
	}

	private void CalculateMoveDirection(Vector outVector)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		FRotator cameraRotation = Global.CharacterCameraManager.GetCameraRotation();
		FVectorDouble val = cameraRotation.VectorDouble();
		TempVector.DeepCopy(ref val);
		Vector gravityDirect = MoveComp.GravityDirect;
		Vector.VectorPlaneProject(TempVector, gravityDirect, outVector);
	}

	private void CalculateMoveDirectionFromFightCamera(Vector outVector)
	{
		CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraRotation.Vector(TempVector);
		Vector gravityDirect = MoveComp.GravityDirect;
		Vector.VectorPlaneProject(TempVector, gravityDirect, outVector);
	}

	private void OnRoleDead()
	{
		InterruptAutoMoving("角色死亡");
	}

	private void OnSequenceNetworkStart(PlotInfo plotInfo)
	{
		if (plotInfo.PlotLevel == EPlotLevel.LevelA || plotInfo.PlotLevel == EPlotLevel.LevelB || plotInfo.PlotLevel == EPlotLevel.LevelC)
		{
			InterruptAutoMoving("进入剧情");
		}
	}

	private void AutoMovingSettingChanged(bool value)
	{
		if (!value)
		{
			AutoMovingConfig.ResetAutoMovingState("退出自动奔跑模式");
		}
	}

	private void OnViewShow(EUiViewName viewName, int viewId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiShowConfig = UiViewConfig.Instance.GetUiShowConfig(viewName);
		if (uiShowConfig.HasValue)
		{
			UiShow value = uiShowConfig.Value;
			if (!value.AllowAutoMoving)
			{
				InterruptAutoMoving("打开了UI" + viewName);
			}
		}
	}

	private void CameraModeChanged(ECustomCameraMode newMode, ECustomCameraMode? oldMode, string cameraName)
	{
		if (!(cameraName != "MainCamera") && (newMode == ECustomCameraMode.Sequence || newMode == ECustomCameraMode.Scene || newMode == ECustomCameraMode.Orbital || newMode == ECustomCameraMode.Free))
		{
			InterruptAutoMoving("CameraModeChange:" + newMode);
		}
	}

	private void UpdateAutoSprint(bool autoMoving, float delta)
	{
		if (!CheckAutoSprintTagImmediately())
		{
			if (AutoSprintConfigTime == 0f)
			{
				AutoSprintConfigTime = ConfigCommonParamById.GetIntConfig("AutoSprintTimerCondition").Value;
			}
			AutoSprintTime += delta;
			if (!autoMoving && AutoSprintTime < AutoSprintConfigTime)
			{
				return;
			}
			AutoSprintTime = 0f;
		}
		RoleGaitComponent component = ((EntityComponent)this).Entity.GetComponent<RoleGaitComponent>();
		if (component == null || !component.EnableRoleGaitState(ERoleGaitEnableType.Sprint))
		{
			return;
		}
		CharacterUnifiedStateComponent? unifiedComp = UnifiedComp;
		if (unifiedComp == null || unifiedComp.MoveState != ECharMoveState.Run)
		{
			if (!autoMoving)
			{
				return;
			}
			CharacterUnifiedStateComponent? unifiedComp2 = UnifiedComp;
			if (unifiedComp2 == null || unifiedComp2.MoveState != ECharMoveState.Walk)
			{
				return;
			}
		}
		UnifiedComp.SprintPress();
		RoleAudioController.Instance.OnPlayAccelerateAudio(((EntityComponent)this).Entity, ECharMoveState.Sprint, ECharPositionState.Ground);
	}

	public void EnableOverShoulderMode(OverShoulderModeConfig? config)
	{
		if (config != null && !IsOverShoulderMode)
		{
			IsOverShoulderMode = true;
			OverShoulderConfig = config;
			SetOverShoulderSprintMode(TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]) ?? false, force: true);
			AddChangeOverShoulderSprintModeListener();
		}
		else if (config == null && IsOverShoulderMode)
		{
			IsOverShoulderMode = false;
			OverShoulderConfig = null;
			SetOverShoulderSprintMode(enable: false, force: true);
			ChangeOverShoulderSprintMode?.EndTask();
			ChangeOverShoulderSprintMode = null;
		}
	}

	private void AddChangeOverShoulderSprintModeListener()
	{
		ChangeOverShoulderSprintMode = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持.长按"], (int tagId, bool tagExists) =>
		{
			if (tagExists)
			{
				SetOverShoulderSprintMode(enable: true);
			}
			else
			{
				SetOverShoulderSprintMode(enable: false);
			}
		});
	}

	public void TrySwitchOverShoulderSprintMode()
	{
		if (IsOverShoulderMode && (IsOverShoulderSprint || CanEnterOverShoulderSprintMode()))
		{
			SetOverShoulderSprintMode(!IsOverShoulderSprint);
		}
	}

	private bool CanEnterOverShoulderSprintMode()
	{
		if (OverShoulderConfig == null)
		{
			return false;
		}
		CharacterUnifiedStateComponent? stateComp = StateComp;
		if (stateComp == null || stateComp.PositionState != ECharPositionState.Ground)
		{
			return false;
		}
		if (SkillComponent?.CurrentSkill != null)
		{
			return false;
		}
		Vector moveDirectionCache = GetMoveDirectionCache();
		if (moveDirectionCache.IsNearlyZero(9.999999747378752E-05))
		{
			return false;
		}
		if (Math.Abs(moveDirectionCache.HeadingAngle() * 57.295780181884766) > (double)OverShoulderConfig.SprintExitDegAbs)
		{
			return false;
		}
		return true;
	}

	private void SetOverShoulderSprintMode(bool enable, bool force = false)
	{
		if (force || IsOverShoulderSprint != enable)
		{
			IsOverShoulderSprint = enable;
			if (enable)
			{
				StateComp?.SprintPress();
			}
			else
			{
				StateComp?.SprintRelease();
			}
		}
	}

	private void SetInputFacingFromCameraDirection(float delta)
	{
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		if (OverShoulderConfig != null)
		{
			StateComp?.SetDirectionState(ECharDirectionState.CameraDirection);
			Entity entity = ((EntityComponent)this).Entity;
			if (entity != null)
			{
				entity.GetComponent<BaseMoveComponent>()?.SetLockedRotation(@lock: true);
			}
			CalculateMoveDirectionFromFightCamera(TempVector2);
			Vector gravityUp = ActorComp.MoveComp.GravityUp;
			if (!TempVector2.Normalize(9.99999993922529E-09))
			{
				TempVector2.DeepCopy(LastCameraDir);
			}
			else if (Math.Abs(TempVector2.DotProduct(gravityUp)) > 0.9999)
			{
				TempVector2.DeepCopy(LastCameraDir);
			}
			if (!TempVector2.IsNearlyZero(9.999999747378752E-05) && !TempVector2.Equals(ActorComp.ActorForwardProxy, 9.999999747378752E-05))
			{
				LastCameraDir.DeepCopy(TempVector2);
				MathUtils.Instance.LookRotationForwardFirst(TempVector2, gravityUp, (object)TempRotator);
				ActorComp.ActorQuatProxy.Inverse(TempQuat);
				TempQuat.Multiply(TempRotator.Quaternion((Quat)null), TempQuat2);
				float num = Math.Abs(MathUtils.Instance.WrapAngle((float)Math.Acos(TempQuat2.W) * 2f * 57.29578f));
				OverShoulderModeConfig overShoulderConfig = OverShoulderConfig;
				float lerpDegAlpha = overShoulderConfig.GetLerpDegAlpha(MathUtils.Instance.Clamp(num / overShoulderConfig.LerpBeginDeg, 0f, 1f));
				float num2 = MathUtils.Instance.Lerp(overShoulderConfig.MinTurnSpeed, overShoulderConfig.MaxTurnSpeed, lerpDegAlpha) * delta * 0.001f;
				float num3 = MathUtils.Instance.Clamp(num2 / num, 0f, 1f);
				Quat.Slerp(ActorComp.ActorQuatProxy, TempRotator.Quaternion((Quat)null), num3, TempQuat);
				TempQuat.Rotator(TempRotator);
				TempRotator.Vector(TempVector2);
				ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TempVector2), clearGravityDirect: true);
				ActorComp.SetActorRotation(TempRotator.ToUeRotator(), "SetInputFacingFromCameraDirection", sweep: false);
			}
		}
	}

	private void UpdateCharacterInputDirectAndFacingOverShoulderMode(float delta)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		Vector zeroVectorProxy = Vector.ZeroVectorProxy;
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && ((EntityComponent)tagComp).Valid)
		{
			CharacterUnifiedStateComponent? stateComp = StateComp;
			if (stateComp != null && ((EntityComponent)stateComp).Valid)
			{
				bool flag = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为改变.保持输入"]);
				bool flag2 = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中.全身动作"]);
				zeroVectorProxy = GetWorldMoveDirectionCache();
				if (zeroVectorProxy.IsNearlyZero(9.999999747378752E-05) & flag)
				{
					zeroVectorProxy = ActorComp.InputDirectProxy;
					if (zeroVectorProxy.IsNearlyZero(9.999999747378752E-05))
					{
						zeroVectorProxy = ActorComp.ActorForwardProxy;
					}
				}
				if (flag2)
				{
					CommitMoveInput(zeroVectorProxy, clearGravityDirect: true);
					if (LockInputRotator())
					{
						ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorComp.ActorForwardProxy));
					}
					else
					{
						SetInputFacingFromCameraDirection(delta);
					}
					return;
				}
				bool flag3 = false;
				CharacterUnifiedStateComponent? unifiedComp = UnifiedComp;
				if (unifiedComp != null && unifiedComp.MoveState == ECharMoveState.Stand)
				{
					if (zeroVectorProxy.IsNearlyZero(9.999999747378752E-05))
					{
						StandInputDelayCountDown = 200f;
						flag3 = true;
					}
					else if (StandInputDelayCountDown > 0f)
					{
						StandInputDelayCountDown -= delta;
						flag3 = true;
					}
				}
				if (!flag3)
				{
					CommitMoveInput(zeroVectorProxy, InputDirectSpaceInternal == EInputDirectSpace.World, InputDirectSpaceInternal);
				}
				switch (StateComp.PositionState)
				{
				case ECharPositionState.Ground:
					SetInputFacingOnGroundFromCameraDirection(delta);
					break;
				case ECharPositionState.Water:
				case ECharPositionState.Floating:
					SetInputFacingFromCameraDirection(delta);
					break;
				case ECharPositionState.Air:
					if (StateComp.MoveState == ECharMoveState.WalkOnAir)
					{
						SetInputFacingOnGroundFromCameraDirection(delta);
					}
					break;
				}
				return;
			}
		}
		zeroVectorProxy = GetWorldMoveDirectionCache();
		CommitMoveInput(zeroVectorProxy, clearGravityDirect: true);
		SetInputFacingFromCameraDirection(delta);
	}

	private void SetInputFacingOnGroundFromCameraDirection(float delta)
	{
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]))
		{
			SetOverShoulderSprintMode(enable: false);
			SetInputFacingFromCameraDirection(delta);
			return;
		}
		if (!CanEnterOverShoulderSprintMode())
		{
			SetOverShoulderSprintMode(enable: false);
		}
		StateComp?.SetDirectionState(ECharDirectionState.FaceDirection);
		Entity entity = ((EntityComponent)this).Entity;
		if (entity != null)
		{
			entity.GetComponent<BaseMoveComponent>()?.SetLockedRotation(@lock: false);
		}
		SetInputFacingFromInputDirect();
	}

	public static void CreateStaticDefaultValue()
	{
		HoldPressMap = new Dictionary<CSharpScript.Game.Input.EInputAction, bool>();
	}

	public static void ResetStaticDefaultValue()
	{
		HoldPressMap = null;
	}

	public bool EnableQuadrupedControl(FQuadrupedControlConfig config)
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			CharacterMoveComponent? moveComp = MoveComp;
			if (moveComp != null && ((EntityComponent)moveComp).Valid)
			{
				CharacterUnifiedStateComponent? stateComp = StateComp;
				if (stateComp != null && ((EntityComponent)stateComp).Valid)
				{
					CharacterAnimationComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
					if (component == null || !((EntityComponent)component).Valid)
					{
						return false;
					}
					if (!QuadrupedControlLogic.IsValidConfig(config))
					{
						Log.Instance.Warn((ELogModule)31, (ELogAuthor)43, "[QuadrupedControl] 四足操控参数无效", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
						return false;
					}
					if (QuadrupedControl == null)
					{
						QuadrupedControl = new QuadrupedControlLogic(ActorComp, MoveComp, StateComp, config);
					}
					else
					{
						QuadrupedControl.Configure(config);
					}
					if (((EntityComponent)this).Active)
					{
						component.SetQuadrupedControl(QuadrupedControl);
					}
					return true;
				}
			}
		}
		return false;
	}

	public void DisableQuadrupedControl()
	{
		if (QuadrupedControl != null)
		{
			QuadrupedControl.ResetRuntimeState();
			QuadrupedControl = null;
			((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>()?.SetQuadrupedControl(null);
		}
	}

	private void CaptureQuadrupedInput(Vector direction, EInputDirectSpace space)
	{
		bool flag = TryGetManualWorldMoveDirection(ProcessedMoveInput);
		QuadrupedControl.CaptureInput(flag ? ProcessedMoveInput : direction, space);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterInputComponent characterInputComponent = (CharacterInputComponent)(object)componentTemplate;
		if (characterInputComponent.DisableReasonSet == null)
		{
			DisableReasonSet = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<EDisableInputReason>(DisableReasonSet), "DisableReasonSet"))
		{
			return false;
		}
		if (characterInputComponent.TempVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (characterInputComponent.TempVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector2), "TempVector2"))
		{
			return false;
		}
		if (characterInputComponent.TempRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempRotator), "TempRotator"))
		{
			return false;
		}
		if (characterInputComponent.TempQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempQuat), "TempQuat"))
		{
			return false;
		}
		if (characterInputComponent.TempQuat2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempQuat2), "TempQuat2"))
		{
			return false;
		}
		if (characterInputComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterInputComponent.AbilityComp == null)
		{
			AbilityComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AbilityComp), "AbilityComp"))
		{
			return false;
		}
		if (characterInputComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterInputComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (characterInputComponent.SkillComponent == null)
		{
			SkillComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComponent), "SkillComponent"))
		{
			return false;
		}
		if (characterInputComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterInputComponent.UnifiedComp == null)
		{
			UnifiedComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedComp), "UnifiedComp"))
		{
			return false;
		}
		if (characterInputComponent.CharacterInternal == null)
		{
			CharacterInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharacterInternal), "CharacterInternal"))
		{
			return false;
		}
		if (characterInputComponent.CharacterControllerInternal == null)
		{
			CharacterControllerInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharacterControllerInternal), "CharacterControllerInternal"))
		{
			return false;
		}
		if (characterInputComponent.InputLayer == null)
		{
			InputLayer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputLayer), "InputLayer"))
		{
			return false;
		}
		if (characterInputComponent.ExtraInputLayer == null)
		{
			ExtraInputLayer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ExtraInputLayer), "ExtraInputLayer"))
		{
			return false;
		}
		IsGameplayOverrideExtraInputLayer = characterInputComponent.IsGameplayOverrideExtraInputLayer;
		if (characterInputComponent.InputEvents != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputEvents), "InputEvents"))
		{
			return false;
		}
		if (characterInputComponent.InputObservers != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<ICharacterInputObserver>(InputObservers), "InputObservers"))
		{
			return false;
		}
		if (characterInputComponent.InputCaches != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputCaches), "InputCaches"))
		{
			return false;
		}
		if (characterInputComponent.AxisValues != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AxisValues), "AxisValues"))
		{
			return false;
		}
		if (characterInputComponent.InputGroup == null)
		{
			InputGroup = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputGroup), "InputGroup"))
		{
			return false;
		}
		IsPlayerAiInputActive = characterInputComponent.IsPlayerAiInputActive;
		if (characterInputComponent.PlayerAiInputLayer == null)
		{
			PlayerAiInputLayer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PlayerAiInputLayer), "PlayerAiInputLayer"))
		{
			return false;
		}
		IsPlayerAiExitPressed = characterInputComponent.IsPlayerAiExitPressed;
		PlayerAiExitPressedTime = characterInputComponent.PlayerAiExitPressedTime;
		if (characterInputComponent.MoveVectorCache != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveVectorCache), "MoveVectorCache"))
		{
			return false;
		}
		if (characterInputComponent.ProcessedMoveInput != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ProcessedMoveInput), "ProcessedMoveInput"))
		{
			return false;
		}
		if (characterInputComponent.InputAngleRanges == null)
		{
			InputAngleRanges = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputAngleRanges), "InputAngleRanges"))
		{
			return false;
		}
		MoveInputOuterRingEnableCount = characterInputComponent.MoveInputOuterRingEnableCount;
		if (characterInputComponent.MoveDirectionCache != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveDirectionCache), "MoveDirectionCache"))
		{
			return false;
		}
		if (characterInputComponent.WorldMoveDirectionCache != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WorldMoveDirectionCache), "WorldMoveDirectionCache"))
		{
			return false;
		}
		InputDirectSpaceInternal = characterInputComponent.InputDirectSpaceInternal;
		IsOnlyAllowFightInputInternal = characterInputComponent.IsOnlyAllowFightInputInternal;
		LastMovementInputTime = characterInputComponent.LastMovementInputTime;
		IsJumpPressingInternal = characterInputComponent.IsJumpPressingInternal;
		IsDropPressingInternal = characterInputComponent.IsDropPressingInternal;
		LastDropCommandFrame = characterInputComponent.LastDropCommandFrame;
		LastDropCommandIsPressing = characterInputComponent.LastDropCommandIsPressing;
		if (characterInputComponent.CommandTimeMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CommandTimeMap), "CommandTimeMap"))
		{
			return false;
		}
		DisableHandle = characterInputComponent.DisableHandle;
		AutomaticFlightMode = characterInputComponent.AutomaticFlightMode;
		if (characterInputComponent.AutomaticFlightDataAsset == null)
		{
			AutomaticFlightDataAsset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AutomaticFlightDataAsset), "AutomaticFlightDataAsset"))
		{
			return false;
		}
		AutomaticFlightModeTimeCache = characterInputComponent.AutomaticFlightModeTimeCache;
		CameraDrivenAutoFlightMode = characterInputComponent.CameraDrivenAutoFlightMode;
		if (characterInputComponent.CameraDrivenAutoFlightDataAsset == null)
		{
			CameraDrivenAutoFlightDataAsset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraDrivenAutoFlightDataAsset), "CameraDrivenAutoFlightDataAsset"))
		{
			return false;
		}
		IsInCameraDrivenAutoFlight = characterInputComponent.IsInCameraDrivenAutoFlight;
		IsStartCameraDrivenAutoFlightTick = characterInputComponent.IsStartCameraDrivenAutoFlightTick;
		CameraDrivenAutoFlightTime = characterInputComponent.CameraDrivenAutoFlightTime;
		MoveDirectionDistanceMin = characterInputComponent.MoveDirectionDistanceMin;
		MoveDirectionDistanceMax = characterInputComponent.MoveDirectionDistanceMax;
		MovementDirectionAngleThreshold = characterInputComponent.MovementDirectionAngleThreshold;
		StandInputDelayCountDown = characterInputComponent.StandInputDelayCountDown;
		NextFrameClear = characterInputComponent.NextFrameClear;
		if (characterInputComponent.NextFrameClearAxis != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<EInputAxis>(NextFrameClearAxis), "NextFrameClearAxis"))
		{
			return false;
		}
		LastShowMouseCursor = characterInputComponent.LastShowMouseCursor;
		if (characterInputComponent.TestInputEvent != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TestInputEvent), "TestInputEvent"))
		{
			return false;
		}
		if (characterInputComponent.CameraInputQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraInputQuat), "CameraInputQuat"))
		{
			return false;
		}
		if (characterInputComponent.PhotoMoveInput != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PhotoMoveInput), "PhotoMoveInput"))
		{
			return false;
		}
		if (characterInputComponent.CurrentMoveDirection != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentMoveDirection), "CurrentMoveDirection"))
		{
			return false;
		}
		if (characterInputComponent.TagEventJump == null)
		{
			TagEventJump = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventJump), "TagEventJump"))
		{
			return false;
		}
		if (characterInputComponent.TagEventClimb == null)
		{
			TagEventClimb = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventClimb), "TagEventClimb"))
		{
			return false;
		}
		if (characterInputComponent.TagEventAttack == null)
		{
			TagEventAttack = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventAttack), "TagEventAttack"))
		{
			return false;
		}
		if (characterInputComponent.TagEventDodge == null)
		{
			TagEventDodge = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventDodge), "TagEventDodge"))
		{
			return false;
		}
		if (characterInputComponent.TagEventSkill == null)
		{
			TagEventSkill = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventSkill), "TagEventSkill"))
		{
			return false;
		}
		if (characterInputComponent.TagEventVision1 == null)
		{
			TagEventVision1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventVision1), "TagEventVision1"))
		{
			return false;
		}
		if (characterInputComponent.TagEventUltimateSkill == null)
		{
			TagEventUltimateSkill = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventUltimateSkill), "TagEventUltimateSkill"))
		{
			return false;
		}
		if (characterInputComponent.TagEventVision2 == null)
		{
			TagEventVision2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventVision2), "TagEventVision2"))
		{
			return false;
		}
		if (characterInputComponent.TagEventChangeRoll1 == null)
		{
			TagEventChangeRoll1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventChangeRoll1), "TagEventChangeRoll1"))
		{
			return false;
		}
		if (characterInputComponent.TagEventChangeRoll2 == null)
		{
			TagEventChangeRoll2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventChangeRoll2), "TagEventChangeRoll2"))
		{
			return false;
		}
		if (characterInputComponent.TagEventChangeRoll3 == null)
		{
			TagEventChangeRoll3 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventChangeRoll3), "TagEventChangeRoll3"))
		{
			return false;
		}
		if (characterInputComponent.TagEventLock == null)
		{
			TagEventLock = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventLock), "TagEventLock"))
		{
			return false;
		}
		if (characterInputComponent.TagEventAim == null)
		{
			TagEventAim = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventAim), "TagEventAim"))
		{
			return false;
		}
		if (characterInputComponent.TagEventMove == null)
		{
			TagEventMove = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagEventMove), "TagEventMove"))
		{
			return false;
		}
		IsMoveAxisToButtonEnabled = characterInputComponent.IsMoveAxisToButtonEnabled;
		if (characterInputComponent.MoveAxisToButtonLogic == null)
		{
			MoveAxisToButtonLogic = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveAxisToButtonLogic), "MoveAxisToButtonLogic"))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)characterInputComponent.CurrentMoveAxisToButtonConfig == (UnrealScriptStructProxy)null)
		{
			CurrentMoveAxisToButtonConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentMoveAxisToButtonConfig), "CurrentMoveAxisToButtonConfig"))
		{
			return false;
		}
		if (characterInputComponent.MoveAxisToButtonActiveCondition == null)
		{
			MoveAxisToButtonActiveCondition = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveAxisToButtonActiveCondition), "MoveAxisToButtonActiveCondition"))
		{
			return false;
		}
		InCameraFollowInput = characterInputComponent.InCameraFollowInput;
		if (characterInputComponent.CameraFollowInputTagTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraFollowInputTagTasks), "CameraFollowInputTagTasks"))
		{
			return false;
		}
		if (characterInputComponent.TagToDaPathMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagToDaPathMap), "TagToDaPathMap"))
		{
			return false;
		}
		CameraFollowInputLockRunState = characterInputComponent.CameraFollowInputLockRunState;
		CameraFollowInputInSprintState = characterInputComponent.CameraFollowInputInSprintState;
		if (characterInputComponent.CameraFollowInputConfig == null)
		{
			CameraFollowInputConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraFollowInputConfig), "CameraFollowInputConfig"))
		{
			return false;
		}
		UseActorRelativeMoveInput = characterInputComponent.UseActorRelativeMoveInput;
		InvertMoveForward = characterInputComponent.InvertMoveForward;
		InvertMoveRight = characterInputComponent.InvertMoveRight;
		UseScreenRelativeMoveInput = characterInputComponent.UseScreenRelativeMoveInput;
		if (characterInputComponent.screenRelativeVector == null)
		{
			screenRelativeVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)screenRelativeVector), "screenRelativeVector"))
		{
			return false;
		}
		if (characterInputComponent.ScreenRelativeRight == null)
		{
			ScreenRelativeRight = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ScreenRelativeRight), "ScreenRelativeRight"))
		{
			return false;
		}
		if (characterInputComponent.ScreenRelativeQuat == null)
		{
			ScreenRelativeQuat = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ScreenRelativeQuat), "ScreenRelativeQuat"))
		{
			return false;
		}
		if (characterInputComponent.ScreenRelativeInputDirectionCache != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ScreenRelativeInputDirectionCache), "ScreenRelativeInputDirectionCache"))
		{
			return false;
		}
		if (characterInputComponent.ScreenRelativeCurrentInputDirection != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ScreenRelativeCurrentInputDirection), "ScreenRelativeCurrentInputDirection"))
		{
			return false;
		}
		IsInputCameraSpaceLocked = characterInputComponent.IsInputCameraSpaceLocked;
		if (characterInputComponent.AutoMovingConfigInternal == null)
		{
			AutoMovingConfigInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AutoMovingConfigInternal), "AutoMovingConfigInternal"))
		{
			return false;
		}
		AutoSprintTime = characterInputComponent.AutoSprintTime;
		AutoSprintConfigTime = characterInputComponent.AutoSprintConfigTime;
		IsOverShoulderMode = characterInputComponent.IsOverShoulderMode;
		IsOverShoulderSprint = characterInputComponent.IsOverShoulderSprint;
		if (characterInputComponent.ChangeOverShoulderSprintMode == null)
		{
			ChangeOverShoulderSprintMode = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChangeOverShoulderSprintMode), "ChangeOverShoulderSprintMode"))
		{
			return false;
		}
		if (characterInputComponent.OverShoulderConfig == null)
		{
			OverShoulderConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OverShoulderConfig), "OverShoulderConfig"))
		{
			return false;
		}
		if (characterInputComponent.LastCameraDir == null)
		{
			LastCameraDir = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastCameraDir), "LastCameraDir"))
		{
			return false;
		}
		if (characterInputComponent.QuadrupedControl == null)
		{
			QuadrupedControl = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)QuadrupedControl), "QuadrupedControl"))
		{
			return false;
		}
		return true;
	}
}
