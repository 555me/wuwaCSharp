using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGamePrepareInfoPanel : UiPanelBase
{
	private class EComponents
	{
		public const int TexRole = 0;

		public const int UiItem_DiceRankSmall = 1;

		public const int TxtName = 2;

		public const int BtnCoreItem = 3;

		public const int PnlItemHor = 4;

		public const int BtnAccessoriesItem = 5;

		public const int PnlDiceHor = 6;

		public const int UiItem_Dice = 7;

		public const int PnlUnlock = 8;

		public const int BtnCommon2 = 9;

		public const int RedDot = 10;

		public const int TxtTips = 11;

		public const int TxtUnlockTips = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePrepareInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePrepareInfoPanel diceGamePrepareInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGamePrepareInfoPanel.Rank = new DiceGameEntryRankPanel();
					diceGamePrepareInfoPanel.Core = new DiceGameEntryCorePanel
					{
						Interactive = false
					};
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						diceGamePrepareInfoPanel.Rank.CreateThenShowByActorAsync(((UActorComponent)diceGamePrepareInfoPanel.GetItem(1)).GetOwner()),
						diceGamePrepareInfoPanel.Core.CreateThenShowByActorAsync(((UActorComponent)diceGamePrepareInfoPanel.GetItem(3)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				UUIHorizontalLayout? horizontalLayout = diceGamePrepareInfoPanel.GetHorizontalLayout(4);
				Func<DiceGameEntryBadgePanel> gridProxyCreateFunction = () => new DiceGameEntryBadgePanel();
				AActor owner = ((UActorComponent)diceGamePrepareInfoPanel.GetItem(5)).GetOwner();
				diceGamePrepareInfoPanel.Badges = new GenericLayout<DiceGameEntryBadgePanel, DiceGameEntryBadgeData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				UUIHorizontalLayout? horizontalLayout2 = diceGamePrepareInfoPanel.GetHorizontalLayout(6);
				Func<DiceGameEntryDicePanel> gridProxyCreateFunction2 = () => new DiceGameEntryDicePanel();
				AActor owner2 = ((UActorComponent)diceGamePrepareInfoPanel.GetItem(7)).GetOwner();
				diceGamePrepareInfoPanel.Dice = new GenericLayout<DiceGameEntryDicePanel, DiceGameEntryDiceData>((UUILayoutBase)(object)horizontalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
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

	private const string ChangeLoadoutTextId = "PrefabTextItem_818368787_Text";

	private const string ViewLoadoutTextId = "PrefabTextItem_242013741_Text";

	private const string EmptySlotTextId = "FateDice_Preparation_EmptySlot";

	private const string NewItemTextId = "FateDice_Preparation_NewItem";

	private int ActivityId;

	private int NpcId;

	private int RankLevel;

	private DiceGameEntryRankPanel? Rank;

	private DiceGameEntryCorePanel? Core;

	private GenericLayout<DiceGameEntryBadgePanel, DiceGameEntryBadgeData>? Badges;

	private GenericLayout<DiceGameEntryDicePanel, DiceGameEntryDiceData>? Dice;

	private DiceGameLoadoutSnapshot? Loadout;

	internal Action? OnChange;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnDetailsClicked));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		Rank?.Destroy();
		Core?.Destroy();
		Rank = null;
		Core = null;
	}

	internal void Refresh(int activityId, int rankLevel, string name, string portrait, DiceGameLoadoutSnapshot? loadout, bool isSelf, int npcId = 0)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		ActivityId = activityId;
		NpcId = npcId;
		RankLevel = rankLevel;
		Loadout = loadout;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(name, true);
		}
		SetTextureByPath(portrait, GetTexture(0));
		Rank?.Refresh(activityId, rankLevel, useSmallIcon: true);
		int num = loadout?.CoreBadgeId ?? 0;
		int level = ((!isSelf) ? DiceGameLoadoutRules.CoreBadgeLevelByRank(num, rankLevel, activityId) : 0);
		Core?.Refresh(num, isSelf, activityId, level);
		Nullable activity = DiceGameConfig.Instance.GetActivity(activityId);
		int num2;
		if (!activity.HasValue)
		{
			num2 = 0;
		}
		else
		{
			DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
			num2 = valueOrDefault.BadgeEquipMaxCount;
		}
		int num3 = num2;
		int num4 = (isSelf ? DiceGameEntryController.GetUnlockedBadgeSlots(activityId, rankLevel) : num3);
		List<DiceGameEntryBadgeData> list = new List<DiceGameEntryBadgeData>();
		for (int i = 0; i < Math.Min(num4, num3); i++)
		{
			int num5 = ((loadout != null && i < loadout.BadgeIds.Count) ? loadout.BadgeIds[i] : 0);
			if (isSelf || num5 > 0)
			{
				list.Add(new DiceGameEntryBadgeData(num5, Locked: false, null, Interactive: false));
			}
		}
		Badges?.RefreshByData(list);
		List<DiceGameEntryDiceData> list2 = new List<DiceGameEntryDiceData>();
		if (loadout != null)
		{
			foreach (int diceConfId in loadout.DiceConfIds)
			{
				list2.Add(new DiceGameEntryDiceData(diceConfId));
			}
		}
		Dice?.RefreshByData(list2);
		RefreshRedDotAndUnlockTip(isSelf, isSelf && HasEmptyBadgeSlot(loadout, num4));
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(true);
			}
		}
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(isSelf || loadout != null);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(11), isSelf ? "PrefabTextItem_818368787_Text" : "PrefabTextItem_242013741_Text");
	}

	internal void RefreshRedDot(int activityId, int rankLevel, DiceGameLoadoutSnapshot? loadout)
	{
		ActivityId = activityId;
		Loadout = loadout;
		int unlockedBadgeSlots = DiceGameEntryController.GetUnlockedBadgeSlots(activityId, rankLevel);
		RefreshRedDotAndUnlockTip(isSelf: true, HasEmptyBadgeSlot(loadout, unlockedBadgeSlots));
	}

	private static bool HasEmptyBadgeSlot(DiceGameLoadoutSnapshot? loadout, int unlocked)
	{
		if (loadout == null)
		{
			return false;
		}
		for (int i = 0; i < unlocked; i++)
		{
			if (((i < loadout.BadgeIds.Count && loadout.BadgeIds[i] != 0) ? 1 : 0) <= (false ? 1 : 0))
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshRedDotAndUnlockTip(bool isSelf, bool hasEmptyBadgeSlot)
	{
		bool flag = isSelf && DiceGameModel.Instance.HasNewEquipItem(ActivityId);
		string text;
		if (isSelf)
		{
			if (hasEmptyBadgeSlot)
			{
				text = "FateDice_Preparation_EmptySlot";
			}
			else
			{
				text = (flag ? "FateDice_Preparation_NewItem" : string.Empty);
			}
		}
		else
		{
			text = string.Empty;
		}
		bool flag2 = !string.IsNullOrEmpty(text);
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
		if (flag2)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(12), text);
		}
	}

	private void OnDetailsClicked()
	{
		if (OnChange != null)
		{
			OnChange();
		}
		else
		{
			ShowLoadoutDetails();
		}
	}

	private void ShowLoadoutDetails()
	{
		if (Loadout != null)
		{
			UiManager.Instance.OpenView(EUiViewName.DiceGameAssemblyView, new DiceGameLoadoutDetailData(ActivityId, Loadout, NpcId, RankLevel));
		}
	}
}
