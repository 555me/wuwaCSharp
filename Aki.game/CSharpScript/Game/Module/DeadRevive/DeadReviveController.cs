using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Controller;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.DeadRevive;

[Controller(0)]
public class DeadReviveController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSelfRevive_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlayerReviveNotify notify;

		public FRotator rotator;

		public FVectorDouble location;

		public DeadReviveController _003C_003E4__this;

		public Vector gravity;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_033c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0341: Unknown result type (might be due to invalid IL or missing references)
			//IL_0349: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Expected Obj, but got Unknown
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeadReviveController deadReviveController = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_02f5;
				}
				if (notify.NeedRollbackSubLevel)
				{
					SubLevelController.Instance.LoadOrUnloadSubLevel((IList<string>)notify.RollbackSubLevel, (IList<string>)notify.RollbackHideSubLevel);
				}
				List<EntityHandle>.Enumerator enumerator = SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true).GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						WorldEntity? entity = enumerator.Current.Entity;
						CharacterActorComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
						obj?.SetInputRotator((IRotator)(object)rotator);
						obj?.SetActorLocationAndRotation(location, rotator, "复活流程");
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				deadReviveController.CloseReviveView();
				DeadReviveModel.Instance.ClearReviveData();
				ITeleportContextParam param = default;
				if (notify.ReviveType <= 0)
				{
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)deadReviveController.PlayerReviveEnded, 1000f, (Stat)null, (string)null, true, 1f);
				}
				else if (deadReviveController.CanRevivePerform(location))
				{
					Log.Instance.Info((ELogModule)83, (ELogAuthor)49, "播放剧情并进行无加载传送", default(ReadOnlySpan<(string, object)>));
					ref Nullable reviveConfig = ref DeadReviveModel.Instance.ReviveConfig;
					object obj2;
					if (!reviveConfig.HasValue)
					{
						obj2 = null;
					}
					else
					{
						Revive valueOrDefault = reviveConfig.GetValueOrDefault();
						obj2 = valueOrDefault.ReviveSequencePath;
					}
					string text = (string)obj2;
					if (text == null || text == "")
					{
						deadReviveController.NoLoadingTeleport(location, rotator, gravity, "RevivePerform");
					}
					else
					{
						string[] array = text.Split(',');
						string flowListName = array[0];
						int flowId = int.Parse(array[1]);
						int stateId = int.Parse(array[2]);
						LevelLoadingController.Instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "DeadRevive_SelfRevive", null, 0.1f);
						long reviveFlowIncId = FlowController.Instance.StartFlow(flowListName, flowId, stateId, null, 0L);
						DeadReviveModel.Instance.ReviveFlowIncId = reviveFlowIncId;
						DeadReviveModel.Instance.RevivePosition = location;
						DeadReviveModel.Instance.ReviveRotator = rotator;
						DeadReviveModel.Instance.ReviveGravity = gravity;
					}
				}
				else
				{
					if (notify.NeedLoading)
					{
						param = new ITeleportContextParam
						{
							ClientReason = "SelfRevive",
							TargetPosition = location,
							TargetRotation = (IRotator?)(object)rotator,
							TargetGravityDirect = (IVector?)(object)gravity,
							TeleportMode = ETeleportMode.Loading,
							TeleportCfgId = notify.TeleportId
						};
						goto IL_02f5;
					}
					Log.Instance.Info((ELogModule)83, (ELogAuthor)49, "复活执行无加载传送", default(ReadOnlySpan<(string, object)>));
					deadReviveController.NoLoadingTeleport(location, rotator, gravity, "NoLoadingRevive");
				}
				goto end_IL_000e;
				IL_02f5:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = TeleportController.Instance.TeleportPlayer(param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSelfRevive_003Ed__17>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						Log.Instance.Info((ELogModule)83, (ELogAuthor)80, "复活传送完成，复活结束", default(ReadOnlySpan<(string, object)>));
						deadReviveController.PlayerReviveEnded(0f);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int TIME_TO_REVIVE = 3000;

	private const int LOGIN_REVIVE = 1000;

	private const float OPEN_FADE_DURATION = 0.1f;

	private const float CLOSE_FADE_DURATION = 0.5f;

	private bool IsReviving;

	private static DeadReviveController? _Instance;

	public static DeadReviveController Instance => _Instance;

	protected override bool OnChangeMode()
	{
		CloseReviveView();
		return true;
	}

	protected override void OnAddEvents()
	{
		Net.Instance.Register((ENotifyMessageId)29078, (Action<IMessage, CallbackStatus>)NotifyOnPlayerDead);
		Net.Instance.Register((ENotifyMessageId)16188, (Action<IMessage, CallbackStatus>)NotifyOnPlayerRevive);
		Net.Instance.Register((ENotifyMessageId)24884, (Action<IMessage, CallbackStatus>)AbyssReviveNotify);
		Net.Instance.Register((ENotifyMessageId)23457, (Action<IMessage, CallbackStatus>)AbyssReviveTimeNotify);
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
		EventSystem.Instance.Add<Entity>(EEventName.OnRevive, OnRoleRevive);
	}

	protected override void OnRemoveEvents()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29078);
		Net.Instance.UnRegister((ENotifyMessageId)16188);
		Net.Instance.UnRegister((ENotifyMessageId)24884);
		Net.Instance.UnRegister((ENotifyMessageId)23457);
		EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotNetworkEnd));
		EventSystem.Instance.Remove(EEventName.OnRevive, (Delegate)new Action<Entity>(OnRoleRevive));
	}

	public void ReviveRequest(bool useItem, Action<bool>? finishCallback = null, int? customParam = null)
	{
		if (IsReviving)
		{
			return;
		}
		ReviveRequest val = ReviveRequest.Create();
		val.UseItem = useItem;
		if (customParam.HasValue)
		{
			val.CustomParam = customParam.Value;
		}
		Quest curTrackedQuest = QuestNewModel.Instance.GetCurTrackedQuest();
		if (curTrackedQuest != null)
		{
			val.QuestId = curTrackedQuest.Id;
			val.StepId = curTrackedQuest.GetCurrentActiveChildQuestNode()?.NodeId ?? 0;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("useItem", useItem);
		buffer[1] = ("questId", val.QuestId);
		buffer[2] = ("stepId", val.StepId);
		instance.Info((ELogModule)83, (ELogAuthor)120, "请求复活数据上报", (ReadOnlySpan<(string, object)>)buffer);
		IsReviving = true;
		Net.Instance.Call((ERequestMessageId)27635, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			ReviveResponse val2 = (ReviveResponse)msg;
			IsReviving = false;
			if (val2 == null)
			{
				finishCallback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26463);
				finishCallback?.Invoke(obj: false);
			}
			else
			{
				finishCallback?.Invoke(obj: true);
			}
		}), 0);
	}

	public void TryReviveRole(long creatureDataId, int roleId, bool needChangeRole = false)
	{
		ReviveCooldownData value = null;
		DeadReviveModel.Instance.ReviveCooldownCreatureMap.TryGetValue(creatureDataId, out value);
		if (value != null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("TuanZiAbyss_RE_ReTime", Math.Floor(0.5 + 0.0010000000474974513 * value.RemainMilliseconds));
			return;
		}
		switch (DeadReviveModel.Instance.ReviveMode)
		{
		case EReviveMode.Common:
			BuffItemControl.Instance.TryUseResurrectionItem(roleId);
			break;
		case EReviveMode.ShareReviveTimes:
			TryReviveRoleByShare(roleId, needChangeRole);
			break;
		}
	}

	public void TryReviveRoleWhenCurrentRoleDead(long creatureDataId, int roleId)
	{
		if (DeadReviveModel.Instance.ReviveMode != EReviveMode.ShareReviveTimes)
		{
			return;
		}
		EUiViewName? openedViewName = DeadReviveModel.Instance.OpenedViewName;
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			if (((entity != null) ? new bool?(((Entity)entity).Active) : ((bool?)null)) == true)
			{
				goto IL_006e;
			}
		}
		if (openedViewName.HasValue && UiManager.Instance.IsViewOpen(openedViewName.Value))
		{
			TryReviveRole(creatureDataId, roleId, needChangeRole: true);
			return;
		}
		goto IL_006e;
		IL_006e:
		ScrollingTipsController.Instance.ShowTipsByTextId("AbyssDangoReviveWait");
	}

	public void CheckOtherPlayerReviveCooldown(int playerId, long creatureDataId)
	{
		if (playerId == CreatureModel.Instance.GetPlayerId())
		{
			return;
		}
		OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(playerId);
		if (currentTeamListById != null)
		{
			ReviveCooldownData value = null;
			DeadReviveModel.Instance.ReviveCooldownCreatureMap.TryGetValue(creatureDataId, out value);
			if (value != null)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("TuanZiAbyss_RE_TimeRemainder", currentTeamListById.PlayerNumber, Math.Floor(0.5 + 0.0010000000474974513 * value.RemainMilliseconds));
			}
		}
	}

	private void NotifyOnPlayerDead(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		PlayerDeadNotify val = (PlayerDeadNotify)msg;
		DeadReviveModel instance = DeadReviveModel.Instance;
		if (val.PlayerId != PlayerInfoModel.Instance.GetId())
		{
			return;
		}
		instance.InitReviveConfig(val.ReviveId);
		instance.ReviveLimitTime = val.DelaySeconds;
		instance.IsShowRevive = val.IsShowRevive;
		instance.IsAutoRevive = val.IsAutoRevive;
		DeadReviveModel.Instance.BlockAllInput = true;
		InputDistributeController.Instance.RefreshInputTag();
		try
		{
			if (!val.IsAutoRevive && val.IsShowRevive && !IsInstChallengeFinish())
			{
				UiManager.Instance.ResetToBattleView();
			}
			LordGymModel instance2 = LordGymModel.Instance;
			if (instance2.IsChallenging())
			{
				instance2.IsDeadInChallenge = true;
			}
			if (val.IsLogin)
			{
				EventSystem.Instance.Add(EEventName.WorldDone, (Action)LoginDeadFinish);
			}
			else if (instance.SkipDeathAnim)
			{
				DeadFinish(0f);
			}
			else if (!RoverlikeController.Instance.CheckInRoverlike())
			{
				instance.DeadDelayTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)DeadFinish, 3000f, (Stat)null, (string)null, true, 1f);
			}
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)83, (ELogAuthor)49, "玩家死亡异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
			DeadReviveModel.Instance.BlockAllInput = false;
			InputDistributeController.Instance.RefreshInputTag();
		}
	}

	private void LoginDeadFinish()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)LoginDeadFinish);
		DeadReviveModel.Instance.DeadDelayTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)DeadFinish, 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void DeadFinish(float delta)
	{
		DeadReviveModel.Instance.DeadDelayTimer = null;
		if (DeadReviveModel.Instance.IsAutoRevive)
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)49, "自动复活", default(ReadOnlySpan<(string, object)>));
			DoDeadFinish();
		}
		else
		{
			OpenReviveView();
		}
	}

	public void DoDeadFinish(bool needReviveRequest = true)
	{
		DeadReviveModel.Instance.BlockAllInput = false;
		InputDistributeController.Instance.RefreshInputTag();
		if (needReviveRequest)
		{
			ReviveRequest(useItem: false);
		}
	}

	private void NotifyOnPlayerRevive(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		PlayerReviveNotify val = (PlayerReviveNotify)msg;
		Vector location = val.Location;
		double num = ((location != null) ? location.X : 0f);
		Vector location2 = val.Location;
		double num2 = ((location2 != null) ? location2.Y : 0f);
		Vector location3 = val.Location;
		FVectorDouble val2 = new FVectorDouble(num, num2, (double)((location3 != null) ? location3.Z : 0f));
		Rotator rotator = val.Rotator;
		float num3 = ((rotator != null) ? rotator.Pitch : 0f);
		Rotator rotator2 = val.Rotator;
		float num4 = ((rotator2 != null) ? rotator2.Yaw : 0f);
		Rotator rotator3 = val.Rotator;
		FRotator val3 = new FRotator(num3, num4, (rotator3 != null) ? rotator3.Roll : 0f);
		Vector val4 = null;
		Vector gravity = val.Gravity;
		if (gravity != null)
		{
			val4 = Vector.Create((double)gravity.X, (double)gravity.Y, (double)gravity.Z);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("PlayerId", val.PlayerId);
		buffer[1] = ("Location", val2);
		buffer[2] = ("Rotator", val3);
		buffer[3] = ("Gravity", val4);
		buffer[4] = ("ReviveType", val.ReviveType);
		instance.Info((ELogModule)83, (ELogAuthor)49, "执行复活流程", (ReadOnlySpan<(string, object)>)buffer);
		if (val.PlayerId == PlayerInfoModel.Instance.GetId())
		{
			UniTaskExtensions.Forget(SelfRevive(val, val2, val3, val4));
		}
		else
		{
			OtherPlayerRevive(val, val2, val3);
		}
	}

	[AsyncStateMachine(typeof(_003CSelfRevive_003Ed__17))]
	private UniTask SelfRevive(PlayerReviveNotify notify, FVectorDouble location, FRotator rotator, Vector? gravity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CSelfRevive_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.notify = notify;
		obj.location = location;
		obj.rotator = rotator;
		obj.gravity = gravity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelfRevive_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CanRevivePerform(FVectorDouble location)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		bool flag = false;
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true))
		{
			WorldEntity? entity = teamEntity.Entity;
			BaseTagComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			if (obj != null && obj.HasTag(GameplayTagDefine.EGameplayTagId["怪物.common.关卡.特殊复活通知"]))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		if (!TeleportController.Instance.QueryCanTeleportNoLoading(location))
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)49, "复活位置不可无加载传送，不允许复活表演", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	private void OnPlotNetworkEnd(PlotResultInfo plotResult)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		long reviveFlowIncId = DeadReviveModel.Instance.ReviveFlowIncId;
		if (reviveFlowIncId != 0L && plotResult.FlowIncId == reviveFlowIncId)
		{
			NoLoadingTeleport(DeadReviveModel.Instance.RevivePosition.Value, DeadReviveModel.Instance.ReviveRotator, DeadReviveModel.Instance.ReviveGravity, "RevivePerform");
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "DeadRevive_PlotEnd", null, 0.5f);
			DeadReviveModel.Instance.ReviveFlowIncId = 0L;
		}
	}

	public void PlayerReviveEnded(float delta)
	{
		SceneTeamController.Instance.ShowControlledRole(PlayerInfoModel.Instance.GetId().Value);
		SceneTeamItem sceneTeamItem = null;
		int changeRoleIdAfterRevive = DeadReviveModel.Instance.ChangeRoleIdAfterRevive;
		if (changeRoleIdAfterRevive != 0)
		{
			sceneTeamItem = SceneTeamModel.Instance.GetTeamItem(changeRoleIdAfterRevive, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.ConfigId,
				OnlyMyRole = true
			});
		}
		DeadReviveModel.Instance.ChangeRoleIdAfterRevive = 0;
		if (sceneTeamItem == null && !GameModeModel.Instance.IsMulti)
		{
			List<SceneTeamItem> teamItems = SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true);
			if (teamItems.Count > 0)
			{
				sceneTeamItem = teamItems[0];
			}
		}
		if (sceneTeamItem != null)
		{
			SceneTeamController.Instance.RequestChangeRole(sceneTeamItem.GetCreatureDataId());
		}
	}

	private void OtherPlayerRevive(PlayerReviveNotify notify, FVectorDouble location, FRotator rotator)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		foreach (ReviveRoleInformation reviveRoleInfo in notify.ReviveRoleInfos)
		{
			long entityId = reviveRoleInfo.EntityId;
			EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
			if (entity == null || !entity.Valid)
			{
				continue;
			}
			if (!entity.IsInit)
			{
				CreatureDataComponent component = ((Entity)entity.Entity).GetComponent<CreatureDataComponent>();
				component?.SetLivingStatus((LivingStatus)0);
				Vector location2 = notify.Location;
				if (location2 != null)
				{
					component?.SetInitLocation(location2);
				}
			}
			else
			{
				CharacterActorComponent component2 = ((Entity)entity.Entity).GetComponent<CharacterActorComponent>();
				component2.SetInputRotator((IRotator)(object)rotator);
				component2.SetActorLocationAndRotation(location, rotator, "复活流程.复活其他角色");
				((Entity)entity.Entity).GetComponent<CharacterMovementSyncComponent>()?.ClearReplaySamples();
			}
		}
		SceneTeamController.Instance.ShowControlledRole(notify.PlayerId);
	}

	private void OpenReviveView()
	{
		var (viewName, viewData) = GetReviveViewName();
		if (!viewName.HasValue)
		{
			DeadReviveModel.Instance.BlockAllInput = false;
			InputDistributeController.Instance.RefreshInputTag();
			return;
		}
		DeadReviveModel.Instance.OpenedViewName = viewName;
		UiManager.Instance.ResetToBattleView((bool success) =>
		{
			if (SceneTeamModel.Instance.GetGroupLivingState(PlayerInfoModel.Instance.GetId().GetValueOrDefault(), ETeamGroupType.Battle) == ETeamLivingState.Alive)
			{
				DeadReviveModel.Instance.BlockAllInput = false;
				InputDistributeController.Instance.RefreshInputTag();
			}
			else
			{
				UiManager.Instance.OpenView(viewName.Value, viewData, (bool _, int _) =>
				{
					DeadReviveModel.Instance.BlockAllInput = false;
					InputDistributeController.Instance.RefreshInputTag();
				});
			}
		});
	}

	private (EUiViewName?, object?) GetReviveViewName()
	{
		if (IsInstChallengeFinish())
		{
			return (null, null);
		}
		if (DeadReviveModel.Instance.ReviveMode == EReviveMode.ShareReviveTimes)
		{
			return (EUiViewName.ShareTimesReviveView, null);
		}
		if (GameModeModel.Instance.IsMulti)
		{
			if (TowerDefenseController.Instance.CheckInInstanceDungeon())
			{
				return (TowerDefenseController.Instance.TryGetReviveViewName(), null);
			}
			return (EUiViewName.MultiReviveView, null);
		}
		if (KurotatoController.Instance.CheckInKurotatoInstance())
		{
			KurotatoModel instance = KurotatoModel.Instance;
			if (instance.GetSettlementData() != null)
			{
				return (null, null);
			}
			if (instance.GetIsSpecialWave())
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.KurotatoEndSpecialWaveCombatConfirm);
				confirmBoxDataNew.FunctionMap[1] = () =>
				{
					//IL_0005: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoEndSpecialWaveCombat());
				};
				return (ConfirmBoxController.Instance.GetUiViewName(532), confirmBoxDataNew);
			}
			EConfirmBoxConfigId configId = (instance.IsReChallengeCountUnlimited() ? EConfirmBoxConfigId.KurotatoDieNoLimitConfirm : EConfirmBoxConfigId.KurotatoDieConfirm);
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(configId);
			confirmBoxDataNew2.IsMultipleView = true;
			if (!instance.IsReChallengeCountUnlimited())
			{
				confirmBoxDataNew2.SetTextArgs(instance.GetRemainReChallengeCount().ToString());
			}
			confirmBoxDataNew2.FunctionMap[1] = () =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoSettlement());
			};
			confirmBoxDataNew2.FunctionMap[2] = () =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoReChallenge(isFromCurWave: true));
			};
			return (ConfirmBoxController.Instance.GetUiViewName((int)configId), confirmBoxDataNew2);
		}
		if (!DeadReviveModel.Instance.IsShowRevive)
		{
			return (null, null);
		}
		BabelTowerModel instance2 = BabelTowerModel.Instance;
		if (instance2.CheckInBattleBabelTower() && instance2.CheckCanRevive())
		{
			BabelTowerInstanceData currentChallengeInstData = instance2.CurrentChallengeInstData;
			BabelTowerReviveViewData item = new BabelTowerReviveViewData
			{
				LevelId = currentChallengeInstData.LevelId,
				StarNum = currentChallengeInstData.CurStarNum
			};
			return (EUiViewName.BabelTowerReviveView, item);
		}
		if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			return (EUiViewName.FlagChallengeReviveView, null);
		}
		return (EUiViewName.ReviveView, null);
	}

	private bool IsInstChallengeFinish()
	{
		if (DangoAbyssModel.Instance.CheckInAbyss())
		{
			return DangoAbyssModel.Instance.IsChallengeFinish();
		}
		return false;
	}

	private void CloseReviveView()
	{
		EUiViewName? openedViewName = DeadReviveModel.Instance.OpenedViewName;
		if (openedViewName.HasValue && UiManager.Instance.IsViewOpen(openedViewName.Value))
		{
			UiManager.Instance.CloseView(openedViewName.Value);
		}
		DeadReviveModel.Instance.OpenedViewName = null;
	}

	private void NoLoadingTeleport(FVectorDouble location, Nullable rotator, Vector? gravity, string reason)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		ITeleportContextParam param = new ITeleportContextParam
		{
			ClientReason = reason,
			TargetPosition = location,
			TargetRotation = (IRotator?)(object)rotator,
			TargetGravityDirect = (IVector?)(object)gravity,
			TeleportMode = ETeleportMode.Auto
		};
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(TeleportController.Instance.TeleportPlayer(param), (Action<bool>)((bool result) =>
		{
			SceneTeamController.Instance.ShowControlledRole(PlayerInfoModel.Instance.GetId().Value);
			TeleportFinishRequest val = TeleportFinishRequest.Create();
			Net.Instance.Call((ERequestMessageId)16649, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? status) =>
			{
			}), 0);
			int changeRoleIdAfterRevive = DeadReviveModel.Instance.ChangeRoleIdAfterRevive;
			if (changeRoleIdAfterRevive != 0)
			{
				SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(changeRoleIdAfterRevive, new GetTeamItemOptions
				{
					ParamType = ETeamParamType.ConfigId,
					OnlyMyRole = true
				});
				DeadReviveModel.Instance.ChangeRoleIdAfterRevive = 0;
				if (teamItem != null)
				{
					SceneTeamController.Instance.RequestChangeRole(teamItem.GetCreatureDataId());
				}
			}
		})));
	}

	private void AbyssReviveNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AbyssReviveNotify val = (AbyssReviveNotify)msg;
		if (val != null)
		{
			DeadReviveModel instance = DeadReviveModel.Instance;
			instance.CurrentShareReviveTimes = val.CurReviveTimes;
			instance.MaxShareReviveTimes = val.MaxReviveTimes;
			if (instance.MaxShareReviveTimes > 0)
			{
				instance.ReviveMode = EReviveMode.ShareReviveTimes;
			}
			EventSystem.Instance.Emit(EEventName.OnShareReviveTimesChange);
		}
	}

	public void TryReviveCurrentRoleByShare()
	{
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (getCurrentTeamItem != null)
		{
			RequestReviveRoleByShare(getCurrentTeamItem.GetConfigId);
		}
	}

	private void TryReviveRoleByShare(int roleId, bool needChangeRole)
	{
		if (DeadReviveModel.Instance.CurrentShareReviveTimes <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("TuanZiAbyss_RE_NoNum");
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ShareReviveRole);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			if (needChangeRole)
			{
				DeadReviveModel.Instance.ChangeRoleIdAfterRevive = roleId;
			}
			RequestReviveRoleByShare(roleId);
		};
		int currentShareReviveTimes = DeadReviveModel.Instance.CurrentShareReviveTimes;
		int maxShareReviveTimes = DeadReviveModel.Instance.MaxShareReviveTimes;
		confirmBoxDataNew.SetTextArgs(currentShareReviveTimes.ToString(), maxShareReviveTimes.ToString());
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void RequestReviveRoleByShare(int roleId)
	{
		AbyssReviveCharacterRequest val = AbyssReviveCharacterRequest.Create();
		val.RoleId = roleId;
		Net.Instance.Call((ERequestMessageId)26793, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? _, CallbackStatus? _) =>
		{
		}), 0);
	}

	private void AbyssReviveTimeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (AbyssEntityReviveTime reviveTime in ((AbyssReviveTimeNotify)msg).ReviveTimeList)
		{
			DeadReviveModel.Instance.RegisterCooldown(reviveTime.EntityId, reviveTime.ReviveTime);
		}
	}

	private void OnRoleRevive(Entity entity)
	{
		long creatureDataId = entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId() ?? 0;
		DeadReviveModel.Instance.UnRegisterCooldown(creatureDataId);
	}

	public static DeadReviveController GetOrCreateInstance()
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
		_Instance = new DeadReviveController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DeadReviveController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
