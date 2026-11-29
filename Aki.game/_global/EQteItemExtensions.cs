using System;

public static class EQteItemExtensions
{
	public static string ToEnumString(this EQteItem value)
	{
		return value switch
		{
			EQteItem.SingleClickItem => "UiItem_QteBtnSingleTap", 
			EQteItem.ContinuousClickItem => "UiItem_QteBtnTapRapidly", 
			EQteItem.DragItem => "UiItem_QteDrag", 
			EQteItem.LongPressItem => "UiItem_QteBtnLongPress", 
			EQteItem.SelectOptionItem => "UiView_PlotInteraction", 
			EQteItem.CustomOptionItem => "UiItem_QteObjectPos", 
			EQteItem.PullUpItem => "UiItem_PullUp", 
			EQteItem.PullDownItem => "UiItem_PullDown", 
			EQteItem.PullLeftItem => "UiItem_PullLeft", 
			EQteItem.FocusSingleButtonItem => "UiItem_FocusSingleButton", 
			EQteItem.RingTapItem => "UiItem_QteBtnRingTab", 
			EQteItem.RingMatchTapItem => "UiItem_QteBtnRingMatch", 
			EQteItem.IntervalTapItem => "UiItem_QteBtnBossShaduolisi", 
			EQteItem.CompassRotateItem => "UiItem_CompassRotate", 
			EQteItem.FullScreenLongPressItem => "UiItem_FullScreenLongPress", 
			EQteItem.SingleTap37Item => "UiItem_QteBtnSingleTap37", 
			EQteItem.RightScreenDragItem => "UiItem_RightScreenDragItem", 
			EQteItem.SuisuiSlideItem => "UiItem_PlotQteSuisui", 
			EQteItem.SuisuiRight => "UiItem_PlotQteSuisuiRight", 
			EQteItem.SuisuiDown => "UiItem_PlotQteSuisuiDown", 
			EQteItem.PlotQteDragItem => "UiItem_PlotQteDragItem", 
			EQteItem.HuntBulbsItem => "UiItem_QteHuntBulbs", 
			EQteItem.HuntBulbsComboItem => "UiItem_QteHuntBulbsCombo", 
			_ => value.ToString(), 
		};
	}

	public static EQteItem FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EQteItem 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EQteItem value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EQteItem.SingleClickItem;
			return false;
		}
		switch (name)
		{
		case "UiItem_QteBtnSingleTap":
			value = EQteItem.SingleClickItem;
			return true;
		case "UiItem_QteBtnTapRapidly":
			value = EQteItem.ContinuousClickItem;
			return true;
		case "UiItem_QteDrag":
			value = EQteItem.DragItem;
			return true;
		case "UiItem_QteBtnLongPress":
			value = EQteItem.LongPressItem;
			return true;
		case "UiView_PlotInteraction":
			value = EQteItem.SelectOptionItem;
			return true;
		case "UiItem_QteObjectPos":
			value = EQteItem.CustomOptionItem;
			return true;
		case "UiItem_PullUp":
			value = EQteItem.PullUpItem;
			return true;
		case "UiItem_PullDown":
			value = EQteItem.PullDownItem;
			return true;
		case "UiItem_PullLeft":
			value = EQteItem.PullLeftItem;
			return true;
		case "UiItem_FocusSingleButton":
			value = EQteItem.FocusSingleButtonItem;
			return true;
		case "UiItem_QteBtnRingTab":
			value = EQteItem.RingTapItem;
			return true;
		case "UiItem_QteBtnRingMatch":
			value = EQteItem.RingMatchTapItem;
			return true;
		case "UiItem_QteBtnBossShaduolisi":
			value = EQteItem.IntervalTapItem;
			return true;
		case "UiItem_CompassRotate":
			value = EQteItem.CompassRotateItem;
			return true;
		case "UiItem_FullScreenLongPress":
			value = EQteItem.FullScreenLongPressItem;
			return true;
		case "UiItem_QteBtnSingleTap37":
			value = EQteItem.SingleTap37Item;
			return true;
		case "UiItem_RightScreenDragItem":
			value = EQteItem.RightScreenDragItem;
			return true;
		case "UiItem_PlotQteSuisui":
			value = EQteItem.SuisuiSlideItem;
			return true;
		case "UiItem_PlotQteSuisuiRight":
			value = EQteItem.SuisuiRight;
			return true;
		case "UiItem_PlotQteSuisuiDown":
			value = EQteItem.SuisuiDown;
			return true;
		case "UiItem_PlotQteDragItem":
			value = EQteItem.PlotQteDragItem;
			return true;
		case "UiItem_QteHuntBulbs":
			value = EQteItem.HuntBulbsItem;
			return true;
		case "UiItem_QteHuntBulbsCombo":
			value = EQteItem.HuntBulbsComboItem;
			return true;
		default:
			value = EQteItem.SingleClickItem;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[23]
		{
			"UiItem_QteBtnSingleTap", "UiItem_QteBtnTapRapidly", "UiItem_QteDrag", "UiItem_QteBtnLongPress", "UiView_PlotInteraction", "UiItem_QteObjectPos", "UiItem_PullUp", "UiItem_PullDown", "UiItem_PullLeft", "UiItem_FocusSingleButton",
			"UiItem_QteBtnRingTab", "UiItem_QteBtnRingMatch", "UiItem_QteBtnBossShaduolisi", "UiItem_CompassRotate", "UiItem_FullScreenLongPress", "UiItem_QteBtnSingleTap37", "UiItem_RightScreenDragItem", "UiItem_PlotQteSuisui", "UiItem_PlotQteSuisuiRight", "UiItem_PlotQteSuisuiDown",
			"UiItem_PlotQteDragItem", "UiItem_QteHuntBulbs", "UiItem_QteHuntBulbsCombo"
		};
	}

	public static EQteItem[] GetValues()
	{
		return new EQteItem[23]
		{
			EQteItem.SingleClickItem,
			EQteItem.ContinuousClickItem,
			EQteItem.DragItem,
			EQteItem.LongPressItem,
			EQteItem.SelectOptionItem,
			EQteItem.CustomOptionItem,
			EQteItem.PullUpItem,
			EQteItem.PullDownItem,
			EQteItem.PullLeftItem,
			EQteItem.FocusSingleButtonItem,
			EQteItem.RingTapItem,
			EQteItem.RingMatchTapItem,
			EQteItem.IntervalTapItem,
			EQteItem.CompassRotateItem,
			EQteItem.FullScreenLongPressItem,
			EQteItem.SingleTap37Item,
			EQteItem.RightScreenDragItem,
			EQteItem.SuisuiSlideItem,
			EQteItem.SuisuiRight,
			EQteItem.SuisuiDown,
			EQteItem.PlotQteDragItem,
			EQteItem.HuntBulbsItem,
			EQteItem.HuntBulbsComboItem
		};
	}

	public static string[] GetNames()
	{
		return new string[23]
		{
			"SingleClickItem", "ContinuousClickItem", "DragItem", "LongPressItem", "SelectOptionItem", "CustomOptionItem", "PullUpItem", "PullDownItem", "PullLeftItem", "FocusSingleButtonItem",
			"RingTapItem", "RingMatchTapItem", "IntervalTapItem", "CompassRotateItem", "FullScreenLongPressItem", "SingleTap37Item", "RightScreenDragItem", "SuisuiSlideItem", "SuisuiRight", "SuisuiDown",
			"PlotQteDragItem", "HuntBulbsItem", "HuntBulbsComboItem"
		};
	}
}
