using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

[Controller(0)]
public class TotalTopUpController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestScoreInfoAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public TotalTopUpController _003C_003E4__this;

		public int timeoutMs;

		private TotalTopUpData _003Cdata_003E5__2;

		private int _003CactId_003E5__3;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Expected Obj, but got Unknown
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUpController totalTopUpController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00de;
				}
				_003Cdata_003E5__2 = totalTopUpController.GetSingleActivityData();
				if (_003Cdata_003E5__2 != null && !_003Cdata_003E5__2.HasRequestedScoreInfo)
				{
					_003CactId_003E5__3 = _003Cdata_003E5__2.Id;
					TotalTopUpUtil.Debug("发送请求更新积分信息", default(ReadOnlySpan<(string, object)>));
					TotalTopUpScoreInfoRequest val2 = TotalTopUpScoreInfoRequest.Create();
					val2.ActivityId = _003CactId_003E5__3;
					val = Net.Instance.CallAsync((ERequestMessageId)29365, (IMessage)(object)val2, timeoutMs).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestScoreInfoAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00de;
				}
				result = true;
				goto end_IL_000e;
				IL_00de:
				TotalTopUpScoreInfoResponse val3 = (TotalTopUpScoreInfoResponse)val.GetResult();
				if (val3 == null || (int)val3.ErrorCode != 0)
				{
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("ActivityId", _003CactId_003E5__3);
					buffer[1] = ("ErrorCode", ((object)((val3 != null) ? new Nullable(val3.ErrorCode) : ((Nullable)null))) ?? ((object)(ErrorCode)3));
					TotalTopUpUtil.Error("请求积分信息失败", buffer);
					ErrorCodeController.Instance.OpenErrorCodeTipView((ErrorCode)((val3 == null) ? 3 : ((int)val3.ErrorCode)), 29365);
					result = false;
				}
				else
				{
					_003Cdata_003E5__2.UpdateGoodsScore((IEnumerable<TotalTopUpScoreInfo>)val3.Infos);
					result = true;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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

	private static TotalTopUpController? _Instance;

	public static TotalTopUpController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23378, (Action<IMessage, CallbackStatus>)OnTotalTopUpUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)28888, (Action<IMessage, CallbackStatus>)OnRewardNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23378);
		Net.Instance.UnRegister((ENotifyMessageId)28888);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnViewDone, (Delegate)new Action<EUiViewName, UiViewBase>(OnShopViewOpen));
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnViewDone, (Delegate)new Action<EUiViewName, UiViewBase>(OnShopViewOpen));
	}

	private void OnShopViewOpen(EUiViewName viewName, UiViewBase viewBase)
	{
		if (!(viewName != EUiViewName.PayShopRootView))
		{
			TotalTopUpData singleActivityData = GetSingleActivityData();
			if (singleActivityData != null)
			{
				singleActivityData.HasRequestedScoreInfo = false;
				TotalTopUpUtil.Debug("商店界面关闭，重置积分信息请求状态", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	public TotalTopUpData? GetSingleActivityData()
	{
		int type = 83;
		List<ActivityBaseData> activitiesByType = ActivityModel.Instance.GetActivitiesByType(type);
		if (activitiesByType == null || activitiesByType.Count <= 0)
		{
			return null;
		}
		if (activitiesByType.Count > 1)
		{
			Log.Instance.Error((ELogModule)323, (ELogAuthor)96, $"multiple data found: {activitiesByType.Count}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		ActivityBaseData activityBaseData = activitiesByType[0];
		if (activityBaseData == null)
		{
			return null;
		}
		if (!activityBaseData.CheckIfInOpenTime())
		{
			return null;
		}
		return activityBaseData as TotalTopUpData;
	}

	private void OnTotalTopUpUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TotalTopUpActivityInfoNotify val = (TotalTopUpActivityInfoNotify)msg;
		TotalTopUpUtil.Debug("收到Activity Info Notify", default(ReadOnlySpan<(string, object)>));
		if (val.TotalTopUpActivityInfo != null)
		{
			TotalTopUpData singleActivityData = GetSingleActivityData();
			if (singleActivityData != null)
			{
				singleActivityData.InitData(val.TotalTopUpActivityInfo, singleActivityData.Id);
				EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, singleActivityData.Id);
			}
		}
	}

	private void OnRewardNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TotalTopUpRewardNotify val = (TotalTopUpRewardNotify)msg;
		List<int> list = new List<int>();
		foreach (TotalTopUpRewardInfo item in val.TotalTopUpRewardInfo)
		{
			list.Add(item.Id);
		}
		TotalTopUpUtil.Debug("收到奖励通知", ("RewardId", (object)string.Join(",", list)));
		TotalTopUpData singleActivityData = GetSingleActivityData();
		if (singleActivityData != null)
		{
			singleActivityData.UpdateReward((IEnumerable<TotalTopUpRewardInfo>)val.TotalTopUpRewardInfo);
			EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, singleActivityData.Id);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, singleActivityData.Id);
		}
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		if (!IsActivity37View(data))
		{
			return "UiView_CumulativeRechargeMain";
		}
		return "UiItem_CumulativeRecharge37Main";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		if (!IsActivity37View(data))
		{
			return new TotalTopUpView();
		}
		return new TotalTopUp37View();
	}

	private bool IsActivity37View(ActivityBaseData data)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = TotalTopUpConfig.Instance?.GetViewConfigByActivityId(data.Id);
		if (!val.HasValue)
		{
			return false;
		}
		TotalTopUpViewConfig valueOrDefault = val.GetValueOrDefault();
		return valueOrDefault.ViewType == 1;
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		TotalTopUpData totalTopUpData = new TotalTopUpData();
		if (data.TotalTopUpActivityInfo != null)
		{
			totalTopUpData.InitData(data.TotalTopUpActivityInfo, data.Id);
		}
		return totalTopUpData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return (UiManager.Instance.GetViewByName(EUiViewName.TotalTopUpPickRoleRewardView)?.OpenParam as TotalTopUpPickRoleViewModel)?.IsFromActivity ?? false;
	}

	public void RequestClaim(int rewardId, int? selectId = null)
	{
		TotalTopUpUtil.Debug("发送请求领取奖励", default(ReadOnlySpan<(string, object)>));
		TotalTopUpRewardRequest val = TotalTopUpRewardRequest.Create();
		val.TotalTopUpRewardId = rewardId;
		if (selectId.HasValue)
		{
			val.SelectedId.Add(selectId.Value);
		}
		Net.Instance.Call((ERequestMessageId)19078, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			TotalTopUpRewardResponse val2 = (TotalTopUpRewardResponse)msg;
			if (val2 == null || (int)val2.ErrorCode != 0)
			{
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("RewardId", rewardId);
				buffer[1] = ("ErrorCode", ((object)((val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null))) ?? ((object)(ErrorCode)3));
				TotalTopUpUtil.Error("领取奖励失败", buffer);
				ErrorCodeController.Instance.OpenErrorCodeTipView((ErrorCode)((val2 == null) ? 3 : ((int)val2.ErrorCode)), 19078);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestScoreInfoAsync_003Ed__15))]
	public UniTask<bool> RequestScoreInfoAsync(int timeoutMs = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestScoreInfoAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.timeoutMs = timeoutMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestScoreInfoAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int GetGoodsScore(int id)
	{
		TotalTopUpData singleActivityData = GetSingleActivityData();
		if (singleActivityData == null)
		{
			return 0;
		}
		if (!singleActivityData.GoodsScoreMap.TryGetValue(id, out var value))
		{
			return 0;
		}
		return value;
	}

	public int GetRechargeItemScore(int id)
	{
		TotalTopUpData singleActivityData = GetSingleActivityData();
		if (singleActivityData == null)
		{
			return 0;
		}
		if (!singleActivityData.RechargeItemMap.TryGetValue(id, out var value))
		{
			return 0;
		}
		return value;
	}

	public bool CheckCurrentTotalUpRunning()
	{
		return GetSingleActivityData()?.CheckIfInOpenTime() ?? false;
	}

	public void SkipToCurrentActivityView()
	{
		TotalTopUpData singleActivityData = GetSingleActivityData();
		if (singleActivityData == null)
		{
			TotalTopUpUtil.Error("跳转累计充值活动界面失败，找不到活动数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SkipTaskManager.Run(ESkipName.SkipToActivity, singleActivityData.Id);
	}

	public void SkipToPayShop(PayShopDefine.EPayShopTabType shopId, int tabIndex)
	{
		if (!TryResumePreviousView(EUiViewName.CommonActivityView, EUiViewName.PayShopRootView, Callback))
		{
			object[] array = new object[2];
			int num = (int)shopId;
			array[0] = num.ToString();
			array[1] = tabIndex.ToString();
			SkipTaskManager.Run(ESkipName.SkipTaskPayShopToSpecifyTab, array);
		}
		void Callback(UiViewBase view)
		{
			if (view is PayShopRootView payShopRootView)
			{
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ShopId", (int)shopId);
				buffer[1] = ("TabIndex", tabIndex);
				TotalTopUpUtil.Debug("恢复商业化商城界面到指定Tab", buffer);
				payShopRootView.SwitchPayShopTabItem(shopId, tabIndex);
			}
		}
	}

	public bool TryResumePreviousView(EUiViewName fromViewName, EUiViewName toViewName, Action<UiViewBase> callbackBeforeClose)
	{
		UiViewBase uiViewBase = UiModel.Instance.PeekNormalView();
		if (uiViewBase == null || uiViewBase.ViewInfo.Name != fromViewName)
		{
			return false;
		}
		UiViewBase uiViewBase2 = UiModel.Instance.PeekNormalView(1);
		if (uiViewBase2 == null || uiViewBase2.ViewInfo.Name != toViewName)
		{
			return false;
		}
		callbackBeforeClose?.Invoke(uiViewBase2);
		uiViewBase.CloseMe();
		return true;
	}

	public string GetCurrentScoreIconPath()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		TotalTopUpData singleActivityData = GetSingleActivityData();
		if (singleActivityData == null)
		{
			return string.Empty;
		}
		ref Nullable viewConfig = ref singleActivityData.ViewConfig;
		object obj;
		if (!viewConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			TotalTopUpViewConfig valueOrDefault = viewConfig.GetValueOrDefault();
			obj = valueOrDefault.ScoreIcon;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public string GetCurrentEnterResourcesId()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		TotalTopUpData singleActivityData = GetSingleActivityData();
		if (singleActivityData == null)
		{
			return string.Empty;
		}
		ref Nullable viewConfig = ref singleActivityData.ViewConfig;
		object obj;
		if (!viewConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			TotalTopUpViewConfig valueOrDefault = viewConfig.GetValueOrDefault();
			obj = valueOrDefault.EnterResourcesId;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public string GetCurrentTagResourcesId()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		TotalTopUpData singleActivityData = GetSingleActivityData();
		if (singleActivityData == null)
		{
			return string.Empty;
		}
		ref Nullable viewConfig = ref singleActivityData.ViewConfig;
		object obj;
		if (!viewConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			TotalTopUpViewConfig valueOrDefault = viewConfig.GetValueOrDefault();
			obj = valueOrDefault.TagResourcesId;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static TotalTopUpController GetOrCreateInstance()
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
		_Instance = new TotalTopUpController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TotalTopUpController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
