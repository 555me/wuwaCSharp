using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.Common.TipList;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Fishing;

public class WorldMapFishingPointSecondaryPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int FishingPoint = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapFishingPointSecondaryPanel _003C_003E4__this;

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
			WorldMapFishingPointSecondaryPanel worldMapFishingPointSecondaryPanel = _003C_003E4__this;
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
					val2 = ((WorldMapSecondaryUiLayoutA)worldMapFishingPointSecondaryPanel).OnBeforeStartAsync();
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
				worldMapFishingPointSecondaryPanel.WorldMapSecondaryTipList = new WorldMapSecondaryTipListPanel();
				val2 = worldMapFishingPointSecondaryPanel.WorldMapSecondaryTipList.CreateThenShowByResourceIdAsync("PnlMapTipListItemA", worldMapFishingPointSecondaryPanel.LayoutContext.PanelProgressItem);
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
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		base.SetupWorldMapSecondaryUiLayout();
		WorldMapSecondaryUiContext? layoutContext = LayoutContext;
		if (layoutContext != null)
		{
			UUIVerticalLayout? panelListLayout = layoutContext.PanelListLayout;
			if (panelListLayout != null)
			{
				((ULGUIBehaviour)panelListLayout).RootUIComp.Get().SetUIActive(false);
			}
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (param.Length != 0 && param[0] is FishingPointMarkItem fishingPointMarkItem)
		{
			LayoutContext.MarkItem = fishingPointMarkItem;
			int entityId = 0;
			if (fishingPointMarkItem.TrackTarget is TTrackTarget_Int tTrackTarget_Int)
			{
				entityId = tTrackTarget_Int.Value;
			}
			string fishingPointNameLocalKey = FishingModel.Instance.GetFishingPointNameLocalKey(entityId);
			string multiText = TextConfig.Instance.GetMultiText(fishingPointNameLocalKey);
			TextConfig instance = TextConfig.Instance;
			MapMark markConfig = fishingPointMarkItem.MarkConfig;
			string multiText2 = instance.GetMultiText(markConfig.MarkTitle, multiText);
			UUIText? title = LayoutContext.Title;
			if (title != null)
			{
				title.SetText(multiText2, true);
			}
			WorldMapSecondaryUiLayoutHelper.UpdateIcon(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByServerMarkItem(LayoutContext);
			TextConfig instance2 = TextConfig.Instance;
			markConfig = fishingPointMarkItem.MarkConfig;
			string multiText3 = instance2.GetMultiText(markConfig.MarkDesc, multiText);
			UUIText? descriptionText = LayoutContext.DescriptionText;
			if (descriptionText != null)
			{
				descriptionText.SetText(multiText3, true);
			}
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithStopDetectionStyle(LayoutContext);
			RefreshTipList();
			UpdateQuickGotoActive(showGoto: false);
		}
	}

	private void RefreshTipList()
	{
		List<IWorldMapSecondaryTipItemParam> data = new List<IWorldMapSecondaryTipItemParam>
		{
			GetCapacityTipItemData(),
			GetNeedTechTipItemData(),
			GetAppearTimeTipItemData()
		};
		WorldMapSecondaryTipList.RefreshByData(data);
	}

	private IWorldMapSecondaryTipItemParam GetCapacityTipItemData()
	{
		FishingPointMarkItem obj = LayoutContext.MarkItem as FishingPointMarkItem;
		int entityId = 0;
		if (obj?.TrackTarget is TTrackTarget_Int tTrackTarget_Int)
		{
			entityId = tTrackTarget_Int.Value;
		}
		int item = FishingModel.Instance.GetFishingPointCapacityInfoTuple(entityId).occupyGridCount;
		string multiText = TextConfig.Instance.GetMultiText("Fishing_MarkText4");
		string desc = item.ToString();
		return new WorldMapSecondaryTipItemParam
		{
			Name = multiText,
			Desc = desc
		};
	}

	private IWorldMapSecondaryTipItemParam GetNeedTechTipItemData()
	{
		MarkItem? markItem = LayoutContext.MarkItem;
		int entityId = 0;
		if (markItem?.TrackTarget is TTrackTarget_Int tTrackTarget_Int)
		{
			entityId = tTrackTarget_Int.Value;
		}
		string fishingPointTechNameLocalKey = FishingModel.Instance.GetFishingPointTechNameLocalKey(entityId);
		string multiText = TextConfig.Instance.GetMultiText("Fishing_MarkText2");
		string multiText2 = TextConfig.Instance.GetMultiText(fishingPointTechNameLocalKey);
		return new WorldMapSecondaryTipItemParam
		{
			Name = multiText,
			Desc = multiText2
		};
	}

	private IWorldMapSecondaryTipItemParam GetAppearTimeTipItemData()
	{
		MarkItem? markItem = LayoutContext.MarkItem;
		int entityId = 0;
		if (markItem?.TrackTarget is TTrackTarget_Int tTrackTarget_Int)
		{
			entityId = tTrackTarget_Int.Value;
		}
		string fishingPointAppearTimeLocalKey = FishingModel.Instance.GetFishingPointAppearTimeLocalKey(entityId);
		string multiText = TextConfig.Instance.GetMultiText("Fishing_MarkText3");
		string multiText2 = TextConfig.Instance.GetMultiText(fishingPointAppearTimeLocalKey);
		return new WorldMapSecondaryTipItemParam
		{
			Name = multiText,
			Desc = multiText2
		};
	}

	protected override void OnConfirmBtnClick(int index)
	{
		FishingController.Instance.RequestFishingEntrustTrace(0);
		FishingQuestModel.Instance.TraceItem(0);
		Close();
	}
}
