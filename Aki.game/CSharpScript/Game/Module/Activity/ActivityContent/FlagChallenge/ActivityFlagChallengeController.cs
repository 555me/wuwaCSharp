using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FlagChallenge;

[Controller(0)]
public class ActivityFlagChallengeController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnOpenSubView_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityFlagChallengeController _003C_003E4__this;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFlagChallengeController activityFlagChallengeController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				}
				if (activityFlagChallengeController.Data == null)
				{
					result = false;
				}
				else
				{
					if (viewName == EUiViewName.FlagChallengeMainView)
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.FlagChallengeMainView, activityFlagChallengeController.Data).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COnOpenSubView_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_00a6;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00a6:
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

	public ActivityFlagChallengeData? Data;

	private static ActivityFlagChallengeController? _Instance;

	public static ActivityFlagChallengeController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
	}

	[AsyncStateMachine(typeof(_003COnOpenSubView_003Ed__3))]
	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnOpenSubView_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnOpenSubView_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		if (!data.GetPreGuideQuestFinishState())
		{
			int unFinishPreGuideQuestId = data.GetUnFinishPreGuideQuestId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
		}
		else
		{
			FlagChallengeController.Instance.OpenFlagChallengeMainView(data.Id);
		}
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_FlagChallengeMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityFlagChallengeSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		Data = new ActivityFlagChallengeData();
		return Data;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		foreach (EUiViewName item in new List<EUiViewName>
		{
			EUiViewName.FlagChallengeMainView,
			EUiViewName.FlagChallengeAreaDetailView
		})
		{
			if (UiManager.Instance.IsViewOpen(item))
			{
				return true;
			}
		}
		return false;
	}

	private void OnWorldDone()
	{
		if (FlagChallengeBattleModel.Instance.IsNeedShowMainView)
		{
			FlagChallengeBattleModel.Instance.IsNeedShowMainView = false;
			if (Data != null && !Data.CheckIfClose())
			{
				AddMainViewSplashTask();
			}
		}
	}

	private void AddMainViewSplashTask()
	{
		if (Data != null)
		{
			SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.None, ESplashScreenType.Other, () =>
			{
				FlagChallengeController.Instance.OpenFlagChallengeMainView(Data.Id);
			});
			SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask);
		}
	}

	public static ActivityFlagChallengeController GetOrCreateInstance()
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
		_Instance = new ActivityFlagChallengeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityFlagChallengeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
