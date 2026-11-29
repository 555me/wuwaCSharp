using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameAssemblyDiceItem : DiceGameEntryGrid<DiceGameAssemblyItemData>, IGridProxy<DiceGameAssemblyItemData>
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int PnlDice = 1;

		public const int ItemBase = 2;

		public const int TxtDiceName = 3;

		public const int TxtDiceCount = 4;

		public const int TxtDiceNum = 5;

		public const int PnlBadge = 6;

		public const int BtnCoreItem = 7;

		public const int TxtBadgeName = 8;

		public const int TxtBadgeNum = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyDiceItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyDiceItem CS_0024_003C_003E8__locals14 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0167;
					}
					CS_0024_003C_003E8__locals14.Dice = new SmallItemGrid();
					val2 = CS_0024_003C_003E8__locals14.Dice.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				CS_0024_003C_003E8__locals14.Dice.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
				CS_0024_003C_003E8__locals14.Dice.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
				{
					CS_0024_003C_003E8__locals14.ShowTips();
				});
				CS_0024_003C_003E8__locals14.Badge = new DiceGameEntryCorePanel
				{
					OnClick = () =>
					{
						if (CS_0024_003C_003E8__locals14.Data.Interactive && CS_0024_003C_003E8__locals14.ConfigId > 0)
						{
							CS_0024_003C_003E8__locals14.Data.OnShowTips(CS_0024_003C_003E8__locals14.Data.Type, CS_0024_003C_003E8__locals14.ConfigId);
						}
					}
				};
				val2 = CS_0024_003C_003E8__locals14.Badge.CreateThenShowByActorAsync(((UActorComponent)((ULGUIBehaviour)CS_0024_003C_003E8__locals14.GetButton(7)).RootUIComp.Get()).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_0167;
				IL_0167:
				val.GetResult();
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

	private const string EquippedCountTextId = "FateDice_Preparation_Count";

	private const string DiceNumTextId = "PrefabTextItem_3005247154_Text";

	private const string BadgeNumTextId = "PrefabTextItem_2728495883_Text";

	private SmallItemGrid? Dice;

	private DiceGameEntryCorePanel? Badge;

	private int ConfigId;

	private bool Selected;

	private DiceGameAssemblyItemData Data;

	private Action? UndeterminedClicked;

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
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action<EToggleState>)((EToggleState _) =>
		{
			DiceGameEntryGrid<DiceGameAssemblyItemData>.SetToggleChecked(GetExtendToggle(0), Selected);
			ShowTips();
		}));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UndeterminedClicked = ShowTips;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnUndeterminedClicked.Add(UndeterminedClicked);
		}
	}

	private void ShowTips()
	{
		if (ConfigId > 0 && Data.Interactive)
		{
			Data.OnShowTips(Data.Type, ConfigId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (UndeterminedClicked != null)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.OnUndeterminedClicked.Remove(UndeterminedClicked);
			}
		}
		UndeterminedClicked = null;
	}

	public override void Refresh(DiceGameAssemblyItemData data, bool isSelected, int gridIndex)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		ConfigId = data.Id;
		Selected = isSelected;
		bool flag = data.Type == EDiceGameAssemblyItemType.Dice;
		Nullable val = (flag ? DiceGameConfig.Instance.GetDice(data.Id) : ((Nullable)null));
		Nullable val2 = ((!flag) ? DiceGameConfig.Instance.GetBadge(data.Id) : ((Nullable)null));
		Nullable val3 = ((!flag) ? DiceGameConfig.Instance.GetCoreBadge(data.Id) : ((Nullable)null));
		bool hasValue = val3.HasValue;
		bool flag2 = !hasValue;
		Dice?.SetActive(flag2);
		Dice?.SetToggleInteractive(flag2 && data.Id > 0 && data.Interactive);
		DiceGameBadge valueOrDefault;
		DiceGameDice valueOrDefault2;
		if (flag2)
		{
			SmallItemGrid? dice = Dice;
			if (dice != null)
			{
				PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid
				{
					IconPath = (flag ? DiceGamePresentationConfig.GetDiceDetailedIcon(data.Id) : DiceGamePresentationConfig.GetBadgeAssemblyIcon(data.Id))
				};
				int rarity;
				if (!val.HasValue)
				{
					if (!val2.HasValue)
					{
						rarity = 0;
					}
					else
					{
						valueOrDefault = val2.GetValueOrDefault();
						rarity = valueOrDefault.Rarity;
					}
				}
				else
				{
					valueOrDefault2 = val.GetValueOrDefault();
					rarity = valueOrDefault2.Rarity;
				}
				propSmallItemGrid.QualityIcon = DiceGameUtil.GetSmallGridQualityBg(rarity);
				dice.Apply(propSmallItemGrid);
			}
		}
		Badge?.SetUiActive(hasValue);
		if (hasValue)
		{
			Badge?.Refresh(data.Id);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(hasValue);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			object obj;
			if (!flag2)
			{
				obj = string.Empty;
			}
			else
			{
				object obj2;
				if (!val.HasValue)
				{
					obj2 = null;
				}
				else
				{
					valueOrDefault2 = val.GetValueOrDefault();
					obj2 = valueOrDefault2.Name;
				}
				if (obj2 == null)
				{
					if (!val2.HasValue)
					{
						obj2 = null;
					}
					else
					{
						valueOrDefault = val2.GetValueOrDefault();
						obj2 = valueOrDefault.Name;
					}
					if (obj2 == null)
					{
						obj2 = string.Empty;
					}
				}
				obj = ConfigMultiTextLang.GetLocalTextNew((string)obj2, (string)null) ?? string.Empty;
			}
			text.SetText((string)obj, true);
		}
		UUIText text2 = GetText(4);
		bool flag3 = data.ShowEquippedCount && data.EquippedCount > 1;
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(flag2 & flag3);
		}
		if (flag3)
		{
			LguiUtil.Instance.SetLocalTextNew(text2, "FateDice_Preparation_Count", new _003C_003Ez__ReadOnlySingleElementList<object>(data.EquippedCount));
		}
		else if (text2 != null)
		{
			text2.SetText(string.Empty, true);
		}
		int num;
		int num2;
		if (!data.ReadOnly)
		{
			int equippedCount = data.EquippedCount;
			int ownedCount = data.OwnedCount;
			num = ownedCount;
			num2 = equippedCount;
		}
		else
		{
			int num3 = Math.Min(data.EquippedCount, data.OwnedCount);
			int ownedCount = data.EquippedCount;
			num = ownedCount;
			num2 = num3;
		}
		if (flag2)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "PrefabTextItem_3005247154_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num2, num }));
		}
		else
		{
			UUIText? text3 = GetText(5);
			if (text3 != null)
			{
				text3.SetText(string.Empty, true);
			}
		}
		UUIText? text4 = GetText(8);
		if (text4 != null)
		{
			object obj3;
			if (!hasValue)
			{
				obj3 = string.Empty;
			}
			else
			{
				object obj4;
				if (!val3.HasValue)
				{
					obj4 = null;
				}
				else
				{
					DiceGameCoreBadge valueOrDefault3 = val3.GetValueOrDefault();
					obj4 = valueOrDefault3.Name;
				}
				if (obj4 == null)
				{
					if (!val2.HasValue)
					{
						obj4 = null;
					}
					else
					{
						valueOrDefault = val2.GetValueOrDefault();
						obj4 = valueOrDefault.Name;
					}
					if (obj4 == null)
					{
						obj4 = string.Empty;
					}
				}
				obj3 = ConfigMultiTextLang.GetLocalTextNew((string)obj4, (string)null) ?? string.Empty;
			}
			text4.SetText((string)obj3, true);
		}
		if (hasValue)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "PrefabTextItem_2728495883_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num2, num }));
		}
		else
		{
			UUIText? text5 = GetText(9);
			if (text5 != null)
			{
				text5.SetText(string.Empty, true);
			}
		}
		UUIText? text6 = GetText(5);
		if (text6 != null)
		{
			((UUIItem)text6).SetUIActive(flag2 && !data.Opponent);
		}
		UUIText? text7 = GetText(9);
		if (text7 != null)
		{
			((UUIItem)text7).SetUIActive(hasValue && !data.Opponent);
		}
		DiceGameEntryGrid<DiceGameAssemblyItemData>.SetToggleChecked(GetExtendToggle(0), isSelected);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(data.Id > 0 && data.Interactive);
		}
	}

	public UniTask RefreshAsync(DiceGameAssemblyItemData data, bool isSelected, int gridIndex)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Refresh(data, isSelected, gridIndex);
		return UniTask.CompletedTask;
	}

	public override void OnSelected(bool fireEvent)
	{
		Selected = true;
		DiceGameEntryGrid<DiceGameAssemblyItemData>.SetToggleChecked(GetExtendToggle(0), isChecked: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		Selected = false;
		DiceGameEntryGrid<DiceGameAssemblyItemData>.SetToggleChecked(GetExtendToggle(0), isChecked: false);
	}

	public override void Clear()
	{
		ConfigId = 0;
		Selected = false;
		Data = default;
		Dice?.SetActive(visibility: false);
		Badge?.SetUiActive(visibility: false);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(string.Empty, true);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(string.Empty, true);
		}
		UUIText? text3 = GetText(4);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(false);
		}
		UUIText? text4 = GetText(5);
		if (text4 != null)
		{
			text4.SetText(string.Empty, true);
		}
		UUIText? text5 = GetText(8);
		if (text5 != null)
		{
			text5.SetText(string.Empty, true);
		}
		UUIText? text6 = GetText(9);
		if (text6 != null)
		{
			text6.SetText(string.Empty, true);
		}
		DiceGameEntryGrid<DiceGameAssemblyItemData>.SetToggleChecked(GetExtendToggle(0), isChecked: false);
	}

	public override object GetKey(DiceGameAssemblyItemData data, int gridIndex)
	{
		return $"{data.Type}:{data.Id}";
	}
}
