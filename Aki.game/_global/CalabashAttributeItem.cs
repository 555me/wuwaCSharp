using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class CalabashAttributeItem : GridProxyAbstract<CalabashAttributeData>
{
	private GenericLayout<CalabashAttributeContentItem, CalabashAttributeContentData>? TargetLayout;

	private LevelSequencePlayer? SequencePlayer;

	private CalabashAttributeData? Data;

	private bool CurrentSelectState;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIVerticalLayout)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		Data?.ClickCallBack?.Invoke(Data);
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetVerticalLayout(7)).RootUIComp.Get().SetUIActive(false);
		SequencePlayer = new LevelSequencePlayer(RootItem);
		TargetLayout = new GenericLayout<CalabashAttributeContentItem, CalabashAttributeContentData>((UUILayoutBase)(object)GetVerticalLayout(7), InitItem);
	}

	private CalabashAttributeContentItem InitItem()
	{
		return new CalabashAttributeContentItem();
	}

	private void ShowBasicAbsorptionInfo(CalabashAttributeData data)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(text, data.Value.TextKey, data.Value.Params);
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void ShowUpAbsorptionInfo(CalabashAttributeData data)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		if (data.Value != null)
		{
			LguiUtil.Instance.TrySetLocalTextNew(text, data.Value.TextKey, data.Value.Params);
		}
		List<CalabashAttributeContentData> list = new List<CalabashAttributeContentData>();
		CalabashAttributeContentData calabashAttributeContentData = new CalabashAttributeContentData();
		calabashAttributeContentData.Type = ECalabashLevelSubShowType.UpgradeTarget;
		calabashAttributeContentData.StringKey = "UpAbsorptionTarget";
		calabashAttributeContentData.StringValue = new TableTextArgNew("UpAbsorptionTargetName");
		list.Add(calabashAttributeContentData);
		calabashAttributeContentData = new CalabashAttributeContentData();
		calabashAttributeContentData.Type = ECalabashLevelSubShowType.UpgradeTarget;
		calabashAttributeContentData.StringKey = "UpAbsorptionTimeText";
		int currentSelectLevel = data.CurrentSelectLevel;
		int num = CalabashModel.Instance?.GetLeftIntensifyCaptureGuarantee() ?? 0;
		Nullable val = CalabashConfig.Instance?.GetCalabashConfigByLevel(currentSelectLevel);
		int num2;
		if (!val.HasValue)
		{
			num2 = 0;
		}
		else
		{
			CalabashLevel valueOrDefault = val.GetValueOrDefault();
			num2 = valueOrDefault.IntensifyCaptureGuarantee;
		}
		int num3 = num2;
		calabashAttributeContentData.StringValue = new TableTextArgNew("UpAbsorptionTimeDescText", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			num.ToString(),
			num3.ToString()
		}));
		list.Add(calabashAttributeContentData);
		TargetLayout?.RefreshByData(list);
	}

	private void ShowLowCostUpAbsorptionInfo(CalabashAttributeData data)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		if (data.Value != null)
		{
			LguiUtil.Instance.TrySetLocalTextNew(text, data.Value.TextKey, data.Value.Params);
		}
		List<CalabashAttributeContentData> list = new List<CalabashAttributeContentData>();
		CalabashAttributeContentData calabashAttributeContentData = new CalabashAttributeContentData();
		calabashAttributeContentData.Type = ECalabashLevelSubShowType.UpgradeTarget;
		calabashAttributeContentData.StringKey = "UpAbsorptionTarget";
		calabashAttributeContentData.StringValue = new TableTextArgNew(ECalabashTxt.UpAbsorptionTargetNameJunior.ToString());
		list.Add(calabashAttributeContentData);
		calabashAttributeContentData = new CalabashAttributeContentData();
		calabashAttributeContentData.Type = ECalabashLevelSubShowType.UpgradeTarget;
		calabashAttributeContentData.StringKey = "UpAbsorptionTimeText";
		int currentSelectLevel = data.CurrentSelectLevel;
		int num = CalabashModel.Instance?.GetLeftLowCostIntensifyCaptureGuarantee() ?? 0;
		Nullable val = CalabashConfig.Instance?.GetCalabashConfigByLevel(currentSelectLevel);
		int num2;
		if (!val.HasValue)
		{
			num2 = 0;
		}
		else
		{
			CalabashLevel valueOrDefault = val.GetValueOrDefault();
			num2 = valueOrDefault.LowCostIntensifyCaptureGuarantee;
		}
		int num3 = num2;
		calabashAttributeContentData.StringValue = new TableTextArgNew("UpAbsorptionTimeDescText", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			num.ToString(),
			num3.ToString()
		}));
		list.Add(calabashAttributeContentData);
		TargetLayout?.RefreshByData(list);
	}

	private void ShowMaxCostInfo(CalabashAttributeData data)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(data.CostCount.ToString(), true);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void ShowMaxQualityInfo(CalabashAttributeData data)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(text, data.Value.TextKey, data.Value.Params);
		int currentSelectLevel = data.CurrentSelectLevel;
		Nullable calabashConfigByLevel = CalabashConfig.Instance.GetCalabashConfigByLevel(currentSelectLevel);
		object obj;
		if (!calabashConfigByLevel.HasValue)
		{
			obj = null;
		}
		else
		{
			CalabashLevel valueOrDefault = calabashConfigByLevel.GetValueOrDefault();
			obj = valueOrDefault.QualityDropWeight();
		}
		Dictionary<int, int> dictionary = (Dictionary<int, int>)obj;
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		List<CalabashAttributeContentData> list = new List<CalabashAttributeContentData>();
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, int> item3 in dictionary)
			{
				int value = item3.Value;
				if (value > 0)
				{
					CalabashAttributeContentData calabashAttributeContentData = new CalabashAttributeContentData();
					calabashAttributeContentData.Type = ECalabashLevelSubShowType.UpgradeQuality;
					calabashAttributeContentData.Key = item3.Key;
					calabashAttributeContentData.Value = value;
					list.Add(calabashAttributeContentData);
				}
			}
		}
		TargetLayout?.RefreshByData(list);
	}

	private void RefreshLayoutItemShowState()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		CalabashAttributeData? data = Data;
		if (data != null && data.CurrentSelect)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
		else
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState((EToggleState)0, false, false, false);
			}
		}
	}

	public override void Refresh(CalabashAttributeData data, bool isSelected, int gridIndex)
	{
		Data = data;
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), data.Name);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(data.Type == ECalabashAttributeDataType.MaxQuality && data.IsUp);
		}
		RefreshLayoutItemShowState();
		RefreshToggleRaycastActive(data.IsToggleRaycast);
		switch (data.Type)
		{
		case ECalabashAttributeDataType.BasicAbsorption:
			ShowBasicAbsorptionInfo(data);
			break;
		case ECalabashAttributeDataType.UpAbsorption:
			ShowUpAbsorptionInfo(data);
			break;
		case ECalabashAttributeDataType.LowCostUpAbsorption:
			ShowLowCostUpAbsorptionInfo(data);
			break;
		case ECalabashAttributeDataType.MaxCost:
			ShowMaxCostInfo(data);
			break;
		case ECalabashAttributeDataType.MaxQuality:
			ShowMaxQualityInfo(data);
			break;
		}
		if (CurrentSelectState != data.CurrentSelect)
		{
			CurrentSelectState = data.CurrentSelect;
			PlaySequenceBySelectState(CurrentSelectState);
		}
	}

	private void RefreshToggleRaycastActive(bool boolValue)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetRaycastTarget(boolValue);
		}
	}

	private void PlaySequenceBySelectState(bool state)
	{
		string sequenceName = (state ? "Show" : "Hide");
		SequencePlayer?.PlaySequencePurely(sequenceName);
	}
}
