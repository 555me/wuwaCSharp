using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGamePresetChoiceItem : DiceGameEntryGrid<DiceGamePresetChoiceData>
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int TxtName = 1;

		public const int BtnCoreItem = 2;

		public const int PnlBadgeLayout = 3;

		public const int BadgeItem = 4;

		public const int PnlDiceLayout = 5;

		public const int DiceItem = 6;

		public const int PanelNum = 7;

		public const int TxtNum = 8;

		public const int PnlLock = 9;

		public const int TxtLock = 10;

		public const int RedDot = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePresetChoiceItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePresetChoiceItem diceGamePresetChoiceItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGamePresetChoiceItem.Core = new DiceGameEntryCorePanel
					{
						Interactive = false
					};
					UniTask val = diceGamePresetChoiceItem.Core.CreateThenShowByActorAsync(((UActorComponent)diceGamePresetChoiceItem.GetItem(2)).GetOwner());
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
				UUIHorizontalLayout? horizontalLayout = diceGamePresetChoiceItem.GetHorizontalLayout(3);
				Func<DiceGameEntryBadgePanel> gridProxyCreateFunction = () => new DiceGameEntryBadgePanel();
				AActor owner = ((UActorComponent)diceGamePresetChoiceItem.GetItem(4)).GetOwner();
				diceGamePresetChoiceItem.Badges = new GenericLayout<DiceGameEntryBadgePanel, DiceGameEntryBadgeData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				UUIHorizontalLayout? horizontalLayout2 = diceGamePresetChoiceItem.GetHorizontalLayout(5);
				Func<DiceGameEntryDicePanel> gridProxyCreateFunction2 = () => new DiceGameEntryDicePanel();
				AActor owner2 = ((UActorComponent)diceGamePresetChoiceItem.GetItem(6)).GetOwner();
				diceGamePresetChoiceItem.Dice = new GenericLayout<DiceGameEntryDicePanel, DiceGameEntryDiceData>((UUILayoutBase)(object)horizontalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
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

	private const string OwnedCountTextId = "PrefabTextItem_3577071501_Text";

	private const string LockTextId = "PrefabTextItem_2017774205_Text";

	private const float MissingIconAlpha = 0.5f;

	private DiceGamePresetChoiceData? Data;

	private DiceGameEntryCorePanel? Core;

	private GenericLayout<DiceGameEntryBadgePanel, DiceGameEntryBadgeData>? Badges;

	private GenericLayout<DiceGameEntryDicePanel, DiceGameEntryDiceData>? Dice;

	private Action? Reselect;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action<EToggleState>)((EToggleState state) =>
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Invalid comparison between Unknown and I4
			DiceGamePresetChoiceData? data = Data;
			if (data.HasValue && data.GetValueOrDefault().Selected)
			{
				UUIExtendToggle? extendToggle = GetExtendToggle(0);
				if (extendToggle != null)
				{
					extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
				}
				Preview();
			}
			else if ((int)state == 1)
			{
				Preview();
			}
		}));
		BtnBindInfo = list2;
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
		Reselect = Preview;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnUndeterminedClicked.Add(Reselect);
		}
	}

	private void Preview()
	{
		DiceGamePresetChoiceData? data = Data;
		if (data.HasValue)
		{
			DiceGamePresetChoiceData valueOrDefault = data.GetValueOrDefault();
			if (!valueOrDefault.Locked)
			{
				valueOrDefault.OnPreview(valueOrDefault.PresetId);
			}
		}
	}

	public override void Refresh(DiceGamePresetChoiceData data, bool isSelected, int gridIndex)
	{
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(data.Loadout.Name, true);
		}
		Core?.Refresh(data.Loadout.CoreBadgeId, useEffectiveLevel: true, data.ActivityId);
		DiceGameViewData diceGameViewData = ((!data.Locked && data.ActivityId > 0) ? DiceGameModel.Instance.GetViewData(data.ActivityId) : null);
		List<DiceGameEntryBadgeData> list = new List<DiceGameEntryBadgeData>();
		for (int i = 0; i < data.BadgeSlots; i++)
		{
			int num = ((i < data.Loadout.BadgeIds.Count) ? data.Loadout.BadgeIds[i] : 0);
			float iconAlpha = ((diceGameViewData != null && num > 0 && !DiceGameLoadoutRules.OwnsBadge(diceGameViewData, num)) ? 0.5f : 1f);
			list.Add(new DiceGameEntryBadgeData(num, Locked: false, null, Interactive: false, ShowEmptyAdd: true, ShowUnused: false, iconAlpha));
		}
		Badges?.RefreshByData(list);
		List<DiceGameEntryDiceData> list2 = new List<DiceGameEntryDiceData>(data.Loadout.DiceConfIds.Count);
		Dictionary<int, int> dictionary = ((diceGameViewData != null) ? new Dictionary<int, int>() : null);
		foreach (int diceConfId in data.Loadout.DiceConfIds)
		{
			float iconAlpha2 = 1f;
			if (diceGameViewData != null && dictionary != null)
			{
				dictionary.TryGetValue(diceConfId, out var value);
				dictionary[diceConfId] = value + 1;
				if (value >= DiceGameLoadoutRules.OwnedDiceCount(diceGameViewData, diceConfId))
				{
					iconAlpha2 = 0.5f;
				}
			}
			list2.Add(new DiceGameEntryDiceData(diceConfId, iconAlpha2));
		}
		Dice?.RefreshByData(list2);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(!data.Locked);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "PrefabTextItem_3577071501_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { data.OwnedItemCount, data.TotalItemCount }));
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(data.Locked);
		}
		if (data.Locked)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "PrefabTextItem_2017774205_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(data.LockedCoreName ?? string.Empty));
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(data.Selected ? 1 : 0), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
		if (extendToggle2 != null)
		{
			((UUISelectableComponent)extendToggle2).SetSelfInteractive(!data.Locked);
		}
		RefreshRedDot();
	}

	private void RefreshRedDot()
	{
		UUIItem? item = GetItem(11);
		if (item == null)
		{
			return;
		}
		DiceGamePresetChoiceData? data = Data;
		int uIActive;
		if (data.HasValue)
		{
			DiceGamePresetChoiceData valueOrDefault = data.GetValueOrDefault();
			if (valueOrDefault.ActivityId > 0)
			{
				uIActive = (DiceGameModel.Instance.IsPresetNew(valueOrDefault.ActivityId, valueOrDefault.PresetId) ? 1 : 0);
				goto IL_004a;
			}
		}
		uIActive = 0;
		goto IL_004a;
		IL_004a:
		item.SetUIActive((byte)uIActive != 0);
	}

	public override void Clear()
	{
		Data = null;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(false);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(string.Empty, true);
		}
		UUIText? text2 = GetText(8);
		if (text2 != null)
		{
			text2.SetText(string.Empty, true);
		}
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		Core?.Refresh(0);
		Badges?.RefreshByData(Array.Empty<DiceGameEntryBadgeData>());
		Dice?.RefreshByData(Array.Empty<DiceGameEntryDiceData>());
	}

	protected override void OnBeforeDestroy()
	{
		Data = null;
		if (Reselect != null)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.OnUndeterminedClicked.Remove(Reselect);
			}
		}
		Reselect = null;
	}

	public override object GetKey(DiceGamePresetChoiceData data, int gridIndex)
	{
		return data.PresetId;
	}
}
