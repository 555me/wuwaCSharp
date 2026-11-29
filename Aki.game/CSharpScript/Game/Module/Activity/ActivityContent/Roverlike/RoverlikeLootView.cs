using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLootView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int Caption = 0;

		public const int LootScroll = 1;

		public const int LootItemTemplate = 2;

		public const int DetailCard = 3;

		public const int BtnConfirm = 4;

		public const int PnlActivated = 5;

		public const int PnlBubble = 6;

		public const int PnlElementIcon = 7;

		public const int TxtTips = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeLootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeLootView roverlikeLootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeLootView.DetailCard = new RoverlikeLootCardItem();
					roverlikeLootView.ElementIcon = new RoverlikeLootElementIcon();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						roverlikeLootView.DetailCard.CreateThenShowByActorAsync(((UActorComponent)roverlikeLootView.GetItem(3)).GetOwner()),
						roverlikeLootView.ElementIcon.CreateThenShowByActorAsync(((UActorComponent)roverlikeLootView.GetItem(7)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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

	protected PopupCaptionItem? Caption;

	protected ButtonItem? BtnConfirm;

	private UUIItem? BtnConfirmRoot;

	private UUIItem? PnlActivated;

	private UUIItem? PnlBubble;

	private RoverlikeLootElementIcon? ElementIcon;

	private UUIText? TxtTips;

	private LoopScrollView<RoverlikeLootItem, RoverlikeLootGainEntry>? LootScroll;

	private RoverlikeLootCardItem? DetailCard;

	private List<RoverlikeLootGainEntry> LootDataList = new List<RoverlikeLootGainEntry>();

	private RoverlikeLootGainEntry? SelectedEntry;

	private bool IsInGame;

	private bool CanSwitch = true;

	private readonly HashSet<int> EquippedLootIds = new HashSet<int>();

	private bool IsSelectMode;

	private Action<int, int>? OnConfirmSelect;

	private int DefaultSelectedLootId;

	private RoverlikeActivityData? ActivityData => RoverlikeActivityController.Instance?.GetCurrentActivityData();

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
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
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Caption = new PopupCaptionItem(GetItem(0));
		BtnConfirmRoot = GetItem(4);
		BtnConfirm = new ButtonItem(BtnConfirmRoot);
		PnlActivated = GetItem(5);
		PnlBubble = GetItem(6);
		TxtTips = GetText(8);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		LootScroll = new LoopScrollView<RoverlikeLootItem, RoverlikeLootGainEntry>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateLootItem);
		InitFromOpenParam();
		Caption.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		BtnConfirm.SetFunction(OnClickConfirm);
		if (!IsInGame)
		{
			ActivityData?.MarkLootUnlockRedDotRead();
		}
		RefreshLootScroll();
		UpdateConfirmState();
	}

	protected override void OnBeforeDestroy()
	{
		if (!IsInGame)
		{
			ActivityData?.ClearNewUnlockedLootIds();
		}
	}

	private void InitFromOpenParam()
	{
		RoverlikeLootViewOpenParam roverlikeLootViewOpenParam = OpenParam as RoverlikeLootViewOpenParam;
		IsInGame = roverlikeLootViewOpenParam?.IsInGame ?? false;
		List<RoverRogueGainEntry> loots = roverlikeLootViewOpenParam?.Loots ?? new List<RoverRogueGainEntry>();
		OnConfirmSelect = roverlikeLootViewOpenParam?.OnConfirmSelect;
		IsSelectMode = OnConfirmSelect != null;
		DefaultSelectedLootId = roverlikeLootViewOpenParam?.DefaultSelectedLootId ?? 0;
		EquippedLootIds.Clear();
		foreach (int item in roverlikeLootViewOpenParam?.EquippedLootIds ?? new List<int>())
		{
			EquippedLootIds.Add(item);
		}
		if (IsInGame)
		{
			InitInGame(roverlikeLootViewOpenParam);
		}
		else
		{
			InitOutOfGame(roverlikeLootViewOpenParam);
		}
		LootDataList = BuildLootDataList(loots);
	}

	private void InitInGame(RoverlikeLootViewOpenParam? param)
	{
		CanSwitch = param?.EnableUse == true;
	}

	private void InitOutOfGame(RoverlikeLootViewOpenParam? param)
	{
		CanSwitch = param?.EnableUse ?? true;
	}

	private List<RoverlikeLootGainEntry> BuildLootDataList(List<RoverRogueGainEntry> loots)
	{
		List<RoverlikeLootGainEntry> list = new List<RoverlikeLootGainEntry>();
		foreach (RoverRogueGainEntry loot in loots)
		{
			RoverlikeLootGainEntry roverlikeLootGainEntry = new RoverlikeLootGainEntry(loot);
			roverlikeLootGainEntry.IsEquipped = EquippedLootIds.Contains(roverlikeLootGainEntry.ConfigId);
			list.Add(roverlikeLootGainEntry);
		}
		list.Sort((RoverlikeLootGainEntry a, RoverlikeLootGainEntry b) =>
		{
			if (a.Unlock != b.Unlock)
			{
				if (!a.Unlock)
				{
					return 1;
				}
				return -1;
			}
			return (a.LootLv != b.LootLv) ? (b.LootLv - a.LootLv) : (a.ConfigId - b.ConfigId);
		});
		return list;
	}

	private RoverlikeLootItem CreateLootItem()
	{
		RoverlikeLootItem roverlikeLootItem = new RoverlikeLootItem();
		roverlikeLootItem.BindOnItemSelect(OnSelectLoot);
		roverlikeLootItem.GetHasRedDot = IsLootRedDotVisible;
		return roverlikeLootItem;
	}

	private bool IsLootRedDotVisible(RoverlikeLootGainEntry data)
	{
		if (IsInGame)
		{
			return false;
		}
		return ActivityData?.IsLootNewUnlocked(data.ConfigId) ?? false;
	}

	private void RefreshLootScroll()
	{
		LootScroll.RefreshByData(LootDataList, keepContentPosition: false, () =>
		{
			int defaultSelectIndex = GetDefaultSelectIndex();
			if (defaultSelectIndex >= 0)
			{
				OnSelectLoot(LootDataList[defaultSelectIndex]);
			}
		});
	}

	private int GetDefaultSelectIndex()
	{
		if (IsSelectMode && DefaultSelectedLootId > 0)
		{
			int num = LootDataList.FindIndex((RoverlikeLootGainEntry entry) => entry.ConfigId == DefaultSelectedLootId && IsSelectable(entry));
			if (num >= 0)
			{
				return num;
			}
		}
		int num2 = LootDataList.FindIndex((RoverlikeLootGainEntry entry) => entry.Unlock && EquippedLootIds.Contains(entry.ConfigId));
		if (num2 >= 0)
		{
			return num2;
		}
		int num3 = LootDataList.FindIndex((RoverlikeLootGainEntry entry) => IsSelectable(entry));
		if (num3 >= 0)
		{
			return num3;
		}
		if (LootDataList.Count <= 0)
		{
			return -1;
		}
		return 0;
	}

	private void OnSelectLoot(RoverlikeLootGainEntry entry)
	{
		if (SelectedEntry == entry)
		{
			return;
		}
		if (!IsInGame)
		{
			RoverlikeActivityData? activityData = ActivityData;
			if (activityData != null && activityData.IsLootNewUnlocked(entry.ConfigId))
			{
				ActivityData.MarkLootNewUnlockedRead(entry.ConfigId);
				int num = LootDataList.IndexOf(entry);
				if (num >= 0)
				{
					LootScroll?.RefreshGridProxy(num);
				}
			}
		}
		bool flag = SelectedEntry == null;
		SelectedEntry = entry;
		int num2 = LootDataList.IndexOf(entry);
		if (num2 >= 0)
		{
			LootScroll.SelectGridProxy(num2);
		}
		RefreshDetail(entry);
		UpdateConfirmState();
		if (!flag)
		{
			PlayOrReplaySequence("Switch");
		}
	}

	private bool IsSelectable(RoverlikeLootGainEntry entry)
	{
		if (entry.Unlock)
		{
			return !EquippedLootIds.Contains(entry.ConfigId);
		}
		return false;
	}

	private void RefreshDetail(RoverlikeLootGainEntry entry)
	{
		DetailCard?.Refresh(entry);
		RefreshApplyRoleType(entry);
	}

	private void RefreshApplyRoleType(RoverlikeLootGainEntry entry)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Nullable lootConfig = RoverlikeConfig.Instance.GetLootConfig(entry.ConfigId);
		int num;
		RoverRogueLoot valueOrDefault;
		if (!lootConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = lootConfig.GetValueOrDefault();
			num = valueOrDefault.ApplyRoleType;
		}
		int num2 = num;
		if (num2 != 0)
		{
			UUIItem? pnlBubble = PnlBubble;
			if (pnlBubble != null)
			{
				pnlBubble.SetUIActive(true);
			}
			Nullable roleTypeConfig = RoverlikeConfig.Instance.GetRoleTypeConfig(num2);
			RoverlikeLootElementIcon? elementIcon = ElementIcon;
			if (elementIcon != null)
			{
				object obj;
				if (!roleTypeConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					RoverRogueRoleType valueOrDefault2 = roleTypeConfig.GetValueOrDefault();
					obj = valueOrDefault2.ElementIcon;
				}
				if (obj == null)
				{
					obj = "";
				}
				elementIcon.Refresh((string)obj);
			}
			LguiUtil instance = LguiUtil.Instance;
			UUIText? txtTips = TxtTips;
			object obj2;
			if (!lootConfig.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = lootConfig.GetValueOrDefault();
				obj2 = valueOrDefault.ApplyRoleTypeLockDesc;
			}
			if (obj2 == null)
			{
				obj2 = "";
			}
			instance.SetLocalTextNew(txtTips, (string?)obj2);
		}
		else
		{
			UUIItem? pnlBubble2 = PnlBubble;
			if (pnlBubble2 != null)
			{
				pnlBubble2.SetUIActive(false);
			}
		}
	}

	private void UpdateConfirmState()
	{
		RoverlikeLootGainEntry selectedEntry = SelectedEntry;
		bool flag = selectedEntry != null && selectedEntry.Unlock && EquippedLootIds.Contains(selectedEntry.ConfigId);
		bool flag2 = selectedEntry != null && !flag;
		UUIItem? pnlActivated = PnlActivated;
		if (pnlActivated != null)
		{
			pnlActivated.SetUIActive(flag);
		}
		UUIItem? btnConfirmRoot = BtnConfirmRoot;
		if (btnConfirmRoot != null)
		{
			btnConfirmRoot.SetUIActive(flag2);
		}
		if (flag2)
		{
			BtnConfirm.SetEnableClick(CanConfirm());
		}
	}

	private bool CanConfirm()
	{
		if (SelectedEntry == null || !IsSelectable(SelectedEntry))
		{
			return false;
		}
		if (IsSelectMode)
		{
			return true;
		}
		return CanSwitch;
	}

	private void OnClickConfirm(int _)
	{
		RoverlikeLootGainEntry selectedEntry = SelectedEntry;
		if (selectedEntry != null && IsSelectable(selectedEntry))
		{
			if (IsSelectMode)
			{
				ConfirmSelect(selectedEntry);
			}
			else if (IsInGame)
			{
				ConfirmInGame(selectedEntry);
			}
			else
			{
				ConfirmOutOfGame(selectedEntry);
			}
		}
	}

	private void ConfirmSelect(RoverlikeLootGainEntry entry)
	{
		OnConfirmSelect?.Invoke(entry.ConfigId, entry.LootLv);
		CloseMe();
	}

	private void ConfirmInGame(RoverlikeLootGainEntry entry)
	{
		if (!CanSwitch)
		{
			return;
		}
		RoverlikeController.Instance.RoverRogueLootChangeRequest(entry.ConfigId, (bool success) =>
		{
			if (success)
			{
				CanSwitch = false;
			}
			CloseMe();
		});
	}

	private void ConfirmOutOfGame(RoverlikeLootGainEntry entry)
	{
	}
}
