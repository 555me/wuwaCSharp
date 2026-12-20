using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class FloroRanchController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendFloroRanchReStartRequest_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		public int subInstanceId;

		public FloroRanchController _003C_003E4__this;

		public int[] races;

		public int skillId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Expected Obj, but got Unknown
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchController floroRanchController = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01c0;
					}
					FloroRanchSettleRequest val2 = FloroRanchSettleRequest.Create();
					val2.ActivityId = activityId;
					val2.SubInsId = subInstanceId;
					val2.Settle = true;
					val3 = Net.Instance.CallAsync((ERequestMessageId)26792, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendFloroRanchReStartRequest_003Ed__26>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				FloroRanchSettleResponse val4 = (FloroRanchSettleResponse)val3.GetResult();
				if (val4 == null)
				{
					Log.Instance.Error((ELogModule)249, (ELogAuthor)59, "SendFloroRanchReStartRequest 失败", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if ((int)val4.ErrorCode == 0)
					{
						EFloroRanchActivityDataType activityDataType = FloroRanchModel.Instance.GetActivityDataType(activityId);
						FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData(activityDataType);
						if (val4.Win)
						{
							activityData.UpdateFloroRanchSubDungeonPass(subInstanceId);
						}
						activityData.ClearUnFinishedSubDungeonId();
						floroRanchController.SendFloroRanchStartPlayRequest(activityId, subInstanceId, races, skillId);
						UniTask val5 = TimerSystem.GameplayTimeInstance.Wait(1000f, (Stat)null);
						val = val5.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSendFloroRanchReStartRequest_003Ed__26>(ref val, ref this);
							return;
						}
						goto IL_01c0;
					}
					ErrorCodeController.Instance.OpenErrorCodeTipView(val4.ErrorCode, 23949);
				}
				goto end_IL_000e;
				IL_01c0:
				val.GetResult();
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

	private static FloroRanchController? _Instance;

	public static FloroRanchController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
		throw new NotImplementedException();
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityPastureGuide";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new FloroRanchActivityView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		FloroRanchActivityData floroRanchActivityData = new FloroRanchActivityData();
		EFloroRanchActivityDataType activityDataType = FloroRanchModel.Instance.GetActivityDataType(data.Id);
		FloroRanchModel.Instance.SetActivityData(activityDataType, floroRanchActivityData);
		return floroRanchActivityData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.FloroRanchUnlockTipView);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)16569, (Action<IMessage, CallbackStatus>)OnFloroRanchUpdatePlayerInfoNotify);
		Net.Instance.Register((ENotifyMessageId)21736, (Action<IMessage, CallbackStatus>)OnFloroRanchPlayGmInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)24460, (Action<IMessage, CallbackStatus>)OnFloroRanchPlayWeeklyEndNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)16569);
		Net.Instance.UnRegister((ENotifyMessageId)21736);
		Net.Instance.UnRegister((ENotifyMessageId)24460);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
	}

	private void OnFloroRanchUpdatePlayerInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected I4, but got Unknown
		FloroRanchUpdatePlayerInfoNotify val = (FloroRanchUpdatePlayerInfoNotify)msg;
		EFloroRanchActivityDataType activityDataType = FloroRanchModel.Instance.GetActivityDataType(val.ActivityId);
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData(activityDataType);
		if (activityData != null)
		{
			FloroConfigType floroCfgType = val.FloroCfgType;
			switch ((int)floroCfgType)
			{
			case 0:
				activityData.UpdateFloroRanchCardData(val.UnlockCard);
				break;
			case 4:
				activityData.UpdateFloroRanchToyData(val.UnlockToy);
				break;
			case 3:
				activityData.UpdateFloroRanchSkillData(val.UnlockSkill);
				break;
			case 2:
				activityData.UpdateFloroRanchTaskData(val.ConditionTask);
				break;
			case 1:
				activityData.UpdateFloroRanchRaceData(val.RaceUnLockInfo);
				break;
			case 5:
				activityData.UpdateFloroRanchDungeonUnLock(val.InsLockInfo);
				break;
			case 6:
				activityData.UpdateFloroRanchSubDungeon(val.FloroSubInsInfo);
				break;
			case 7:
				activityData.UpdateFloroRanchSubDungeonHistoryData(val.SubInfHistory);
				EventSystem.Instance.Emit(EEventName.FloroRanchSubInsHistoryUpdate);
				break;
			}
		}
	}

	public void SendFloroRanchStartPlayRequest(int activityId, int subInstanceId, int[]? races = null, int? skillId = null, Action<FloroRanchStartPlayResponse?>? callback = null)
	{
		FloroRanchStartPlayRequest val = FloroRanchStartPlayRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		if (races != null && skillId.HasValue)
		{
			val.Races.AddRange((IEnumerable<int>)races);
			val.SkillId = skillId.Value;
		}
		Net.Instance.Call((ERequestMessageId)24501, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchStartPlayResponse val2 = (FloroRanchStartPlayResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(null);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22241);
				callback?.Invoke(null);
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("SubInsId", val2.PlayInfo.SubInsId);
				buffer[1] = ("SkillId", val2.PlayInfo.Role.SKillData.SkillId);
				buffer[2] = ("Races", string.Join(",", (IEnumerable<int>)val2.PlayInfo.Races));
				buffer[3] = ("Stage", val2.PlayInfo.Stage);
				buffer[4] = ("Day", val2.PlayInfo.Day);
				instance.Info((ELogModule)249, (ELogAuthor)79, "弗洛洛牧场 游戏开始", (ReadOnlySpan<(string, object)>)buffer);
				FloroRanchGamePlayModel.Instance.InitGame(activityId, new List<int>((IEnumerable<int>)val2.PlayInfo.Races), val2.PlayInfo.Role.SKillData.SkillId, val2.PlayInfo.IsOver);
				EFloroRanchActivityDataType activityDataType = FloroRanchModel.Instance.GetActivityDataType(activityId);
				FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData(activityDataType);
				FloroRanchGamePlayModel.Instance.SetCurrentActivityData(activityData);
				FloroRanchGamePlayModel.Instance.EnterGame(val2);
				callback?.Invoke(val2);
				activityData.SetUnFinishedSubDungeonId(subInstanceId);
			}
		}), 0);
	}

	public void SendFloroRanchPlayNextDayRequest(int activityId, int subInstanceId, Action<FloroRanchPlayNextDayResponse?> callback)
	{
		FloroRanchPlayNextDayRequest val = FloroRanchPlayNextDayRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		Net.Instance.Call((ERequestMessageId)25545, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchPlayNextDayResponse val2 = (FloroRanchPlayNextDayResponse)msg;
			if (val2 == null)
			{
				callback(null);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15875);
				callback(null);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnFloroRanchNextDayTaskRefresh, (IReadOnlyList<FloroRanchPlayTask>)val2.Task);
				callback(val2);
			}
		}), 0);
	}

	public void FloroRanchPlayGachaRequest(int activityId, int subInstanceId, int cardId, int incId, Action<FloroRanchPlayGachaResponse?> callback)
	{
		FloroRanchPlayGachaRequest val = FloroRanchPlayGachaRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		val.CardId = cardId;
		val.IncId = incId;
		Net.Instance.Call((ERequestMessageId)16669, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchPlayGachaResponse response = (FloroRanchPlayGachaResponse)msg;
			if (response == null)
			{
				callback(null);
			}
			else if ((int)response.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 24263);
				callback(null);
			}
			else
			{
				UniTaskExtensions.ContinueWith(FloroRanchEntityActionSystem.AddEntities(new List<FloroRanchPlayUnit>((IEnumerable<FloroRanchPlayUnit>)response.GachaResult)), (Action)(() =>
				{
					callback(response);
				}));
			}
		}), 0);
	}

	public void FloroRanchPlayRefreshGachaRequest(int activityId, int subInstanceId, int incId, Action<FloroRanchPlayGachaRefreshResponse?> callback)
	{
		FloroRanchPlayGachaRefreshRequest val = FloroRanchPlayGachaRefreshRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		val.IncId = incId;
		Net.Instance.Call((ERequestMessageId)29637, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchPlayGachaRefreshResponse val2 = (FloroRanchPlayGachaRefreshResponse)msg;
			if (val2 == null)
			{
				callback(null);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27729);
				callback(null);
			}
			else
			{
				FloroRanchGamePlayModel.Instance.OnCurrencyChange(val2.CurCoin, val2.CurDiamond);
				callback(val2);
			}
		}), 0);
	}

	public void SendFloroRanchPlayShopBuyRequest(int activityId, int subInstanceId, int taskIncId, int id, int type, int goodIncId, Action<FloroRanchPlayShopBuyResponse?> callback)
	{
		FloroRanchPlayShopBuyRequest val = FloroRanchPlayShopBuyRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		val.BuyId = id;
		val.Type = (FloroRanchShopItemType)type;
		val.IncId = taskIncId;
		val.ItemIncId = goodIncId;
		Net.Instance.Call((ERequestMessageId)18788, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchPlayShopBuyResponse val2 = (FloroRanchPlayShopBuyResponse)msg;
			if (val2 == null)
			{
				callback(null);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21262);
				callback(null);
			}
			else
			{
				FloroRanchGamePlayModel.Instance.OnShopItemPurchased(val2);
				callback(val2);
			}
		}), 0);
	}

	public void SendFloroRanchPlayRefreshShopRequest(int activityId, int subInstanceId, int incId, Action<FloroRanchPlayRefreshShopResponse?> callback)
	{
		FloroRanchPlayRefreshShopRequest val = FloroRanchPlayRefreshShopRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		val.IncId = incId;
		Net.Instance.Call((ERequestMessageId)20375, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchPlayRefreshShopResponse val2 = (FloroRanchPlayRefreshShopResponse)msg;
			if (val2 == null)
			{
				callback(null);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24671);
				callback(null);
			}
			else
			{
				FloroRanchGamePlayModel.Instance.OnCurrencyChange(val2.CurCoin, val2.CurDiamond);
				callback(val2);
			}
		}), 0);
	}

	public void SendFloroRanchPlaySelectCardGroupRequest(int activityId, int subInstanceId, int[] cardIdList, Action<FloroRanchPlaySelectCardGroupResponse?> callback)
	{
		FloroRanchPlaySelectCardGroupRequest val = FloroRanchPlaySelectCardGroupRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		val.CardId.AddRange((IEnumerable<int>)cardIdList);
		Net.Instance.Call((ERequestMessageId)25794, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchPlaySelectCardGroupResponse response = (FloroRanchPlaySelectCardGroupResponse)msg;
			if (response != null)
			{
				if ((int)response.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 17960);
					callback(null);
				}
				else
				{
					UniTaskExtensions.ContinueWith(FloroRanchEntityActionSystem.AddEntities(new List<FloroRanchPlayUnit>((IEnumerable<FloroRanchPlayUnit>)response.NewPhantoms)), (Action)(() =>
					{
						callback(response);
					}));
				}
			}
		}), 0);
	}

	public void SendFloroRanchExecuteSkillPlayRequest(int activityId, int subInstanceId, Action<bool> callback)
	{
		FloroRanchExecuteSkillPlayRequest val = FloroRanchExecuteSkillPlayRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		Net.Instance.Call((ERequestMessageId)17873, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchExecuteSkillPlayResponse val2 = (FloroRanchExecuteSkillPlayResponse)msg;
			if (val2 == null)
			{
				callback(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25485);
				callback(obj: false);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnFloroRanchNextDayTaskRefresh, (IReadOnlyList<FloroRanchPlayTask>)val2.Task);
				callback(obj: true);
			}
		}), 0);
	}

	public void SendFloroRanchEventChoiceRequest(int activityId, int subInstanceId, int eventIncId, int choiceId, Action<FloroRanchEventChoiceResponse?> callback)
	{
		FloroRanchEventChoiceRequest val = FloroRanchEventChoiceRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		val.IncId = eventIncId;
		val.Choice = choiceId;
		Net.Instance.Call((ERequestMessageId)27285, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchEventChoiceResponse val2 = (FloroRanchEventChoiceResponse)msg;
			if (val2 == null)
			{
				callback(null);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25461);
				callback(null);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnFloroRanchNextDayTaskRefresh, (IReadOnlyList<FloroRanchPlayTask>)val2.Task);
				callback(val2);
			}
		}), 0);
	}

	public void SendFloroRanchPlayTributeRequest(int activityId, int subInstanceId, Action<FloroRanchPlayTributeResponse?> callback)
	{
		FloroRanchPlayTributeRequest val = FloroRanchPlayTributeRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		Net.Instance.Call((ERequestMessageId)28046, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchPlayTributeResponse val2 = (FloroRanchPlayTributeResponse)msg;
			if (val2 == null)
			{
				callback(null);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18169);
				callback(null);
			}
			else
			{
				FloroRanchGamePlayModel.Instance.OnTributeResult(val2);
				EventSystem.Instance.Emit(EEventName.OnFloroRanchNextDayTaskRefresh, (IReadOnlyList<FloroRanchPlayTask>)val2.Task);
				callback(val2);
			}
		}), 0);
	}

	public void SendFloroRanchPlayUnlimitedModeRequest(int activityId, int subInstanceId, Action<FloroRanchPlayUnlimitedModeResponse?>? callback = null)
	{
		FloroRanchPlayUnlimitedModeRequest val = FloroRanchPlayUnlimitedModeRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		Net.Instance.Call((ERequestMessageId)20892, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchPlayUnlimitedModeResponse val2 = (FloroRanchPlayUnlimitedModeResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(null);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23704);
				callback?.Invoke(null);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnFloroRanchInsertTask, (IReadOnlyList<FloroRanchPlayTask>)val2.Task);
				FloroRanchGamePlayModel.Instance.IsEndlessMode = true;
				FloroRanchGamePlayModel.Instance.CurStage = val2.CurStage;
				EventSystem.Instance.Emit(EEventName.OnFloroRanchStageInfoRefresh);
				callback?.Invoke(val2);
			}
		}), 0);
	}

	public void SendFloroRanchPlayRemoveUnitRequest(int activityId, int subInstanceId, int entityId, Action<FloroRanchPlayRemoveUnitResponse?> callback)
	{
		FloroRanchPlayRemoveUnitRequest val = FloroRanchPlayRemoveUnitRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		val.UnitIncId = entityId;
		Net.Instance.Call((ERequestMessageId)29225, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchPlayRemoveUnitResponse response = (FloroRanchPlayRemoveUnitResponse)msg;
			if (response == null)
			{
				callback(null);
			}
			else if ((int)response.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 28023);
				callback(null);
			}
			else
			{
				UniTaskExtensions.ContinueWith(FloroRanchEntityActionSystem.RemoveEntity(entityId), (Action)(() =>
				{
					FloroRanchGamePlayModel.Instance.OnCurrencyChange(response.CurCoin, response.CurDiamond);
					EventSystem.Instance.Emit(EEventName.OnFloroRanchInsertTask, (IReadOnlyList<FloroRanchPlayTask>)response.Task);
					callback(response);
				}));
			}
		}), 0);
	}

	public void SendFloroRanchSettleDataRequest(int activityId, int subInstanceId, Action<FloroRanchSettleDataResponse?> callback)
	{
		FloroRanchSettleDataRequest val = FloroRanchSettleDataRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		Net.Instance.Call((ERequestMessageId)23556, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchSettleDataResponse val2 = (FloroRanchSettleDataResponse)msg;
			if (val2 == null)
			{
				callback(null);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26844);
				callback(null);
			}
			else
			{
				callback(val2);
			}
		}), 0);
	}

	public void SendFloroRanchSettleRequest(int activityId, int subInstanceId, bool isSettle, Action<FloroRanchSettleResponse?> callback)
	{
		FloroRanchSettleRequest val = FloroRanchSettleRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		val.Settle = isSettle;
		Net.Instance.Call((ERequestMessageId)26792, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchSettleResponse val2 = (FloroRanchSettleResponse)msg;
			if (val2 == null)
			{
				callback(null);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23949);
				callback(null);
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("isWin", val2.Win);
				buffer[1] = ("subInstanceId", subInstanceId);
				instance.Info((ELogModule)248, (ELogAuthor)72, "副本结算", (ReadOnlySpan<(string, object)>)buffer);
				callback(val2);
				FloroRanchActivityData currentActivityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
				if (val2.Win)
				{
					currentActivityData?.UpdateFloroRanchSubDungeonPass(subInstanceId);
				}
				currentActivityData?.ClearUnFinishedSubDungeonId();
				EventSystem.Instance.Emit(EEventName.FloroRanchSettlement);
				FloroRanchGamePlayModel.Instance.GameEnd();
			}
		}), 0);
	}

	public void SendFloroRanchAbandonArchiveRequest(int activityId, int subInstanceId, Action<FloroRanchSettleResponse?> callback)
	{
		FloroRanchSettleRequest val = FloroRanchSettleRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		val.Settle = true;
		Net.Instance.Call((ERequestMessageId)26792, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchSettleResponse val2 = (FloroRanchSettleResponse)msg;
			if (val2 == null)
			{
				callback(null);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23949);
				callback(null);
			}
			else
			{
				EFloroRanchActivityDataType activityDataType = FloroRanchModel.Instance.GetActivityDataType(activityId);
				FloroRanchModel.Instance.GetActivityData(activityDataType)?.ClearUnFinishedSubDungeonId();
				EventSystem.Instance.Emit(EEventName.FloroRanchSettlement);
				callback(val2);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CSendFloroRanchReStartRequest_003Ed__26))]
	public UniTask SendFloroRanchReStartRequest(int activityId, int subInstanceId, int[] races, int skillId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CSendFloroRanchReStartRequest_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj.subInstanceId = subInstanceId;
		obj.races = races;
		obj.skillId = skillId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendFloroRanchReStartRequest_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendFloroRanchCloseTaskRequest(int activityId, int subInstanceId, int taskId, Action<FloroRanchCloseTaskResponse?>? callback = null)
	{
		FloroRanchCloseTaskRequest val = FloroRanchCloseTaskRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		val.TaskIncId = taskId;
		Net.Instance.Call((ERequestMessageId)26034, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchCloseTaskResponse val2 = (FloroRanchCloseTaskResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(null);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25883);
				callback?.Invoke(null);
			}
			else
			{
				callback?.Invoke(val2);
			}
		}), 0);
	}

	public void SendFloroRanchOutRequest(int activityId, int subInstanceId)
	{
		FloroRanchOutRequest val = FloroRanchOutRequest.Create();
		val.ActivityId = activityId;
		val.SubInsId = subInstanceId;
		Net.Instance.Call((ERequestMessageId)27742, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchOutResponse val2 = (FloroRanchOutResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25821);
			}
		}), 0);
	}

	private void OnFloroRanchPlayGmInfoUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FloroRanchPlayGmInfoUpdateNotify val = (FloroRanchPlayGmInfoUpdateNotify)msg;
	}

	private void OnFloroRanchPlayWeeklyEndNotify(IMessage? msg, CallbackStatus? _)
	{
		if (FloroRanchGamePlayModel.Instance.IsInGamePlay)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FloroRanchWeeklyEnd);
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				FloroRanchGamePlayModel.Instance.ExitGame(needSettle: false);
				UiManager.Instance.CloseView(EUiViewName.FloroRanchWeeklyMainView);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else if (UiManager.Instance.IsViewOpen(EUiViewName.FloroRanchWeeklyMainView))
		{
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.FloroRanchWeeklyEnd);
			confirmBoxDataNew2.FunctionMap[1] = () =>
			{
				UiManager.Instance.CloseView(EUiViewName.FloroRanchWeeklyMainView);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
		}
	}

	public void RequestTaskReward(int[] taskIds)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData();
		FloroRanchRewardTaskRequest val = new FloroRanchRewardTaskRequest();
		val.TaskIds.AddRange((IEnumerable<int>)taskIds);
		val.ActivityId = activityData.Id;
		Net.Instance.Call((ERequestMessageId)24016, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchRewardTaskResponse val2 = (FloroRanchRewardTaskResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24371);
				}
				else
				{
					activityData.UpdateTaskRewardStatus(new List<int>(taskIds));
				}
			}
		}), 0);
	}

	public void RequestMilestoneReward(int[] rewardIds)
	{
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData();
		FloroRanchRewardMilestoneRequest val = FloroRanchRewardMilestoneRequest.Create();
		val.ActivityId = activityData.Id;
		val.MilestoneIds.AddRange((IEnumerable<int>)rewardIds);
		Net.Instance.Call((ERequestMessageId)20598, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchRewardMilestoneResponse val2 = (FloroRanchRewardMilestoneResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18115);
				}
				activityData.UpdateFloroRanchMilestoneDataList(new List<int>(rewardIds));
			}
		}), 0);
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData(EFloroRanchActivityDataType.Normal, bShowLog: false);
		if (activityData != null)
		{
			FloroRanchActivity floroRanchParamConfig = activityData.GetFloroRanchParamConfig();
			if (floroRanchParamConfig.MilestoneItemId == configId)
			{
				activityData.UpdateFloroRanchMilestoneItemCount();
			}
			floroRanchParamConfig = activityData.GetFloroRanchParamConfig();
			if (floroRanchParamConfig.TechPointItem == configId)
			{
				EventSystem.Instance.Emit(EEventName.FloroRanchDataRedDot);
			}
		}
	}

	public void RequestUnlockTechPoint(int technologyId, Action<FloroRanchUnlockTechPointResponse> callback)
	{
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData();
		FloroRanchUnlockTechPointRequest val = FloroRanchUnlockTechPointRequest.Create();
		val.ActivityId = activityData.Id;
		val.TechPoint = technologyId;
		Net.Instance.Call((ERequestMessageId)20703, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchUnlockTechPointResponse val2 = (FloroRanchUnlockTechPointResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20874);
				}
				else
				{
					activityData.UpdateFloroRanchTechnologyData(technologyId);
					callback(val2);
				}
			}
		}), 0);
	}

	public void RequestComicRead()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData();
		if (activityData.GetIsReadComic())
		{
			return;
		}
		FloroRanchAnimationRequest val = new FloroRanchAnimationRequest();
		val.ActivityId = activityData.Id;
		Net.Instance.Call((ERequestMessageId)26309, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchAnimationResponse val2 = (FloroRanchAnimationResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16002);
				}
				else
				{
					activityData.ReadComic();
				}
			}
		}), 0);
	}

	public void RequestSubDungeonRead(int subDungeonId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData();
		FloroRanchFirstEnterRequest val = new FloroRanchFirstEnterRequest();
		val.ActivityId = activityData.Id;
		val.SubInsId = subDungeonId;
		Net.Instance.Call((ERequestMessageId)25007, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchFirstEnterResponse val2 = (FloroRanchFirstEnterResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15389);
				}
				else
				{
					activityData.UpdateFloroRanchSubDungeonRedDot(new List<int> { subDungeonId });
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
				}
			}
		}), 0);
	}

	public static FloroRanchController GetOrCreateInstance()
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
		_Instance = new FloroRanchController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FloroRanchController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
