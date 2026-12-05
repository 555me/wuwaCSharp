using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class ActivitySubViewRealmBetween : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewRealmBetween _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewRealmBetween activitySubViewRealmBetween = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					activitySubViewRealmBetween.GeneralActivityInfo = new ActivitySubViewGeneralInfo();
					activitySubViewRealmBetween.GeneralActivityInfo.SetData(activitySubViewRealmBetween.ActivityBaseData);
					activitySubViewRealmBetween.GeneralActivityInfo.SetClickFunc(activitySubViewRealmBetween.OnBtnClick);
					list.Add(activitySubViewRealmBetween.GeneralActivityInfo.CreateThenShowByActorAsync(((UActorComponent)activitySubViewRealmBetween.GetItem(0)).GetOwner()));
					activitySubViewRealmBetween.ExpComponent = new RealmBetweenExpComponent();
					list.Add(activitySubViewRealmBetween.ExpComponent.CreateThenShowByActorAsync(((UActorComponent)activitySubViewRealmBetween.GetItem(1)).GetOwner()));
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
				activitySubViewRealmBetween.GeneralActivityInfo.SetBtnText("RealmBetweenEnterName_Text");
				bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female;
				activitySubViewRealmBetween.GetItem(2).SetUIActive(!flag);
				activitySubViewRealmBetween.GetItem(3).SetUIActive(flag);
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

	protected ActivitySubViewGeneralInfo? GeneralActivityInfo;

	protected RealmBetweenExpComponent? ExpComponent;

	protected new ActivityRealmBetweenData? ActivityBaseData => base.ActivityBaseData as ActivityRealmBetweenData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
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

	protected override void OnRefreshView()
	{
		RefreshExpComponent();
		RefreshButton();
	}

	private void OnBtnClick(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			UiManager.Instance.OpenView(EUiViewName.RealmBetweenMainView, ActivityBaseData);
		});
	}

	private void RefreshExpComponent()
	{
		ExpComponent.SetProgress(ActivityBaseData.GetCurrentExp(), ActivityBaseData.GetCurrentTargetExp(), ActivityBaseData.TravelLevel == ActivityBaseData.MaxTravelLevel);
		ExpComponent.SetLevel(ActivityBaseData.TravelLevel);
	}

	private void RefreshButton()
	{
		GeneralActivityInfo.SetFunctionRedDotVisible(ActivityBaseData.RedPointShowState);
	}
}
