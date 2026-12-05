using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;

public static class WorldMapSecondaryUiLayoutHelper
{
	public static void UpdateAreaTxtByConfigMarkItem(WorldMapSecondaryUiContext context)
	{
		string text = ((ConfigMarkItem)context.MarkItem)?.GetAreaText();
		if (!string.IsNullOrEmpty(text))
		{
			UUIText? areaText = context.AreaText;
			if (areaText != null)
			{
				areaText.SetText(text, true);
			}
		}
	}

	public static void UpdateAreaAndIconByConfigOrDynamicConfigMarkItem(WorldMapSecondaryUiContext context)
	{
		string text = null;
		if (context.MarkItem is ConfigMarkItem configMarkItem)
		{
			text = configMarkItem.GetAreaText();
		}
		else if (context.MarkItem is DynamicConfigMarkItem dynamicConfigMarkItem)
		{
			text = dynamicConfigMarkItem.GetAreaText();
		}
		bool flag = text != null;
		UUIText? areaText = context.AreaText;
		if (areaText != null)
		{
			((UUIItem)areaText).SetUIActive(flag);
		}
		UUIItem? areaIconItem = context.AreaIconItem;
		if (areaIconItem != null)
		{
			areaIconItem.SetUIActive(flag);
		}
		if (flag)
		{
			UUIText? areaText2 = context.AreaText;
			if (areaText2 != null)
			{
				areaText2.SetText(text, true);
			}
		}
	}

	public static void UpdateAreaTxtByServerMarkItem(WorldMapSecondaryUiContext context)
	{
		string text = (context.MarkItem as ServerMarkItem)?.GetAreaText();
		if (!string.IsNullOrEmpty(text))
		{
			UUIText? areaText = context.AreaText;
			if (areaText != null)
			{
				areaText.SetText(text, true);
			}
		}
	}

	public static void UpdateIconAndTitleByServerMarkItem(WorldMapSecondaryUiContext context)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		ServerMarkItem serverMarkItem = (ServerMarkItem)context.MarkItem;
		UpdateIconByServerMarkItem(context);
		Nullable configMark = MapConfig.Instance.GetConfigMark(serverMarkItem?.ConfigId ?? 0);
		UUIText? title = context.Title;
		if (title != null)
		{
			object obj;
			if (!configMark.HasValue)
			{
				obj = null;
			}
			else
			{
				MapMark valueOrDefault = configMark.GetValueOrDefault();
				obj = valueOrDefault.MarkTitle;
			}
			if (obj == null)
			{
				obj = "";
			}
			title.ShowTextNew((string)obj);
		}
	}

	public static void UpdateIconAndTitle(WorldMapSecondaryUiContext context)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		UpdateIcon(context);
		string text = "";
		MapMark val;
		if (context.MarkItem is ConfigMarkItem { MarkConfig: var markConfig })
		{
			val = markConfig.Value;
			text = val.MarkTitle;
		}
		else if (context.MarkItem is DynamicConfigMarkItem dynamicConfigMarkItem)
		{
			DynamicMapMark value = dynamicConfigMarkItem.MarkConfig.Value;
			text = value.MarkTitle;
		}
		else if (context.MarkItem is TraceExploreEntityMarkItem traceExploreEntityMarkItem)
		{
			val = traceExploreEntityMarkItem.MarkConfig;
			text = val.MarkTitle;
		}
		else if (context.MarkItem is FishingShipMarkItem fishingShipMarkItem)
		{
			val = fishingShipMarkItem.MarkConfig;
			text = val.MarkTitle;
		}
		UUIText? title = context.Title;
		if (title != null)
		{
			title.ShowTextNew(text);
		}
	}

	public static void SetTitleUseChangeColor(WorldMapSecondaryUiContext context, bool useChangeColor)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UUIText? title = context.Title;
		if (title != null)
		{
			bool flag = useChangeColor;
			UUIText? title2 = context.Title;
			Nullable val = ((title2 != null) ? new Nullable(((UUIItem)title2).changeColor) : ((Nullable)null));
			((UUIItem)title).SetChangeColor(flag, ref val);
		}
	}

	public static void UpdateIcon(WorldMapSecondaryUiContext context)
	{
		if (context.MarkItem != null && context.SetSpriteByPathAction != null)
		{
			context.SetSpriteByPathAction(context.MarkItem.IconPath, context.Icon, setSize: false);
		}
	}

	public static void UpdateIconByServerMarkItem(WorldMapSecondaryUiContext context)
	{
		if (context.MarkItem is ServerMarkItem serverMarkItem && context.SetSpriteByPathAction != null)
		{
			context.SetSpriteByPathAction(serverMarkItem.IconPath, context.Icon, setSize: false);
		}
	}

	public static void UpdateDesc(WorldMapSecondaryUiContext context)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		MapMark val;
		if (context.MarkItem is ConfigMarkItem { MarkConfig: var markConfig })
		{
			object obj;
			if (!markConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				val = markConfig.GetValueOrDefault();
				obj = val.MarkDesc;
			}
			if (obj == null)
			{
				obj = "";
			}
			text = (string)obj;
		}
		else if (context.MarkItem is DynamicConfigMarkItem dynamicConfigMarkItem)
		{
			ref readonly Nullable markConfig2 = ref dynamicConfigMarkItem.MarkConfig;
			object obj2;
			if (!markConfig2.HasValue)
			{
				obj2 = null;
			}
			else
			{
				DynamicMapMark valueOrDefault = markConfig2.GetValueOrDefault();
				obj2 = valueOrDefault.MarkDesc;
			}
			if (obj2 == null)
			{
				obj2 = "";
			}
			text = (string)obj2;
		}
		else if (context.MarkItem is TraceExploreEntityMarkItem traceExploreEntityMarkItem)
		{
			val = traceExploreEntityMarkItem.MarkConfig;
			text = val.MarkDesc;
		}
		else if (context.MarkItem is FishingShipMarkItem fishingShipMarkItem)
		{
			val = fishingShipMarkItem.MarkConfig;
			text = val.MarkDesc;
		}
		UUIText? descriptionText = context.DescriptionText;
		if (descriptionText != null)
		{
			descriptionText.ShowTextNew(text);
		}
	}

	public static void UpdateBoxDesc(WorldMapSecondaryUiContext context)
	{
		IBoxMark boxMark = context.MarkItem as IBoxMark;
		UUIText? descriptionText = context.DescriptionText;
		if (descriptionText != null)
		{
			descriptionText.ShowTextNew(boxMark?.GetDescText() ?? "");
		}
	}

	public static void UpdateServerMarkDesc(WorldMapSecondaryUiContext context)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		int markId = ((ServerMarkItem)context.MarkItem)?.ConfigId ?? 0;
		Nullable val = MapConfig.Instance.SearchMarkConfig(markId);
		string text = "";
		if (val.Value.IsT1)
		{
			MapMark asT = val.Value.AsT1;
			text = asT.MarkDesc;
		}
		else if (val.Value.IsT2)
		{
			DynamicMapMark asT2 = val.Value.AsT2;
			text = asT2.MarkDesc;
		}
		UUIText? descriptionText = context.DescriptionText;
		if (descriptionText != null)
		{
			descriptionText.ShowTextNew(text);
		}
	}

	public static void UpdateConfirmButtonTextWithFastMoveStyle(WorldMapSecondaryUiContext context)
	{
		string textContentIdById = TextConfig.Instance.GetTextContentIdById("TeleportFastMove");
		context.SetConfirmBtnText(textContentIdById);
	}

	public static void UpdateConfirmButtonTextWithStopDetectionStyle(WorldMapSecondaryUiContext context)
	{
		context.SetConfirmBtnText("Text_TeleportStop_Text");
	}

	public static void UpdateConfirmButtonTextWithTrackStyle(WorldMapSecondaryUiContext context)
	{
		MarkItem? markItem = context.MarkItem;
		string text = "";
		text = ((markItem == null || !markItem.IsTracked) ? "InstanceDungeonEntranceTrack" : "InstanceDungeonEntranceCancelTrack");
		string textContentIdById = TextConfig.Instance.GetTextContentIdById(text);
		context.SetConfirmBtnText(textContentIdById);
	}

	public static void UpdateConfirmButtonEnableClickByTeleportState(WorldMapSecondaryUiContext context)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		MarkItem markItem = context.MarkItem;
		IMarkShowState markExtraShowState = MapModel.Instance.GetMarkExtraShowState(markItem?.MarkId ?? 0);
		bool flag = markExtraShowState != null && (int)markExtraShowState.ShowFlag == 2;
		context.SetConfirmBtnEnableClick(!flag);
	}

	public static void UpdateTrackButtonTextWithTrackStyle(WorldMapSecondaryUiContext context)
	{
		MarkItem? markItem = context.MarkItem;
		string text = "";
		text = ((markItem == null || !markItem.IsTracked) ? "InstanceDungeonEntranceTrack" : "InstanceDungeonEntranceCancelTrack");
		context.TrackButtonItem?.SetLocalText(text);
	}

	public static void UpdateDownStateIcon(WorldMapSecondaryUiContext context)
	{
		MarkItem markItem = context.MarkItem;
		if (markItem != null)
		{
			bool showChildIcon = markItem.ShowChildIcon;
			string childIconPath = markItem.ChildIconPath;
			UUISprite? downStateIcon = context.DownStateIcon;
			if (downStateIcon != null)
			{
				((UUIItem)downStateIcon).SetUIActive(showChildIcon);
			}
			if (showChildIcon && context.SetSpriteByPathAction != null)
			{
				context.SetSpriteByPathAction(childIconPath, context.DownStateIcon, setSize: false);
			}
		}
	}

	public static void UpdateAutoPilotState(WorldMapSecondaryUiAutoPilotContext context)
	{
		MarkItem markItem = context.LayoutContext.MarkItem;
		if (markItem == null)
		{
			return;
		}
		int autoPilotAreaId = AutoPilotController.Instance.GetAutoPilotAreaId(markItem.WorldPosition, markItem.MapId);
		if (!UpdateAutoPilotTrackToggleActive(context, autoPilotAreaId))
		{
			return;
		}
		int autoPilotAreaId2 = AutoPilotModel.Instance.AutoPilotAreaId;
		bool item = autoPilotAreaId2 != 0 && autoPilotAreaId2 == autoPilotAreaId;
		bool exploreSkillFlagEnable = ExploreSkillFlagModel.Instance.GetExploreSkillFlagEnable((EExploreSkillType)10001007);
		bool item2 = AutoPilotModel.Instance.CheckPlayerToTargetDistanceValid(markItem.WorldPosition);
		(bool, string)[] array = new (bool, string)[3]
		{
			(item, (autoPilotAreaId2 == 0) ? AutoPilotDefine.EAutoPilotTextId.TextAutoPilotActivated : AutoPilotDefine.EAutoPilotTextId.TextAutoPilotAreaIsolatedTips),
			(exploreSkillFlagEnable, AutoPilotDefine.EAutoPilotTextId.TextAutoPilotForbidden),
			(item2, AutoPilotDefine.EAutoPilotTextId.TextAutoPilotUnValidTooNearTips)
		};
		(bool, string)? tuple = null;
		(bool, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(bool, string) value = array2[i];
			if (!value.Item1)
			{
				tuple = value;
				break;
			}
		}
		bool isInteractive = !tuple.HasValue;
		if (tuple.HasValue)
		{
			context.LayoutContext.MapTipsActivateTipPanel?.SetUiActive(visibility: true);
			context.LayoutContext.MapTipsActivateTipPanel?.SetActivatedTip(tuple.Value.Item2, false);
		}
		context.UpdateAutoPilotNavBtn(markItem.IsAutoPilotTracked, isInteractive);
		context.SetDownStateBtnRootActive(!markItem.IsAutoPilotTracked);
		context.RefreshAutoPilotTrackBtnGroup(markItem.IsAutoPilotTracked);
	}

	private static bool UpdateAutoPilotTrackToggleActive(WorldMapSecondaryUiAutoPilotContext context, int autoPilotAreaId)
	{
		bool flag = CheckAutoPilotTrackToggleCanShow(context, autoPilotAreaId);
		context.SetAutoPilotNavBtnActive(flag);
		return flag;
	}

	private static bool CheckAutoPilotTrackToggleCanShow(WorldMapSecondaryUiAutoPilotContext context, int autoPilotAreaId)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldMapModel.Instance.IsCanAutoPilotTrack)
		{
			return false;
		}
		if (context.LayoutContext.GetIsConfirmBtnActive() || !context.LayoutContext.TrackButtonItem.IsUiActiveInHierarchy())
		{
			return false;
		}
		if (autoPilotAreaId == 0)
		{
			return false;
		}
		MarkItem markItem = context.LayoutContext.MarkItem;
		int valueOrDefault = markItem.InstanceDungeonId.GetValueOrDefault();
		if (valueOrDefault != 0)
		{
			IReadOnlyList<MapRoadWays>? obj = MapConfig.Instance.GetMapRoadWaysByMapId(markItem.MapId) ?? Array.Empty<MapRoadWays>();
			bool flag = false;
			foreach (MapRoadWays item in obj)
			{
				MapRoadWays current = item;
				int[] showDungeonListArray = current.GetShowDungeonListArray();
				if (showDungeonListArray != null && Array.IndexOf(showDungeonListArray, valueOrDefault) >= 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}
}
