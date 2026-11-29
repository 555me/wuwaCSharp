using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityRegressAreaActivityInfoPanel : UiPanelBase
{
	private enum EComponents
	{
		ComActivityTitle,
		ComActivityDesc,
		ComActivityReward,
		ComActivityBottom
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressAreaActivityInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressAreaActivityInfoPanel activityRegressAreaActivityInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activityRegressAreaActivityInfoPanel.GetItem(0);
					activityRegressAreaActivityInfoPanel.ActivityTitlePanel = new ActivityTitleTypeA();
					UUIItem item2 = activityRegressAreaActivityInfoPanel.GetItem(1);
					activityRegressAreaActivityInfoPanel.ActivityDescPanel = new ActivityDescriptionTypeB();
					UUIItem item3 = activityRegressAreaActivityInfoPanel.GetItem(2);
					item3.SetUIActive(false);
					activityRegressAreaActivityInfoPanel.ActivityRewardListPanel = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UUIItem item4 = activityRegressAreaActivityInfoPanel.GetItem(3);
					activityRegressAreaActivityInfoPanel.ActivityBottom = new ActivityFunctionalTypeA(null);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						activityRegressAreaActivityInfoPanel.ActivityTitlePanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						activityRegressAreaActivityInfoPanel.ActivityDescPanel.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()),
						activityRegressAreaActivityInfoPanel.ActivityRewardListPanel.CreateByActorAsync(((UActorComponent)item3).GetOwner()),
						activityRegressAreaActivityInfoPanel.ActivityBottom.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private Nullable Config;

	private ActivityTitleTypeA? ActivityTitlePanel;

	private ActivityDescriptionTypeB? ActivityDescPanel;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? ActivityRewardListPanel;

	private ActivityFunctionalTypeA? ActivityBottom;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ActivityBottom.FunctionButton.SetFunction(OnGotoAreaBtnClick);
		ActivityBottom.FunctionButton.SetLocalTextNew("RecallActivity_Go");
		ActivityRewardListPanel.InitGridLayout(ActivityRewardListPanel.InitCommonGridItem);
		ActivityTitlePanel.SetTimeTextVisible(bVisible: false);
	}

	public void RefreshByData(RegressBase config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		RefreshTitle();
		RefreshDesc();
		RefreshReward();
	}

	private void RefreshTitle()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ActivityTitleTypeA? activityTitlePanel = ActivityTitlePanel;
		RegressBase value = Config.Value;
		activityTitlePanel.SetTitleByTextId(value.Title);
	}

	private void RefreshDesc()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		RegressBase value = Config.Value;
		string subTitle = value.SubTitle;
		value = Config.Value;
		string description = value.Description;
		bool flag = !StringUtils.IsEmpty(subTitle);
		ActivityTitlePanel.SetSubTitleVisible(flag);
		if (flag)
		{
			ActivityTitlePanel.SetSubTitleByTextId(subTitle);
		}
		ActivityDescPanel.SetContentByTextId(description);
	}

	private void RefreshReward()
	{
	}

	private void OnGotoAreaBtnClick()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		ActivityRegressHelper.ReportRecallLog1024(EReportLogEventType.NewArea);
		RegressBase value = Config.Value;
		int markId = value.GetArgIdArray()[0];
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		if (configMark.HasValue)
		{
			MapMark value2 = configMark.Value;
			MapController.Instance.OpenMapViewAndFocusMark((EMarkType)value2.ObjectType, markId, null, isFocusTween: false);
		}
	}
}
