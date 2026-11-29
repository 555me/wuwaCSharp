using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeOutsideBlessTabView : RoverlikeOutsideTabViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateDetailCardAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeOutsideBlessTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeOutsideBlessTabView roverlikeOutsideBlessTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeOutsideBlessTabView.DetailCard = new RoverlikeBlessingCardItem();
					UniTask val = roverlikeOutsideBlessTabView.DetailCard.CreateThenShowByActorAsync(((UActorComponent)roverlikeOutsideBlessTabView.GetSlotItem(EOutsideSlot.ItemBlessDetail)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDetailCardAsync_003Ed__3>(ref val2, ref this);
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

	private RoverlikeBlessingCardItem? DetailCard;

	protected override IReadOnlyList<(EOutsideSlot Slot, Type Type)> Layout => RoverlikeOutsideLayout.WithRole;

	[AsyncStateMachine(typeof(_003CCreateDetailCardAsync_003Ed__3))]
	protected override UniTask CreateDetailCardAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDetailCardAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDetailCardAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		ActivityData?.MarkBlessUnlockRedDotRead();
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		base.OnShowUiTabViewFromToggle();
		ActivityData?.MarkBlessUnlockRedDotRead();
	}

	protected override void OnBeforeDestroy()
	{
		ActivityData?.ClearNewUnlockedBlessIds();
		base.OnBeforeDestroy();
	}

	protected override UUIItem? GetDetailItemComponent()
	{
		return GetSlotItem(EOutsideSlot.ItemBlessDetail);
	}

	protected override void RefreshDetailCard(RoverlikeGainEntry entry)
	{
		RoverlikeBlessingItemData data = new RoverlikeBlessingItemData
		{
			BlessId = entry.ConfigId,
			AllowToggleInteract = false
		};
		DetailCard?.Refresh(data, isSelected: false, 0);
	}

	protected override bool ShouldShowRoleList()
	{
		return true;
	}

	protected override void OnRoleSelected()
	{
		PlaySequence("Switch01");
	}

	protected override void OnRefreshRoleLockedDesc(string unlockDesc)
	{
		UUIText roleEmptyText = GetRoleEmptyText();
		if (roleEmptyText != null)
		{
			if (StringUtils.IsEmpty(unlockDesc))
			{
				roleEmptyText.SetText("", true);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(roleEmptyText, unlockDesc);
			}
		}
	}

	protected override bool ShouldShowToggle()
	{
		return true;
	}

	protected override List<RoverlikeOutsideRoleData> BuildRoleDataList()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		int num = ActivityData?.Id ?? 0;
		List<RoverRogueBlessRole> list = new List<RoverRogueBlessRole>(RoverlikeConfig.Instance.GetBlessRoleConfigList());
		list.Sort((RoverRogueBlessRole a, RoverRogueBlessRole b) => a.SortId - b.SortId);
		List<RoverlikeOutsideRoleData> list2 = new List<RoverlikeOutsideRoleData>();
		foreach (RoverRogueBlessRole item in list)
		{
			RoverRogueBlessRole current = item;
			if (num <= 0 || current.ActivityId == num)
			{
				list2.Add(new RoverlikeOutsideRoleData
				{
					RoleId = current.Id,
					IconPath = current.RoleIcon,
					Unlocked = (ActivityData?.IsBlessRoleUnlocked(current.Id) ?? false),
					UnlockDesc = current.UnlockDesc,
					HasRedDot = RoleHasNewUnlockedBless(current.Id)
				});
			}
		}
		return list2;
	}

	private bool RoleHasNewUnlockedBless(int blessRoleId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		RoverlikeActivityData activityData = ActivityData;
		if (activityData == null)
		{
			return false;
		}
		foreach (int newUnlockedBlessId in activityData.GetNewUnlockedBlessIds())
		{
			Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(newUnlockedBlessId);
			if (blessConfig.HasValue)
			{
				RoverRogueBless valueOrDefault = blessConfig.GetValueOrDefault();
				if (valueOrDefault.BlessRoleId == blessRoleId)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override bool IsRoleRedDotVisible(RoverlikeOutsideRoleData data, int gridIndex)
	{
		return RoleHasNewUnlockedBless(data.RoleId);
	}

	protected override void OnRoleRedDotClear(int roleId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		RoverlikeActivityData activityData = ActivityData;
		if (activityData == null)
		{
			return;
		}
		foreach (int newUnlockedBlessId in activityData.GetNewUnlockedBlessIds())
		{
			Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(newUnlockedBlessId);
			if (blessConfig.HasValue)
			{
				RoverRogueBless valueOrDefault = blessConfig.GetValueOrDefault();
				if (valueOrDefault.BlessRoleId == roleId)
				{
					activityData.MarkBlessNewUnlockedRead(newUnlockedBlessId);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityData.Id);
		RefreshRoleGrids();
	}

	protected override int BuildScrollDataList()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		int selectedRoleId = GetSelectedRoleId();
		bool flag = IsShowAllChecked();
		RoverlikeActivityData? activityData = ActivityData;
		object obj;
		if (activityData == null)
		{
			obj = null;
		}
		else
		{
			Nullable paramConfig = activityData.GetParamConfig();
			if (!paramConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				RoverRogueActivity valueOrDefault = paramConfig.GetValueOrDefault();
				obj = valueOrDefault.SlotList();
			}
		}
		if (obj == null)
		{
			obj = new int[0];
		}
		HashSet<int> hashSet = new HashSet<int>((IEnumerable<int>)obj);
		List<RoverlikeGainEntry> list = new List<RoverlikeGainEntry>();
		List<RoverlikeGainEntry> list2 = new List<RoverlikeGainEntry>();
		foreach (RoverRogueBless blessConfig in RoverlikeConfig.Instance.GetBlessConfigList())
		{
			RoverRogueBless current = blessConfig;
			if ((selectedRoleId <= 0 || current.BlessRoleId == selectedRoleId) && (flag || current.Level == 1))
			{
				RoverlikeGainEntry item = RoverlikeGainEntry.Create((RoverRogueGainDataType)1, current.Id);
				if (hashSet.Contains(current.SlotId))
				{
					list.Add(item);
				}
				else
				{
					list2.Add(item);
				}
			}
		}
		SortGroup(list);
		SortGroup(list2);
		int num = -1;
		if (list.Count > 0)
		{
			PushTitle("RoverRogue_SystemShow_CoreBlessing");
			foreach (RoverlikeGainEntry item2 in list)
			{
				int num2 = PushGrid(item2);
				if (num < 0)
				{
					num = num2;
				}
			}
		}
		if (list2.Count > 0)
		{
			PushTitle("RoverRogue_SystemShow_NormalBlessing");
			foreach (RoverlikeGainEntry item3 in list2)
			{
				int num3 = PushGrid(item3);
				if (num < 0)
				{
					num = num3;
				}
			}
		}
		return num;
	}

	protected override bool IsEntryLocked(RoverlikeGainEntry entry)
	{
		return !(ActivityData?.IsBlessUnlocked(entry.ConfigId) ?? false);
	}

	private UUIText? GetRoleEmptyText()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? slotItem = GetSlotItem(EOutsideSlot.PnlRoleEmpty);
		AActor val = ((slotItem != null) ? ((UActorComponent)slotItem).GetOwner() : null);
		if (val == null)
		{
			return null;
		}
		TArray<UActorComponent> componentsInChildren = ULGUIBPLibrary.GetComponentsInChildren(val, TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()), true);
		if (componentsInChildren.Num() <= 0)
		{
			return null;
		}
		UActorComponent val2 = componentsInChildren.Get(0);
		return (UUIText?)(object)((val2 is UUIText) ? val2 : null);
	}

	private void SortGroup(List<RoverlikeGainEntry> group)
	{
		group.Sort((RoverlikeGainEntry a, RoverlikeGainEntry b) =>
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(a.ConfigId);
			int num;
			RoverRogueBless valueOrDefault;
			if (!blessConfig.HasValue)
			{
				num = 0;
			}
			else
			{
				valueOrDefault = blessConfig.GetValueOrDefault();
				num = valueOrDefault.Quality;
			}
			int num2 = num;
			blessConfig = RoverlikeConfig.Instance.GetBlessConfig(b.ConfigId);
			int num3;
			if (!blessConfig.HasValue)
			{
				num3 = 0;
			}
			else
			{
				valueOrDefault = blessConfig.GetValueOrDefault();
				num3 = valueOrDefault.Quality;
			}
			int num4 = num3;
			return (num2 != num4) ? (num4 - num2) : (a.ConfigId - b.ConfigId);
		});
	}
}
