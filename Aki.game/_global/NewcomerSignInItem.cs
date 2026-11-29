using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class NewcomerSignInItem : GridProxyAbstract<OneItemConfig>
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int StateNormalRoot = 1;

		public const int NormalDayText = 2;

		public const int StateText = 3;

		public const int StateGetItem = 4;

		public const int GetDayText = 5;

		public const int GetStateText = 6;

		public const int PropItem = 7;

		public const int FinishMask = 8;

		public const int RedDotItem = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewcomerSignInItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewcomerSignInItem CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals7.Grid = new CommonItemSmallItemGrid();
					UniTask val = CS_0024_003C_003E8__locals7.Grid.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals7.GetItem(7)).GetOwner());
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
				CS_0024_003C_003E8__locals7.Grid.BindOnCanExecuteChange((object? obj, bool state, EToggleState eToggleState) => false);
				CS_0024_003C_003E8__locals7.Grid.BindOnExtendToggleClicked((MediumItemGridExtendCallback index) =>
				{
					CS_0024_003C_003E8__locals7.OnClickGrid();
				});
				CS_0024_003C_003E8__locals7.Grid.SetAllowClickBack(isAllow: false);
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

	private CommonItemSmallItemGrid Grid;

	private ActivitySevenDaySignData ActivityData;

	protected bool CanGetReward;

	private int ItemId;

	private Dictionary<int, Nullable> GrandRewardConfigMap;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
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

	private void OnClickToggle(EToggleState toggleState)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		if ((int)(ActivityData?.GetRewardStateByDay(GridIndex)).GetValueOrDefault() == 1)
		{
			ActivitySevenDaySignController.Instance.GetRewardByDay(ActivityData.Id, GridIndex);
		}
	}

	private void OnClickGrid()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if ((int)(ActivityData?.GetRewardStateByDay(GridIndex)).GetValueOrDefault() == 1)
		{
			ActivitySevenDaySignController.Instance.GetRewardByDay(ActivityData.Id, GridIndex);
			return;
		}
		GrandRewardConfigMap.TryGetValue(GridIndex + 1, out var value);
		if (value.HasValue)
		{
			ActivitySignGrandReward value2 = value.Value;
			if (value2.PreviewType == 1)
			{
				RoleController instance = RoleController.Instance;
				value2 = value.Value;
				instance.OpenRoleMainView(ERoleAgentType.Preview, 0, new List<int>(value2.GetPreviewListArray()));
				return;
			}
		}
		ItemController.Instance.OpenItemTipsByItemId(ItemId);
	}

	private string GetRewardStateTextId(SignState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (int)state switch
		{
			0 => "NeedSign", 
			1 => "CanGetReward", 
			2 => "CollectActivity_state_recived", 
			_ => "NeedSign", 
		};
	}

	public void SetDayText(int day)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "DayNum", new _003C_003Ez__ReadOnlySingleElementList<object>(day));
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "DayNum", new _003C_003Ez__ReadOnlySingleElementList<object>(day));
	}

	public void SetStateText(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), textId);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), textId);
	}

	public override void Refresh(OneItemConfig data, bool isSelected, int gridIndex)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityData != null)
		{
			GridIndex = gridIndex;
			SignState valueOrDefault = (ActivityData?.GetRewardStateByDay(gridIndex)).GetValueOrDefault();
			ItemId = data.ItemId;
			SetDayText(gridIndex + 1);
			bool flag = (int)valueOrDefault == 2;
			bool flag2 = (CanGetReward = (int)valueOrDefault == 1);
			SetStateText(GetRewardStateTextId(valueOrDefault));
			GetItem(1).SetUIActive(!flag2);
			GetItem(4).SetUIActive(flag2);
			GetItem(8).SetUIActive(flag);
			GetItem(9).SetUIActive(flag2);
			TItem data2 = new TItem(new InventoryDefine.GetItemData(data.ItemId, 0), data.Count);
			Grid?.Refresh(data2);
			Grid?.SetReceivableVisible(flag2);
			Grid?.SetReceivedVisible(flag);
		}
	}

	public void SetActivityData(ActivitySevenDaySignData data)
	{
		ActivityData = data;
	}

	public void SetGrandRewardConfigMap(Dictionary<int, Nullable> grandRewardConfigMap)
	{
		GrandRewardConfigMap = grandRewardConfigMap;
	}
}
