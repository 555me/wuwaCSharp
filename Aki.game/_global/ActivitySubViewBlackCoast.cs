using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewBlackCoast : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TitleItem = 0;

		public const int TextItem = 1;

		public const int RewardItem = 2;

		public const int PanelBottom = 3;

		public const int DataCount = 4;

		public const int DataTotal = 5;

		public const int DataIcon = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewBlackCoast _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewBlackCoast activitySubViewBlackCoast = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = activitySubViewBlackCoast.GetItem(0);
					activitySubViewBlackCoast.TitleComponent = new ActivityTitleTypeA();
					list.Add(activitySubViewBlackCoast.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					UUIItem item2 = activitySubViewBlackCoast.GetItem(1);
					activitySubViewBlackCoast.DescriptionComponent = new ActivityDescriptionTypeB();
					list.Add(activitySubViewBlackCoast.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()));
					UUIItem item3 = activitySubViewBlackCoast.GetItem(2);
					activitySubViewBlackCoast.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					list.Add(activitySubViewBlackCoast.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()));
					UUIItem item4 = activitySubViewBlackCoast.GetItem(3);
					activitySubViewBlackCoast.FunctionalComponent = new ActivityFunctionalTypeA(activitySubViewBlackCoast.ActivityData);
					list.Add(activitySubViewBlackCoast.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	protected ActivityBlackCoastData? ActivityData;

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeB? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalTypeA? FunctionalComponent;

	protected override void OnSetData()
	{
		ActivityData = (ActivityBlackCoastData)ActivityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityData.LocalConfig;
		TitleComponent.SetActivityBaseData(ActivityData);
		TitleComponent.SetTitleByText(ActivityData.GetTitle());
		ActivityTitleTypeA? titleComponent = TitleComponent;
		object obj;
		Activity val;
		if (!localConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj = val.DescTheme;
		}
		titleComponent.SetSubTitleVisible(!StringUtils.IsEmpty((string)obj));
		object obj2;
		if (!localConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj2 = val.DescTheme;
		}
		if (obj2 != null)
		{
			ActivityTitleTypeA? titleComponent2 = TitleComponent;
			val = localConfig.Value;
			titleComponent2.SetSubTitleByTextId(val.DescTheme);
		}
		ActivityDescriptionTypeB? descriptionComponent = DescriptionComponent;
		object obj3;
		if (!localConfig.HasValue)
		{
			obj3 = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj3 = val.Desc;
		}
		descriptionComponent.SetContentVisible(!StringUtils.IsEmpty((string)obj3));
		object obj4;
		if (!localConfig.HasValue)
		{
			obj4 = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj4 = val.Desc;
		}
		if (obj4 != null)
		{
			ActivityDescriptionTypeB? descriptionComponent2 = DescriptionComponent;
			val = localConfig.Value;
			descriptionComponent2.SetContentByTextId(val.Desc);
		}
		UUITexture textureIcon = GetTexture(6);
		((UUIItem)textureIcon).SetUIActive(false);
		SetItemIcon(textureIcon, ActivityData.GetProgressItemId, null, (bool _) =>
		{
			((UUIItem)textureIcon).SetUIActive(true);
		});
		List<TItem> previewReward = ActivityData.GetPreviewReward();
		RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
		RewardListComponent.RefreshItemLayout(previewReward);
		FunctionalComponent.FunctionButton.SetFunction(ButtonFunction);
		OnRefreshView();
	}

	protected override void OnRefreshView()
	{
		RefreshCount();
		RefreshState();
		RefreshRedDot();
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	private void RefreshTimerText()
	{
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void RefreshCount()
	{
		GetText(4).SetText(ActivityData.GetProgressItemCount() + "/", true);
		GetText(5).SetText(ActivityData.GetProgressItemTotal().ToString(), true);
	}

	private void RefreshState()
	{
		bool flag = ActivityData.IsUnLock();
		FunctionalComponent.SetPanelConditionVisible(!flag);
		if (!flag)
		{
			FunctionalComponent.SetPerformanceConditionLock(ActivityData.ConditionGroupId, ActivityData.Id);
		}
		FunctionalComponent.FunctionButton.SetActive(flag);
	}

	private void RefreshRedDot()
	{
		bool functionRedDotVisible = ActivityData.RewardRedDotState();
		FunctionalComponent.SetFunctionRedDotVisible(functionRedDotVisible);
	}

	private void ButtonFunction()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			UiManager.Instance.OpenView(EUiViewName.BlackCoastActivityMainView, ActivityData);
		});
	}
}
