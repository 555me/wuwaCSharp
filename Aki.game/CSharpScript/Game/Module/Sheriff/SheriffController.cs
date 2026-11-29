using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Sheriff.View;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Sheriff;

[Controller(0)]
public class SheriffController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnUiGameplayFinish_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int gameplayId;

		public int progressId;

		public int endingId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected Obj, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Expected Obj, but got Unknown
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					UiGamePlayRequest val = UiGamePlayRequest.Create();
					val.Type = (UiGamePlayType)9;
					val.GamePlayKey = $"{gameplayId}";
					val.GamePlayData = new UiGamePlayData();
					val.GamePlayData.SheriffInferenceData = new UiGameSheriffInferenceData();
					val.GamePlayData.SheriffInferenceData.ProgressId = progressId;
					val.GamePlayData.SheriffInferenceData.EndingId = endingId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)15059, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003COnUiGameplayFinish_003Ed__14>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UiGamePlayResponse val3 = (UiGamePlayResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorId != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorId, 21067);
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	public int ActivityId;

	public Dictionary<EFunctionType, int> ZoneConfigMap = new Dictionary<EFunctionType, int>();

	private static SheriffController? _Instance;

	public static SheriffController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiView_ActivitySkyEye";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new SheriffSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new SheriffActivityData();
	}

	public SheriffActivityData? GetActivityData()
	{
		if (!(ActivityModel.Instance.GetActivityById(ActivityId) is SheriffActivityData result))
		{
			return null;
		}
		return result;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, RequestSheriffZoneInfo);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, RequestSheriffZoneInfo);
		EventSystem.Instance.Add<IProto_NormalItem, int, int>(EEventName.OnCommonItemCountRefresh, OnCurrencyChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<EFunctionType, bool>(EEventName.OnFunctionOpenSet, RequestSheriffZoneInfo);
		EventSystem.Instance.Remove<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, RequestSheriffZoneInfo);
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountRefresh, (Delegate)new Action<IProto_NormalItem, int, int>(OnCurrencyChange));
	}

	private void OnCurrencyChange(IProto_NormalItem item, int count, int lastCount)
	{
		if (item.Id == SheriffModel.Instance.GetShopCurrencyId() && lastCount < count)
		{
			SheriffModel.Instance.ReArmShopRedDot();
		}
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)22311, (Action<IMessage, CallbackStatus>)OnSheriffAnomalyInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20770, (Action<IMessage, CallbackStatus>)OnSheriffCriminalUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)15627, (Action<IMessage, CallbackStatus>)OnSheriffZoneItemUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)22311);
		Net.Instance.UnRegister((ENotifyMessageId)20770);
		Net.Instance.UnRegister((ENotifyMessageId)15627);
	}

	public void OpenAnalysisClueView(int questionId)
	{
		UiManager.Instance.OpenView(EUiViewName.SheriffMainView, questionId);
	}

	[AsyncStateMachine(typeof(_003COnUiGameplayFinish_003Ed__14))]
	public UniTask<bool> OnUiGameplayFinish(int gameplayId, int progressId, int endingId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COnUiGameplayFinish_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.gameplayId = gameplayId;
		obj.progressId = progressId;
		obj.endingId = endingId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnUiGameplayFinish_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSheriffAnomalyInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SheriffAnomalyInfoUpdateNotify val = (SheriffAnomalyInfoUpdateNotify)msg;
		SheriffModel.Instance.UpdateAnomalyInfo((IReadOnlyList<SheriffAnomalyInfo>)val.AnomalyInfos);
		SheriffModel.Instance.CheckNeedOpenReportPop();
	}

	private void OnSheriffCriminalUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SheriffCriminalUpdateNotify val = (SheriffCriminalUpdateNotify)msg;
		SheriffModel.Instance.UpdateCriminalInfo((IEnumerable<SheriffCriminalInfo>)val.CriminalInfos);
	}

	private void OnSheriffZoneItemUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SheriffZoneItemUpdateNotify val = (SheriffZoneItemUpdateNotify)msg;
		SheriffModel.Instance.UpdateZoneItemCount(val.ZoneId, (int)val.ItemCount);
		EventSystem.Instance.Emit(EEventName.RefreshGoods, 0, SheriffModel.Instance.ShopId, 0);
	}

	private void RequestSheriffZoneInfo(EFunctionType id, bool isOpen)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (ZoneConfigMap.Count == 0)
		{
			foreach (SheriffZone item in SheriffConfig.Instance.GetZoneConfigAll())
			{
				SheriffZone current = item;
				ZoneConfigMap[(EFunctionType)current.AnomalyFuncId] = current.Id;
			}
		}
		if (!ZoneConfigMap.ContainsKey(id) || !isOpen)
		{
			return;
		}
		SheriffZoneInfoRequest val = SheriffZoneInfoRequest.Create();
		int num = ZoneConfigMap[id];
		val.ZoneIds.Add(num);
		Net.Instance.Call((ERequestMessageId)22828, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			SheriffZoneInfoResponse val2 = (SheriffZoneInfoResponse)msg;
			if (!ErrorCodeController.Instance.CheckErrorCode(val2.ErrorCode, (EResponseMessageId)16096))
			{
				SheriffModel.Instance.UpdateZoneInfo((IEnumerable<SheriffZoneInfo>)val2.ZoneInfos);
			}
		}), 0);
	}

	public void ReadTerminalFirstOpenRedDot()
	{
		GetActivityData()?.ReadTerminalFirstOpenRedDot();
	}

	public void OpenSheriffMap(SheriffMapPanelParam? panelParams = null)
	{
		GetActivityData()?.ReadRedDot();
		SheriffMapPanelParam sheriffMapPanelParam = panelParams ?? new SheriffMapPanelParam();
		if (!sheriffMapPanelParam.TabType.HasValue)
		{
			sheriffMapPanelParam.TabType = ESheriffMainTabType.Event;
		}
		if (!sheriffMapPanelParam.TargetMarkId.HasValue)
		{
			switch (sheriffMapPanelParam.TabType)
			{
			case ESheriffMainTabType.Event:
				sheriffMapPanelParam.TargetMarkId = SheriffModel.Instance.GetTargetAnomalyMarkId();
				break;
			case ESheriffMainTabType.Quest:
			{
				SheriffQuestState questState = SheriffModel.Instance.GetQuestState(1, ESheriffQuestType.POI);
				sheriffMapPanelParam.TargetMarkId = SheriffModel.Instance.GetTargetMapMarkIdByQuestIds(questState.TotalList);
				if (sheriffMapPanelParam.TargetMarkId == 0)
				{
					SheriffQuestState questState2 = SheriffModel.Instance.GetQuestState(1, ESheriffQuestType.Branch);
					sheriffMapPanelParam.TargetMarkId = SheriffModel.Instance.GetTargetMapMarkIdByQuestIds(questState2.TotalList);
				}
				break;
			}
			}
		}
		WorldMapViewOpenParams mapOpenParam = new WorldMapViewOpenParams
		{
			MarkType = EMarkType.SheriffAnomaly,
			MarkId = sheriffMapPanelParam.TargetMarkId,
			IsNotFocal = true,
			IsNotFocusTween = true,
			SkipToExtraUiName = EWorldMapExtraUiPanelName.SheriffMapPanel,
			SkipToExtraUiParam = sheriffMapPanelParam
		};
		WorldMapController.Instance.OpenExtraUi(EWorldMapExtraUiPanelName.SheriffMapPanel, mapOpenParam, sheriffMapPanelParam);
	}

	public void OpenDetailClueFromQuestPanel()
	{
		SheriffShowClueViewPopInfo param = new SheriffShowClueViewPopInfo
		{
			AnomalyId = SheriffModel.Instance.LastCacheAnomaly,
			ClueId = SheriffModel.Instance.LastCacheClue
		};
		UiManager.Instance.OpenView(EUiViewName.SheriffShowClueViewPop, param);
	}

	public void OpenAnomalyConditionView(int anomalyId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		Nullable anomalyConfigById = SheriffConfig.Instance.GetAnomalyConfigById(anomalyId);
		if (!anomalyConfigById.HasValue)
		{
			return;
		}
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		ConditionConfig instance = ConditionConfig.Instance;
		SheriffAnomaly value = anomalyConfigById.Value;
		int[] groupConditionIds = instance.GetGroupConditionIds(value.UnlockConditionGroupId);
		if (groupConditionIds == null)
		{
			return;
		}
		int[] array = groupConditionIds;
		foreach (int conditionId in array)
		{
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId);
			if (!conditionConfig.HasValue)
			{
				continue;
			}
			int accessType = -1;
			Condition value2 = conditionConfig.Value;
			if (string.IsNullOrEmpty(value2.Description))
			{
				continue;
			}
			value2 = conditionConfig.Value;
			if (value2.AccessId > 0)
			{
				GetWayConfig instance2 = GetWayConfig.Instance;
				value2 = conditionConfig.Value;
				Nullable configById = instance2.GetConfigById(value2.AccessId);
				int num;
				if (!configById.HasValue)
				{
					num = -1;
				}
				else
				{
					AccessPath valueOrDefault = configById.GetValueOrDefault();
					num = valueOrDefault.SkipName;
				}
				accessType = num;
			}
			ActivityConditionData activityConditionData = new ActivityConditionData
			{
				ConditionId = conditionId
			};
			value2 = conditionConfig.Value;
			activityConditionData.ConditionTextId = value2.Description;
			activityConditionData.IsFinished = false;
			value2 = conditionConfig.Value;
			activityConditionData.AccessId = value2.AccessId;
			activityConditionData.AccessType = accessType;
			ActivityConditionData item = activityConditionData;
			list.Add(item);
		}
		value = anomalyConfigById.Value;
		ConditionGroupData param = new ConditionGroupData(value.UnlockConditionGroupId, list);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}

	public void OpenSheriffReportPop(int criminalId, bool bothPage)
	{
		SheriffReportPopViewParam param = new SheriffReportPopViewParam
		{
			CriminalId = criminalId,
			BothPage = bothPage
		};
		UiManager.Instance.OpenView(EUiViewName.SheriffReportPop, param);
	}

	public static SheriffController GetOrCreateInstance()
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
		_Instance = new SheriffController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SheriffController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
