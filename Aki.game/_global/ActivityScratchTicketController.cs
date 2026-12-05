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
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class ActivityScratchTicketController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenScratchTicketMainView_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ae;
				}
				ScratchTicketData scratchTicketData = ActivityScratchTicketModel.Instance.GetScratchTicketData();
				if (scratchTicketData != null)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.ScratchTicketMainView, scratchTicketData).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenScratchTicketMainView_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_00ae;
				}
				Log.Instance.Error((ELogModule)244, (ELogAuthor)59, "scratchTicketData为空，无法打开", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_0007;
				IL_00ae:
				result = val.GetResult().HasValue;
				end_IL_0007:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendScratchCardActivityInfoRequest_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private ScratchTicketData _003CscratchTicketData_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Expected Obj, but got Unknown
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				}
				_003CscratchTicketData_003E5__2 = ActivityScratchTicketModel.Instance.GetScratchTicketData();
				if (_003CscratchTicketData_003E5__2 != null)
				{
					ScratchCardActivityInfoRequest val2 = ScratchCardActivityInfoRequest.Create();
					val2.ActivityId = _003CscratchTicketData_003E5__2.Id;
					val = Net.Instance.CallAsync((ERequestMessageId)27153, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendScratchCardActivityInfoRequest_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00a6;
				}
				result = false;
				goto end_IL_0007;
				IL_00a6:
				ScratchCardActivityInfoResponse val3 = (ScratchCardActivityInfoResponse)val.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.Error != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Error, 15806);
					result = false;
				}
				else if (val3.Info == null)
				{
					result = false;
				}
				else
				{
					_003CscratchTicketData_003E5__2.InitData(val3.Info);
					result = true;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CscratchTicketData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CscratchTicketData_003E5__2 = null;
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

	private static ActivityScratchTicketController? _Instance;

	public static ActivityScratchTicketController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ScratchoffTicketMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ScratchTicketActivityView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ScratchTicketData scratchTicketData = new ScratchTicketData();
		ActivityScratchTicketModel.Instance.SetScratchTicketData(scratchTicketData);
		return scratchTicketData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003COpenScratchTicketMainView_003Ed__5))]
	public static UniTask<bool> OpenScratchTicketMainView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenScratchTicketMainView_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenScratchTicketMainView_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)16808, (Action<IMessage, CallbackStatus>)OnScratchCardCountInfoNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)16808);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
	}

	private void OnScratchCardCountInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ScratchCardCountInfoNotify message = (ScratchCardCountInfoNotify)msg;
		ActivityScratchTicketModel.Instance.OnScratchCardCountInfoNotify(message);
	}

	public void SendScratchCardRewardRequest(int roundId, int index, Action<EScratchTicketRewardType, int, List<ScratchTicketRoundResult>, List<RewardItemData>> callback)
	{
		ScratchCardRewardRequest val = ScratchCardRewardRequest.Create();
		val.RoundId = roundId;
		val.Index = index;
		Net.Instance.Call((ERequestMessageId)23653, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ScratchCardRewardResponse val2 = (ScratchCardRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.Error != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Error, 15806);
				}
				else
				{
					ActivityScratchTicketModel.Instance.OnScratchCardRewardResponse(index, roundId, val2, callback);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CSendScratchCardActivityInfoRequest_003Ed__12))]
	public UniTask<bool> SendScratchCardActivityInfoRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSendScratchCardActivityInfoRequest_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendScratchCardActivityInfoRequest_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		ScratchTicketData scratchTicketData = ActivityScratchTicketModel.Instance.GetScratchTicketData();
		if (scratchTicketData != null && configId == scratchTicketData.GetCostItemId())
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, scratchTicketData.Id);
		}
	}

	public void ShowScratchTicketRewardTip(List<RewardItemData> rewardItemDataList)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (rewardItemDataList.Count >= 1)
		{
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(rewardItemDataList[0].ConfigId);
			if (itemConfigData != null)
			{
				string text = itemConfigData.IconSmall + "/";
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(itemConfigData.Name, (string)null);
				Nullable itemQualityConfig = InventoryConfig.Instance.GetItemQualityConfig(itemConfigData.QualityId);
				GenericPromptController instance = GenericPromptController.Instance;
				object[] array = new object[4] { text, null, null, null };
				QualityInfo value = itemQualityConfig.Value;
				array[1] = value.TextColor;
				array[2] = localTextNew;
				array[3] = rewardItemDataList[0].Count.ToString();
				instance.ShowPromptByCode("ScratchCardRewardTips", array);
			}
		}
	}

	public static ActivityScratchTicketController GetOrCreateInstance()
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
		_Instance = new ActivityScratchTicketController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityScratchTicketController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
