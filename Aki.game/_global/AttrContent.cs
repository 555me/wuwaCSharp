using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class AttrContent : GridProxyAbstract<RecommendItemData>
{
	private RecommendItemData? CurrentData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTogOption)) };
	}

	private void OnClickTogOption(EToggleState toggleState)
	{
		if (CurrentData != null && CurrentData.OnSelectCallBack != null)
		{
			CurrentData.OnSelectCallBack(CurrentData);
		}
	}

	public override void Refresh(RecommendItemData data, bool isSelected, int gridIndex)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(true);
		((UUIItem)GetTexture(1)).SetUIActive(true);
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(data.AttrId);
		PropertyIndex value = propertyIndexInfo.Value;
		SetTextureByPath(value.Icon, GetTexture(1));
		string text;
		if (CurrentData.AddType == 2)
		{
			value = propertyIndexInfo.Value;
			if (!(value.AnotherName != ""))
			{
				value = propertyIndexInfo.Value;
				text = value.Name;
			}
			else
			{
				value = propertyIndexInfo.Value;
				text = value.AnotherName;
			}
		}
		else
		{
			value = propertyIndexInfo.Value;
			text = value.Name;
		}
		string text2 = text;
		GetText(2).ShowTextNew(text2);
		GetText(3).SetText(data.UsageText, true);
		bool flag = false;
		foreach (VisionSelectRecommendData item in data.CurrentSelectArray)
		{
			if (item.AttrId == data.AttrId && item.AddType == data.AddType)
			{
				flag = true;
				break;
			}
		}
		EToggleState val = (EToggleState)(flag ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}
}
