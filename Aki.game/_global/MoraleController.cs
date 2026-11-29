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
public class MoraleController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestGetExplorerBoxTrackList_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int areaId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Expected Obj, but got Unknown
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					MoraleTreasureBoxTraceRequest val = MoraleTreasureBoxTraceRequest.Create();
					val.AreaPos = areaId;
					Log.Instance.Info((ELogModule)277, (ELogAuthor)70, "Proto_MoraleTreasureBoxTraceRequest", new ReadOnlySpan<(string, object)>(("", (object)val)));
					val2 = Net.Instance.CallAsync((ERequestMessageId)25316, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestGetExplorerBoxTrackList_003Ed__5>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MoraleTreasureBoxTraceResponse val3 = (MoraleTreasureBoxTraceResponse)val2.GetResult();
				Log.Instance.Info((ELogModule)277, (ELogAuthor)70, "Proto_MoraleTreasureBoxTraceResponse", new ReadOnlySpan<(string, object)>(("", (object)val3)));
				if (!ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)29636))
				{
					MoraleModel.Instance?.ProtoMoraleTreasureBoxTraceResponse(val3);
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
	private struct _003CRequestGetPlayerMoraleAreaId_003Ed__4 : IAsyncStateMachine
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
					MoralePosRequest val = MoralePosRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)18266, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestGetPlayerMoraleAreaId_003Ed__4>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				MoralePosResponse response = (MoralePosResponse)val2.GetResult();
				MoraleModel.Instance?.ProtoMoralePosResponse(response);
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
	private struct _003CRequestProgressReward_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int[] ids;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Expected Obj, but got Unknown
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					OccupyRewardRequest val = OccupyRewardRequest.Create();
					if (ids != null)
					{
						val.Ids.AddRange((IEnumerable<int>)ids);
					}
					val2 = Net.Instance.CallAsync((ERequestMessageId)28266, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestProgressReward_003Ed__3>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				OccupyRewardResponse val3 = (OccupyRewardResponse)val2.GetResult();
				if (!ErrorCodeController.Instance.CheckErrorCode(val3.ErrorCode, (EResponseMessageId)24929))
				{
					MoraleModel.Instance?.ProtoProgressRewardResponse(val3);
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

	private const string MORALE_CHARACTER_BUFF_TIPS_PARAM = "0";

	private static MoraleController? _Instance;

	public static MoraleController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemNotify, EventOnAddCommonItemNotify);
		EventSystem.Instance.Add<IProto_NormalItem, int, int>(EEventName.OnCommonItemCountRefresh, EventOnCommonItemCountRefresh);
		EventSystem.Instance.Add(EEventName.OnResponseCommonItemFinished, (Action)EventCommonItemFinished);
		EventSystem.Instance.Add<bool>(EEventName.OnMoraleActiveChanged, EventOnMoraleActiveChanged);
		EventSystem.Instance.Add<int, int, int, int>(EEventName.OnMoraleSumLevelChanged, EventOnMoraleSumLevelChanged);
		EventSystem.Instance.Add<int, GameplayCue, bool, int>(EEventName.CharOnBuffAddShowMoraleBuffTips, EventOnShowMoraleBuffTips);
		EventSystem.Instance.Add<int>(EEventName.OpenTreasureBox, EventOpenTreasureBox);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemNotify, EventOnAddCommonItemNotify);
		EventSystem.Instance.Remove<IProto_NormalItem, int, int>(EEventName.OnCommonItemCountRefresh, EventOnCommonItemCountRefresh);
		EventSystem.Instance.Remove(EEventName.OnResponseCommonItemFinished, (Action)EventCommonItemFinished);
		EventSystem.Instance.Remove<bool>(EEventName.OnMoraleActiveChanged, EventOnMoraleActiveChanged);
		EventSystem.Instance.Remove<int, int, int, int>(EEventName.OnMoraleSumLevelChanged, EventOnMoraleSumLevelChanged);
		EventSystem.Instance.Remove<int, GameplayCue, bool, int>(EEventName.CharOnBuffAddShowMoraleBuffTips, EventOnShowMoraleBuffTips);
		EventSystem.Instance.Remove<int>(EEventName.OpenTreasureBox, EventOpenTreasureBox);
	}

	[AsyncStateMachine(typeof(_003CRequestProgressReward_003Ed__3))]
	public UniTask RequestProgressReward(int[] ids)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestProgressReward_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.ids = ids;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestProgressReward_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestGetPlayerMoraleAreaId_003Ed__4))]
	public UniTask RequestGetPlayerMoraleAreaId()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestGetPlayerMoraleAreaId_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestGetPlayerMoraleAreaId_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestGetExplorerBoxTrackList_003Ed__5))]
	public UniTask RequestGetExplorerBoxTrackList(int areaId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestGetExplorerBoxTrackList_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.areaId = areaId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestGetExplorerBoxTrackList_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void EventOnMoraleActiveChanged(bool active)
	{
		if (active)
		{
			MoraleModel.Instance?.InitData();
		}
	}

	private void EventOnMoraleSumLevelChanged(int oldLevel, int newLevel, int oldTemp, int newTemp)
	{
		if (oldLevel != newLevel)
		{
			MoraleModel.Instance?.CheckSumLevelChanged(oldLevel, newLevel);
		}
		if (oldTemp != 0 || newTemp != 0)
		{
			int num = Math.Max(oldLevel + oldTemp, newLevel);
			int num2 = newLevel + newTemp;
			if (num != num2)
			{
				MoraleModel.Instance?.CheckSumLevelChanged(num, num2);
			}
		}
	}

	private void EventOnAddCommonItemNotify(IReadOnlyList<IProto_NormalItem> commonItemList)
	{
		IProto_NormalItem val = null;
		for (int i = 0; i < commonItemList.Count; i++)
		{
			IProto_NormalItem val2 = commonItemList[i];
			MoraleModel instance = MoraleModel.Instance;
			if (instance != null && instance.IsProgressScoreId(val2.Id))
			{
				val = val2;
				break;
			}
		}
		if (val != null)
		{
			MoraleModel.Instance.CheckProgressScoreChange(val.Id, val.Count);
		}
	}

	private void EventOnCommonItemCountRefresh(IProto_NormalItem item, int count, int lastCount)
	{
		MoraleModel instance = MoraleModel.Instance;
		if (instance != null && instance.IsProgressScoreId(item.Id))
		{
			MoraleModel.Instance.CheckProgressScoreChange(item.Id, count - lastCount, count);
		}
	}

	private void EventCommonItemFinished()
	{
		MoraleModel instance = MoraleModel.Instance;
		if (instance != null && instance.IsInitData)
		{
			MoraleModel.Instance.UpdateProgressScore();
		}
	}

	private void EventOnShowMoraleBuffTips(int entityId, GameplayCue cue, bool isAdd, int handleId)
	{
		if (isAdd && !(cue.Parameters(0) != "0"))
		{
			string text = ((cue.ParametersLength > 1) ? cue.Parameters(1) : null);
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result) && result != 0)
			{
				MoraleModel.Instance?.TryAddAreaBuffActiveState(result);
			}
		}
	}

	private void EventOpenTreasureBox(int entityId)
	{
		MoraleModel.Instance?.CheckExplorerBoxOpen(entityId);
	}

	public static MoraleController GetOrCreateInstance()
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
		_Instance = new MoraleController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoraleController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
