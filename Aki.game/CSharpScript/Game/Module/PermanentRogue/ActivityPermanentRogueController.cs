using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.PermanentRogue;

[Controller(0)]
public class ActivityPermanentRogueController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityPermanentRogueController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityPermanentRogueController activityPermanentRogueController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = activityPermanentRogueController.OpenSeasonMainView().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnOpenSubView_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003COpenSeasonMainView_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_00d0;
				}
				int newSeasonId = ActivityPermanentRogueModel.Instance.GetNewSeasonId();
				if (!UiManager.Instance.IsViewOpen(EUiViewName.RogueSeasonEntranceView))
				{
					Log.Instance.Info((ELogModule)218, (ELogAuthor)78, "肉鸽赛季界面数据:", new ReadOnlySpan<(string, object)>(("seasonId:", (object)newSeasonId)));
					val = UiManager.Instance.OpenViewAsync(EUiViewName.RogueSeasonEntranceView, newSeasonId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenSeasonMainView_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_00d0;
				}
				result = true;
				goto end_IL_0007;
				IL_00d0:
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
	private struct _003CRequestRogueResLastInstInfo_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RogueResLastInstInfoResponse> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueResLastInstInfoResponse result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RogueResLastInstInfoRequest val = RogueResLastInstInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)29790, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRogueResLastInstInfo_003Ed__28>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueResLastInstInfoResponse val3 = (RogueResLastInstInfoResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 18335);
				}
				result = val3;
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
	private struct _003CRequestRogueResTalentSkillLevel_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int skillId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RogueResTalentSkillLevelRequest val = RogueResTalentSkillLevelRequest.Create();
					val.SkillId = skillId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)21757, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestRogueResTalentSkillLevel_003Ed__27>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueResTalentSkillLevelResponse val3 = (RogueResTalentSkillLevelResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 15004);
				}
				else
				{
					ActivityPermanentRogueModel.Instance.GetActivityData().UpgradeSkill(skillId, val3.Level);
					EventSystem.Instance.Emit(EEventName.RogueResTalentLevelUp, skillId);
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

	public int ActivityId;

	private int DungeonId;

	private bool IsFromRogue;

	private ActivityPermanentRogueData? ActivityData;

	private static ActivityPermanentRogueController? _Instance;

	public static ActivityPermanentRogueController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityRogue23Main";
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__6))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewPermanentRogue();
	}

	protected override ActivityPermanentRogueData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		ActivityData = new ActivityPermanentRogueData();
		return ActivityData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24683, (Action<IMessage, CallbackStatus>)OnRogueResIllustrationUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)24660, (Action<IMessage, CallbackStatus>)OnRogueResTaskUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)29934, (Action<IMessage, CallbackStatus>)OnRogueResCurrencyNotify);
		Net.Instance.Register((ENotifyMessageId)16750, (Action<IMessage, CallbackStatus>)OnRogueResEndingUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20861, (Action<IMessage, CallbackStatus>)OnRogueResCurrencyUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)29902, (Action<IMessage, CallbackStatus>)OnRogueResTotalShopItemUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)24327, (Action<IMessage, CallbackStatus>)OnRogueResTalentUnlockNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24683);
		Net.Instance.UnRegister((ENotifyMessageId)24660);
		Net.Instance.UnRegister((ENotifyMessageId)29934);
		Net.Instance.UnRegister((ENotifyMessageId)16750);
		Net.Instance.UnRegister((ENotifyMessageId)20861);
		Net.Instance.UnRegister((ENotifyMessageId)29902);
		Net.Instance.UnRegister((ENotifyMessageId)24327);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnCloseLoadingView, (Action)OnCloseLoading);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnCloseLoadingView, (Action)OnCloseLoading);
	}

	public new void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		GenericPromptController.Instance.ShowPromptByItsType(EPromptSubViewType.RogueResOpen);
	}

	private void OnCloseLoading()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (IsFromRogue)
		{
			IsFromRogue = false;
			Nullable config = ConfigRogueResDungeonConfigById.GetConfig(DungeonId, true);
			if (config.HasValue)
			{
				RogueResDungeonConfig value = config.Value;
				int seasonId = value.SeasonId;
				UiManager.Instance.OpenView(EUiViewName.RogueSeasonEntranceView, seasonId);
			}
		}
	}

	public void SetReturnToWorld(int dungeonId)
	{
		if (ConfigRogueResDungeonConfigById.GetConfig(dungeonId, true).HasValue)
		{
			DungeonId = dungeonId;
			IsFromRogue = true;
		}
	}

	public ActivityRogueData? GetCurrentActivityData()
	{
		if (!(ActivityModel.Instance.GetActivityById(ActivityId) is ActivityRogueData result))
		{
			return null;
		}
		return result;
	}

	private void OnRogueResIllustrationUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResIllustrationUpdateNotify updateData = (RogueResIllustrationUpdateNotify)msg;
		ActivityPermanentRogueModel.Instance.GetActivityData().UpdateIllustrateState(updateData);
	}

	public void RequestIllustrationAward(int[] configId)
	{
		RogueResIllustrationAwardRequest val = RogueResIllustrationAwardRequest.Create();
		val.ConfigIds.AddRange((IEnumerable<int>)configId);
		Net.Instance.Call((ERequestMessageId)19081, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			RogueResIllustrationAwardResponse val2 = (RogueResIllustrationAwardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24417);
				return;
			}
			if (val2.IsFull)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Text_EchoLimit_Text");
			}
			ActivityData.SetIllustratedRewardGot(configId);
			EventSystem.Instance.Emit(EEventName.PermanentRogueRewardUpdate);
			HashSet<int> hashSet = new HashSet<int>();
			List<int> list = new List<int>();
			int[] array = configId;
			foreach (int num in array)
			{
				RogueResCollection value = ConfigRogueResCollectionByIdKey.GetConfig(num, true).Value;
				list = ((value.Type == 0) ? ActivityData.GetTokenInSeason(num) : ((value.Type != 1) ? ActivityData.GetEventMapInSeason(num) : ActivityData.GetEventNormalInSeason(num)));
				foreach (int item in list)
				{
					hashSet.Add(item);
				}
			}
			foreach (int item2 in list)
			{
				EventSystem.Instance.Emit(EEventName.PermanentRogueSeasonRedDotUpdate, item2);
			}
		}), 0);
	}

	public void RequestTaskAward(int configId)
	{
		RogueResTaskAwardRequest val = RogueResTaskAwardRequest.Create();
		val.ConfigId = configId;
		Net.Instance.Call((ERequestMessageId)24834, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RogueResTaskAwardResponse val2 = (RogueResTaskAwardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29739);
			}
			else
			{
				ActivityPermanentRogueModel.Instance.GetActivityData().SetTaskRewardGot(configId);
				EventSystem.Instance.Emit(EEventName.PermanentRogueRewardUpdate);
			}
		}), 0);
	}

	public void RequestEnterDungeon(int dungeonId)
	{
		RogueResInstStartRequest val = RogueResInstStartRequest.Create();
		val.InstId = dungeonId;
		Net.Instance.Call((ERequestMessageId)21018, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RogueResInstStartResponse val2 = (RogueResInstStartResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29103);
			}
		}), 0);
	}

	private void OnRogueResTaskUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResTaskUpdateNotify updateData = (RogueResTaskUpdateNotify)msg;
		ActivityPermanentRogueModel.Instance.GetActivityData().UpdateTaskNotify(updateData);
	}

	private void OnRogueResCurrencyNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResCurrencyNotify val = (RogueResCurrencyNotify)msg;
		ActivityPermanentRogueModel.Instance.InitCurrency((IDictionary<int, int>)val.CurrencyDict);
	}

	private void OnRogueResCurrencyUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResCurrencyUpdateNotify val = (RogueResCurrencyUpdateNotify)msg;
		ActivityPermanentRogueModel.Instance.UpdateCurrency((IDictionary<int, int>)val.CurrencyUpdateDict, val.EventType);
	}

	private void OnRogueResTotalShopItemUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResTotalShopItemUpdateNotify val = (RogueResTotalShopItemUpdateNotify)msg;
		ActivityPermanentRogueModel.Instance.UpdateTotalShopItem(val.SeasonId, val.TotalShopItem);
	}

	private void OnRogueResTalentUnlockNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResTalentUnlockNotify val = (RogueResTalentUnlockNotify)msg;
		ActivityPermanentRogueModel.Instance.UpdateSkillTreeUnlockState(val.SkillId);
	}

	[AsyncStateMachine(typeof(_003CRequestRogueResTalentSkillLevel_003Ed__27))]
	public UniTask RequestRogueResTalentSkillLevel(int skillId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRogueResTalentSkillLevel_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.skillId = skillId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRogueResTalentSkillLevel_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestRogueResLastInstInfo_003Ed__28))]
	public UniTask<RogueResLastInstInfoResponse?> RequestRogueResLastInstInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRogueResLastInstInfo_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RogueResLastInstInfoResponse>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRogueResLastInstInfo_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRogueResEndingUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RogueResEndingUpdateNotify message = (RogueResEndingUpdateNotify)msg;
		ActivityPermanentRogueModel.Instance.GetActivityData().UpdateEndingNotify(message);
	}

	public void RequestRogueResEndingReward(int seasonId, int configId, int index)
	{
		RogueResEndingRewardRequest val = RogueResEndingRewardRequest.Create();
		val.SeasonId = seasonId;
		val.Index = index;
		Net.Instance.Call((ERequestMessageId)28009, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RogueResEndingRewardResponse val2 = (RogueResEndingRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17493);
			}
			else
			{
				ActivityPermanentRogueModel.Instance.SetEndingAwardData(configId);
				IActivityRewardViewData endingAwardViewData = ActivityPermanentRogueModel.Instance.GetEndingAwardViewData(seasonId);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, endingAwardViewData);
				EventSystem.Instance.Emit(EEventName.PermanentRogueSeasonRedDotUpdate, seasonId);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003COpenSeasonMainView_003Ed__31))]
	public UniTask<bool> OpenSeasonMainView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenSeasonMainView_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenSeasonMainView_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static ActivityPermanentRogueController GetOrCreateInstance()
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
		_Instance = new ActivityPermanentRogueController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityPermanentRogueController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
