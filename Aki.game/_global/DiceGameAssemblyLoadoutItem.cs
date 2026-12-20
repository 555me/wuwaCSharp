using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameAssemblyLoadoutItem : DiceGameEntryGrid<DiceGameAssemblyLoadoutData>, IGridProxy<DiceGameAssemblyLoadoutData>, IGridProxy
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int PnlInfo = 1;

		public const int BtnCoreItem = 2;

		public const int PnlBadgeHor = 3;

		public const int BadgeItem = 4;

		public const int PnlDiceHor = 5;

		public const int DiceItem = 6;

		public const int TxtName = 7;

		public const int TxtIndex = 8;

		public const int PnlUse = 9;

		public const int PnlEmpty = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyLoadoutItem _003C_003E4__this;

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
			DiceGameAssemblyLoadoutItem diceGameAssemblyLoadoutItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameAssemblyLoadoutItem.Core = new DiceGameEntryCorePanel
					{
						Interactive = false
					};
					UniTask val = diceGameAssemblyLoadoutItem.Core.CreateThenShowByActorAsync(((UActorComponent)diceGameAssemblyLoadoutItem.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				UUIHorizontalLayout? horizontalLayout = diceGameAssemblyLoadoutItem.GetHorizontalLayout(3);
				Func<DiceGameEntryBadgePanel> gridProxyCreateFunction = () => new DiceGameEntryBadgePanel();
				AActor owner = ((UActorComponent)diceGameAssemblyLoadoutItem.GetItem(4)).GetOwner();
				diceGameAssemblyLoadoutItem.Badges = new GenericLayout<DiceGameEntryBadgePanel, DiceGameEntryBadgeData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				UUIHorizontalLayout? horizontalLayout2 = diceGameAssemblyLoadoutItem.GetHorizontalLayout(5);
				Func<DiceGameEntryDicePanel> gridProxyCreateFunction2 = () => new DiceGameEntryDicePanel();
				AActor owner2 = ((UActorComponent)diceGameAssemblyLoadoutItem.GetItem(6)).GetOwner();
				diceGameAssemblyLoadoutItem.Dice = new GenericLayout<DiceGameEntryDicePanel, DiceGameEntryDiceData>((UUILayoutBase)(object)horizontalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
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

	private DiceGameAssemblyLoadoutData Data;

	private DiceGameEntryCorePanel? Core;

	private GenericLayout<DiceGameEntryBadgePanel, DiceGameEntryBadgeData>? Badges;

	private GenericLayout<DiceGameEntryDicePanel, DiceGameEntryDiceData>? Dice;

	protected override void OnRegisterComponent()
	{
		int num = 11;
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
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIArtText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action<EToggleState>)((EToggleState state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 1 && !Data.Pending)
			{
				Data.OnSelect(Data.Index);
			}
		}));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(DiceGameAssemblyLoadoutData data, bool isSelected, int gridIndex)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		bool flag = data.Loadout != null;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(data.Selected ? 1 : 0), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
		if (extendToggle2 != null)
		{
			((UUISelectableComponent)extendToggle2).SetSelfInteractive(!data.Pending);
		}
		UUIText? text = GetText(7);
		if (text != null)
		{
			text.SetText(flag ? DiceGameLoadoutRules.LoadoutDisplayName(data.Loadout.Name) : string.Empty, true);
		}
		UUIArtText? artText = GetArtText(8);
		if (artText != null)
		{
			artText.SetText((data.Index + 1).ToString("D2"));
		}
		UUIItem? item3 = GetItem(9);
		if (item3 != null)
		{
			item3.SetUIActive(flag && data.InUse);
		}
		Core?.Refresh(data.Loadout?.CoreBadgeId ?? 0, useEffectiveLevel: true, data.ActivityId);
		List<DiceGameEntryBadgeData> list = new List<DiceGameEntryBadgeData>();
		Nullable activity = DiceGameConfig.Instance.GetActivity(data.ActivityId);
		int num;
		if (!activity.HasValue)
		{
			num = data.Loadout?.BadgeIds.Count ?? 0;
		}
		else
		{
			DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
			num = valueOrDefault.BadgeEquipMaxCount;
		}
		int num2 = num;
		int unlockedBadgeSlots = DiceGameEntryController.GetUnlockedBadgeSlots(data.ActivityId, data.RankLevel);
		if (flag)
		{
			for (int i = 0; i < num2; i++)
			{
				list.Add(new DiceGameEntryBadgeData((i < data.Loadout.BadgeIds.Count) ? data.Loadout.BadgeIds[i] : 0, i >= unlockedBadgeSlots, null, Interactive: false));
			}
		}
		Badges?.RefreshByData(list);
		List<DiceGameEntryDiceData> list2 = new List<DiceGameEntryDiceData>();
		if (flag)
		{
			foreach (int diceConfId in data.Loadout.DiceConfIds)
			{
				list2.Add(new DiceGameEntryDiceData(diceConfId));
			}
		}
		Dice?.RefreshByData(list2);
	}

	public UniTask RefreshAsync(DiceGameAssemblyLoadoutData data, bool isSelected, int gridIndex)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Refresh(data, isSelected, gridIndex);
		return UniTask.CompletedTask;
	}

	public override void Clear()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
		if (extendToggle2 != null)
		{
			((UUISelectableComponent)extendToggle2).SetSelfInteractive(false);
		}
		UUIText? text = GetText(7);
		if (text != null)
		{
			text.SetText(string.Empty, true);
		}
		UUIArtText? artText = GetArtText(8);
		if (artText != null)
		{
			artText.SetText(string.Empty);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(10);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		Core?.Refresh(0);
		Badges?.RefreshByData(Array.Empty<DiceGameEntryBadgeData>());
		Dice?.RefreshByData(Array.Empty<DiceGameEntryDiceData>());
	}

	public override object GetKey(DiceGameAssemblyLoadoutData data, int gridIndex)
	{
		return data.Index;
	}
}
