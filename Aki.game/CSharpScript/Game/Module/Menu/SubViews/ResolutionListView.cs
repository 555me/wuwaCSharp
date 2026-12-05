using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class ResolutionListView(UiViewInfo viewInfo) : LanguageSettingViewBase<ResolutionToggle>(viewInfo)
{
	private FIntPoint[] ResolutionList = new FIntPoint[0];

	protected override ResolutionToggle? CreateToggle(UUIItem uiItem, int index, bool isToggled)
	{
		ResolutionToggle resolutionToggle = new ResolutionToggle();
		resolutionToggle.Initialize(uiItem, index, isToggled);
		return resolutionToggle;
	}

	protected override ILayoutItem<UiPanelBase>? DoRefreshScrollView(object index, UUIItem uiItem, int _)
	{
		bool flag = MenuController.Instance.GetTargetConfig(EFunction.RESOLUTION) == (int)index;
		ResolutionToggle resolutionToggle = CreateToggle(uiItem, (int)index, flag);
		if (resolutionToggle == null)
		{
			return null;
		}
		if (flag)
		{
			SelectedToggle = resolutionToggle;
		}
		else
		{
			resolutionToggle.UnSelect();
		}
		resolutionToggle.SetSelectedCallBack(DoSelected);
		OnRefreshView(resolutionToggle);
		return null;
	}

	protected override void OnRefreshView(ResolutionToggle newToggle)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		FIntPoint val = ResolutionList[newToggle.GetIndex()];
		newToggle.SetMainRawText($"{val.X}x{val.Y}");
	}

	protected override void OnSelected(ResolutionToggle newToggle, EToggleState newToggleState)
	{
	}

	protected override void InitScrollViewData()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		List<int> allowResolutionList = MenuModel.Instance.AllowResolutionList;
		if (allowResolutionList == null)
		{
			return;
		}
		int num = 0;
		int i = 1;
		HashSet<float> hashSet = new HashSet<float>();
		for (; i < allowResolutionList.Count; i += 2)
		{
			int num2 = allowResolutionList[num];
			int num3 = allowResolutionList[i];
			hashSet.Add((float)num2 / (float)num3);
			num += 2;
		}
		ResolutionList = GameSettingsDeviceRender.Instance.GetResolutionList().ToArray();
		List<int> list = new List<int>();
		for (int j = 0; j < ResolutionList.Length; j++)
		{
			FIntPoint val = ResolutionList[j];
			float item = (float)val.X / (float)val.Y;
			if (hashSet.Contains(item))
			{
				list.Add(j);
			}
		}
		ScrollView.RefreshByData(list);
	}
}
