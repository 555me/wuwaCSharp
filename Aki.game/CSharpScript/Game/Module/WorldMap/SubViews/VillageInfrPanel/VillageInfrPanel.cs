using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.VillageInfr;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.VillageInfrPanel;

public class VillageInfrPanel : WorldMapSecondaryUiLayoutA
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrPanel villageInfrPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((WorldMapSecondaryUiLayoutA)villageInfrPanel).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__2>(ref val2, ref this);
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
				villageInfrPanel.VerticalLayout = new GenericLayout<MapVerticalLayoutItem, IMapSubViewListItemData>((UUILayoutBase)(object)villageInfrPanel.GetVerticalLayout(5), () => new MapVerticalLayoutItem());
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

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__2))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__2>(ref obj);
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

	protected override void OnShowWorldMapSecondaryUi(params object[] parameters)
	{
		ConfigMarkItem configMarkItem = parameters[0] as ConfigMarkItem;
		LayoutContext.MarkItem = configMarkItem;
		UpdateConfirmButtonEnableClickByTeleportState();
		WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
		WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
		GetText(4).ShowTextNew(configMarkItem.GetLocaleDesc());
		UpdateMultiMap();
		UpdateTopRightIconByTeleportState();
		bool flag = UpdateQuickGoto();
		LayoutContext.SetConfirmBtnActive(!flag);
		RefreshGiftTip();
		RefreshVerticalLayout();
	}

	private void UpdateConfirmButtonEnableClickByTeleportState()
	{
		ConfigMarkItem configMarkItem = LayoutContext.MarkItem as ConfigMarkItem;
		LayoutContext.SetConfirmBtnEnableClick(!(configMarkItem?.IsLocked ?? false));
	}

	private void RefreshGiftTip()
	{
		if (VillageInfrModel.Instance.GetCanVillageLevelUp())
		{
			GetItem(25).SetUIActive(true);
			GetText(30).ShowTextNew("VillageInfr_Map_Village2");
		}
		else
		{
			GetItem(25).SetUIActive(false);
		}
	}

	private void RefreshVerticalLayout()
	{
		VerticalLayout.RefreshByData(GetVerticalLayoutData());
		int villageLevel = VillageInfrModel.Instance.GetVillageLevel();
		int infrMaxLevel = VillageInfrConfig.Instance.GetInfrMaxLevel();
		((UUIItem)GetText(51)).SetUIActive(villageLevel >= infrMaxLevel);
		GetText(51).ShowTextNew("VillageInfr_Map_Village3");
	}

	private List<IMapSubViewListItemData> GetVerticalLayoutData()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable infrLevel = VillageInfrConfig.Instance.GetInfrLevel(VillageInfrModel.Instance.GetVillageLevel());
		List<IMapSubViewListItemData> list = new List<IMapSubViewListItemData>();
		MapSubViewListItemData mapSubViewListItemData = new MapSubViewListItemData
		{
			LeftTextId = "VillageInfr_Map_Village1"
		};
		InfrV2Level value = infrLevel.Value;
		mapSubViewListItemData.RightTextId = value.Name;
		mapSubViewListItemData.ShowBtnHelp = false;
		mapSubViewListItemData.ShowIcon = false;
		mapSubViewListItemData.ShowSprite = false;
		mapSubViewListItemData.ShowScaleIcon = false;
		list.Add(mapSubViewListItemData);
		return list;
	}
}
