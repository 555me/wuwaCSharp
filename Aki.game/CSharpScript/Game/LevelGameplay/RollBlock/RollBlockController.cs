using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Gameplay.RollBlock;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Gamepad;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.NewWorld.SceneItem.Jigsaw;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.RollBlock;

public class RollBlockController : ControllerBase
{
	private const string COMMON_FORCE_FEEDBACK_PATH = "/Game/Aki/Character/Role/Common/Data/GamePadShake/CommonShake/FF_Common_Lv1.FF_Common_Lv1";

	private readonly Dictionary<int, RollBlockGameplayInfo> OpenedGameplayInfo = new Dictionary<int, RollBlockGameplayInfo>();

	private readonly Dictionary<int, WaitEntityTask> WaitEntityTask = new Dictionary<int, WaitEntityTask>();

	private readonly Dictionary<int, Dictionary<Entity, Action>> NotLoadCompletedEntity = new Dictionary<int, Dictionary<Entity, Action>>();

	private bool IsMainController;

	private int? CurrentIncId;

	private int? OnlineCurrentIncId;

	private bool IsReseting;

	public BP_RollBlockGameplaySetting_C? GameplaySetting;

	private string? CurrentKey;

	private readonly HashSet<string> PressedKey = new HashSet<string>();

	private bool IsRequesting;

	private int MistakeInputCount;

	private int TotalInputCount;

	private readonly Dictionary<int, List<Action<float>>> PendingTickFunctions = new Dictionary<int, List<Action<float>>>();

	private bool IsOpeningGuide;

	private UKuroForceFeedbackEffect? CommonForceFeedback;

	private Nullable InputDir;

	private Vector2D CurBirthEffectAreaWidth = Vector2D.Create();

	private Vector2D CurBirthEffectAreaHeight = Vector2D.Create();

	private readonly HashSet<RbBaseComponent> NeedShowEntities = new HashSet<RbBaseComponent>();

	private TimerHandle? SliceBirthEffectTimerHandle;

	private int SliceBirthEffectIncId;

	private static RollBlockController? _Instance;

	public static RollBlockController Instance => _Instance;

	protected override bool OnInit()
	{
		Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[RollBlockController] 初始化", default(ReadOnlySpan<(string, object)>));
		ResourceSystem.Instance.LoadAsync<BP_RollBlockGameplaySetting_C>("/Game/Aki/Data/Gameplay/RollBlock/DA_RollBlockSetting.DA_RollBlockSetting", (Action<BP_RollBlockGameplaySetting_C, string>)((BP_RollBlockGameplaySetting_C? result, string _) =>
		{
			if (result == null)
			{
				Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[RollBlockController] 配置加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)"/Game/Aki/Data/Gameplay/RollBlock/DA_RollBlockSetting.DA_RollBlockSetting")));
			}
			else
			{
				GameplaySetting = result;
			}
		}), 100, "js_undefined");
		ResourceSystem.Instance.LoadAsync<UKuroForceFeedbackEffect>("/Game/Aki/Character/Role/Common/Data/GamePadShake/CommonShake/FF_Common_Lv1.FF_Common_Lv1", (Action<UKuroForceFeedbackEffect, string>)((UKuroForceFeedbackEffect? result, string _) =>
		{
			if (result == null)
			{
				Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[RollBlockController] 通用震动配置加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)"/Game/Aki/Character/Role/Common/Data/GamePadShake/CommonShake/FF_Common_Lv1.FF_Common_Lv1")));
			}
			else
			{
				CommonForceFeedback = result;
			}
		}), 100, "js_undefined");
		return true;
	}

	public void EnterRollBlockGameplay(RollBlockOpenGamePlayNotify notify, bool isReset = false)
	{
		if (GameplaySetting == null)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[EnterRollBlockGameplay] GameplaySetting未加载完成", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RollBlockGamePlayPbInfo info = notify.Info;
		int? num = ((info != null) ? new int?(info.IncId) : ((int?)null));
		if (!num.HasValue)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[EnterRollBlockGameplay] IncId未定义", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (OpenedGameplayInfo.ContainsKey(num.Value))
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[EnterRollBlockGameplay] IncId重复", new ReadOnlySpan<(string, object)>(("IncId", (object)num)));
			return;
		}
		if (notify.Info == null)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[EnterRollBlockGameplay] Info未定义", new ReadOnlySpan<(string, object)>(("IncId", (object)num)));
			return;
		}
		RollBlockGameplayInfo rollBlockGameplayInfo = new RollBlockGameplayInfo(notify.Info);
		if (IsMainController && rollBlockGameplayInfo.IsMainController)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("IncId", num);
			buffer[1] = ("GroupId", rollBlockGameplayInfo.GroupId);
			buffer[2] = ("Difficulty", rollBlockGameplayInfo.Difficulty);
			instance.Error((ELogModule)304, (ELogAuthor)32, "[EnterRollBlockGameplay] IsMainController重复", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (rollBlockGameplayInfo.Forward == null || rollBlockGameplayInfo.Right == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("IncId", num);
			buffer2[1] = ("Forward", rollBlockGameplayInfo.Forward);
			buffer2[2] = ("Right", rollBlockGameplayInfo.Right);
			instance2.Error((ELogModule)304, (ELogAuthor)32, "[EnterRollBlockGameplay] Forward或Right未定义", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		IsMainController = rollBlockGameplayInfo.IsMainController;
		if (IsMainController)
		{
			CurrentIncId = num;
			if (!isReset)
			{
				TotalInputCount = 0;
			}
			MistakeInputCount = 0;
			IsOpeningGuide = false;
			EventSystem.Instance.Add(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnGuideGroupOpening));
			EventSystem.Instance.Emit(EEventName.OnRollBlockDifficultyChanged, rollBlockGameplayInfo.Difficulty);
		}
		else
		{
			if (!EventSystem.Instance.Has(EEventName.OnLeaveOnlineWorld, ExitOnOnlineModeChange))
			{
				EventSystem.Instance.Add(EEventName.OnLeaveOnlineWorld, (Action)ExitOnOnlineModeChange);
			}
			OnlineCurrentIncId = num;
		}
		if (OpenedGameplayInfo.Count == 0)
		{
			EventSystem.Instance.Add(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnEntityCreated));
		}
		OpenedGameplayInfo[num.Value] = rollBlockGameplayInfo;
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer3 = default;
		buffer3[0] = ("IncId", num);
		buffer3[1] = ("GroupId", rollBlockGameplayInfo.GroupId);
		buffer3[2] = ("Difficulty", rollBlockGameplayInfo.Difficulty);
		buffer3[3] = ("IsMainController", rollBlockGameplayInfo.IsMainController);
		buffer3[4] = ("EntityIds", rollBlockGameplayInfo.EntityIds);
		buffer3[5] = ("InitVisibleEntityIds", rollBlockGameplayInfo.InitVisibleEntityIds);
		instance3.Info((ELogModule)304, (ELogAuthor)32, "[EnterRollBlockGameplay] EnterRollBlockGameplay成功", (ReadOnlySpan<(string, object)>)buffer3);
		int playerId = CreatureModel.Instance.GetPlayerId();
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		BaseTagComponent baseTagComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<BaseTagComponent>() : null);
		if (rollBlockGameplayInfo.CameraTag != 0)
		{
			baseTagComponent?.AddTag(rollBlockGameplayInfo.CameraTag.Value);
		}
		rollBlockGameplayInfo.InitState = ERollBlockInitState.Enter;
		HandleGroupEntitiesCreate(num.Value);
		if (!IsReseting && rollBlockGameplayInfo.IsMainController)
		{
			UiManager.Instance.OpenView(EUiViewName.RollBlockView);
			baseTagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["系统.功能.休闲待机.禁用休闲待机"]);
		}
		PressedKey.Clear();
		CurrentKey = null;
	}

	public void ExitRollBlockGameplay(int incId, bool isReset = false)
	{
		if (!OpenedGameplayInfo.TryGetValue(incId, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[ExitRollBlockGameplay] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
			return;
		}
		OpenedGameplayInfo.Remove(incId);
		PendingTickFunctions.Remove(incId);
		if (value.IsMainController)
		{
			IsMainController = false;
			CurrentIncId = null;
		}
		else
		{
			if (EventSystem.Instance.Has(EEventName.OnLeaveOnlineWorld, ExitOnOnlineModeChange))
			{
				EventSystem.Instance.Remove(EEventName.OnLeaveOnlineWorld, (Action)ExitOnOnlineModeChange);
			}
			OnlineCurrentIncId = null;
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		BaseTagComponent baseTagComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<BaseTagComponent>() : null);
		if (value.CameraTag != 0)
		{
			baseTagComponent?.RemoveTag(value.CameraTag.Value);
		}
		if (!isReset && value.IsMainController)
		{
			UiManager.Instance.CloseView(EUiViewName.RollBlockView);
			baseTagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["系统.功能.休闲待机.禁用休闲待机"]);
		}
		if (EventSystem.Instance.Has(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnGuideGroupFinished)))
		{
			EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnGuideGroupFinished));
		}
		if (EventSystem.Instance.Has(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnGuideGroupOpening)))
		{
			EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnGuideGroupOpening));
		}
		if (EventSystem.Instance.Has(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnEntityCreated)))
		{
			EventSystem.Instance.Remove(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnEntityCreated));
		}
		if (!NotLoadCompletedEntity.TryGetValue(incId, out Dictionary<Entity, Action> value2))
		{
			return;
		}
		foreach (KeyValuePair<Entity, Action> item in value2)
		{
			EventSystem.Instance.RemoveWithTarget(item.Key, EEventName.OnSceneInteractionLoadCompleted, item.Value);
		}
		NotLoadCompletedEntity.Remove(incId);
	}

	public void UpdateRollBlockGameplayInfo(RollBlockGamePlayPbInfo newInfo)
	{
		int incId = newInfo.IncId;
		if (!OpenedGameplayInfo.TryGetValue(incId, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[UpdateCurRollBlockGameplayInfo] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
			return;
		}
		RollBlockGameplayInfo rollBlockGameplayInfo = new RollBlockGameplayInfo(newInfo);
		IsMainController = rollBlockGameplayInfo.IsMainController;
		if (IsMainController)
		{
			CurrentIncId = incId;
		}
		rollBlockGameplayInfo.MultiBlock = value.MultiBlock;
		OpenedGameplayInfo[incId] = rollBlockGameplayInfo;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("IncId", incId);
		buffer[1] = ("Info", newInfo);
		instance.Info((ELogModule)304, (ELogAuthor)32, "[UpdateCurRollBlockGameplayInfo] 更新玩法信息", (ReadOnlySpan<(string, object)>)buffer);
		foreach (long entityId in rollBlockGameplayInfo.EntityIds)
		{
			WorldEntity worldEntity = CreatureModel.Instance.GetEntity(entityId)?.Entity;
			if (worldEntity == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("IncId", incId);
				buffer2[1] = ("EntityId", entityId);
				instance2.Error((ELogModule)304, (ELogAuthor)32, "[UpdateCurRollBlockGameplayInfo] Entity不存在", (ReadOnlySpan<(string, object)>)buffer2);
				continue;
			}
			if (((Entity)worldEntity).GetComponent<BaseTagComponent>() == null)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("IncId", incId);
				buffer3[1] = ("EntityId", entityId);
				instance3.Error((ELogModule)304, (ELogAuthor)32, "[UpdateCurRollBlockGameplayInfo] BaseTagComponent不存在", (ReadOnlySpan<(string, object)>)buffer3);
				continue;
			}
			RbBaseComponent component = ((Entity)worldEntity).GetComponent<RbBaseComponent>();
			if (component == null)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("IncId", incId);
				buffer4[1] = ("EntityId", entityId);
				instance4.Error((ELogModule)304, (ELogAuthor)32, "[UpdateCurRollBlockGameplayInfo] rbBaseComponent不存在", (ReadOnlySpan<(string, object)>)buffer4);
			}
			else
			{
				component.RegisterToGameplay(incId);
			}
		}
		foreach (long initVisibleEntityId in rollBlockGameplayInfo.InitVisibleEntityIds)
		{
			WorldEntity worldEntity2 = CreatureModel.Instance.GetEntity(initVisibleEntityId)?.Entity;
			if (worldEntity2 == null)
			{
				Log instance5 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
				buffer5[0] = ("IncId", incId);
				buffer5[1] = ("EntityId", initVisibleEntityId);
				instance5.Error((ELogModule)304, (ELogAuthor)32, "[UpdateCurRollBlockGameplayInfo] Entity不存在", (ReadOnlySpan<(string, object)>)buffer5);
				continue;
			}
			if (((Entity)worldEntity2).GetComponent<BaseTagComponent>() == null)
			{
				Log instance6 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer6 = default;
				buffer6[0] = ("IncId", incId);
				buffer6[1] = ("EntityId", initVisibleEntityId);
				instance6.Error((ELogModule)304, (ELogAuthor)32, "[UpdateCurRollBlockGameplayInfo] BaseTagComponent不存在", (ReadOnlySpan<(string, object)>)buffer6);
				continue;
			}
			RbBaseComponent component2 = ((Entity)worldEntity2).GetComponent<RbBaseComponent>();
			if (component2 == null)
			{
				Log instance7 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer7 = default;
				buffer7[0] = ("IncId", incId);
				buffer7[1] = ("EntityId", initVisibleEntityId);
				instance7.Error((ELogModule)304, (ELogAuthor)32, "[UpdateCurRollBlockGameplayInfo] rbBaseComponent不存在", (ReadOnlySpan<(string, object)>)buffer7);
			}
			else
			{
				component2.RegisterToGameplay(incId);
			}
		}
	}

	public void OnClickMoveInput(string name, InputDistributeDefine.EActionType actionType)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if (IsReseting)
		{
			return;
		}
		if (!OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo value))
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[OnClickMoveInput] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentIncId)));
			return;
		}
		bool flag = false;
		foreach (RbBaseComponent rollBlockEntity in value.RollBlockEntities)
		{
			if (((EntityComponent)rollBlockEntity).Valid && rollBlockEntity.IsMainController)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)94, "[OnClickMoveInput] 没有主控制方块，拦截输入", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentIncId)));
			return;
		}
		ProcessMoveInput(name, actionType);
		if ((name == CurrentKey && actionType == InputDistributeDefine.EActionType.Press) || (CurrentKey != null && value != null && value.AvailableInputs.Contains(RollBlockDefind.Input2RbGridDirection[CurrentKey]) && actionType == InputDistributeDefine.EActionType.Release))
		{
			OnClickMove();
		}
	}

	private void ProcessMoveInput(string name, InputDistributeDefine.EActionType actionType)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (actionType == InputDistributeDefine.EActionType.Press)
		{
			if (CurrentKey == null)
			{
				CurrentKey = name;
			}
			PressedKey.Add(name);
		}
		else
		{
			PressedKey.Remove(name);
			if (CurrentKey == name)
			{
				string currentKey = null;
				using (HashSet<string>.Enumerator enumerator = PressedKey.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						currentKey = enumerator.Current;
					}
				}
				CurrentKey = currentKey;
			}
		}
		if (CurrentKey != null)
		{
			InputDir = RollBlockDefind.Input2RbGridDirection[CurrentKey];
		}
		else
		{
			InputDir = null;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("Name", name);
		buffer[1] = ("ActionType", actionType);
		buffer[2] = ("CurrentKey", CurrentKey);
		buffer[3] = ("InputDir", InputDir);
		buffer[4] = ("PressedKey", PressedKey);
		instance.Info((ELogModule)304, (ELogAuthor)32, "[Input] InputDir", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void OnClickTip()
	{
		if (IsReseting || IsRequesting)
		{
			return;
		}
		if (!OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[OnClickTip] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentIncId)));
			return;
		}
		if (value.HasTipActorNum > 0)
		{
			Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickTip] 已经有虚影方块", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickTip]", default(ReadOnlySpan<(string, object)>));
		RollBlockToggleHintRequest val = RollBlockToggleHintRequest.Create();
		val.IncId = CurrentIncId.Value;
		val.IsOpen = true;
		Net.Instance.Call((ERequestMessageId)15560, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Invalid comparison between Unknown and I4
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			RollBlockToggleHintResponse val2 = (RollBlockToggleHintResponse)msg;
			IsRequesting = false;
			if (val2 != null)
			{
				ErrorCode code = val2.Code;
				if ((int)code != 0 && (int)code != 2200235)
				{
					Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[OnClickTip] RollBlockToggleHintRequest失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)val2.Code)));
				}
				Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickTip] RollBlockToggleHintRequest成功", default(ReadOnlySpan<(string, object)>));
			}
		}), 0);
		IsRequesting = true;
	}

	public void OnClickReset(bool needDelay = false, bool resetByRollBlockDestroy = false)
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected Obj, but got Unknown
		if ((IsReseting || IsRequesting) && !resetByRollBlockDestroy)
		{
			return;
		}
		if (!OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo value))
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[OnClickMoveInput] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentIncId)));
			return;
		}
		bool flag = false;
		foreach (RbBaseComponent rollBlockEntity in value.RollBlockEntities)
		{
			if (((EntityComponent)rollBlockEntity).Valid && rollBlockEntity.IsMainController)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)94, "[OnClickReset] 没有主控制方块，拦截重置", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentIncId)));
			return;
		}
		IsReseting = true;
		EventSystem.Instance.Emit(EEventName.OnRollBlockReseting, ERollBlockResetPhase.Start);
		if (needDelay)
		{
			TimerSystem.Instance.Delay((TTimerAction)ExecuteResetInternal, (float)GameplaySetting.BlockDestroyDelayResetTime, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			ExecuteResetInternal(0f);
		}
	}

	private void ExecuteResetInternal(float _)
	{
		Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickReset] 重置操作开始", default(ReadOnlySpan<(string, object)>));
		RollBlockResetGamePlayRequest val = RollBlockResetGamePlayRequest.Create();
		val.IncId = CurrentIncId.Value;
		Net.Instance.Call((ERequestMessageId)22610, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? val3) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			RollBlockResetGamePlayResponse val2 = (RollBlockResetGamePlayResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.Code != 0)
				{
					Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[OnClickReset] RollBlockResetGamePlayRequest失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)val2.Code)));
					IsReseting = false;
					EventSystem.Instance.Emit(EEventName.OnRollBlockReseting, ERollBlockResetPhase.Failure);
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.OnRollBlockReseting, ERollBlockResetPhase.Succeed);
					Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickReset] RollBlockResetGamePlayRequest成功", default(ReadOnlySpan<(string, object)>));
				}
			}
		}), 0);
	}

	public void OnClickEsc()
	{
		if (IsReseting || IsRequesting)
		{
			return;
		}
		if (!OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo value))
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[OnClickMoveInput] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentIncId)));
			return;
		}
		bool flag = false;
		foreach (RbBaseComponent rollBlockEntity in value.RollBlockEntities)
		{
			if (((EntityComponent)rollBlockEntity).Valid && rollBlockEntity.IsMainController)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)94, "[OnClickEsc] 没有主控制方块，拦截退出", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentIncId)));
			return;
		}
		Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickEsc]", default(ReadOnlySpan<(string, object)>));
		RollBlockExitGamePlayRequest val = RollBlockExitGamePlayRequest.Create();
		val.IncId = CurrentIncId.Value;
		Net.Instance.Call((ERequestMessageId)28361, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			RollBlockExitGamePlayResponse val2 = (RollBlockExitGamePlayResponse)msg;
			IsRequesting = false;
			if (val2 != null)
			{
				if ((int)val2.Code != 0)
				{
					Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[OnClickEsc] RollBlockExitGamePlayRequest失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)val2.Code)));
				}
				else
				{
					Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickEsc] RollBlockExitGamePlayRequest成功", default(ReadOnlySpan<(string, object)>));
				}
			}
		}), 0);
		IsRequesting = true;
	}

	public void OnClickSwitch()
	{
		if (IsReseting || IsRequesting)
		{
			return;
		}
		Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickSwitch]", default(ReadOnlySpan<(string, object)>));
		bool flag = OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo value) && value.MultiBlock;
		if (!flag)
		{
			Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickSwitch] 单方块玩法不支持切换控制方块", new ReadOnlySpan<(string, object)>(("MultiBlock", (object)flag)));
			return;
		}
		RollBlockSwitchControlBlockRequest val = RollBlockSwitchControlBlockRequest.Create();
		val.IncId = CurrentIncId.Value;
		Net.Instance.Call((ERequestMessageId)17791, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			RollBlockSwitchControlBlockResponse val2 = (RollBlockSwitchControlBlockResponse)msg;
			IsRequesting = false;
			if (val2 != null)
			{
				if ((int)val2.Code != 0)
				{
					Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[OnClickSwitch] RollBlockSwitchControlBlockRequest失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)val2.Code)));
				}
				else
				{
					Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickSwitch] RollBlockSwitchControlBlockRequest成功", default(ReadOnlySpan<(string, object)>));
					long preMainControlBlockEntityId = val2.PreMainControlBlockEntityId;
					EntityHandle? entity = CreatureModel.Instance.GetEntity(preMainControlBlockEntityId);
					object obj;
					if (entity == null)
					{
						obj = null;
					}
					else
					{
						WorldEntity? entity2 = entity.Entity;
						obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<RbBaseComponent>() : null);
					}
					RbBaseComponent rbBaseComponent = (RbBaseComponent)obj;
					if (rbBaseComponent != null)
					{
						rbBaseComponent.IsMainController = false;
					}
					long curMainControlBlockEntityId = val2.CurMainControlBlockEntityId;
					EntityHandle? entity3 = CreatureModel.Instance.GetEntity(curMainControlBlockEntityId);
					object obj2;
					if (entity3 == null)
					{
						obj2 = null;
					}
					else
					{
						WorldEntity? entity4 = entity3.Entity;
						obj2 = ((entity4 != null) ? ((Entity)entity4).GetComponent<RbBaseComponent>() : null);
					}
					RbBaseComponent rbBaseComponent2 = (RbBaseComponent)obj2;
					if (rbBaseComponent2 != null)
					{
						rbBaseComponent2.IsMainController = true;
					}
				}
			}
		}), 0);
		IsRequesting = true;
	}

	public void OnNotifyGameplayReset(RollBlockResetGamePlayNotify notify)
	{
		int incId = notify.Info.IncId;
		if (OpenedGameplayInfo.ContainsKey(incId))
		{
			ExitRollBlockGameplay(incId, isReset: true);
		}
		RollBlockOpenGamePlayNotify val = RollBlockOpenGamePlayNotify.Create();
		val.Info = notify.Info;
		EnterRollBlockGameplay(val, isReset: true);
		IsReseting = false;
		Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickReset] 重置操作完成", new ReadOnlySpan<(string, object)>(("IncId", (object)notify.Info.IncId)));
	}

	public void OnNotifyAvailableInputsChange(RollBlockUpdateAvailableInputsNotify notify)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (!OpenedGameplayInfo.TryGetValue(notify.IncId, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[OnNotifyAvailableInputsChange] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)notify.IncId)));
			return;
		}
		value.AvailableInputs = new List<RbGridDirection>();
		foreach (RbInput availableInput in notify.AvailableInputs)
		{
			RbRollInput roll = availableInput.Roll;
			if (roll != null)
			{
				_ = roll.Direction;
				if (true)
				{
					value.AvailableInputs.Add(availableInput.Roll.Direction);
					Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnNotifyAvailableInputsChange] 可用输入", new ReadOnlySpan<(string, object)>(("Direction", (object)availableInput.Roll.Direction)));
				}
			}
		}
	}

	private void OnClickMove()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		if (IsRequesting)
		{
			return;
		}
		if (!InputDir.HasValue)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[OnClickMove] InputDir未定义", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (IsBlockMoving())
		{
			Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickMove] 方块正在移动，忽略此次输入", new ReadOnlySpan<(string, object)>(("InputDir", (object)InputDir)));
			return;
		}
		if (!OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo value) || !value.AvailableInputs.Contains(InputDir.Value))
		{
			Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickMove] 当前方向不可用，忽略此次输入", new ReadOnlySpan<(string, object)>(("InputDir", (object)InputDir)));
			MistakeInputCount++;
			if (CommonForceFeedback != null && Info.Instance.IsInGamepad())
			{
				ControlScreenModel instance = ControlScreenModel.Instance;
				if (instance == null || !instance.IsTouching)
				{
					GamepadController.Instance.PlayKuroForceFeedback(CommonForceFeedback, FNameUtil.GetDynamicFName("RollBlock"), bLooping: false, bIgnoreTimeDilation: false, bPlayWhilePaused: false, "RollBlockController");
				}
			}
			RollBlockGameplayInfo value2;
			foreach (RbBaseComponent item in OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out value2) ? value2.RollBlockEntities : new List<RbBaseComponent>())
			{
				if (item.IsMainController)
				{
					BaseTagComponent component = ((EntityComponent)item).Entity.GetComponent<BaseTagComponent>();
					component?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.滚方块.错误输入"]);
					component?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.滚方块.错误输入"]);
					break;
				}
			}
			if (MistakeInputCount >= GameplaySetting.ShowMistakeTipsCount)
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(GameplaySetting.RollBlockErrorTipKey, (string)null);
				GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FloatLinePrompt, null, null, new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
			}
			return;
		}
		Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickMove] OnClickMove", new ReadOnlySpan<(string, object)>(("InputDir", (object)InputDir)));
		RollBlockInputRequest val = RollBlockInputRequest.Create();
		val.IncId = CurrentIncId.Value;
		RbRollInput input = RbRollInput.Create();
		input.Direction = InputDir.Value;
		RbInput val2 = RbInput.Create();
		val2.Roll = input;
		val.Input = val2;
		Net.Instance.Call((ERequestMessageId)19364, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			RollBlockInputResponse val3 = (RollBlockInputResponse)msg;
			IsRequesting = false;
			if (val3 != null)
			{
				if ((int)val3.Code != 0)
				{
					Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[OnClickMove] RollBlockInputRequest失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)val3.Code)));
					if (RollBlockDefind.RbGridDirection2Input.TryGetValue(input.Direction, out string value3) && value3 == CurrentKey)
					{
						ProcessMoveInput(value3, InputDistributeDefine.EActionType.Release);
					}
				}
				Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnClickMove] RollBlockInputRequest成功", default(ReadOnlySpan<(string, object)>));
				MistakeInputCount = 0;
				TotalInputCount++;
				if (OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo value4) && TotalInputCount > value4.ShowTipsInputCount && !value4.ShowedTips)
				{
					EventSystem.Instance.Emit(EEventName.ShowRollBlockTips);
					value4.ShowedTips = true;
				}
			}
		}), 0);
		IsRequesting = true;
	}

	private bool IsBlockMoving()
	{
		if (!OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[IsBlockMoving] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentIncId)));
			return false;
		}
		foreach (RbBaseComponent rollBlockEntity in value.RollBlockEntities)
		{
			if (rollBlockEntity.IsMainController)
			{
				return rollBlockEntity.IsMoving();
			}
		}
		return false;
	}

	public void OnRollBlockStateChange(RbBlockStateChangeNotify notify)
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		int incId = notify.IncId;
		long entityId = notify.EntityId;
		WorldEntity worldEntity = CreatureModel.Instance.GetEntity(entityId)?.Entity;
		if (worldEntity == null)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[StartRollBlockMovement] Entity不存在", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
			return;
		}
		RbBlockComponent component = ((Entity)worldEntity).GetComponent<RbBlockComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[StartRollBlockMovement] RollBlockItemComponent不存在", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
			return;
		}
		if (!(((Entity)worldEntity).GetComponent<CreatureDataComponent>()?.GetCreatureDataId()).HasValue)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[StartRollBlockMovement] CreatureDataId不存在", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
			return;
		}
		if (!OpenedGameplayInfo.TryGetValue(incId, out RollBlockGameplayInfo value) || (!value.EntityIds.Contains(entityId) && !value.InitVisibleEntityIds.Contains(entityId)))
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[StartRollBlockMovement] Entity不在EntityIds或者InitInvisibleEntityIds中", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
			return;
		}
		RbBlockPbState state = notify.State;
		component.ChangeMoveState(state);
		if (((state != null) ? state.IdleState : null) != null && RollBlockDefind.isRbBlockIdleState(OneOf<RbBlockIdlePbState, RbJumpMovement, RbRollMovement>.op_Implicit(state.IdleState)) && CurrentKey != null)
		{
			OnClickMove();
		}
	}

	private void HandleGroupEntitiesCreate(int incId)
	{
		if (!OpenedGameplayInfo.TryGetValue(incId, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[HandleGroupEntitiesCreate] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
			return;
		}
		List<long> entityIds = value.EntityIds;
		if (entityIds.Count == 0)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[HandleGroupEntitiesCreate] EntityIds为空", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
		}
		if (WaitEntityTask.ContainsKey(incId))
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[HandleGroupEntitiesCreate] WaitEntityTask已存在，将强行停止", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
			if (WaitEntityTask.TryGetValue(incId, out WaitEntityTask value2))
			{
				value2?.Cancel();
			}
		}
		WaitEntityTask value3 = global::WaitEntityTask.Create("[RollBlockController.HandleGroupEntitiesCreate]", entityIds, (bool? result) =>
		{
			OnAllEntityCreated(result, incId);
		}, -1, checkExist: false, waitUntil: true);
		WaitEntityTask[incId] = value3;
		value.InitState = ERollBlockInitState.WaitEntitiesCreate;
	}

	private void OnAllEntityCreated(bool? result, int incId)
	{
		WaitEntityTask.Remove(incId);
		if (result != true)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[OnAllEntityCreated] 生成实体失败或者等待超时", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
			return;
		}
		Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnAllEntityCreated] 生成实体成功", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
		if (!OpenedGameplayInfo.TryGetValue(incId, out RollBlockGameplayInfo value))
		{
			return;
		}
		List<long> entityIds = value.EntityIds;
		value.InitState = ERollBlockInitState.WaitSceneItemLoadCompleted;
		if (entityIds.Count == 0)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[OnAllEntityCreated] EntityIds为空", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
			return;
		}
		foreach (long entityId in entityIds)
		{
			WorldEntity entity = CreatureModel.Instance.GetEntity(entityId)?.Entity;
			if (entity == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("IncId", incId);
				buffer[1] = ("EntityId", entityId);
				instance.Error((ELogModule)304, (ELogAuthor)32, "[OnAllEntityCreated] Entity不存在", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			SceneItemActorComponent component = ((Entity)entity).GetComponent<SceneItemActorComponent>();
			if (component == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("IncId", incId);
				buffer2[1] = ("EntityId", entityId);
				instance2.Error((ELogModule)304, (ELogAuthor)32, "[OnAllEntityCreated] SceneItemActorComponent不存在", (ReadOnlySpan<(string, object)>)buffer2);
				continue;
			}
			BaseTagComponent component2 = ((Entity)entity).GetComponent<BaseTagComponent>();
			if (component2 == null)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("IncId", incId);
				buffer3[1] = ("EntityId", entityId);
				instance3.Error((ELogModule)304, (ELogAuthor)32, "[OnAllEntityCreated] BaseTagComponent不存在", (ReadOnlySpan<(string, object)>)buffer3);
				continue;
			}
			component2.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.隐藏"]);
			if (!component.GetIsSceneInteractionLoadCompleted())
			{
				if (!NotLoadCompletedEntity.TryGetValue(incId, out Dictionary<Entity, Action> entityHandleMap))
				{
					entityHandleMap = new Dictionary<Entity, Action>();
				}
				NotLoadCompletedEntity[incId] = entityHandleMap;
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("IncId", incId);
				buffer4[1] = ("EntityId", entityId);
				instance4.Info((ELogModule)304, (ELogAuthor)32, "[OnAllEntityCreated] 实体IsSceneInteractionLoadCompleted is false", (ReadOnlySpan<(string, object)>)buffer4);
				Action handle = null;
				handle = () =>
				{
					EventSystem.Instance.RemoveWithTarget(entity, EEventName.OnSceneInteractionLoadCompleted, handle);
					entityHandleMap.Remove((Entity)(object)entity);
					NotLoadCompletedEntity[incId] = entityHandleMap;
					Log instance5 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
					buffer5[0] = ("IncId", incId);
					buffer5[1] = ("EntityId", entityId);
					instance5.Info((ELogModule)304, (ELogAuthor)32, "[OnAllEntityCreated] 实体IsSceneInteractionLoadCompleted is true", (ReadOnlySpan<(string, object)>)buffer5);
					if (entityHandleMap.Count == 0)
					{
						OnAllSceneItemLoadCompleted(incId);
					}
				};
				EventSystem.Instance.AddWithTarget(entity, EEventName.OnSceneInteractionLoadCompleted, handle);
				entityHandleMap[(Entity)(object)entity] = handle;
			}
			Action<float> onSetEntityEnable = null;
			onSetEntityEnable = (float _) =>
			{
				CreatureController.Instance.SetEntityEnable((Entity?)(object)entity, enable: true, "RollBlockController");
				if (PendingTickFunctions.TryGetValue(incId, out List<Action<float>> value3))
				{
					int num = value3.IndexOf(onSetEntityEnable);
					if (num > -1)
					{
						value3.RemoveAt(num);
					}
					if (value3.Count == 0)
					{
						PendingTickFunctions.Remove(incId);
					}
				}
			};
			if (!PendingTickFunctions.TryGetValue(incId, out List<Action<float>> value2))
			{
				value2 = new List<Action<float>>();
			}
			value2.Add(onSetEntityEnable);
			PendingTickFunctions[incId] = value2;
			TickProcessSystem.Instance.RegisterOnceTickProcess((ETickingGroup)5, true, onSetEntityEnable);
		}
	}

	private void OnAllSceneItemLoadCompleted(int incId)
	{
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected Obj, but got Unknown
		if (!OpenedGameplayInfo.TryGetValue(incId, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[OnAllSceneItemLoadCompleted] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
			return;
		}
		Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[OnAllSceneItemLoadCompleted] 场景物件加载完成", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
		int num = 0;
		foreach (long entityId in value.EntityIds)
		{
			WorldEntity worldEntity = CreatureModel.Instance.GetEntity(entityId)?.Entity;
			if (worldEntity == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("IncId", incId);
				buffer[1] = ("EntityId", entityId);
				instance.Error((ELogModule)304, (ELogAuthor)32, "[OnAllSceneItemLoadCompleted] Entity不存在", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			if (((Entity)worldEntity).GetComponent<BaseTagComponent>() == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("IncId", incId);
				buffer2[1] = ("EntityId", entityId);
				instance2.Error((ELogModule)304, (ELogAuthor)32, "[OnAllSceneItemLoadCompleted] BaseTagComponent不存在", (ReadOnlySpan<(string, object)>)buffer2);
				continue;
			}
			RbBaseComponent component = ((Entity)worldEntity).GetComponent<RbBaseComponent>();
			if (component == null)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("IncId", incId);
				buffer3[1] = ("EntityId", entityId);
				instance3.Error((ELogModule)304, (ELogAuthor)32, "[OnAllSceneItemLoadCompleted] rbBaseComponent不存在", (ReadOnlySpan<(string, object)>)buffer3);
				continue;
			}
			component.RegisterToGameplay(incId);
			if (component is RbBlockComponent)
			{
				num++;
			}
			foreach (JigsawIndex item in component.OccupiedCellIndex)
			{
				string key = item.GetKey();
				if (!value.IndexedEntityMap.TryGetValue(key, out List<RbBaseComponent> value2))
				{
					value2 = new List<RbBaseComponent>();
				}
				value2.Add(component);
				value.IndexedEntityMap[key] = value2;
			}
		}
		value.MultiBlock = num > 1;
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			StartRollBlockBirthEffect(incId);
		}), 100f, (Stat)null, (string)null, true, 1f);
	}

	private void StartRollBlockBirthEffect(int incId)
	{
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Expected Obj, but got Unknown
		if (!OpenedGameplayInfo.TryGetValue(incId, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[StartRollBlockBirthEffect] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
			return;
		}
		if (value.Width % 2 == 0)
		{
			CurBirthEffectAreaWidth = Vector2D.Create((double)(value.Width / 2 - 1), (double)(value.Width / 2));
		}
		else
		{
			CurBirthEffectAreaWidth = Vector2D.Create((double)(int)Math.Floor((double)value.Width / 2.0), (double)(int)Math.Floor((double)value.Width / 2.0));
		}
		if (value.Height % 2 == 0)
		{
			CurBirthEffectAreaHeight = Vector2D.Create((double)(value.Height / 2 - 1), (double)(value.Height / 2));
		}
		else
		{
			CurBirthEffectAreaHeight = Vector2D.Create((double)(int)Math.Floor((double)value.Height / 2.0), (double)(int)Math.Floor((double)value.Height / 2.0));
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Width", CurBirthEffectAreaWidth);
		buffer[1] = ("Height", CurBirthEffectAreaHeight);
		instance.Info((ELogModule)304, (ELogAuthor)32, "[StartRollBlockBirthEffect] 出生表现开始", (ReadOnlySpan<(string, object)>)buffer);
		value.InitState = ERollBlockInitState.HandleBirthEffect;
		NeedShowEntities.Clear();
		for (int i = (int)CurBirthEffectAreaWidth.X; (double)i <= CurBirthEffectAreaWidth.Y; i++)
		{
			for (int j = (int)CurBirthEffectAreaHeight.X; (double)j <= CurBirthEffectAreaHeight.Y; j++)
			{
				JigsawIndex jigsawIndex = new JigsawIndex(i, j);
				if (!value.IndexedEntityMap.TryGetValue(jigsawIndex.GetKey(), out List<RbBaseComponent> value2))
				{
					continue;
				}
				foreach (RbBaseComponent item in value2)
				{
					NeedShowEntities.Add(item);
				}
			}
		}
		foreach (RbBaseComponent needShowEntity in NeedShowEntities)
		{
			Entity entity = ((EntityComponent)needShowEntity).Entity;
			BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
			if (component == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("IncId", incId);
				buffer2[1] = ("EntityId", ((ObjectBase)entity).Id);
				instance2.Error((ELogModule)304, (ELogAuthor)32, "[StartRollBlockBirthEffect] BaseTagComponent不存在", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				component.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.隐藏"]);
			}
		}
		SliceBirthEffectIncId = incId;
		SliceBirthEffectTimerHandle = TimerSystem.Instance.Forever((TTimerAction)SliceBirthEffect, (float)GameplaySetting.ShowBlockInterval, 1f, (Stat)null, (string)null, true);
		Log instance3 = Log.Instance;
		(string, object) reference = ("HandleId", SliceBirthEffectTimerHandle?.Id);
		instance3.Info((ELogModule)304, (ELogAuthor)32, "[StartRollBlockBirthEffect] 出生表现开始", new ReadOnlySpan<(string, object)>(in reference));
	}

	private void SliceBirthEffect(float _)
	{
		if (!OpenedGameplayInfo.TryGetValue(SliceBirthEffectIncId, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[SliceBirthEffect] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)SliceBirthEffectIncId)));
			TimerSystem.Instance.Remove(SliceBirthEffectTimerHandle);
			return;
		}
		if (CurBirthEffectAreaWidth.X == 0.0 && CurBirthEffectAreaWidth.Y == (double)(value.Width - 1) && CurBirthEffectAreaHeight.X == 0.0 && CurBirthEffectAreaHeight.Y == (double)(value.Height - 1))
		{
			TimerSystem.Instance.Remove(SliceBirthEffectTimerHandle);
			foreach (long entityId in value.EntityIds)
			{
				WorldEntity worldEntity = CreatureModel.Instance.GetEntity(entityId)?.Entity;
				if (worldEntity == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("IncId", CurrentIncId);
					buffer[1] = ("EntityId", entityId);
					instance.Error((ELogModule)304, (ELogAuthor)32, "[OnAllSceneItemLoadCompleted] Entity不存在", (ReadOnlySpan<(string, object)>)buffer);
					continue;
				}
				RbBaseComponent component = ((Entity)worldEntity).GetComponent<RbBaseComponent>();
				if (component == null)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("IncId", CurrentIncId);
					buffer2[1] = ("EntityId", entityId);
					instance2.Error((ELogModule)304, (ELogAuthor)32, "[OnAllSceneItemLoadCompleted] rbBaseComponent不存在", (ReadOnlySpan<(string, object)>)buffer2);
				}
				else
				{
					component.OnActualShow();
				}
			}
			Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[SliceBirthEffect] 出生表现完成, 进行玩法准备通知", default(ReadOnlySpan<(string, object)>));
			HandleGameplayReady();
			return;
		}
		NeedShowEntities.Clear();
		CurBirthEffectAreaWidth.X = Math.Max(0.0, CurBirthEffectAreaWidth.X - 1.0);
		CurBirthEffectAreaWidth.Y = Math.Min(value.Width - 1, CurBirthEffectAreaWidth.Y + 1.0);
		CurBirthEffectAreaHeight.X = Math.Max(0.0, CurBirthEffectAreaHeight.X - 1.0);
		CurBirthEffectAreaHeight.Y = Math.Min(value.Height - 1, CurBirthEffectAreaHeight.Y + 1.0);
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("Width", CurBirthEffectAreaWidth);
		buffer3[1] = ("Height", CurBirthEffectAreaHeight);
		instance3.Info((ELogModule)304, (ELogAuthor)32, "[SliceBirthEffect] 出生表现分帧", (ReadOnlySpan<(string, object)>)buffer3);
		for (int i = (int)CurBirthEffectAreaWidth.X; (double)i <= CurBirthEffectAreaWidth.Y; i++)
		{
			JigsawIndex jigsawIndex = new JigsawIndex(i, (int)CurBirthEffectAreaHeight.X);
			if (!value.IndexedEntityMap.TryGetValue(jigsawIndex.GetKey(), out List<RbBaseComponent> value2))
			{
				continue;
			}
			foreach (RbBaseComponent item in value2)
			{
				NeedShowEntities.Add(item);
				Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[SliceBirthEffect] 上边界", new ReadOnlySpan<(string, object)>(("Index", (object)jigsawIndex.GetKey())));
			}
		}
		for (int j = (int)CurBirthEffectAreaWidth.X; (double)j <= CurBirthEffectAreaWidth.Y; j++)
		{
			JigsawIndex jigsawIndex2 = new JigsawIndex(j, (int)CurBirthEffectAreaHeight.Y);
			if (!value.IndexedEntityMap.TryGetValue(jigsawIndex2.GetKey(), out List<RbBaseComponent> value3))
			{
				continue;
			}
			foreach (RbBaseComponent item2 in value3)
			{
				NeedShowEntities.Add(item2);
				Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[SliceBirthEffect] 下边界", new ReadOnlySpan<(string, object)>(("Index", (object)jigsawIndex2.GetKey())));
			}
		}
		for (int k = (int)CurBirthEffectAreaHeight.X + 1; (double)k <= CurBirthEffectAreaHeight.Y - 1.0; k++)
		{
			JigsawIndex jigsawIndex3 = new JigsawIndex((int)CurBirthEffectAreaWidth.X, k);
			if (!value.IndexedEntityMap.TryGetValue(jigsawIndex3.GetKey(), out List<RbBaseComponent> value4))
			{
				continue;
			}
			foreach (RbBaseComponent item3 in value4)
			{
				NeedShowEntities.Add(item3);
				Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[SliceBirthEffect] 左边界", new ReadOnlySpan<(string, object)>(("Index", (object)jigsawIndex3.GetKey())));
			}
		}
		for (int l = (int)CurBirthEffectAreaHeight.X + 1; (double)l <= CurBirthEffectAreaHeight.Y - 1.0; l++)
		{
			JigsawIndex jigsawIndex4 = new JigsawIndex((int)CurBirthEffectAreaWidth.Y, l);
			if (!value.IndexedEntityMap.TryGetValue(jigsawIndex4.GetKey(), out List<RbBaseComponent> value5))
			{
				continue;
			}
			foreach (RbBaseComponent item4 in value5)
			{
				NeedShowEntities.Add(item4);
				Log.Instance.Info((ELogModule)304, (ELogAuthor)32, "[SliceBirthEffect] 右边界", new ReadOnlySpan<(string, object)>(("Index", (object)jigsawIndex4.GetKey())));
			}
		}
		foreach (RbBaseComponent needShowEntity in NeedShowEntities)
		{
			Entity entity = ((EntityComponent)needShowEntity).Entity;
			BaseTagComponent component2 = entity.GetComponent<BaseTagComponent>();
			if (component2 == null)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("IncId", CurrentIncId);
				buffer4[1] = ("EntityId", ((ObjectBase)entity).Id);
				instance4.Error((ELogModule)304, (ELogAuthor)32, "[StartRollBlockBirthEffect] BaseTagComponent不存在", (ReadOnlySpan<(string, object)>)buffer4);
			}
			else
			{
				component2.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.隐藏"]);
			}
		}
	}

	private void OnEntityCreated(EAddEntityType addType, EntityHandle handle, AActor? actor)
	{
		long creatureDataId = handle.CreatureDataId;
		if (creatureDataId == 0L)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[OnEntityCreated] CreatureDataId不存在", new ReadOnlySpan<(string, object)>(("EntityId", (object)handle.Id)));
			return;
		}
		foreach (KeyValuePair<int, RollBlockGameplayInfo> item in OpenedGameplayInfo)
		{
			int key = item.Key;
			RollBlockGameplayInfo value = item.Value;
			if (value.EntityIds.Contains(creatureDataId) || value.InitVisibleEntityIds.Contains(creatureDataId))
			{
				object obj;
				if (handle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = handle.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent<RbBaseComponent>() : null);
				}
				RbBaseComponent rbBaseComponent = (RbBaseComponent)obj;
				if (rbBaseComponent == null)
				{
					Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[OnEntityCreated] rbBaseComponent不存在", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)(handle?.Entity?)).Id)));
					break;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", handle?.CreatureDataId);
				buffer[1] = ("IncId", key);
				instance.Info((ELogModule)304, (ELogAuthor)32, "[OnEntityCreated] 实体创建, 注册到IncId", (ReadOnlySpan<(string, object)>)buffer);
				rbBaseComponent.RegisterToGameplay(key);
				if (rbBaseComponent is RbBlockComponent { IsVisionBlock: false })
				{
					EventSystem.Instance.AddWithTarget((object)handle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnMainBlockEntityRemoved));
				}
			}
		}
	}

	private void OnMainBlockEntityRemoved(ERemoveEntityType removeType, EntityHandle handle)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		if ((int)removeType == 10)
		{
			OnClickReset(needDelay: true, resetByRollBlockDestroy: true);
		}
		if (EventSystem.Instance.HasWithTarget((object)handle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnMainBlockEntityRemoved)))
		{
			EventSystem.Instance.RemoveWithTarget((object)handle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnMainBlockEntityRemoved));
		}
	}

	public void RegisterRollBlockToGameplay(RbBaseComponent blockComp, int incId)
	{
		if (!OpenedGameplayInfo.TryGetValue(incId, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[RegisterRollBlockToGameplay] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
		}
		else
		{
			value.RollBlockEntities.Add(blockComp);
		}
	}

	public void RegisterVisionRollBlockToGameplay(int incId)
	{
		if (!OpenedGameplayInfo.TryGetValue(incId, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[RegisterTipActorCreated] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
		}
		else
		{
			value.HasTipActorNum++;
		}
	}

	public void UnRegisterVisionRollBlockToGameplay(int incId)
	{
		if (!OpenedGameplayInfo.TryGetValue(incId, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[UnRegisterVisionRollBlockToGameplay] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
		}
		else
		{
			value.HasTipActorNum--;
		}
	}

	public Vector? GetForwardVector(int incId)
	{
		if (!OpenedGameplayInfo.TryGetValue(incId, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[GetFowardVector] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
			return null;
		}
		return value.Forward;
	}

	public Vector? GetRightVector(int incId)
	{
		if (!OpenedGameplayInfo.TryGetValue(incId, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[GetRightVector] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
			return null;
		}
		return value.Right;
	}

	public bool GetIsMultiBlock()
	{
		if (!OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[GetIsMultiBlock] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentIncId)));
			return false;
		}
		return value.MultiBlock;
	}

	public bool IsCurrentIncId(int incId)
	{
		return CurrentIncId == incId;
	}

	private void OnGuideGroupOpening(EUiViewName viewName, int viewId)
	{
		if (!OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo _))
		{
			EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnGuideGroupOpening));
		}
		else if (!(viewName != EUiViewName.GuideTutorialView) || !(viewName != EUiViewName.GuideTutorialPopView))
		{
			IsOpeningGuide = true;
			EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnGuideGroupFinished);
		}
	}

	private void OnGuideGroupFinished(EUiViewName viewName, int viewId)
	{
		if (viewName != EUiViewName.GuideTutorialView && viewName != EUiViewName.GuideTutorialPopView)
		{
			return;
		}
		IsOpeningGuide = false;
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnGuideGroupFinished);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnGuideGroupOpening);
		if (OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo value))
		{
			if (value.InitState != ERollBlockInitState.WaitGameplayReadyResponse)
			{
				EventSystem.Instance.Emit(EEventName.RollBlockAllCompleted);
			}
			if (value.InitState == ERollBlockInitState.WaitGuideGroupFinished)
			{
				value.InitState = ERollBlockInitState.AllCompleted;
			}
		}
	}

	public int GetCurrentDifficulty()
	{
		if (!OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[GetCurrentDifficulty] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentIncId)));
			return -1;
		}
		return value.Difficulty;
	}

	public int GetTotalDifficulty()
	{
		if (!OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo value))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[GetTotalDifficulty] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentIncId)));
			return -1;
		}
		return value.TotalDifficulty;
	}

	private void HandleGameplayReady()
	{
		if (!OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo info))
		{
			Log.Instance.Warn((ELogModule)304, (ELogAuthor)32, "[GetTotalDifficulty] IncId不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentIncId)));
			return;
		}
		RollBlockGamePlayReadyRequest val = RollBlockGamePlayReadyRequest.Create();
		val.IncId = CurrentIncId.Value;
		info.InitState = ERollBlockInitState.WaitGameplayReadyResponse;
		Net.Instance.Call((ERequestMessageId)26018, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			RollBlockGamePlayReadyResponse val2 = (RollBlockGamePlayReadyResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.Code != 0)
				{
					Log.Instance.Error((ELogModule)304, (ELogAuthor)94, "[GamePlayReadyRequest] RollBlockGamePlayReadyRequest失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)val2.Code)));
				}
				else
				{
					Log.Instance.Info((ELogModule)304, (ELogAuthor)94, "[GamePlayReadyRequest] RollBlockGamePlayReadyRequest成功", default(ReadOnlySpan<(string, object)>));
					if (IsOpeningGuide)
					{
						info.InitState = ERollBlockInitState.WaitGuideGroupFinished;
					}
					else
					{
						info.InitState = ERollBlockInitState.AllCompleted;
						EventSystem.Instance.Emit(EEventName.RollBlockAllCompleted);
					}
				}
			}
		}), 0);
	}

	public void NotifyServerShowAllBlock()
	{
		if (!OpenedGameplayInfo.TryGetValue(CurrentIncId.Value, out RollBlockGameplayInfo value) || value.RollBlockEntities == null)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "[NotifyServerShowAllBlock] RollBlockEntities不存在", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentIncId)));
			return;
		}
		foreach (RbBaseComponent rollBlockEntity in value.RollBlockEntities)
		{
			CreatureController.Instance.SetEntityEnable(((EntityComponent)rollBlockEntity).Entity, enable: true, "RollBlockController");
		}
	}

	public void UpdateRollBlockItem(RollBlockItemUpdateNotify notify)
	{
		long entityId = notify.EntityId;
		EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
		if (entity == null || !entity.Valid)
		{
			return;
		}
		if (notify.Component == null)
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)94, "[UpdateRollBlockItem] 下发的组件信息不存在", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
			return;
		}
		WorldEntity? entity2 = entity.Entity;
		RbItemComponent rbItemComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<RbItemComponent>() : null);
		if (rbItemComponent == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("EntityId", ((ObjectBase)(entity?.Entity?)).Id);
			instance.Error((ELogModule)304, (ELogAuthor)94, "[UpdateRollBlockItem] rbItemComponent", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			rbItemComponent.UpdateRollBlockItem(notify.Component);
		}
	}

	public void ExitOnOnlineModeChange()
	{
		if (OnlineCurrentIncId.HasValue)
		{
			ExitRollBlockGameplay(OnlineCurrentIncId.Value);
		}
		else
		{
			EventSystem.Instance.Remove(EEventName.OnLeaveOnlineWorld, (Action)ExitOnOnlineModeChange);
		}
	}

	public static RollBlockController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new RollBlockController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RollBlockController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
