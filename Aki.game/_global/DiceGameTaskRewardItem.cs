using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameTaskRewardItem : DiceGameEntryGrid<DiceGameTaskRewardData>
{
	private class EComponents
	{
		public const int ClaimButton = 0;

		public const int ProgressButton = 1;

		public const int ClaimedRoot = 2;

		public const int DescriptionText = 3;

		public const int ProgressText = 4;

		public const int RewardScroll = 5;

		public const int StateText = 6;

		public const int ClaimedSprite = 7;

		public const int RepeatRoot = 8;

		public const int RepeatText = 9;

		public const int RewardTemplate = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClaimAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameTaskRewardItem _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Invalid comparison between Unknown and I4
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTaskRewardItem diceGameTaskRewardItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				}
				if (diceGameTaskRewardItem.ActivityId > 0 && diceGameTaskRewardItem.TaskId > 0 && (int)diceGameTaskRewardItem.Status == 1 && !ActivityController.Instance.IsBpTaskRewardPending())
				{
					val = ActivityController.Instance.ClaimBpTaskRewardsAsync(diceGameTaskRewardItem.ActivityId, new int[1] { diceGameTaskRewardItem.TaskId }).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CClaimAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00aa;
				}
				goto end_IL_000e;
				IL_00aa:
				val.GetResult();
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameTaskRewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTaskRewardItem CS_0024_003C_003E8__locals12 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = CS_0024_003C_003E8__locals12.GetScrollViewWithScrollbar(5);
					Func<DiceGameRewardGrid> gridProxyCreateFunction = CS_0024_003C_003E8__locals12.CreateRewardGrid;
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals12.GetItem(10)).GetOwner();
					CS_0024_003C_003E8__locals12.RewardScroll = new GenericScrollViewNew<DiceGameRewardGrid, TItem>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					CS_0024_003C_003E8__locals12.ClaimButton = new ButtonItem();
					UniTask val = CS_0024_003C_003E8__locals12.ClaimButton.OnlyCreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals12.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals12.AddChild(CS_0024_003C_003E8__locals12.ClaimButton);
				CS_0024_003C_003E8__locals12.ClaimButton.SetLocalTextNew("PrefabTextItem_2315884324_Text");
				CS_0024_003C_003E8__locals12.ClaimButton.SetFunction((int _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget(CS_0024_003C_003E8__locals12.ClaimAsync());
				});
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

	private const string ClaimTextId = "PrefabTextItem_2315884324_Text";

	private const string ProgressTextId = "PrefabTextItem_1090321532_Text";

	private const string StateClaimableTextId = "PrefabTextItem_357045385_Text";

	private const string StateClaimedTextId = "PrefabTextItem_3921709175_Text";

	private const string StateInProgressTextId = "PrefabTextItem_1591266527_Text";

	private const string RepeatTimesTextId = "PrefabTextItem_3043136494_Text";

	private GenericScrollViewNew<DiceGameRewardGrid, TItem>? RewardScroll;

	private ButtonItem? ClaimButton;

	private ConditionTaskState Status;

	private int ActivityId;

	private int TaskId;

	protected override void OnRegisterComponent()
	{
		int num = 11;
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
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		RefreshClaimState();
	}

	public override void Refresh(DiceGameTaskRewardData data, bool isSelected, int gridIndex)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Invalid comparison between Unknown and I4
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Invalid comparison between Unknown and I4
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Invalid comparison between Unknown and I4
		ActivityBpTaskSnapshot task = data.Task;
		ActivityId = data.ActivityId;
		TaskId = task.Id;
		Status = task.Status;
		bool flag = (int)task.Status == 2;
		RefreshClaimState();
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		RefreshDescription(data.Config);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "PrefabTextItem_1090321532_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { task.Current, task.Target }));
		LguiUtil instance = LguiUtil.Instance;
		UUIText text = GetText(6);
		ConditionTaskState status = task.Status;
		string textStringId;
		if ((int)status == 1)
		{
			textStringId = "PrefabTextItem_357045385_Text";
		}
		else
		{
			textStringId = (((int)status != 2) ? "PrefabTextItem_1591266527_Text" : "PrefabTextItem_3921709175_Text");
		}
		instance.SetLocalTextNew(text, textStringId);
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(!flag && (int)task.Status != 1);
		}
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		RefreshReward(data.Config);
		int num = data.Config?.MaxRepeatTimes ?? 0;
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(num > 1);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "PrefabTextItem_3043136494_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			Math.Clamp(task.FinishTimes, 0, num),
			num
		}));
	}

	public override object GetKey(DiceGameTaskRewardData data, int gridIndex)
	{
		return data.Task.Id;
	}

	public override void Clear()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ActivityId = 0;
		TaskId = 0;
		Status = (ConditionTaskState)0;
		ClaimButton?.SetUiActive(visibility: false);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		RewardScroll?.RefreshByData(Array.Empty<TItem>());
	}

	protected override void OnBeforeDestroy()
	{
		RewardScroll?.GetGenericLayout()?.ClearChildren();
		RewardScroll = null;
		ClaimButton = null;
	}

	private void RefreshClaimState()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		bool flag = TaskId > 0 && (int)Status == 1;
		ClaimButton?.SetUiActive(flag);
		ClaimButton?.SetEnableClick(flag && !ActivityController.Instance.IsBpTaskRewardPending());
	}

	[AsyncStateMachine(typeof(_003CClaimAsync_003Ed__20))]
	private UniTask ClaimAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CClaimAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClaimAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshDescription(ActivityBpTaskConfig? config)
	{
		UUIText text = GetText(3);
		if (!config.HasValue || IsPlaceholderText(config.Value.Desc))
		{
			if (text != null)
			{
				text.SetText(string.Empty, true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, config.Value.Desc, ParseDescParams(config.Value.DescParams));
		}
	}

	private void RefreshReward(ActivityBpTaskConfig? config)
	{
		if (RewardScroll == null || !config.HasValue || config.Value.DropId <= 0)
		{
			RewardScroll?.RefreshByData(Array.Empty<TItem>());
		}
		else
		{
			RewardScroll.RefreshByData(RewardConfig.Instance.GetDropPackagePreviewItemList(config.Value.DropId));
		}
	}

	private DiceGameRewardGrid CreateRewardGrid()
	{
		DiceGameRewardGrid diceGameRewardGrid = new DiceGameRewardGrid();
		diceGameRewardGrid.ShowReceivedCallBack = (TItem _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)Status == 2;
		};
		diceGameRewardGrid.ShowReceivableCallBack = (TItem _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)Status == 1;
		};
		diceGameRewardGrid.SetUseFixedAsync(bUseFixedAsync: true);
		return diceGameRewardGrid;
	}

	private static string[] ParseDescParams(string value)
	{
		if (IsPlaceholderText(value))
		{
			return Array.Empty<string>();
		}
		string text = value.Trim();
		if (text.Length >= 2 && text[0] == '[')
		{
			string text2 = text;
			if (text2[text2.Length - 1] == ']')
			{
				string text3 = text;
				text = text3.Substring(1, text3.Length - 1 - 1);
			}
		}
		string[] array = text.Split(new char[3] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = array[i].Trim();
		}
		return array;
	}

	private static bool IsPlaceholderText(string? value)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.Equals(value, "test", StringComparison.OrdinalIgnoreCase))
		{
			return value == "10";
		}
		return true;
	}
}
