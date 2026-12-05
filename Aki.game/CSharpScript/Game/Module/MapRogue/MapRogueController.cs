using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.PermanentRogue;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.MapRogue;

[Controller(0)]
public class MapRogueController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestInstResultEnd_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private MapRogueGameInfo _003CgameInfo_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Expected Obj, but got Unknown
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
					if (instanceId != 0)
					{
						ActivityPermanentRogueController.Instance.SetReturnToWorld(instanceId);
					}
					_003CgameInfo_003E5__2 = MapRogueModel.Instance.GameInfo;
					if (_003CgameInfo_003E5__2 != null)
					{
						_003CgameInfo_003E5__2.IsEnd = true;
					}
					RogueResInstResultRequest val = RogueResInstResultRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)22518, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestInstResultEnd_003Ed__11>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueResInstResultResponse val3 = (RogueResInstResultResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, (EResponseMessageId)28357);
					if (_003CgameInfo_003E5__2 != null)
					{
						_003CgameInfo_003E5__2.IsEnd = false;
					}
				}
				else
				{
					MapRogueModel.Instance.ResetGameInfo();
					if (((val3 != null) ? val3.InstResultView : null) != null)
					{
						UiManager.Instance.OpenView(EUiViewName.RogueBattleSettleView, val3.InstResultView);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgameInfo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgameInfo_003E5__2 = null;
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

	private static MapRogueController? _Instance;

	public static MapRogueController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29300, (Action<IMessage, CallbackStatus>)OnRogueResOpDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)25331, (Action<IMessage, CallbackStatus>)OnRogueResInstGlobalDataNotify);
		Net.Instance.Register((ENotifyMessageId)28389, (Action<IMessage, CallbackStatus>)OnRogueResGridDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)26318, (Action<IMessage, CallbackStatus>)OnRogueResMoodUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)23230, (Action<IMessage, CallbackStatus>)OnRogueResPlayerStatusUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)18322, (Action<IMessage, CallbackStatus>)OnRogueResTeamLevelUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)19251, (Action<IMessage, CallbackStatus>)OnRogueResMoodRangeUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29300);
		Net.Instance.UnRegister((ENotifyMessageId)25331);
		Net.Instance.UnRegister((ENotifyMessageId)28389);
		Net.Instance.UnRegister((ENotifyMessageId)26318);
		Net.Instance.UnRegister((ENotifyMessageId)23230);
		Net.Instance.UnRegister((ENotifyMessageId)18322);
		Net.Instance.UnRegister((ENotifyMessageId)19251);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	private void OnRogueResInstGlobalDataNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResInstGlobalDataNotify val = (RogueResInstGlobalDataNotify)msg;
		IGameInfoInitData gameInfo = new GameInfoInitData
		{
			InstanceId = val.InstId,
			RandomSeed = val.RandomSeedId,
			MapGrids = MapRogueModel.Instance.CreateMapGridDataList((IList<RogueResGridData>)val.RogueResGridDatas, val.RandomSeedId),
			MapWidth = val.Columns,
			MapHeight = val.Rows,
			PlayerGridIndex = val.Index,
			MoodMin = val.MinMood,
			MoodMax = val.MaxMood,
			InitMood = val.Mood,
			TeamLv = val.TeamLevel,
			InBattle = val.InBattle,
			CurrencyItemId = val.GoldItem,
			MoodRuleId = val.MoodRuleId,
			RoleLevel = val.RoleLevel,
			RoleMaxStar = val.RoleMaxStar
		};
		MapRogueModel.Instance.ResetGameInfo();
		MapRogueModel.Instance.RefreshGameInfo(gameInfo);
		RogueResOpDataNotify rogueResOpDataNotify = val.RogueResOpDataNotify;
		if (((rogueResOpDataNotify != null) ? rogueResOpDataNotify.RogueResOpDatas : null) != null)
		{
			MapRogueModel.Instance.GenerateOpList((IList<RogueResOpData>)val.RogueResOpDataNotify.RogueResOpDatas);
		}
		if (val.RogueResInstOptionsNotify != null)
		{
			RogueBattleModel.Instance?.InitOptionData(val.RogueResInstOptionsNotify);
		}
		if (val.RogueResGainDataTotalNotify != null)
		{
			RogueBattleModel.Instance?.InitGainData(val.RogueResGainDataTotalNotify);
		}
		if (val.RogueResFormations != null)
		{
			RogueBattleModel.Instance.InitFormationData(new List<RogueResFormation>((IEnumerable<RogueResFormation>)val.RogueResFormations));
		}
		RogueBattleModel.Instance.MaxRoleStar = val.RoleMaxStar;
	}

	private void OnRogueResGridDataUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResGridDataUpdateNotify val = (RogueResGridDataUpdateNotify)msg;
		MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
		if (gameInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<int, RogueResGridData> item in val.RogueResGridDataDict)
		{
			int key = item.Key;
			RogueResGridData value = item.Value;
			MapRogueModel.Instance.RefreshMapGridData(key, value);
		}
		if (val.HasPlayerIndex)
		{
			gameInfo.PlayerGridIndex = val.PlayerIndex;
		}
	}

	private void OnRogueResMoodUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResMoodUpdateNotify val = (RogueResMoodUpdateNotify)msg;
		if (MapRogueModel.Instance.GameInfo != null)
		{
			MapRogueModel.Instance.GameInfo.SetMood(val.Mood, val.EventType, null, null, val.IgnorePerformance);
			MapRogueModel.Instance.GameInfo.MoodRuleId = val.MoodRuleId;
		}
	}

	private void OnRogueResMoodRangeUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResMoodRangeUpdateNotify val = (RogueResMoodRangeUpdateNotify)msg;
		MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
		gameInfo?.SetMood(gameInfo.Mood, null, val.MinMood, val.MaxMood);
	}

	private void OnRogueResPlayerStatusUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResPlayerStatusUpdateNotify val = (RogueResPlayerStatusUpdateNotify)msg;
		MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
		if (gameInfo == null)
		{
			return;
		}
		gameInfo.InBattle = val.InBattle;
		if (gameInfo.IsEnd)
		{
			return;
		}
		if (val.InBattle)
		{
			if (gameInfo.HasBindView)
			{
				gameInfo.EnterBattleFlag = true;
				UiManager.Instance.CloseView(EUiViewName.MapRogueMainView);
			}
		}
		else if (!gameInfo.HasBindView)
		{
			UiManager.Instance.OpenView(EUiViewName.MapRogueMainView);
		}
		foreach (MapRogueOp allOpDatum in MapRogueModel.Instance.GetAllOpData())
		{
			allOpDatum.BattleStateUpdate(val.InBattle, gameInfo);
		}
		if (val.InBattle)
		{
			return;
		}
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true))
		{
			WorldEntity? entity = teamEntity.Entity;
			if (entity != null)
			{
				((Entity)entity).GetComponent<BaseSkillComponent>()?.StopAllSkills("RogueBattleStateUpdate");
			}
		}
	}

	private void OnRogueResTeamLevelUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResTeamLevelUpdateNotify val = (RogueResTeamLevelUpdateNotify)msg;
		if (MapRogueModel.Instance.GameInfo != null)
		{
			MapRogueModel.Instance.GameInfo.SetTeamLv(val.TeamLevel, val.EventType);
			MapRogueModel.Instance.SetRoleLevel(val.RoleLevel);
		}
	}

	[AsyncStateMachine(typeof(_003CRequestInstResultEnd_003Ed__11))]
	public UniTask RequestInstResultEnd()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestInstResultEnd_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestInstResultEnd_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestInstLeave()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		if (instanceId != 0)
		{
			ActivityPermanentRogueController.Instance.SetReturnToWorld(instanceId);
		}
		MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
		if (gameInfo != null)
		{
			gameInfo.IsEnd = true;
		}
		UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0), (Action<bool>)((bool success) =>
		{
			if (gameInfo != null)
			{
				gameInfo.IsEnd = success;
			}
			if (success)
			{
				MapRogueModel.Instance.ResetGameInfo();
			}
		}));
	}

	public void RequestBackToMap(Action<bool>? callback = null)
	{
		RogueResGridEventRequest val = RogueResGridEventRequest.Create();
		Net.Instance.Call((ERequestMessageId)16464, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			RogueResGridEventResponse val2 = (RogueResGridEventResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, (EResponseMessageId)28230);
				callback?.Invoke(obj: false);
			}
			else
			{
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	private void OnWorldDoneAndCloseLoading()
	{
		if (MapRogueModel.Instance.GameInfo != null && CheckInMapRogueInstance())
		{
			MapRogueModel.Instance.ExecuteOpDataList();
		}
	}

	private void OnRogueResOpDataUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResOpDataUpdateNotify val = (RogueResOpDataUpdateNotify)msg;
		if (MapRogueModel.Instance.GameInfo == null)
		{
			return;
		}
		foreach (int remove in val.Removes)
		{
			MapRogueModel.Instance.RemoveOpData(remove);
		}
		foreach (RogueResOpData update in val.Updates)
		{
			MapRogueModel.Instance.UpdateOpData(update);
		}
		foreach (RogueResOpData add in val.Adds)
		{
			MapRogueModel.Instance.AddOpData(add);
		}
		MapRogueModel.Instance.ExecuteOpDataList();
	}

	public void RequestMove(List<int> pathList, Action<bool>? callback = null)
	{
		RogueResMoveRequest val = RogueResMoveRequest.Create();
		MoveOp val2 = MoveOp.Create();
		val2.Paths.AddRange((IEnumerable<int>)pathList);
		val.MoveOp = val2;
		Net.Instance.Call((ERequestMessageId)26615, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			RogueResMoveResponse val3 = (RogueResMoveResponse)msg;
			if (val3 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val3.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, (EResponseMessageId)15952);
				callback?.Invoke(obj: false);
			}
			else
			{
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	public void RequestExecuteOp(int incId, int clientId, Action<bool>? callback = null)
	{
		RogueResOpDoneRequest val = RogueResOpDoneRequest.Create();
		val.IncId = incId;
		val.ClientSelectId = clientId;
		Net.Instance.Call((ERequestMessageId)27894, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			RogueResOpDoneResponse val2 = (RogueResOpDoneResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else
			{
				if ((int)val2.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, (EResponseMessageId)16584);
					callback?.Invoke(obj: false);
				}
				callback?.Invoke(obj: true);
				MapRogueModel.Instance.GameInfo?.SetInteractAvailable(EMapForbiddenTag.WaitExecuteOp, bAvailable: true);
			}
		}), 0);
	}

	public void RequestExecuteOpMultiSelect(int incId, List<int> clientIds, Action<bool>? callback = null)
	{
		RogueResOpDoneRequest val = RogueResOpDoneRequest.Create();
		val.IncId = incId;
		val.ClientSelectIds.AddRange((IEnumerable<int>)clientIds);
		Net.Instance.Call((ERequestMessageId)27894, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			RogueResOpDoneResponse val2 = (RogueResOpDoneResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else
			{
				if ((int)val2.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, (EResponseMessageId)16584);
					callback?.Invoke(obj: false);
				}
				callback?.Invoke(obj: true);
				MapRogueModel.Instance.GameInfo?.SetInteractAvailable(EMapForbiddenTag.WaitExecuteOp, bAvailable: true);
			}
		}), 0);
	}

	public bool CheckInMapRogueInstance()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 34)
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.MapRogueMainView, CanOpenMainView, "MapRogueController.CanOpenMainView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.MapRogueMainView, CanOpenMainView);
	}

	private bool CanOpenMainView(EUiViewName viewName, object param)
	{
		if (!CheckInMapRogueInstance())
		{
			return false;
		}
		MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
		if (gameInfo == null)
		{
			return false;
		}
		if (gameInfo.InBattle)
		{
			return false;
		}
		return true;
	}

	public void OpenRogueTipsView(ERogueTipsType type, string textId, string[]? textParam = null, Action? finishCallback = null)
	{
		RogueTipsData param = new RogueTipsData
		{
			TextId = textId,
			TextParam = (textParam ?? new string[0]),
			FinishCallback = finishCallback
		};
		if (type == ERogueTipsType.Normal)
		{
			UiManager.Instance.OpenView(EUiViewName.MapRogueFloatTipsAView, param);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.MapRogueFloatTipsBView, param);
		}
	}

	public void OpenRogueMenuView()
	{
		UiManager.Instance.OpenView(EUiViewName.RogueBattleMapSummaryView);
	}

	public void OpenRogueFetterView(int? fetterId = null)
	{
		RogueBattleMapSummeryOpenInfo param = new RogueBattleMapSummeryOpenInfo
		{
			TabName = EUiTabViewName.RogueBattleMapSummaryFettersTabView,
			FetterId = fetterId
		};
		UiManager.Instance.OpenView(EUiViewName.RogueBattleMapSummaryView, param);
	}

	public void OpenExploreEnd(bool exitToMap = false)
	{
		ExploreEndViewData exploreEndViewData = new ExploreEndViewData();
		exploreEndViewData.ExitToMap = exitToMap;
		UiManager.Instance.OpenView(EUiViewName.MapRogueExploreEndView, exploreEndViewData);
	}

	public void OpenExplore()
	{
		ExploreEndViewData param = new ExploreEndViewData();
		UiManager.Instance.OpenView(EUiViewName.MapRogueExploreView, param);
	}

	public void OpenMapHelpView()
	{
		UiManager.Instance.OpenView(EUiViewName.RogueBattleMapHelpView);
	}

	public static MapRogueController GetOrCreateInstance()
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
		_Instance = new MapRogueController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MapRogueController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
