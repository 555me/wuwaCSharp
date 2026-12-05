using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DailyAdventureTaskItem : GridProxyAbstract<DailyAdventureTaskData>
{
	private class EComponents
	{
		public const int ButtonReward = 0;

		public const int Item = 1;

		public const int SpriteIcon = 2;

		public const int TxtName = 3;

		public const int TxtInfo = 4;

		public const int ButtonJump = 5;

		public const int SpriteBg = 6;

		public const int TxtOngoing = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRewardItem_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyAdventureTaskItem _003C_003E4__this;

		public AActor item;

		private DailyAdventureSmallGridItem _003CrewardItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DailyAdventureTaskItem dailyAdventureTaskItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CrewardItem_003E5__2 = new DailyAdventureSmallGridItem();
					_003CrewardItem_003E5__2.BindOnExtendToggleClicked(dailyAdventureTaskItem.HandleRewardItemClick);
					UniTask val = _003CrewardItem_003E5__2.CreateThenShowByActorAsync(item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardItem_003Ed__9>(ref val2, ref this);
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
				dailyAdventureTaskItem.RewardItemGrid = _003CrewardItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrewardItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrewardItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyAdventureTaskItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DailyAdventureTaskItem dailyAdventureTaskItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dailyAdventureTaskItem.CreateRewardItem(((UActorComponent)dailyAdventureTaskItem.GetItem(1)).GetOwner());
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

	private DailyAdventureTaskData? Data;

	private DailyAdventureSmallGridItem? RewardItemGrid;

	protected EDailyAdventureTaskJumpType TaskJumpType = EDailyAdventureTaskJumpType.Normal;

	protected List<string> TaskJumpParams = new List<string>();

	private const float NORMAL_BG_ALPHA = 1f;

	private const float CLAMIED_BG_ALPHA = 0.5f;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(ButtonJump));
		num++;
		span2[num] = (0, new Action(ButtonReward));
		BtnBindInfo = list2;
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

	[AsyncStateMachine(typeof(_003CCreateRewardItem_003Ed__9))]
	private UniTask CreateRewardItem(AActor item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardItem_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardItem_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HandleRewardItemClick(MediumItemGridExtendCallback parameter)
	{
		if (Data != null)
		{
			if (Data.TaskState != ERewardState.FinishedAndUnClaimed)
			{
				IItemGridData itemGridData = parameter.Data as IItemGridData;
				ItemController.Instance.OpenItemTipsByItemId(itemGridData.Item.ItemData.ItemId);
			}
			else
			{
				ActivityDailyAdventureController.Instance.RequestTaskReward(Data.TaskId);
			}
		}
	}

	public override void Refresh(DailyAdventureTaskData data, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable dailyAdventureTaskConfig = ActivityDailyAdventureConfig.Instance.GetDailyAdventureTaskConfig(data.TaskId);
		if (!dailyAdventureTaskConfig.HasValue)
		{
			return;
		}
		DailyAdventureTask value = dailyAdventureTaskConfig.Value;
		List<string> list = new List<string>(value.TaskFunc());
		if (list.Count >= 1)
		{
			TaskJumpType = (EDailyAdventureTaskJumpType)int.Parse(list[0]);
		}
		if (list.Count >= 2)
		{
			TaskJumpParams = list.GetRange(1, list.Count - 1);
			if (TaskJumpType == EDailyAdventureTaskJumpType.Map)
			{
				TaskJumpParams.Add(ActivityDailyAdventureController.Instance.GetDefaultMapMarkId().ToString());
			}
		}
		List<TItem> list2 = new List<TItem>();
		value = dailyAdventureTaskConfig.Value;
		foreach (KeyValuePair<int, int> item2 in value.TaskReward())
		{
			int key = item2.Key;
			int value2 = item2.Value;
			TItem item = new TItem
			{
				ItemData = new InventoryDefine.GetItemData(key, 0),
				Count = value2
			};
			list2.Add(item);
		}
		if (list2.Count != 1)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)38, "[日常探险活动] 任务奖励配置不正确", new ReadOnlySpan<(string, object)>(("TaskId", (object)Data.TaskId)));
			return;
		}
		ItemGridData data2 = new ItemGridData
		{
			Item = list2[0],
			HasClaimed = (Data.TaskState == ERewardState.FinishedAndClaimed)
		};
		RewardItemGrid.Refresh(data2, Data.TaskState == ERewardState.FinishedAndUnClaimed, Data.TaskState == ERewardState.Progress);
		value = dailyAdventureTaskConfig.Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.TaskTitle, (string)null);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "Text_ActivityTaskProgress_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[3]
		{
			localTextNew,
			Data.CurrentProgress.ToString(),
			Data.TargetProgress.ToString()
		}));
		value = dailyAdventureTaskConfig.Value;
		bool flag = !StringUtils.IsEmpty(value.TaskDescription);
		GetItem(4).SetUIActive(flag);
		if (flag)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(4);
			value = dailyAdventureTaskConfig.Value;
			instance.SetLocalTextNew(text, value.TaskDescription);
		}
		RefreshState(data.TaskState);
	}

	private void RefreshState(ERewardState state)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		switch (state)
		{
		case ERewardState.Progress:
		{
			bool flag = TaskJumpType != EDailyAdventureTaskJumpType.Normal;
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(flag);
			GetItem(7).SetUIActive(!flag);
			SetTextChangeColor(useChangeColor: false);
			SetIconChangeColor(useChangeColor: false);
			((UUIItem)GetSprite(6)).SetAlpha(1f);
			break;
		}
		case ERewardState.FinishedAndUnClaimed:
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
			GetItem(7).SetUIActive(false);
			SetTextChangeColor(useChangeColor: true);
			SetIconChangeColor(useChangeColor: true);
			((UUIItem)GetSprite(6)).SetAlpha(1f);
			break;
		case ERewardState.FinishedAndClaimed:
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
			GetItem(7).SetUIActive(false);
			SetTextChangeColor(useChangeColor: false);
			SetIconChangeColor(useChangeColor: false);
			((UUIItem)GetSprite(6)).SetAlpha(0.5f);
			break;
		}
	}

	private void SetTextChangeColor(bool useChangeColor)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(3);
		bool flag = useChangeColor;
		Nullable val = ((UUIItem)GetText(3)).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
	}

	private void SetIconChangeColor(bool useChangeColor)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(2);
		bool flag = useChangeColor;
		Nullable val = ((UUIItem)GetSprite(2)).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
	}

	private void ButtonJump()
	{
		if (Data != null && Data.TaskState == ERewardState.Progress)
		{
			DailyAdventureTaskController.Instance.TrackTaskByType(TaskJumpType, TaskJumpParams.ToArray());
		}
	}

	private void ButtonReward()
	{
		if (Data != null && Data.TaskState == ERewardState.FinishedAndUnClaimed)
		{
			ActivityDailyAdventureController.Instance.RequestTaskReward(Data.TaskId);
		}
	}
}
