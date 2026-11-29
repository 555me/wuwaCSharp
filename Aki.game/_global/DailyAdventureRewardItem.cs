using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DailyAdventureRewardItem : UiPanelBase
{
	private class EComponents
	{
		public const int Button = 0;

		public const int SpriteBase = 1;

		public const int TxtNum = 2;

		public const int Item1 = 3;

		public const int Item2 = 4;

		public const int TxtState = 5;

		public const int SpriteReceive = 6;

		public const int PanelReceive = 7;

		public const int SpriteDone = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRewardItem_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyAdventureRewardItem _003C_003E4__this;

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
			DailyAdventureRewardItem dailyAdventureRewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CrewardItem_003E5__2 = new DailyAdventureSmallGridItem();
					_003CrewardItem_003E5__2.BindOnExtendToggleClicked(dailyAdventureRewardItem.HandleRewardItemClick);
					UniTask val = _003CrewardItem_003E5__2.CreateByActorAsync(item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardItem_003Ed__6>(ref val2, ref this);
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
				dailyAdventureRewardItem.RewardItemList.Add(_003CrewardItem_003E5__2);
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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyAdventureRewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DailyAdventureRewardItem dailyAdventureRewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int[] array = new int[2] { 3, 4 };
					List<UniTask> list = new List<UniTask>();
					int[] array2 = array;
					foreach (int name in array2)
					{
						list.Add(dailyAdventureRewardItem.CreateRewardItem(((UActorComponent)dailyAdventureRewardItem.GetItem(name)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	protected DailyAdventureRewardData? Data;

	private readonly List<DailyAdventureSmallGridItem> RewardItemList = new List<DailyAdventureSmallGridItem>();

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(RequestReward));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		RewardItemList.Clear();
	}

	[AsyncStateMachine(typeof(_003CCreateRewardItem_003Ed__6))]
	private UniTask CreateRewardItem(AActor item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardItem_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardItem_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HandleRewardItemClick(MediumItemGridExtendCallback parameter)
	{
		if (Data != null)
		{
			if (Data.RewardState != ERewardState.FinishedAndUnClaimed)
			{
				IItemGridData itemGridData = parameter.Data as IItemGridData;
				ItemController.Instance.OpenItemTipsByItemId(itemGridData.Item.ItemData.ItemId);
			}
			else
			{
				ActivityDailyAdventureController.Instance.RequestPointReward(Data.RewardId);
			}
		}
	}

	public void Refresh(DailyAdventureRewardData data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable dailyAdventurePointConfig = ActivityDailyAdventureConfig.Instance.GetDailyAdventurePointConfig(data.RewardId);
		if (!dailyAdventurePointConfig.HasValue)
		{
			return;
		}
		DailyAdventurePoint value = dailyAdventurePointConfig.Value;
		List<TItem> previewReward = GetPreviewReward(value.Drop);
		for (int i = 0; i < RewardItemList.Count; i++)
		{
			bool flag = previewReward.Count > i;
			DailyAdventureSmallGridItem dailyAdventureSmallGridItem = RewardItemList[i];
			if (flag)
			{
				ItemGridData data2 = new ItemGridData
				{
					Item = previewReward[i],
					HasClaimed = (Data.RewardState == ERewardState.FinishedAndClaimed)
				};
				dailyAdventureSmallGridItem.Refresh(data2, Data.RewardState == ERewardState.FinishedAndUnClaimed, Data.RewardState == ERewardState.Progress);
			}
			dailyAdventureSmallGridItem.SetActive(flag);
		}
		UUIText? text = GetText(2);
		value = dailyAdventurePointConfig.Value;
		text.SetText(value.NeedPt.ToString(), true);
		RefreshState(data.RewardState);
	}

	private void RefreshState(ERewardState state)
	{
		switch (state)
		{
		case ERewardState.Progress:
			SetTextChangeColor(useChangeColor: false);
			GetText(5).ShowTextNew("Text_ActivityTaskOngoing_Text");
			GetItem(1).SetUIActive(true);
			GetItem(6).SetUIActive(false);
			GetItem(7).SetUIActive(false);
			GetItem(8).SetUIActive(false);
			break;
		case ERewardState.FinishedAndUnClaimed:
			SetTextChangeColor(useChangeColor: true);
			GetText(5).ShowTextNew("Text_ActivityTaskReceive_Text");
			GetItem(1).SetUIActive(false);
			GetItem(6).SetUIActive(true);
			GetItem(7).SetUIActive(true);
			GetItem(8).SetUIActive(false);
			break;
		case ERewardState.FinishedAndClaimed:
			SetTextChangeColor(useChangeColor: false);
			GetText(5).ShowTextNew("Text_ActivityTaskClaimed_Text");
			GetItem(1).SetUIActive(true);
			GetItem(6).SetUIActive(false);
			GetItem(7).SetUIActive(false);
			GetItem(8).SetUIActive(true);
			break;
		}
	}

	private void SetTextChangeColor(bool useChangeColor)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(5);
		bool flag = useChangeColor;
		Nullable val = ((UUIItem)GetText(5)).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
	}

	private List<TItem> GetPreviewReward(int dropId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(dropId);
		object obj;
		if (!dropPackage.HasValue)
		{
			obj = null;
		}
		else
		{
			DropPackage valueOrDefault = dropPackage.GetValueOrDefault();
			obj = valueOrDefault.DropPreview();
		}
		Dictionary<int, int> dictionary = (Dictionary<int, int>)obj;
		List<TItem> list = new List<TItem>();
		if (dictionary == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key = item2.Key;
			int value = item2.Value;
			TItem item = new TItem
			{
				ItemData = new InventoryDefine.GetItemData(key, 0),
				Count = value
			};
			list.Add(item);
		}
		return list;
	}

	private void RequestReward()
	{
		if (Data != null && Data.RewardState == ERewardState.FinishedAndUnClaimed)
		{
			ActivityDailyAdventureController.Instance.RequestPointReward(Data.RewardId);
		}
	}
}
