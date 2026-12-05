using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestHandBookView : UiViewBase
{
	private class EGeographyHandBookViewDefine
	{
		public const int TitleItem = 0;

		public const int VerticalLayout = 1;

		public const int CollectCountText = 2;
	}

	protected GenericLayoutNew<PlotHandBookItem>? GenericLayout;

	private List<PlotType> PlotTypeList;

	private PopupCaptionItem? CaptionItem;

	public QuestHandBookView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		PlotTypeList = new List<PlotType>();
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		Refresh();
		InitCommonTabTitle();
	}

	private void OnHandBookDataUpdate(EHandBookTabType eHandBookTabType, int i)
	{
		Refresh();
	}

	protected void Refresh()
	{
		InitVerticalLayout();
		RefreshCollectText();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnHandBookDataInit, (Action)Refresh);
		EventSystem.Instance.Add<EHandBookTabType, int>(EEventName.OnHandBookDataUpdate, OnHandBookDataUpdate);
		EventSystem.Instance.Add(EEventName.OnPhotoSelect, (Delegate)new Action<int>(OnPhotoSelect));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnHandBookDataInit, (Action)Refresh);
		EventSystem.Instance.Remove(EEventName.OnHandBookDataUpdate, (Delegate)new Action<EHandBookTabType, int>(OnHandBookDataUpdate));
		EventSystem.Instance.Remove(EEventName.OnPhotoSelect, (Delegate)new Action<int>(OnPhotoSelect));
	}

	protected override void OnAfterShow()
	{
	}

	protected void InitCommonTabTitle()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Nullable handBookEntranceConfig = HandBookConfig.Instance.GetHandBookEntranceConfig(EHandBookTabType.Quest);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickCloseButton);
		PopupCaptionItem? captionItem = CaptionItem;
		HandBookEntrance value = handBookEntranceConfig.Value;
		captionItem.SetTitleLocalText(value.Name);
		PopupCaptionItem? captionItem2 = CaptionItem;
		value = handBookEntranceConfig.Value;
		captionItem2.SetTitleIcon(value.TitleIcon);
	}

	protected void InitVerticalLayout()
	{
		List<PlotType> list = ConfigCommon.ToList<PlotType>(HandBookConfig.Instance.GetPlotTypeConfigList());
		list.Sort(SortIndex);
		PlotTypeList = list;
		if (GenericLayout == null)
		{
			GenericLayout = new GenericLayoutNew<PlotHandBookItem>((UUILayoutBase)(object)GetVerticalLayout(1), InitPlotHandBookItem);
		}
		GenericLayout.ClearChildren();
		GenericLayout.RebuildLayoutByDataNew(PlotTypeList);
	}

	private ILayoutItem<PlotHandBookItem> InitPlotHandBookItem(object data, UUIItem uiItem, int index)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		PlotHandBookItem plotHandBookItem = new PlotHandBookItem(uiItem);
		plotHandBookItem.Refresh((PlotType)data, isSelected: false, index);
		return new LayoutItem<PlotHandBookItem>
		{
			Key = index,
			Value = plotHandBookItem
		};
	}

	private int SortIndex(PlotType a, PlotType b)
	{
		return a.Id - b.Id;
	}

	private void OnClickCloseButton()
	{
		UiManager.Instance.CloseView(EUiViewName.QuestHandBookView);
	}

	protected void RefreshCollectText()
	{
		int[] collectProgress = HandBookController.Instance.GetCollectProgress(EHandBookTabType.Quest);
		LguiUtil.Instance.SetLocalText(GetText(2), "RoleExp", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			collectProgress[0],
			collectProgress[1]
		}));
	}

	protected override void OnBeforeShow()
	{
		bool flag = true;
		List<PlotHandBookItem> list = GenericLayout?.GetLayoutItemList();
		if (list == null)
		{
			return;
		}
		foreach (PlotHandBookItem item in list)
		{
			foreach (PlotHandBookChildItem childItem in item.GetChildItemList())
			{
				UUIExtendToggle tog = childItem.GetTog();
				if (flag && childItem.GetIsUnlock())
				{
					tog.SetToggleStateForce((EToggleState)1, false, true, false);
					flag = false;
				}
				else
				{
					tog.SetToggleStateForce((EToggleState)0, false, true, false);
				}
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (GenericLayout != null)
		{
			GenericLayout.ClearChildren();
			GenericLayout = null;
		}
		PlotTypeList = new List<PlotType>();
	}

	protected void OnPhotoSelect(int configId)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		List<PlotHandBookItem> list = GenericLayout?.GetLayoutItemList();
		if (list == null)
		{
			return;
		}
		foreach (PlotHandBookItem item in list)
		{
			foreach (PlotHandBookChildItem childItem in item.GetChildItemList())
			{
				UUIExtendToggle tog = childItem.GetTog();
				HandBookCommonItemData data = childItem.GetData();
				if (data != null)
				{
					PhotographHandBook val = (PhotographHandBook)data.Config;
					if (val.Id == configId)
					{
						tog.SetToggleStateForce((EToggleState)1, false, true, false);
					}
					else
					{
						tog.SetToggleStateForce((EToggleState)0, false, true, false);
					}
				}
			}
		}
	}
}
