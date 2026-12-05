using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoDevelop;

public class ActivitySubViewMotorDevelop : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewMotorDevelop _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewMotorDevelop activitySubViewMotorDevelop = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activitySubViewMotorDevelop.TaskGenericLayout = new GenericLayout<ActivitySubViewMotorDevelopMonsterItem, ConditionTask>((UUILayoutBase)(object)activitySubViewMotorDevelop.GetVerticalLayout(1), activitySubViewMotorDevelop.CreateGrid);
					List<UniTask> list = new List<UniTask>();
					UUIItem item = activitySubViewMotorDevelop.GetItem(0);
					activitySubViewMotorDevelop.TitleComponent = new ActivityTitleTypeA();
					list.Add(activitySubViewMotorDevelop.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					UUIItem item2 = activitySubViewMotorDevelop.GetItem(3);
					activitySubViewMotorDevelop.PanelLock = new FunctionalPanelConditionLock();
					list.Add(activitySubViewMotorDevelop.PanelLock.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	public GenericLayout<ActivitySubViewMotorDevelopMonsterItem, ConditionTask>? TaskGenericLayout;

	public FunctionalPanelConditionLock? PanelLock;

	public ActivityMotorDevelopData? ActivityData;

	public ActivityTitleTypeA? TitleComponent;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnClickBtnGo)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ActivityMotorDevelopController.Instance.RefreshFirstUnlockUnReadRedDot();
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnMotorDevelopTaskUpdate, (Action)OnMotorDevelopTaskUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnMotorDevelopTaskUpdate, (Action)OnMotorDevelopTaskUpdate);
	}

	protected override void OnRefreshView()
	{
		RefreshTimerText();
		RefreshTaskLayout(isPlayGridAnim: true);
		RefreshCondition();
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	private void RefreshCondition()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ActivityBaseData.IsUnLock();
		GetItem(3).SetUIActive(!flag);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(flag);
		if (!flag)
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(ActivityBaseData.ConditionGroupId);
			if (!string.IsNullOrEmpty(conditionGroupHintText))
			{
				PanelLock.SetTextByTextId(conditionGroupHintText);
			}
			PanelLock.ButtonCallBack = () =>
			{
				ActivityController.Instance?.OpenActivityConditionView(ActivityBaseData.Id);
			};
		}
	}

	private void OnClickBtnGo()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			Nullable val = ActivityMotorDevelopConfig.Instance?.GetActivityDataById(ActivityMotorDevelopController.Instance.ActivityId);
			if (val.HasValue)
			{
				MotorcycleDevelopController instance = MotorcycleDevelopController.Instance;
				if (instance != null)
				{
					MotorDevelopActivity value = val.Value;
					instance.OpenMotorDevelopTechTreeTabView(value.SkillTreeId);
				}
			}
		});
	}

	public void RefreshTimerText()
	{
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	public void RefreshTaskLayout(bool isPlayGridAnim = false)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ActivityMotorDevelopData activityData = ActivityMotorDevelopController.Instance.GetActivityData();
		if (activityData != null)
		{
			UniTaskExtensions.Forget(TaskGenericLayout.RefreshByDataAsync(activityData.GetMotorDevelopTaskList() ?? new List<ConditionTask>(), isPlayGridAnim));
		}
	}

	private void OnMotorDevelopTaskUpdate()
	{
		RefreshTaskLayout();
	}

	private ActivitySubViewMotorDevelopMonsterItem CreateGrid()
	{
		return new ActivitySubViewMotorDevelopMonsterItem();
	}
}
