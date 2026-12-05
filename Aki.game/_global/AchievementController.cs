using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class AchievementController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestAchievementBasicInfo_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					AchievementInfoRequest val = AchievementInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)22315, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestAchievementBasicInfo_003Ed__11>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AchievementInfoResponse response = (AchievementInfoResponse)val2.GetResult();
				AchievementModel.Instance.PhraseBaseData(response);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestUpdateAchievementInfo_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					AchievementUpdateRequest val = AchievementUpdateRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)28975, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestUpdateAchievementInfo_003Ed__12>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AchievementUpdateResponse val3 = (AchievementUpdateResponse)val2.GetResult();
				if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 22115);
				}
				else
				{
					AchievementModel.Instance.PhraseUpdateData(val3);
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

	private bool AchievementPopViewShowState = true;

	private static AchievementController? _Instance;

	public static AchievementController Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		OnRegisterNetEvent();
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		OnUnRegisterNetEvent();
		return true;
	}

	protected void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Add(EEventName.BattleViewActiveSequenceFinish, (Action)OnBattleViewShow);
		EventSystem.Instance.Add<IReadOnlyList<int>, IReadOnlyList<int>, IReadOnlyList<int>, int, int>(EEventName.TsSyncAchievementFinish, TsSyncAchievementFinish);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Remove(EEventName.BattleViewActiveSequenceFinish, (Action)OnBattleViewShow);
		EventSystem.Instance.Remove(EEventName.TsSyncAchievementFinish, (Delegate)new Action<IReadOnlyList<int>, IReadOnlyList<int>, IReadOnlyList<int>, int, int>(TsSyncAchievementFinish));
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29757, (Action<IMessage, CallbackStatus>)OnAchievementProgressNotify);
		Net.Instance.Register((ENotifyMessageId)18514, (Action<IMessage, CallbackStatus>)OnAchievementGroupProgressNotify);
		Net.Instance.Register((ENotifyMessageId)29111, (Action<IMessage, CallbackStatus>)OnAchievementListProgressNotify);
		Net.Instance.Register((ENotifyMessageId)20230, (Action<IMessage, CallbackStatus>)OnAchievementCountChangeNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29757);
		Net.Instance.UnRegister((ENotifyMessageId)18514);
		Net.Instance.UnRegister((ENotifyMessageId)29111);
		Net.Instance.UnRegister((ENotifyMessageId)20230);
	}

	public void OpenAchievementMainView()
	{
		UiManager.Instance.OpenView(EUiViewName.AchievementMainView);
	}

	public void ChangeAchievementPopViewShowState()
	{
		AchievementPopViewShowState = !AchievementPopViewShowState;
	}

	public void OpenAchievementDetailView(int categoryId, int? groupId, int achievementId = -1)
	{
		AchievementGroupData achievementGroupData = AchievementModel.Instance.GetAchievementGroupData(groupId);
		AchievementCategoryData category = AchievementModel.Instance.GetCategory(categoryId);
		AchievementModel.Instance.CurrentSelectCategory = category;
		AchievementModel.Instance.CurrentSelectGroup = achievementGroupData;
		AchievementModel.Instance.AchievementSearchState = false;
		AchievementModel.Instance.CurrentSelectAchievementId = achievementId;
		AchievementModel.Instance.CurrentSearchText = "";
		UiManager.Instance.OpenView(EUiViewName.AchievementDetailView);
	}

	private void OnLoadingNetDataDone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RequestAchievementBasicInfo();
	}

	[AsyncStateMachine(typeof(_003CRequestAchievementBasicInfo_003Ed__11))]
	private UniTask RequestAchievementBasicInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestAchievementBasicInfo_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestAchievementBasicInfo_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestUpdateAchievementInfo_003Ed__12))]
	public UniTask RequestUpdateAchievementInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestUpdateAchievementInfo_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestUpdateAchievementInfo_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestGetAchievementReward(bool isGroup, int id)
	{
		AchievementReceiveRequest val = AchievementReceiveRequest.Create();
		val.Id = id;
		val.IsGroupId = isGroup;
		Net.Instance.Call((ERequestMessageId)16062, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			AchievementReceiveResponse val2 = (AchievementReceiveResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25408);
			}
		}), 0);
	}

	public void RequestGetMultiAchievementReward(int[] ids, int[] groupIds)
	{
		MulAchievementReceiveRequest val = MulAchievementReceiveRequest.Create();
		val.AchievementIds.AddRange((IEnumerable<int>)ids);
		val.AchievementGroupIds.AddRange((IEnumerable<int>)groupIds);
		Net.Instance.Call((ERequestMessageId)28143, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			MulAchievementReceiveResponse val2 = (MulAchievementReceiveResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19770);
			}
		}), 0);
	}

	public void RequestAchievementFinish(int id)
	{
		AchievementFinishRequest val = AchievementFinishRequest.Create();
		val.Id = id;
		Net.Instance.Call((ERequestMessageId)27912, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			AchievementFinishResponse val2 = (AchievementFinishResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19182);
			}
		}), 0);
	}

	private void OnAchievementProgressNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AchievementProgressNotify val = (AchievementProgressNotify)msg;
		UpdateAchievement(val.AchievementEntry);
	}

	private void UpdateAchievement(AchievementEntry? data)
	{
		EAchievementStateEnum finishState = AchievementModel.Instance.GetAchievementData(data.Id).GetFinishState();
		AchievementModel.Instance.OnAchievementProgressNotify(data);
		EAchievementStateEnum finishState2 = AchievementModel.Instance.GetAchievementData(data.Id).GetFinishState();
		if (finishState != finishState2 && finishState2 != EAchievementStateEnum.HaveGetReward && finishState2 != EAchievementStateEnum.UnFinished)
		{
			AchievementData achievementData = AchievementModel.Instance.GetAchievementData(data.Id);
			if (!AchievementModel.Instance.IsHideAchievementGroup(achievementData.GetGroupId()))
			{
				AchievementModel.Instance.CurrentFinishAchievementArray.Add(data.Id);
				TryOpenAchievementFinishView();
			}
		}
	}

	private void OnBattleViewShow()
	{
		TryOpenAchievementFinishView();
	}

	private void TryOpenAchievementFinishView()
	{
		if (AchievementPopViewShowState)
		{
			List<int> currentFinishAchievementArray = AchievementModel.Instance.CurrentFinishAchievementArray;
			while (currentFinishAchievementArray.Count > 0)
			{
				int id = currentFinishAchievementArray[0];
				currentFinishAchievementArray.RemoveAt(0);
				AchievementData achievementData = AchievementModel.Instance.GetAchievementData(id);
				UiManager.Instance.OpenView(EUiViewName.AchievementCompleteTipsView, achievementData);
			}
		}
	}

	private void OnAchievementListProgressNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AchievementListProgressNotify val = (AchievementListProgressNotify)msg;
		int count = val.AchievementEntryList.Count;
		for (int i = 0; i < count; i++)
		{
			UpdateAchievement(val.AchievementEntryList[i]);
		}
	}

	private void OnAchievementCountChangeNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AchievementCountChangeNotify message = (AchievementCountChangeNotify)msg;
		AchievementModel.Instance.OnAchievementCountChangeNotify(message);
	}

	private void OnAchievementGroupProgressNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AchievementGroupProgressNotify message = (AchievementGroupProgressNotify)msg;
		AchievementModel.Instance.OnAchievementGroupProgressNotify(message);
	}

	private void TsSyncAchievementFinish(IReadOnlyList<int> categoryIds, IReadOnlyList<int> groupIds, IReadOnlyList<int> achievementIds, int startCount, int finishCount)
	{
		AchievementModel.Instance.OnTsDataReady(categoryIds, groupIds, achievementIds, startCount, finishCount);
	}

	public static AchievementController GetOrCreateInstance()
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
		_Instance = new AchievementController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AchievementController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
