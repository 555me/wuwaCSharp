using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.KeySetting;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipSetView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	protected TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private MultiTemplateScrollView? SetMultiTemplateScrollView;

	private List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	private int CurrentCalibrationValue;

	private bool HaveFirstShow = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIMultiTemplateScrollViewComponent)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(TabItemProxyCreate, ToggleCallBack, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(GetItem(1), data, () =>
		{
			CloseMe();
		});
		TabComponent.SetHelpButtonShowState(state: false);
		SetMultiTemplateScrollView = new MultiTemplateScrollView(GetMultiTemplateScrollViewComponent(0));
		TabComponent.RefreshTabItemByLength(1, () =>
		{
			TabComponent?.SelectToggleByIndex(0);
		});
	}

	protected override void OnBeforeShow()
	{
		if (HaveFirstShow)
		{
			HaveFirstShow = false;
		}
		else
		{
			RefreshSliderItem();
		}
	}

	private void RefreshScrollView()
	{
		InitScrollViewData();
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(ScrollDataList);
		multiTemplateScrollViewRefreshContext.ScrollToGridIndex = 0;
		SetMultiTemplateScrollView?.RefreshByData(multiTemplateScrollViewRefreshContext);
	}

	private void RefreshSliderItem()
	{
		int num = ScrollDataList.FindIndex((IMultiTemplateGridData data) => (data.Data as RhythmShipSetData).Type == ERhythmShipSetDataType.ItemBar);
		SetMultiTemplateScrollView?.GetProxyByGridIndex(num)?.Refresh(ScrollDataList[num].Data);
	}

	private void InitScrollViewData()
	{
		ScrollDataList = new List<IMultiTemplateGridData>();
		AddTitleData("RhythmShipSetTitle_1", ERhythmShipSetDataType.OnlyTitle);
		AddItemBtnData("RhythmShipSetItem_1", ERhythmShipSetDataType.ItemBtn, OnSetKeyItemBtnClickCallBack);
		AddTitleData("RhythmShipSetTitle_2", ERhythmShipSetDataType.OnlyTitle);
		AddItemBtnData("RhythmShipSetItem_2", ERhythmShipSetDataType.ItemBtn, OnSetCalibrationItemBtnClickCallBack);
		AddItemSliderData("RhythmShipSetItem_3", ERhythmShipSetDataType.ItemBar, OnCalibrationValueChange);
	}

	private void AddTitleData(string titleText, ERhythmShipSetDataType type)
	{
		RhythmShipSetTitleData item = new RhythmShipSetTitleData(new RhythmShipSetData
		{
			Text = titleText,
			Type = type
		});
		ScrollDataList.Add(item);
	}

	private void AddItemBtnData(string text, ERhythmShipSetDataType type, Action callBack)
	{
		RhythmShipSetItemBtnData item = new RhythmShipSetItemBtnData(new RhythmShipSetData
		{
			Text = text,
			Type = type,
			BtnCallBack = callBack
		});
		ScrollDataList.Add(item);
	}

	private void AddItemSliderData(string text, ERhythmShipSetDataType type, Action<int> barValueChange)
	{
		RhythmShipSetItemSliderData rhythmShipSetItemSliderData = new RhythmShipSetItemSliderData(new RhythmShipSetData
		{
			Text = text,
			Type = type
		});
		rhythmShipSetItemSliderData.OnSliderValueChangeCallBack = barValueChange;
		ScrollDataList.Add(rhythmShipSetItemSliderData);
	}

	private CommonTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		RefreshScrollView();
	}

	private CommonTabData GetCommonData(int index)
	{
		CommonTabTitleData titleData = new CommonTabTitleData("RhythmRole_SetView_Title");
		return new CommonTabData(UiResourceConfig.Instance.GetResourcePath("SP_SETanjian"), titleData);
	}

	private void OnCalibrationValueChange(int currentCalibrationValue)
	{
		CurrentCalibrationValue = currentCalibrationValue;
	}

	private void OnSetCalibrationItemBtnClickCallBack()
	{
		SaveCurrentCalibration();
		UiManager.Instance.OpenView(EUiViewName.RhythmShipCalibrationView);
	}

	private void OnSetKeyItemBtnClickCallBack()
	{
		if (Info.Instance.IsInTouch())
		{
			TouchUiEditController.Instance.OpenCommonTouchUiEditView(4);
			return;
		}
		CommonKeySettingViewOpenData param = new CommonKeySettingViewOpenData
		{
			ViewType = EKeySettingExclusiveType.RhythmShip,
			BgSourceId = "T_RhythmShipLevelBg"
		};
		UiManager.Instance.OpenView(EUiViewName.CommonKeySettingView, param);
	}

	protected override void OnBeforeHide()
	{
		SaveCurrentCalibration();
	}

	private void SaveCurrentCalibration()
	{
		RhythmShipModel.Instance.SetLocalCalibrationValue(CurrentCalibrationValue);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		string text = configParams[0];
		if (text == "Tab")
		{
			int index = int.Parse(configParams[1]);
			UUIItem val = TabComponent?.GetTabItemByIndex(index)?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		if (text.Contains("Btn"))
		{
			int gridIndex = int.Parse(configParams[1]);
			if (!(SetMultiTemplateScrollView.GetProxyByGridIndex(gridIndex) is RhythmShipSetItemBtn rhythmShipSetItemBtn))
			{
				return null;
			}
			UUIItem btnItem = rhythmShipSetItemBtn.GetBtnItem();
			if (text == "Btn")
			{
				if (btnItem == null)
				{
					return null;
				}
				return new UUIItem[2] { btnItem, btnItem };
			}
			UUIItem navigationItem = rhythmShipSetItemBtn.GetNavigationItem();
			if (btnItem == null || navigationItem == null)
			{
				return null;
			}
			return new UUIItem[2] { btnItem, navigationItem };
		}
		return null;
	}
}
