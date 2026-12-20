using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class ActivitySubViewGeograph : ActivitySubViewBase
{
	private class EComponent
	{
		public const int ComActivityInfo = 0;

		public const int ProgressPnl = 1;

		public const int TxtValue = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewGeograph _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewGeograph activitySubViewGeograph = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activitySubViewGeograph.CommonInfoPanel.SetData(activitySubViewGeograph.ActivityBaseData);
					UniTask val = activitySubViewGeograph.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)activitySubViewGeograph.GetItem(0)).GetOwner());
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

	protected ActivitySubViewGeneralInfo CommonInfoPanel = new ActivitySubViewGeneralInfo();

	protected new ActivityGeographData? ActivityBaseData => base.ActivityBaseData as ActivityGeographData;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
		EventSystem.Instance.Add(EEventName.GeographActivityDataRefresh, (Action)RefreshActivityInfo);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
		EventSystem.Instance.Remove(EEventName.GeographActivityDataRefresh, (Action)RefreshActivityInfo);
	}

	protected override void OnStart()
	{
		RefreshActivityInfo();
	}

	protected override void OnRefreshView()
	{
		RefreshActivityInfo();
	}

	private void OnRefreshRedDot(int activityId)
	{
		if (ActivityBaseData != null && activityId == ActivityBaseData.Id)
		{
			RefreshActivityInfo();
		}
	}

	private void RefreshActivityInfo()
	{
		if (ActivityBaseData != null)
		{
			CommonInfoPanel.SetBtnText("LongShanStage_Join01");
			CommonInfoPanel.SetClickFunc((ActivityBaseData? _) =>
			{
				OnConfirmBtnClick();
			});
			CommonInfoPanel.SetFunctionRedDotVisible(ActivityBaseData.CheckRedDot());
			ActivityFunctionalTypeA? functional = CommonInfoPanel.GetFunctional();
			ActivityFunctionAreaParams parameters = new ActivityFunctionAreaParams
			{
				UnlockBtnTextId = "LongShanStage_Join01",
				UnlockBtnFunction = OnConfirmBtnClick
			};
			functional.RefreshGeneralPerformance(parameters);
			RefreshProgress();
		}
	}

	private void RefreshProgress()
	{
		(int Completed, int Total) progress = ActivityGeographModel.Instance.GetProgress();
		int item = progress.Completed;
		int item2 = progress.Total;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{item}/{item2}", true);
		}
	}

	private void OnConfirmBtnClick()
	{
		if (ActivityBaseData != null)
		{
			ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget<int?>(ActivityGeographController.Instance.OpenGeographMainView());
			});
		}
	}
}
