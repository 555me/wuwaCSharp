using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class VisionAssembleAttrScrollItem : GridProxyAbstract<VisionAssembleAttrData>
{
	private enum EComponent
	{
		LeftItem,
		LeftSpriteBg,
		LeftTextureIcon,
		LeftAttributeText,
		LeftNumText,
		RightSpriteBg,
		RightTextureIcon,
		RightAttributeText,
		RightNumText,
		UpItem,
		DownItem,
		RightItem
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public void PlaySequence(string name)
	{
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName(name);
	}

	public void SetLeftItemAlpha(float alpha)
	{
		GetItem(0).SetAlpha(alpha);
	}

	public void SetRightItemAlpha(float alpha)
	{
		GetItem(11).SetAlpha(alpha);
	}

	private void RefreshBg(int gridIndex)
	{
		bool uIActive = gridIndex % 2 == 0;
		GetItem(1).SetUIActive(uIActive);
		GetItem(5).SetUIActive(uIActive);
	}

	public override void Refresh(VisionAssembleAttrData data, bool isSelected, int gridIndex)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		RefreshBg(gridIndex);
		bool compareMode = data.CompareMode;
		GetItem(0).SetUIActive(compareMode);
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(data.AttrId);
		PropertyIndex value;
		if (compareMode)
		{
			value = propertyIndexInfo.Value;
			SetTextureByPath(value.Icon, GetTexture(2));
			UUIText? text = GetText(3);
			value = propertyIndexInfo.Value;
			text.ShowTextNew(value.Name);
			double propRatioValue = TipsDataTool.GetPropRatioValue(data.CompareValue, data.IfPercentage);
			string formatAttributeValueString = AttributeModel.Instance.GetFormatAttributeValueString(data.AttrId, propRatioValue, data.IfPercentage);
			GetText(4).SetText(formatAttributeValueString, true);
			bool flag = data.CompareValue == data.CurrentValue;
			bool flag2 = data.CompareValue < data.CurrentValue;
			GetItem(9).SetUIActive(flag2 && !flag);
			GetItem(10).SetUIActive(!flag2 && !flag);
		}
		else
		{
			GetItem(9).SetUIActive(false);
			GetItem(10).SetUIActive(false);
		}
		value = propertyIndexInfo.Value;
		SetTextureByPath(value.Icon, GetTexture(6));
		UUIText? text2 = GetText(7);
		value = propertyIndexInfo.Value;
		text2.ShowTextNew(value.Name);
		double propRatioValue2 = TipsDataTool.GetPropRatioValue(data.CurrentValue, data.IfPercentage);
		string formatAttributeValueString2 = AttributeModel.Instance.GetFormatAttributeValueString(data.AttrId, propRatioValue2, data.IfPercentage);
		GetText(8).SetText(formatAttributeValueString2, true);
	}
}
