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

public class ExploreProgressController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAllExploreProgressAsyncRequest_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int timeoutMs;

		public ExploreProgressController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Expected Obj, but got Unknown
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreProgressController exploreProgressController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ExploreProgressModel instance = ExploreProgressModel.Instance;
					instance.InitializeExploreAreaData();
					instance.InitializeCurrentCountryIdAndAreaId();
					ExploreProgressRequest val = ExploreProgressRequest.Create();
					val.AreaIds.AddRange((IEnumerable<int>)instance.GetAllAreaIdList());
					val2 = Net.Instance.CallAsync((ERequestMessageId)17916, (IMessage)(object)val, timeoutMs).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CAllExploreProgressAsyncRequest_003Ed__6>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ExploreProgressResponse val3 = (ExploreProgressResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else
				{
					exploreProgressController.ExploreProgressResponseHandle(val3);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExploreEntityTraceRequest_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int exploratoryDegree;

		public int areaId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected Obj, but got Unknown
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ExploreEntityTraceRequest val = ExploreEntityTraceRequest.Create();
					val.ExploratoryDegree = exploratoryDegree;
					val.AreaId = areaId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)16925, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CExploreEntityTraceRequest_003Ed__12>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ExploreEntityTraceResponse val3 = (ExploreEntityTraceResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 28393);
					}
					else if (val3.EntityIds.Count == 0)
					{
						ScrollingTipsController.Instance.ShowTipsByTextId("Explore_EntityNull_Text");
					}
					else
					{
						int[] array = new int[val3.EntityIds.Count];
						for (int i = 0; i < array.Length; i++)
						{
							array[i] = val3.EntityIds[i];
						}
						ExploreProgressModel.Instance.UpdateTraceEntities(areaId, exploratoryDegree, array);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CQueryOnlinePlayersAreaAsyncRequest_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreProgressController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected Obj, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreProgressController exploreProgressController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					QueryOnlinePlayersAreaRequest val = QueryOnlinePlayersAreaRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)25251, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CQueryOnlinePlayersAreaAsyncRequest_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				QueryOnlinePlayersAreaResponse response = (QueryOnlinePlayersAreaResponse)val2.GetResult();
				exploreProgressController.QueryOnlinePlayersAreaResponseHandle(response);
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
	private struct _003CReceiveAreaStageRewardAsyncRequest_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int[] rewardIds;

		public ExploreProgressController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected Obj, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreProgressController exploreProgressController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					ExploreProgressRewardRequest val = ExploreProgressRewardRequest.Create();
					val.RewardIds.AddRange((IEnumerable<int>)rewardIds);
					val2 = Net.Instance.CallAsync((ERequestMessageId)25210, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CReceiveAreaStageRewardAsyncRequest_003Ed__8>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ExploreProgressRewardResponse response = (ExploreProgressRewardResponse)val2.GetResult();
				exploreProgressController.ReceiveAreaStageRewardResponseHandle(response);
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

	private static ExploreProgressController? _Instance;

	public static ExploreProgressController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)25938, (Action<IMessage, CallbackStatus>)HandleExploreProgressRewardIdsNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25938);
	}

	protected override void OnAddEvents()
	{
		base.OnAddEvents();
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		base.OnRemoveEvents();
	}

	private void HandleExploreProgressRewardIdsNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ExploreProgressRewardIdsNotify val = (ExploreProgressRewardIdsNotify)msg;
		ExploreProgressModel.Instance.UpdateAreaStageRewardDataList((IReadOnlyList<int>)val.RewardIds);
	}

	private void OnWorldDone()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		AllExploreProgressAsyncRequest();
	}

	[AsyncStateMachine(typeof(_003CAllExploreProgressAsyncRequest_003Ed__6))]
	public UniTask<bool> AllExploreProgressAsyncRequest(int timeoutMs = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAllExploreProgressAsyncRequest_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.timeoutMs = timeoutMs;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAllExploreProgressAsyncRequest_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ExploreProgressResponseHandle(ExploreProgressResponse? response)
	{
		ExploreProgressModel instance = ExploreProgressModel.Instance;
		foreach (AreaExploreInfo item in response.AreaProgress)
		{
			instance.RefreshExploreAreaData(item);
		}
		EventSystem.Instance.Emit(EEventName.OnExploreProgressResponse);
	}

	[AsyncStateMachine(typeof(_003CReceiveAreaStageRewardAsyncRequest_003Ed__8))]
	public UniTask ReceiveAreaStageRewardAsyncRequest(int[] rewardIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CReceiveAreaStageRewardAsyncRequest_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rewardIds = rewardIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReceiveAreaStageRewardAsyncRequest_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ReceiveAreaStageRewardResponseHandle(ExploreProgressRewardResponse? response)
	{
		if (((response != null) ? response.RewardIds : null) != null && response.RewardIds.Count > 0)
		{
			ExploreProgressModel.Instance.UpdateAreaStageRewardDataList((IReadOnlyList<int>)response.RewardIds);
			EventSystem.Instance.Emit(EEventName.OnReceiveAreaStageRewardResponse, (IReadOnlyList<int>)response.RewardIds);
		}
	}

	[AsyncStateMachine(typeof(_003CQueryOnlinePlayersAreaAsyncRequest_003Ed__10))]
	public UniTask QueryOnlinePlayersAreaAsyncRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryOnlinePlayersAreaAsyncRequest_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryOnlinePlayersAreaAsyncRequest_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void QueryOnlinePlayersAreaResponseHandle(QueryOnlinePlayersAreaResponse? response)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)response.ErrorCode != 0)
		{
			ErrorCodeConfig.Instance.GetTextByErrorId(response.ErrorCode);
		}
		else
		{
			ExploreProgressModel.Instance.UpdateOnlinePlayersArea(new Dictionary<int, int>((IDictionary<int, int>)response.AreaDict));
		}
	}

	[AsyncStateMachine(typeof(_003CExploreEntityTraceRequest_003Ed__12))]
	public UniTask ExploreEntityTraceRequest(int exploratoryDegree, int areaId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExploreEntityTraceRequest_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.exploratoryDegree = exploratoryDegree;
		obj.areaId = areaId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExploreEntityTraceRequest_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static ExploreProgressController GetOrCreateInstance()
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
		_Instance = new ExploreProgressController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ExploreProgressController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
