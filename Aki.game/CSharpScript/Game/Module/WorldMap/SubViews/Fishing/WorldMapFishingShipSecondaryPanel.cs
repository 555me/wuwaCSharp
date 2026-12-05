using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.Common.TipList;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Fishing;

public class WorldMapFishingShipSecondaryPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int FishingShip = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapFishingShipSecondaryPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapFishingShipSecondaryPanel worldMapFishingShipSecondaryPanel = _003C_003E4__this;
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
						goto IL_00eb;
					}
					val2 = ((WorldMapSecondaryUiLayoutA)worldMapFishingShipSecondaryPanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val, ref this);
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
				worldMapFishingShipSecondaryPanel.WorldMapSecondaryTipList = new WorldMapSecondaryTipListPanel();
				val2 = worldMapFishingShipSecondaryPanel.WorldMapSecondaryTipList.CreateThenShowByResourceIdAsync("PnlMapTipListItemA", worldMapFishingShipSecondaryPanel.LayoutContext.PanelProgressItem);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val, ref this);
					return;
				}
				goto IL_00eb;
				IL_00eb:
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

	private WorldMapSecondaryTipListPanel WorldMapSecondaryTipList;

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
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		base.SetupWorldMapSecondaryUiLayout();
		WorldMapSecondaryUiContext? layoutContext = LayoutContext;
		if (layoutContext != null)
		{
			UUIText? areaText = layoutContext.AreaText;
			if (areaText != null)
			{
				((UUIItem)areaText).SetUIActive(false);
			}
		}
		WorldMapSecondaryUiContext? layoutContext2 = LayoutContext;
		if (layoutContext2 != null)
		{
			UUIVerticalLayout? panelListLayout = layoutContext2.PanelListLayout;
			if (panelListLayout != null)
			{
				((ULGUIBehaviour)panelListLayout).RootUIComp.Get().SetUIActive(false);
			}
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		if (param.Length != 0 && param[0] is FishingShipMarkItem markItem)
		{
			LayoutContext.MarkItem = markItem;
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateDesc(LayoutContext);
			LayoutContext?.SetConfirmBtnText("Fishing_FastOnBoat");
			RefreshTipList();
			UpdateQuickGotoActive(showGoto: false);
		}
	}

	private void RefreshTipList()
	{
		List<IWorldMapSecondaryTipItemParam> data = new List<IWorldMapSecondaryTipItemParam> { GetCapacityTipItemData() };
		WorldMapSecondaryTipList.RefreshByData(data);
	}

	private IWorldMapSecondaryTipItemParam GetCapacityTipItemData()
	{
		int backpackUseSize = DockyardModel.Instance.BackpackUseSize;
		int backpackSize = DockyardModel.Instance.BackpackSize;
		string multiText = TextConfig.Instance.GetMultiText("Fishing_MarkText1");
		string multiText2 = TextConfig.Instance.GetMultiText("Fishing_QTE_Count", backpackUseSize.ToString(), backpackSize.ToString());
		return new WorldMapSecondaryTipItemParam
		{
			Name = multiText,
			Desc = multiText2
		};
	}

	protected override void OnConfirmBtnClick(int index)
	{
		FishingController.Instance.FishingTeleportToBoat();
	}
}
