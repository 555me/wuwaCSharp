using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewGeneralInfo : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TitleItem = 0;

		public const int DescriptionItem = 1;

		public const int RewardListItem = 2;

		public const int FunctionArea = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewGeneralInfo _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewGeneralInfo activitySubViewGeneralInfo = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activitySubViewGeneralInfo.GetItem(0);
					activitySubViewGeneralInfo.TitleComponent = new ActivityTitleTypeA();
					UUIItem item2 = activitySubViewGeneralInfo.GetItem(1);
					activitySubViewGeneralInfo.DescriptionComponent = new ActivityDescriptionTypeA();
					UUIItem item3 = activitySubViewGeneralInfo.GetItem(2);
					activitySubViewGeneralInfo.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UUIItem item4 = activitySubViewGeneralInfo.GetItem(3);
					activitySubViewGeneralInfo.FunctionalComponent = new ActivityFunctionalTypeA(activitySubViewGeneralInfo.ActivityBaseData);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						activitySubViewGeneralInfo.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						activitySubViewGeneralInfo.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()),
						activitySubViewGeneralInfo.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()),
						activitySubViewGeneralInfo.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalTypeA? FunctionalComponent;

	private Action<ActivityBaseData?>? ClickFunc;

	private Func<TItem, bool>? ShowReceivedCallBack;

	private bool HideRemainTimeInternal;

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

	protected override void OnSetData()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		if (!localConfig.HasValue)
		{
			return;
		}
		Activity value = localConfig.Value;
		string descTheme = value.DescTheme;
		bool flag = !StringUtils.IsEmpty(descTheme);
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		TitleComponent.SetSubTitleVisible(flag);
		if (flag)
		{
			value = localConfig.Value;
			string descThemeIcon = value.DescThemeIcon;
			TitleComponent.SetSubTitleByTextId(descTheme);
			if (!StringUtils.IsEmpty(descThemeIcon))
			{
				TitleComponent?.SetSubTitleIconByPath(descThemeIcon);
			}
		}
		value = localConfig.Value;
		string desc = value.Desc;
		DescriptionComponent.SetContentByTextId(desc);
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardListComponent.SetTitleByTextId("CollectActivity_reward");
		RewardListComponent.ShowReceivedCallBack = ShowReceivedCallBack;
		RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
		RewardListComponent.RefreshItemLayout(previewReward);
		FunctionalComponent.FunctionButton.SetFunction(FunctionExecute);
		FunctionalComponent.FunctionButton.SetLocalTextNew("CollectActivity_reward");
		OnRefreshView();
	}

	public new void OnRefreshView()
	{
		RefreshFunction();
		RefreshTimerText();
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	public void RefreshFunction()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ActivityBaseData.IsUnLock();
		Nullable localConfig = ActivityBaseData.LocalConfig;
		bool togActPlayTypeInteractive = false;
		if (localConfig.HasValue)
		{
			Activity value = localConfig.Value;
			int[] array = value.ShowActTypeIds();
			for (int i = 0; i < array.Length; i++)
			{
				EActivityShowActType eActivityShowActType = (EActivityShowActType)array[i];
				if (eActivityShowActType == EActivityShowActType.Permanent || eActivityShowActType == EActivityShowActType.LimitedTime || eActivityShowActType == EActivityShowActType.Periodic)
				{
					togActPlayTypeInteractive = true;
					break;
				}
			}
		}
		FunctionalComponent?.FunctionButton?.SetUiActive(flag);
		FunctionalComponent?.SetPanelConditionVisible(!flag);
		if (!flag)
		{
			FunctionalComponent.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
		}
		TitleComponent?.SetTogActPlayTypeInteractive(togActPlayTypeInteractive);
	}

	private void RefreshTimerText()
	{
		if (HideRemainTimeInternal)
		{
			TitleComponent.SetTimeTextVisible(bVisible: false);
			return;
		}
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	public void HideRemainTime()
	{
		HideRemainTimeInternal = true;
		TitleComponent.SetTimeTextVisible(bVisible: false);
	}

	public void SetBtnText(string textId, params object[] args)
	{
		FunctionalComponent?.FunctionButton?.SetLocalTextNew(textId, args);
	}

	public void SetClickFunc(Action<ActivityBaseData?> clickFunc)
	{
		ClickFunc = clickFunc;
	}

	public void SetShowReceivedCallBack(Func<TItem, bool> showReceivedCallBack)
	{
		ShowReceivedCallBack = showReceivedCallBack;
	}

	private void FunctionExecute()
	{
		ClickFunc?.Invoke(ActivityBaseData);
	}

	public void SetFunctionRedDotVisible(bool bVisible)
	{
		FunctionalComponent?.SetFunctionRedDotVisible(bVisible);
	}

	public void SetRewardButtonFunction(Action buttonFunction)
	{
		FunctionalComponent?.SetRewardButtonFunction(buttonFunction);
	}

	public void SetPanelTipVisible(bool bVisible)
	{
		FunctionalComponent?.SetPanelTipVisible(bVisible);
	}

	public void SetSubTitleTextById(string textId)
	{
		TitleComponent.SetSubTitleVisible(bVisible: true);
		TitleComponent.SetSubTitleByTextId(textId);
	}

	public ActivityFunctionalTypeA? GetFunctional()
	{
		return FunctionalComponent;
	}

	public UUIItem? GetFunctionalButtonItem()
	{
		return FunctionalComponent?.GetFunctionButtonItem();
	}

	public void SetRewardComponentVisible(bool visible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}
}
