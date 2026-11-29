using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class ActivityRoleTowerController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityRoleTowerController _003C_003E4__this;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRoleTowerController activityRoleTowerController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009e;
				}
				if (activityRoleTowerController.Data == null)
				{
					result = false;
				}
				else
				{
					if (viewName == EUiViewName.RoleTowerActivityView)
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.RoleTowerActivityView).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_009e;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_009e:
				result = val.GetResult() > 0;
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

	public ActivityRoleTowerData? Data;

	private const int EXPIRE_CHECK_GAP = 1000;

	private readonly EUiViewName[] OutsideViewList = new EUiViewName[14]
	{
		EUiViewName.RoleTowerActivityView,
		EUiViewName.RoleTowerLevelSelectView,
		EUiViewName.RoleTowerPrepareView,
		EUiViewName.RoleTowerRewardView,
		EUiViewName.RoleTowerRankView,
		EUiViewName.RoleTowerTokenView,
		EUiViewName.RoleTowerTimeRecordView,
		EUiViewName.RoleTowerStarUpView,
		EUiViewName.RoleTowerMonsterSelectView,
		EUiViewName.RoleTowerMonsterDetailView,
		EUiViewName.RoleTowerBuffDetailView,
		EUiViewName.RoleTowerVisionDetailView,
		EUiViewName.RoleTowerRolePropertyView,
		EUiViewName.RoleTowerAttributeDetailView
	};

	private TimerHandle? ExpireCheckTimer;

	private bool IsExpireHandled;

	private static ActivityRoleTowerController? _Instance;

	public static ActivityRoleTowerController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return IsOpeningOutsideView();
	}

	private bool IsOpeningOutsideView()
	{
		if (RoleTowerModel.Instance.IsInRoleTowerDungeon())
		{
			return false;
		}
		EUiViewName[] outsideViewList = OutsideViewList;
		foreach (EUiViewName viewName in outsideViewList)
		{
			if (UiManager.Instance.IsViewOpen(viewName))
			{
				return true;
			}
		}
		return false;
	}

	private void OnExpireCheckTimer(float delta)
	{
		if (!IsOpeningOutsideView())
		{
			IsExpireHandled = false;
			return;
		}
		ActivityRoleTowerData data = Data;
		if (!IsExpireHandled && data != null && !data.CheckIfInOpenTime())
		{
			IsExpireHandled = true;
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
		}
	}

	private void ClearExpireCheckTimer()
	{
		if (ExpireCheckTimer != null)
		{
			TimerSystem.Instance.Remove(ExpireCheckTimer);
			ExpireCheckTimer = null;
		}
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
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

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityRoleTower";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewRoleTower();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		Data = new ActivityRoleTowerData();
		return Data;
	}

	protected override void OnRegisterNetEvent()
	{
	}

	protected override void OnUnRegisterNetEvent()
	{
	}

	protected override void OnAddEvents()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		EventSystem.Instance.Add(EEventName.RoleTowerRewardReceive, (Action)RefreshActivityRedDot);
		EventSystem.Instance.Add(EEventName.RoleTowerInfoUpdate, (Action)RefreshActivityRedDot);
		ClearExpireCheckTimer();
		ExpireCheckTimer = TimerSystem.Instance.Forever((TTimerAction)OnExpireCheckTimer, 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.RoleTowerRewardReceive, (Action)RefreshActivityRedDot);
		EventSystem.Instance.Remove(EEventName.RoleTowerInfoUpdate, (Action)RefreshActivityRedDot);
		ClearExpireCheckTimer();
		IsExpireHandled = false;
	}

	public static void RefreshActivityRedDot()
	{
		ActivityRoleTowerData data = Instance.Data;
		if (data != null)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, data.Id);
		}
	}

	public static ActivityRoleTowerController GetOrCreateInstance()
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
		_Instance = new ActivityRoleTowerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRoleTowerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
