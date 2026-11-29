using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

public class ActivityTrapDefenseController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public EUiViewName viewName;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				}
				if (num != 1)
				{
					if (viewName == EUiViewName.TrapDefenseMainView)
					{
						TrapDefenseModel.Instance.OpenMainEntryView();
						val = UniTask.FromResult<bool>(true).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnOpenSubView_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_0084;
					}
					val = UniTask.FromResult<bool>(false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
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
				goto end_IL_0007;
				IL_0084:
				result = val.GetResult();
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

	public ActivityTrapDefenseData? Data;

	private static ActivityTrapDefenseController? _Instance;

	public static ActivityTrapDefenseController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
	}

	private void OnWorldDone()
	{
		if (TrapDefenseModel.Instance.NeedOpenActivityMainView)
		{
			AddMainViewSplashTask();
		}
	}

	private void AddMainViewSplashTask()
	{
		SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.None, ESplashScreenType.Other, () =>
		{
			UiManager.Instance.OpenView(EUiViewName.TrapDefenseMainView);
		});
		SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask);
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__6))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_TowerDefenseActivityMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewTrapDefense();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		Data = new ActivityTrapDefenseData();
		return Data;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23750, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TrapDefenseChallengeUpdateNotify response = (TrapDefenseChallengeUpdateNotify)msg;
			TrapDefenseModel.Instance?.ProtoChallengeUpdateNotify(response);
		}));
		Net.Instance.Register((ENotifyMessageId)21494, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TrapDefenseRewardUpdateNotify response = (TrapDefenseRewardUpdateNotify)msg;
			TrapDefenseModel.Instance?.ProtoRewardUpdateNotify(response);
		}));
		Net.Instance.Register((ENotifyMessageId)23739, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TrapDefenseSpecialRewardUpdateNotify response = (TrapDefenseSpecialRewardUpdateNotify)msg;
			TrapDefenseModel.Instance?.ProtoSpecialRewardUpdateNotify(response);
		}));
		Net.Instance.Register((ENotifyMessageId)26554, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TrapDefenseTechUpdateNotify response = (TrapDefenseTechUpdateNotify)msg;
			TrapDefenseModel.Instance?.ProtoTechUpdateNotify(response);
		}));
		Net.Instance.Register((ENotifyMessageId)20937, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TrapDefenseBdUpdateNotify response = (TrapDefenseBdUpdateNotify)msg;
			TrapDefenseModel.Instance?.ProtoBdUpdateNotify(response);
		}));
		Net.Instance.Register((ENotifyMessageId)15068, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TrapDefenseBdGroupUnlockNotify response = (TrapDefenseBdGroupUnlockNotify)msg;
			TrapDefenseModel.Instance?.ProtoBdBuffUpdateNotify(response);
		}));
		Net.Instance.Register((ENotifyMessageId)26886, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			TrapDefenseTechPointUpdateNotify response = (TrapDefenseTechPointUpdateNotify)msg;
			TrapDefenseModel.Instance?.ProtoTechPointUpdateNotify(response);
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23750);
		Net.Instance.UnRegister((ENotifyMessageId)21494);
		Net.Instance.UnRegister((ENotifyMessageId)23739);
		Net.Instance.UnRegister((ENotifyMessageId)26554);
		Net.Instance.UnRegister((ENotifyMessageId)20937);
	}

	public void RefreshActivityRedDot()
	{
		int? num = Data?.Id;
		if (num.HasValue && num != 0)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, num.Value);
		}
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.TrapDefenseActivityUnlockView);
	}

	public static ActivityTrapDefenseController GetOrCreateInstance()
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
		_Instance = new ActivityTrapDefenseController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityTrapDefenseController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
