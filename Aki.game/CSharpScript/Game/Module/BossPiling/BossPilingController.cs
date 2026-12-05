using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BossPiling.View;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.BossPiling;

[Controller(0)]
public class BossPilingController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private void MoveNext()
		{
			bool result;
			try
			{
				UiManager.Instance.OpenView(EUiViewName.BossPilingMainView);
				result = false;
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
	private struct _003CRequestBossPilingReward_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int levelId;

		private List<BossPilingTaskInfo> _003ClevelTasks_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Expected Obj, but got Unknown
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Invalid comparison between Unknown and I4
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Invalid comparison between Unknown and I4
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_0113;
				}
				BossPilingActivityData activityData = BossPilingModel.Instance.GetActivityData();
				_003ClevelTasks_003E5__2 = activityData.GetBaseTaskGroupByLevel(levelId);
				List<int> list = new List<int>();
				List<BossPilingTaskInfo>.Enumerator enumerator = _003ClevelTasks_003E5__2.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						BossPilingTaskInfo current = enumerator.Current;
						if ((int)current.Status == 1)
						{
							list.Add(current.Id);
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (list.Count != 0)
				{
					BossPilingRewardRequest val2 = BossPilingRewardRequest.Create();
					val2.ActivityId = activityData.Id;
					val2.BossPilingTaskIds.AddRange((IEnumerable<int>)list);
					val = Net.Instance.CallAsync((ERequestMessageId)21613, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestBossPilingReward_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0113;
				}
				result = true;
				goto end_IL_0007;
				IL_0113:
				BossPilingRewardResponse val3 = (BossPilingRewardResponse)val.GetResult();
				if (ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)26058))
				{
					result = false;
				}
				else
				{
					enumerator = _003ClevelTasks_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							BossPilingTaskInfo current2 = enumerator.Current;
							if ((int)current2.Status == 1)
							{
								current2.Status = (ConditionTaskState)2;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					EventSystem.Instance.Emit(EEventName.OnBossPilingReward);
					result = true;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClevelTasks_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClevelTasks_003E5__2 = null;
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
	private struct _003CRequestBossPilingSettle_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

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
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					BossPilingSettleRequest val = BossPilingSettleRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)19863, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestBossPilingSettle_003Ed__22>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BossPilingSettleResponse val3 = (BossPilingSettleResponse)val2.GetResult();
				result = !ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)17879);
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

	public int CacheLevelId;

	public Dictionary<int, int>? CacheBuffMap;

	public List<int> CurTeamRole = new List<int>();

	public List<int> CurTeamTag = new List<int>();

	private static BossPilingController? _Instance;

	public static BossPilingController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_BossPilingActivityMain";
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__7))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new BossPilingSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new BossPilingActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public BossPilingActivityData? GetActivityData()
	{
		if (!(ActivityModel.Instance.GetActivityById(ActivityId) is BossPilingActivityData result))
		{
			return null;
		}
		return result;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29397, (Action<IMessage, CallbackStatus>)OnBossPilingLevelInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)15347, (Action<IMessage, CallbackStatus>)OnBossPilingInstNotify);
		Net.Instance.Register((ENotifyMessageId)19869, (Action<IMessage, CallbackStatus>)OnBossPilingBuffUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)25811, (Action<IMessage, CallbackStatus>)OnBossPilingSettleNotify);
		Net.Instance.Register((ENotifyMessageId)15232, (Action<IMessage, CallbackStatus>)OnBossPilingTaskNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29397);
		Net.Instance.UnRegister((ENotifyMessageId)15347);
		Net.Instance.UnRegister((ENotifyMessageId)19869);
		Net.Instance.UnRegister((ENotifyMessageId)25811);
		Net.Instance.UnRegister((ENotifyMessageId)15232);
	}

	private void OnBossPilingLevelInfoUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BossPilingLevelInfoUpdateNotify val = (BossPilingLevelInfoUpdateNotify)msg;
		BossPilingModel.Instance.GetActivityData().UpdateLevelData((IReadOnlyList<BossPilingLevelInfo>)val.BossPilingLevelInfo);
	}

	private void OnBossPilingInstNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BossPilingInstNotify val = (BossPilingInstNotify)msg;
		if (GetActivityData() == null)
		{
			CacheLevelId = val.BossPilingLevelId;
			CacheBuffMap = new Dictionary<int, int>();
			{
				foreach (int key in val.BossPilingBuffs.Keys)
				{
					int value = val.BossPilingBuffs[key];
					CacheBuffMap[key] = value;
				}
				return;
			}
		}
		BossPilingModel.Instance.InstBuffAcquireCount = 0;
		BossPilingModel.Instance.GetActivityData().InitDungeon(val.BossPilingLevelId, new Dictionary<int, int>((IDictionary<int, int>)val.BossPilingBuffs));
	}

	private void OnBossPilingBuffUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BossPilingBuffUpdateNotify val = (BossPilingBuffUpdateNotify)msg;
		RefreshBuffView(new Dictionary<int, int>((IDictionary<int, int>)val.BossPilingBuffs));
		BossPilingModel.Instance.GetActivityData().UpdateDungeonBuff(new Dictionary<int, int>((IDictionary<int, int>)val.BossPilingBuffs));
	}

	private void OnBossPilingSettleNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BossPilingSettleNotify param = (BossPilingSettleNotify)msg;
		UiManager.Instance.OpenView(EUiViewName.BossPilingSettleView, param);
	}

	private void OnBossPilingTaskNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BossPilingTaskInfoUpdateNotify val = (BossPilingTaskInfoUpdateNotify)msg;
		BossPilingModel.Instance.GetActivityData().UpdateTaskData((IReadOnlyList<ConditionTask>)val.ConditionTasks);
		EventSystem.Instance.Emit(EEventName.OnBossPilingReward);
	}

	private void RefreshBuffView(Dictionary<int, int> buffInfo)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		foreach (int key in buffInfo.Keys)
		{
			BossPilingBuff value = BossPilingConfig.Instance.GetBuffInfo(key).Value;
			if (value.Quality == 5)
			{
				BossPilingModel.Instance.InstKeyBuffList.Add(key);
			}
		}
		if (BossPilingModel.Instance.InstKeyBuffList.Count > 0 && !UiManager.Instance.IsViewOpen(EUiViewName.BossPilingKeyBuffFloatView))
		{
			UiManager.Instance.OpenView(EUiViewName.BossPilingKeyBuffFloatView);
		}
	}

	[AsyncStateMachine(typeof(_003CRequestBossPilingReward_003Ed__20))]
	public UniTask<bool> RequestBossPilingReward(int levelId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestBossPilingReward_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.levelId = levelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestBossPilingReward_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestChallenge(int levelId, List<int> teamList, List<int> tagList, bool isBoss = false)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		BossPilingLevels value = BossPilingConfig.Instance.GetLevelInfo(levelId).Value;
		int instanceId = (isBoss ? value.InstIds()[1] : value.InstIds()[0]);
		BossPilingModel.Instance.GetActivityData().ClearDungeonInfo();
		BossPilingCtx val = BossPilingCtx.Create();
		val.BossPilingLevelId = levelId;
		List<int> list = new List<int>();
		for (int i = 0; i < tagList.Count; i++)
		{
			int num = tagList[i];
			if (num != 0 || teamList[i] != 0)
			{
				list.Add(num);
			}
		}
		val.SkillBranchId.AddRange((IEnumerable<int>)list);
		InstanceDungeonModel.Instance.InstanceEnterContentText.BossPilingCtx = val;
		UniTaskExtensions.ContinueWith<bool>(InstanceDungeonController.Instance.PrewarTeamFightRequest(instanceId, teamList), (Action<bool>)((bool flag) =>
		{
			if (flag)
			{
				CurTeamRole = teamList;
				CurTeamTag = tagList;
			}
		}));
	}

	[AsyncStateMachine(typeof(_003CRequestBossPilingSettle_003Ed__22))]
	public UniTask<bool> RequestBossPilingSettle()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestBossPilingSettle_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestBossPilingSettle_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenPauseView()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		if (!instanceDungeon.HasValue || !BossPilingModel.Instance.CheckIsBossPiling())
		{
			return;
		}
		BossPilingModel instance = BossPilingModel.Instance;
		InstanceDungeon value = instanceDungeon.Value;
		bool isFirst = instance.GetLevelIdAndHalfByInstId(value.Id).Item2;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BossPilingExitConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(isFirst ? "BossPilingActivity_DungeonQuit05" : "BossPilingActivity_DungeonQuit06");
		confirmBoxDataNew.SetTextArgs(configTextByKey);
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			if (isFirst)
			{
				UiManager.Instance.OpenView(EUiViewName.BossPilingMainView);
			}
			else
			{
				RequestBossPilingSettle();
			}
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			InstanceDungeonController.Instance.SingleInstReChallengeRequest();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public static BossPilingController GetOrCreateInstance()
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
		_Instance = new BossPilingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BossPilingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
