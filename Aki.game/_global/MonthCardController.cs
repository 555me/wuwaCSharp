using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class MonthCardController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestMonthCardData_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MonthCardController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected Obj, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MonthCardController monthCardController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MonthCardRequest val = MonthCardRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)22235, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestMonthCardData_003Ed__2>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MonthCardResponse val3 = (MonthCardResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode == 0)
					{
						monthCardController.SetMonthCardRemainDays(val3.Days);
					}
					else
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 26286);
					}
				}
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

	private static MonthCardController? _Instance;

	public static MonthCardController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	private void SetMonthCardRemainDays(int value)
	{
		MonthCardModel.Instance.SetRemainDays(value);
		EventSystem.Instance.Emit(EEventName.ReceiveMonthCardDataEvent);
	}

	[AsyncStateMachine(typeof(_003CRequestMonthCardData_003Ed__2))]
	public UniTask RequestMonthCardData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestMonthCardData_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestMonthCardData_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTryOpenMonthCardRewardView()
	{
		TryOpenMonthCardRewardView();
	}

	private void OnLoadingNetDataDone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RequestMonthCardData());
	}

	private void OnReceiveDailyRewardNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		MonthCardDailyRewardNotify val = (MonthCardDailyRewardNotify)msg;
		int count = val.Count;
		int itemId = val.ItemId;
		int days = val.Days;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Count", count);
		buffer[1] = ("itemId", itemId);
		buffer[2] = ("remainDays", days);
		instance.Info((ELogModule)65, (ELogAuthor)38, "MonthCard:【月卡每日奖励】信息推送 - MonthCardDailyRewardNotify", (ReadOnlySpan<(string, object)>)buffer);
		TItem value = new TItem(new InventoryDefine.GetItemData(itemId, 0), count);
		MonthCardModel.Instance.ServerDailyReward = value;
		MonthCardModel.Instance.CanShowDailyRewardView = true;
		SetMonthCardRemainDays(days);
		TryOpenMonthCardRewardView(isInstantly: true);
	}

	private void OnMonthCardUse(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MonthCardUseNotify val = (MonthCardUseNotify)msg;
		int days = val.Days;
		Log.Instance.Info((ELogModule)65, (ELogAuthor)38, "MonthCard:【月卡购买通知】-MonthCardBuyNotify-信息推送", new ReadOnlySpan<(string, object)>(("remainDays", (object)days)));
		TItem value = new TItem(new InventoryDefine.GetItemData(val.ItemId, 0), val.Count);
		MonthCardModel.Instance.ServerOnceReward = value;
		if (MonthCardModel.Instance.GetRemainDays() < 0)
		{
			MonthCardModel.Instance.CanShowDailyRewardView = true;
		}
		SetMonthCardRemainDays(days);
		if (GameModeModel.Instance.WorldDoneAndLoadingClosed)
		{
			TItem? serverOnceReward = MonthCardModel.Instance.ServerOnceReward;
			int itemId = serverOnceReward.Value.ItemData.ItemId;
			if (itemId != 0)
			{
				RewardItemData item = new RewardItemData(itemId, serverOnceReward.Value.Count);
				List<RewardItemData> rewardItemDataList = new List<RewardItemData> { item };
				int monthCardRewardId = PayShopConfig.Instance.GetMonthCardRewardId();
				ItemRewardController.Instance.OpenCommonRewardView(monthCardRewardId, rewardItemDataList, TryOpenMonthCardRewardViewInShop);
			}
			else
			{
				TryOpenMonthCardRewardViewInShop();
			}
		}
	}

	private void TryOpenMonthCardRewardViewInShop()
	{
		if (MonthCardModel.Instance.CanShowDailyRewardView)
		{
			OpenMonthCardRewardView(isBySplashScreen: false);
		}
	}

	private void TryOpenMonthCardRewardView(bool isInstantly = false)
	{
		if (MonthCardModel.Instance.CanShowDailyRewardView)
		{
			SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.MonthCard, ESplashScreenType.Config, () =>
			{
				OpenMonthCardRewardView(isBySplashScreen: true);
			});
			SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask, isInstantly);
		}
	}

	private void OpenMonthCardRewardView(bool isBySplashScreen)
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.MonthCardRewardView))
		{
			UiManager.Instance.OpenView(EUiViewName.MonthCardRewardView, isBySplashScreen);
		}
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnItemUse, OnItemUse);
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnTryOpenMonthCardRewardView);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnItemUse, (Delegate)new Action<int, int>(OnItemUse));
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnTryOpenMonthCardRewardView);
	}

	private void OnItemUse(int configId, int itemNum)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo value = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(configId).Value;
		int? num = null;
		if (value.Parameters().TryGetValue(13, out var value2))
		{
			num = value2;
		}
		if (!num.HasValue && value.Parameters().TryGetValue(14, out var value3))
		{
			num = value3;
		}
		if (num.HasValue)
		{
			GenericPromptController.Instance.ShowPromptByCode("UseMonthCard");
		}
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28994, (Action<IMessage, CallbackStatus>)OnReceiveDailyRewardNotify);
		Net.Instance.Register((ENotifyMessageId)17882, (Action<IMessage, CallbackStatus>)OnMonthCardUse);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28994);
		Net.Instance.UnRegister((ENotifyMessageId)17882);
	}

	public static MonthCardController GetOrCreateInstance()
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
		_Instance = new MonthCardController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MonthCardController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
