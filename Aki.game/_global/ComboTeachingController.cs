using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

[Controller(0)]
public class ComboTeachingController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenTeachingViewAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComboTeachingController _003C_003E4__this;

		public bool resetRecovery;

		public int comboId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComboTeachingController comboTeachingController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = comboTeachingController.PrepareTeachingViewAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenTeachingViewAsync_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					if (resetRecovery)
					{
						ComboTeachingModel.Instance.RecoveryComboId = comboId;
					}
					UiManager.Instance.OpenView(EUiViewName.ComboTeachingView, comboId);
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
	private struct _003CPrepareTeachingViewAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ComboTeachingController _003C_003E4__this;

		private int _003Cversion_003E5__2;

		private UiViewBase _003CreplayView_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComboTeachingController comboTeachingController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				bool flag;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016e;
					}
					_003Cversion_003E5__2 = ++comboTeachingController.ViewRequestVersion;
					UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.ComboTeachingView);
					_003CreplayView_003E5__3 = UiManager.Instance.GetViewByName(EUiViewName.ComboTimelineReplayView);
					flag = viewByName != null;
					if (!flag)
					{
						goto IL_00d5;
					}
					val = UiManager.Instance.CloseViewByIdAsync(viewByName.GetViewId()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareTeachingViewAsync_003Ed__7>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				flag = !val.GetResult();
				goto IL_00d5;
				IL_00d5:
				if (flag)
				{
					result = false;
				}
				else
				{
					if (_003Cversion_003E5__2 == comboTeachingController.ViewRequestVersion)
					{
						flag = _003CreplayView_003E5__3 != null;
						if (flag)
						{
							val = UiManager.Instance.CloseViewByIdAsync(_003CreplayView_003E5__3.GetViewId()).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareTeachingViewAsync_003Ed__7>(ref val, ref this);
								return;
							}
							goto IL_016e;
						}
						goto IL_017a;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_016e:
				flag = !val.GetResult();
				goto IL_017a;
				IL_017a:
				result = !flag && _003Cversion_003E5__2 == comboTeachingController.ViewRequestVersion && GameModeController.Instance.IsInInstance();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CreplayView_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CreplayView_003E5__3 = null;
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

	private int ViewRequestVersion;

	private static ComboTeachingController? _Instance;

	public static ComboTeachingController Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		ViewRequestVersion++;
		return ((ControllerBase)this).OnLeaveLevel();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.ComboTeachingViewOpen, OnOpenComboTeachingView);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		ViewRequestVersion++;
		EventSystem.Instance.Remove(EEventName.ComboTeachingViewOpen, (Delegate)new Action<int>(OnOpenComboTeachingView));
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
	}

	private void OnOpenComboTeachingView(int comboId)
	{
		OpenTeachingView(comboId, resetRecovery: true);
	}

	public void OpenTeachingView(int comboId, bool resetRecovery = false)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OpenTeachingViewAsync(comboId, resetRecovery));
	}

	[AsyncStateMachine(typeof(_003COpenTeachingViewAsync_003Ed__6))]
	private UniTask OpenTeachingViewAsync(int comboId, bool resetRecovery)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenTeachingViewAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.comboId = comboId;
		obj.resetRecovery = resetRecovery;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenTeachingViewAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareTeachingViewAsync_003Ed__7))]
	public UniTask<bool> PrepareTeachingViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareTeachingViewAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareTeachingViewAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnWorldDone()
	{
		ComboTeachingModel.Instance.InitStart = true;
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.ComboTeachingView, CheckOpenComboTeachingView, "ComboTeachingController.CheckOpenComboTeachingView");
	}

	private bool CheckOpenComboTeachingView(EUiViewName viewName, object param)
	{
		return GameModeController.Instance.IsInInstance();
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.ComboTeachingView, CheckOpenComboTeachingView);
	}

	public BaseCheckCondition GetSuccessChecker(int type, string conditionString)
	{
		switch (type)
		{
		case 0:
			return new CheckSkillIdSuccessCondition(conditionString, isSuccessNode: true);
		case 5:
			return new CheckTagAddCondition(conditionString, isSuccessNode: true);
		case 4:
			return new CheckBuffAddCondition(conditionString, isSuccessNode: true);
		case 2:
			return new CheckSkillEnterNextAttrCondition(conditionString, isSuccessNode: true);
		case 6:
			return new CheckIsJumpCondition(conditionString, isSuccessNode: true);
		case 1:
			return new CheckSkillHitSuccessCondition(conditionString, isSuccessNode: true);
		case 3:
			return new CheckEnergyCondition(conditionString, isSuccessNode: true);
		case 7:
			return new CheckBuffNotHaveCondition(conditionString, isSuccessNode: true);
		case 8:
			return new CheckTagNotHaveCondition(conditionString, isSuccessNode: true);
		case 9:
			return new CheckBulletHitCondition(conditionString, isSuccessNode: true);
		case 10:
			return new CheckKeyInputCondition(conditionString, isSuccessNode: true);
		case 11:
			return new CheckKeyHoldingCondition(conditionString, isSuccessNode: true);
		default:
			Log.Instance.Error((ELogModule)201, (ELogAuthor)35, "角色出招教学，成功条件检查未实现", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return new BaseCheckCondition(conditionString, isSuccessNode: true);
		}
	}

	public BaseCheckCondition GetFailChecker(int type, string conditionString)
	{
		switch (type)
		{
		case 0:
			return new CheckSkillIdFailCondition(conditionString, isSuccessNode: false, EComboTeachingFailCondition.SkillIdChecker);
		case 9:
			return new CheckSkillIdFailCondition(conditionString, isSuccessNode: false, EComboTeachingFailCondition.HoldSkillIdChecker);
		case 2:
			return new CheckNotInSkillCondition(conditionString, isSuccessNode: false);
		case 1:
			return new CheckSkillExitNextAttrCondition(conditionString, isSuccessNode: false);
		case 4:
			return new CheckBuffNotHaveCondition(conditionString, isSuccessNode: false);
		case 5:
			return new CheckTagNotHaveCondition(conditionString, isSuccessNode: false);
		case 6:
			return new CheckIsInJumpCondition(conditionString, isSuccessNode: false);
		case 3:
			return new CheckEnergyCondition(conditionString, isSuccessNode: false);
		case 7:
			return new CheckKeyInputCondition(conditionString, isSuccessNode: false);
		case 8:
			return new CheckKeyHoldingCondition(conditionString, isSuccessNode: false);
		default:
			Log.Instance.Error((ELogModule)201, (ELogAuthor)35, "角色出招教学，失败条件检查未实现", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return new BaseCheckCondition(conditionString, isSuccessNode: false);
		}
	}

	public static ComboTeachingController GetOrCreateInstance()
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
		_Instance = new ComboTeachingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ComboTeachingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
