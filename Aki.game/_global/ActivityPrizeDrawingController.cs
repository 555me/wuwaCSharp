using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class ActivityPrizeDrawingController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGachaRequest_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<WuWuKujiGachaResponse> _003C_003Et__builder;

		public ActivityPrizeDrawingController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected Obj, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityPrizeDrawingController activityPrizeDrawingController = _003C_003E4__this;
			WuWuKujiGachaResponse result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					WuWuKujiGachaRequest val = new WuWuKujiGachaRequest();
					val.ActivityId = activityPrizeDrawingController.ActivityId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)24138, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CGachaRequest_003Ed__13>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				WuWuKujiGachaResponse val3 = (WuWuKujiGachaResponse)val2.GetResult();
				if (val3 == null)
				{
					result = null;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 17008);
					result = null;
				}
				else
				{
					activityPrizeDrawingController.ActivityData?.OnAwardsUpdate(val3);
					result = val3;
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
	private struct _003COnOpenSubView_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityPrizeDrawingController _003C_003E4__this;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityPrizeDrawingController activityPrizeDrawingController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				}
				if (activityPrizeDrawingController.ActivityData == null)
				{
					result = false;
				}
				else if (viewName == EUiViewName.PrizeDrawingMainView)
				{
					if (activityPrizeDrawingController.ActivityData.GetPreGuideQuestFinishState())
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.PrizeDrawingMainView).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_00b8;
					}
					result = false;
				}
				else
				{
					result = false;
				}
				goto end_IL_000e;
				IL_00b8:
				result = val.GetResult().HasValue;
				end_IL_000e:;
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

	private static ActivityPrizeDrawingController? _Instance;

	public ActivityPrizeDrawingData? ActivityData => ActivityModel.Instance.GetActivityById(ActivityId) as ActivityPrizeDrawingData;

	public static ActivityPrizeDrawingController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_PrizeDrawingActivity";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityPrizeDrawingSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new ActivityPrizeDrawingData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChanged);
		EventSystem.Instance.Add<TQuest>(EEventName.OnAddNewQuest, OnAddNewQuest);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChanged);
		EventSystem.Instance.Remove<TQuest>(EEventName.OnAddNewQuest, OnAddNewQuest);
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__10))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnQuestStateChanged(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 3)
		{
			ActivityData?.QuestCompletedNotify(questId);
		}
	}

	private void OnAddNewQuest(TQuest quest)
	{
		if (quest is Quest quest2)
		{
			ActivityData?.QuestAddNotify(quest2.Id);
		}
	}

	[AsyncStateMachine(typeof(_003CGachaRequest_003Ed__13))]
	public UniTask<WuWuKujiGachaResponse?> GachaRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGachaRequest_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<WuWuKujiGachaResponse>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGachaRequest_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static ActivityPrizeDrawingController GetOrCreateInstance()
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
		_Instance = new ActivityPrizeDrawingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityPrizeDrawingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
