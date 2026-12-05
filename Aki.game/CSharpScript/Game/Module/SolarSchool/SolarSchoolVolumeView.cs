using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolVolumeView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int ScrollView = 0;

		public const int Caption = 1;
	}

	private TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private MultiTemplateScrollView? ScrollView;

	private readonly List<IMultiTemplateGridData> SettingItems = new List<IMultiTemplateGridData>();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(CreateTabItem, OnTabSelected, GetTabData);
		TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(GetItem(1), data, CloseSelf);
		TabComponent.SetHelpButtonShowState(state: false);
		ScrollView = new MultiTemplateScrollView(GetMultiTemplateScrollViewComponent(0));
		SettingItems.Add(new SolarSchoolVolumeTitleData());
		AddSliderItem(EFunction.MASTERVOLUMEFUNCTION);
		AddSliderItem(EFunction.VOICEVOLUMEFUNCTION);
		AddSliderItem(EFunction.MUSICVOLUMEFUNCTION);
		AddSliderItem(EFunction.SFXVOLUMEFUNCTION);
		AddSliderItem(EFunction.AMBVOLUMEFUNCTION);
		AddSliderItem(EFunction.UIVOLUMEFUNCTION);
		AddSwitchItem(EFunction.BackendVolume);
		TabComponent.RefreshTabItemByLength(1, () =>
		{
			TabComponent?.SelectToggleByIndex(0);
		});
	}

	private void AddSliderItem(EFunction functionId)
	{
		if (GameSettingsManager.Instance.IsValid(functionId))
		{
			SettingItems.Add(new SolarSchoolVolumeSliderData(functionId));
		}
	}

	private void AddSwitchItem(EFunction functionId)
	{
		if (GameSettingsManager.Instance.IsValid(functionId))
		{
			SettingItems.Add(new SolarSchoolVolumeSwitchData(functionId));
		}
	}

	private CommonTabItem CreateTabItem(UUIItem? item, int? index)
	{
		return new CommonTabItem();
	}

	private void OnTabSelected(int index)
	{
		RefreshSettings();
	}

	private CommonTabData GetTabData(int index)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Nullable mainTypeConfigById = MenuBaseConfig.Instance.GetMainTypeConfigById(1);
		if (!mainTypeConfigById.HasValue)
		{
			return new CommonTabData(string.Empty, new CommonTabTitleData(string.Empty));
		}
		MainType value = mainTypeConfigById.Value;
		string mainIcon = value.MainIcon;
		value = mainTypeConfigById.Value;
		return new CommonTabData(mainIcon, new CommonTabTitleData(value.MainName));
	}

	protected override void OnBeforeShow()
	{
		RefreshSettings();
	}

	private void RefreshSettings()
	{
		ScrollView?.RefreshByData(new MultiTemplateScrollViewRefreshContext(SettingItems)
		{
			ScrollToGridIndex = 0
		});
	}

	protected override void OnAfterDestroy()
	{
		if (!IsDestroyByClear && SolarSchoolGamePlayModel.Instance.IsInGamePlay)
		{
			SolarSchoolModel.Instance.ShowSettingView();
		}
	}
}
