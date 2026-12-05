using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolNormalRewardView : UiViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int TaskScroll = 1;

		public const int TaskItem = 2;

		public const int HeadTexture = 3;

		public const int LookBtn = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolNormalRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolNormalRewardView solarSchoolNormalRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolNormalRewardView.ActivityData = solarSchoolNormalRewardView.OpenParam as SolarSchoolActivityData;
					solarSchoolNormalRewardView.CaptionItem = new SolarSchoolShortCaptionItem();
					UniTask val = solarSchoolNormalRewardView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolNormalRewardView.GetItem(0)).GetOwner());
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
				solarSchoolNormalRewardView.CaptionItem.SetNavCallbacks(solarSchoolNormalRewardView.CloseSelf, solarSchoolNormalRewardView.CloseSelf);
				string title = ConfigMultiTextLang.GetLocalTextNew("SolarSchoolPermanentReward", (string)null) ?? "";
				solarSchoolNormalRewardView.CaptionItem.SetTitle(title);
				solarSchoolNormalRewardView.TaskLayout = new GenericScrollViewNew<SolarSchoolRewardTaskItem, ConditionTask>(solarSchoolNormalRewardView.GetScrollViewWithScrollbar(1), solarSchoolNormalRewardView.CreateTaskItem);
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

	private SolarSchoolActivityData? ActivityData;

	private SolarSchoolShortCaptionItem? CaptionItem;

	private GenericScrollViewNew<SolarSchoolRewardTaskItem, ConditionTask>? TaskLayout;

	private int? LookTaskId;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(LookBtnClick));
		BtnBindInfo = list2;
	}

	private void LookBtnClick()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSolarSchoolTaskById.GetConfig(LookTaskId.Value, true);
		RewardConfig instance = RewardConfig.Instance;
		SolarSchoolTask value = config.Value;
		List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.DropId);
		ItemController.Instance.OpenItemTipsByItemId(dropPackagePreviewItemList[1].ItemData.ItemId);
	}

	public SolarSchoolNormalRewardView(UiViewInfo info)
		: base(info)
	{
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

	private SolarSchoolRewardTaskItem CreateTaskItem()
	{
		SolarSchoolRewardTaskItem solarSchoolRewardTaskItem = new SolarSchoolRewardTaskItem();
		solarSchoolRewardTaskItem.SetActivityDataAndType(ActivityData, (SolarSchoolTaskType)0);
		return solarSchoolRewardTaskItem;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolRewardTaskUpdate, (Action)OnUpdateTaskInfo);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolRewardTaskUpdate, (Action)OnUpdateTaskInfo);
	}

	private void OnUpdateTaskInfo()
	{
		UpdateTaskScroll();
	}

	protected override void OnStart()
	{
		UpdateTaskScroll();
		TaskLayout?.PlayTurnAnimation();
	}

	private void UpdateTaskScroll()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		List<ConditionTask> taskList = ActivityData.GetTaskList((SolarSchoolTaskType)0);
		TaskLayout.RefreshByData(taskList);
		ConditionTask val = null;
		foreach (ConditionTask item in taskList)
		{
			Nullable config = ConfigSolarSchoolTaskById.GetConfig(item.Id, true);
			if (config.HasValue)
			{
				SolarSchoolTask valueOrDefault = config.GetValueOrDefault();
				if (valueOrDefault.SortId == 1)
				{
					val = item;
					break;
				}
			}
		}
		LookTaskId = ((val != null) ? new int?(val.Id) : ((int?)null));
	}

	protected override void OnAfterDestroy()
	{
		if (SolarSchoolGamePlayModel.Instance.IsInGamePlay)
		{
			SolarSchoolModel.Instance.ShowSettingView();
		}
	}
}
