using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.VillageInfr;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.VillageInfrPanel;

public class VillageInfrTreePanel : WorldMapSecondaryUiLayoutA
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRewardItemBar_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrTreePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrTreePanel villageInfrTreePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = villageInfrTreePanel.RewardsView.CreateThenShowByActorAsync(((UActorComponent)villageInfrTreePanel.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardItemBar_003Ed__5>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrTreePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrTreePanel villageInfrTreePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						((WorldMapSecondaryUiLayoutA)villageInfrTreePanel).OnBeforeStartAsync(),
						villageInfrTreePanel.CreateRewardItemBar()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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
				villageInfrTreePanel.VerticalLayout = new GenericLayout<MapVerticalLayoutItem, IMapSubViewListItemData>((UUILayoutBase)(object)villageInfrTreePanel.GetVerticalLayout(5), () => new MapVerticalLayoutItem());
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

	private GenericLayout<MapVerticalLayoutItem, IMapSubViewListItemData>? VerticalLayout;

	public MapSubViewRewardPanel RewardsView = new MapSubViewRewardPanel();

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		base.SetupWorldMapSecondaryUiLayout();
		((ULGUIBehaviour)GetVerticalLayout(7)).RootUIComp.Get().SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(14).SetUIActive(true);
		((ULGUIBehaviour)GetVerticalLayout(5)).RootUIComp.Get().SetUIActive(true);
	}

	[AsyncStateMachine(typeof(_003CCreateRewardItemBar_003Ed__5))]
	private UniTask CreateRewardItemBar()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardItemBar_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardItemBar_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] parameters)
	{
		VillageInfrTreeMarkItem villageInfrTreeMarkItem = (VillageInfrTreeMarkItem)parameters[0];
		LayoutContext.MarkItem = villageInfrTreeMarkItem;
		UpdateConfirmButtonEnableClickByTeleportState();
		WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
		GetText(4).ShowTextNew(villageInfrTreeMarkItem.GetLocaleDesc());
		UpdateMultiMap();
		UpdateTopRightIconActive();
		bool flag = UpdateQuickGoto();
		LayoutContext.SetConfirmBtnActive(!flag);
		RefreshGiftTip();
		VerticalLayout.RefreshByData(GetVerticalLayoutData());
		RefreshRewardItemBar();
	}

	private void UpdateConfirmButtonEnableClickByTeleportState()
	{
		VillageInfrTreeMarkItem villageInfrTreeMarkItem = (VillageInfrTreeMarkItem)LayoutContext.MarkItem;
		LayoutContext.SetConfirmBtnEnableClick(!villageInfrTreeMarkItem.IsLocked);
	}

	private void RefreshGiftTip()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		VillageInfrTreeMarkItem villageInfrTreeMarkItem = (VillageInfrTreeMarkItem)LayoutContext.MarkItem;
		Nullable treeConfigByMarkId = VillageInfrConfig.Instance.GetTreeConfigByMarkId(villageInfrTreeMarkItem.MarkId);
		VillageInfrModel instance = VillageInfrModel.Instance;
		InfrV2TreeBuild value = treeConfigByMarkId.Value;
		if (instance.GetCanTreeLevelUp(value.Id))
		{
			GetItem(25).SetUIActive(true);
			GetText(30).ShowTextNew("VillageInfr_Map_Tree5");
		}
		else
		{
			GetItem(25).SetUIActive(false);
		}
	}

	private List<IMapSubViewListItemData> GetVerticalLayoutData()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		VillageInfrTreeMarkItem villageInfrTreeMarkItem = (VillageInfrTreeMarkItem)LayoutContext.MarkItem;
		Nullable treeConfigByMarkId = VillageInfrConfig.Instance.GetTreeConfigByMarkId(villageInfrTreeMarkItem.MarkId);
		VillageInfrModel instance = VillageInfrModel.Instance;
		InfrV2TreeBuild value = treeConfigByMarkId.Value;
		IVillageInfrTreeData? treeData = instance.GetTreeData(value.Id);
		InfrV2StatusPb val = (InfrV2StatusPb)((treeData != null) ? ((int)treeData.Status) : 0);
		MapSubViewListItemData item = new MapSubViewListItemData
		{
			LeftTextId = "VillageInfr_Map_Tree1",
			RightTextId = (((int)val == 2) ? "VillageInfr_Map_Tree3" : "VillageInfr_Map_Tree2"),
			ShowBtnHelp = false,
			ShowIcon = false,
			ShowSprite = false,
			ShowScaleIcon = false
		};
		return new List<IMapSubViewListItemData> { item };
	}

	private void RefreshRewardItemBar()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		VillageInfrTreeMarkItem villageInfrTreeMarkItem = (VillageInfrTreeMarkItem)LayoutContext.MarkItem;
		Nullable treeConfigByMarkId = VillageInfrConfig.Instance.GetTreeConfigByMarkId(villageInfrTreeMarkItem.MarkId);
		VillageInfrModel instance = VillageInfrModel.Instance;
		InfrV2TreeBuild value = treeConfigByMarkId.Value;
		IVillageInfrTreeData? treeData = instance.GetTreeData(value.Id);
		if (treeData != null && (int)treeData.Status == 2)
		{
			return;
		}
		((ULGUIBehaviour)GetVerticalLayout(7)).RootUIComp.Get().SetUIActive(true);
		GetItem(8).SetUIActive(true);
		List<(int, TItem)> list = new List<(int, TItem)>();
		value = treeConfigByMarkId.Value;
		foreach (DicIntInt item in value.RequirementIter())
		{
			DicIntInt current = item;
			list.Add((current.Key, new TItem(new InventoryDefine.GetItemData(current.Key, 0), current.Value)));
		}
		list.Sort(((int Key, TItem Item) a, (int Key, TItem Item) b) => a.Key.CompareTo(b.Key));
		TItem[] array = new TItem[list.Count];
		for (int num = 0; num < array.Length; num++)
		{
			array[num] = list[num].Item2;
		}
		RewardsView.RebuildRewardsByData(array);
		RewardsView.SetTitleNewTxt("VillageInfr_Map_Tree4");
	}
}
