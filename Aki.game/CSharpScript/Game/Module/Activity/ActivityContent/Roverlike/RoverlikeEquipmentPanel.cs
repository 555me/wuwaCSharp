using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeEquipmentPanel : UiPanelBase
{
	private class EComponents
	{
		public const int BtnEquip = 0;

		public const int TxtEquippmentName = 1;

		public const int RedDot = 2;

		public const int ItemSlot = 3;

		public const int SprIconSwitch = 4;

		public const int PnlLock = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeEquipmentPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeEquipmentPanel CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals9.LootGrid = new CommonItemSmallItemGrid();
					CS_0024_003C_003E8__locals9.StarLayout = new RoverlikeLootStarLayout();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						CS_0024_003C_003E8__locals9.LootGrid.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals9.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals9.StarLayout.CreateThenShowByResourceIdAsync("UiItem_RoverLikeStarHLayout", CS_0024_003C_003E8__locals9.GetItem(3))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals9.LootGrid.SetAllowClickBack(isAllow: false);
				CS_0024_003C_003E8__locals9.LootGrid.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
				{
					CS_0024_003C_003E8__locals9.OnClickEquip();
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

	private const string ROVERLIKE_LOOT_STAR_LAYOUT_RESOURCE_ID = "UiItem_RoverLikeStarHLayout";

	private CommonItemSmallItemGrid? LootGrid;

	private RoverlikeLootStarLayout? StarLayout;

	private RoverlikeActivityData? ActivityData => RoverlikeActivityController.Instance.GetCurrentActivityData();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickEquip));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		LootGrid = null;
		StarLayout = null;
	}

	public void Refresh()
	{
		RefreshByLootId(GetCurrentLootId());
	}

	private bool IsLootFeatureUnlocked()
	{
		return ActivityData?.IsLootFeatureUnlocked() ?? false;
	}

	private int GetCurrentLootId()
	{
		return ActivityData?.GetEquippedLootId() ?? 0;
	}

	private void RefreshByLootId(int lootId)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsLootFeatureUnlocked();
		Nullable val = ((flag && lootId > 0) ? RoverlikeConfig.Instance.GetLootConfig(lootId) : ((Nullable)null));
		bool hasValue = val.HasValue;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(hasValue);
		}
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(hasValue);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		RoverRogueLoot val2;
		if (val.HasValue)
		{
			PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid
			{
				Data = null
			};
			val2 = val.Value;
			propSmallItemGrid.IconPath = val2.Icon;
			propSmallItemGrid.IsQualityHidden = true;
			PropSmallItemGrid parameters = propSmallItemGrid;
			LootGrid?.Apply(parameters);
		}
		int lootId2 = (val.HasValue ? lootId : 0);
		int maxLevel;
		if (!val.HasValue)
		{
			maxLevel = 0;
		}
		else
		{
			val2 = val.GetValueOrDefault();
			maxLevel = val2.MaxLevel;
		}
		RefreshStars(lootId2, maxLevel);
		UUIText text = GetText(1);
		if (text != null)
		{
			if (val.HasValue)
			{
				LguiUtil instance = LguiUtil.Instance;
				val2 = val.Value;
				instance.TrySetLocalTextNew(text, val2.Name);
			}
			else if (!flag)
			{
				LguiUtil.Instance.TrySetLocalTextNew(text, "RoverRogue_LootSystemUnlock");
			}
			else
			{
				LguiUtil.Instance.TrySetLocalTextNew(text, "RoverRogue_LootSystemUnlock");
			}
		}
		SetRedDotShow(ActivityData?.HasNewLootUnlockRedDot() ?? false);
	}

	public void SetRedDotShow(bool isShow)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(isShow);
		}
	}

	private void RefreshStars(int lootId, int maxLevel)
	{
		if (lootId <= 0 || maxLevel <= 0)
		{
			StarLayout?.SetVisible(visible: false);
			StarLayout?.SetStars(0, 0);
		}
		else
		{
			StarLayout?.SetVisible(visible: true);
			StarLayout?.SetStars(RoverlikeController.Instance.GetEquippedLootLevel(), maxLevel);
		}
	}

	private void OnClickEquip()
	{
		if (!IsLootFeatureUnlocked())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RoverRogue_LootUnlockHint");
			return;
		}
		RoverlikeActivityData? activityData = ActivityData;
		if (activityData != null && activityData.HasSaveProgress())
		{
			RoverlikeController.Instance.OpenRoverRogueLootViewRequest();
		}
		else
		{
			RoverlikeController.Instance.OpenRoverRogueLootSelectView(GetCurrentLootId(), OnLootConfirm);
		}
	}

	private void OnLootConfirm(int lootId, int lootLv)
	{
		RoverlikeController.Instance.RoverRogueOutGameLootChangeRequest(lootId, lootLv, (bool success) =>
		{
			if (success)
			{
				Refresh();
			}
		});
	}
}
