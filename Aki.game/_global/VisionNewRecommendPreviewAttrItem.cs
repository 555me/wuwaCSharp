using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class VisionNewRecommendPreviewAttrItem : GridProxyAbstract<VisionAssembleAttrData>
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
		RightItem,
		LeftHighLightBg,
		RightHighLightBg
	}

	private VisionAssembleAttrData? Data;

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
			(11, typeof(UUIItem)),
			(12, typeof(UUISprite)),
			(13, typeof(UUISprite))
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
		UUISprite? sprite = GetSprite(12);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(Data?.IsHighLight ?? false);
		}
		UUISprite? sprite2 = GetSprite(13);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(Data?.IsHighLight ?? false);
		}
	}

	public override void Refresh(VisionAssembleAttrData data, bool isSelected, int gridIndex)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RefreshBg(gridIndex);
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(data.AttrId);
		PropertyIndex value = propertyIndexInfo.Value;
		SetTextureByPath(value.Icon, GetTexture(2));
		UUIText? text = GetText(3);
		value = propertyIndexInfo.Value;
		text.ShowTextNew(value.Name);
		double propRatioValue = TipsDataTool.GetPropRatioValue(data.CompareValue, data.IfPercentage);
		string formatAttributeValueString = AttributeModel.Instance.GetFormatAttributeValueString(data.AttrId, propRatioValue, data.IfPercentage);
		GetText(4).SetText(formatAttributeValueString.ToString(), true);
		bool flag = data.CompareValue == data.CurrentValue;
		bool flag2 = data.CompareValue < data.CurrentValue;
		GetItem(9).SetUIActive(flag2 && !flag);
		GetItem(10).SetUIActive(!flag2 && !flag);
		value = propertyIndexInfo.Value;
		SetTextureByPath(value.Icon, GetTexture(6));
		UUIText? text2 = GetText(7);
		value = propertyIndexInfo.Value;
		text2.ShowTextNew(value.Name);
		propRatioValue = TipsDataTool.GetPropRatioValue(data.CurrentValue, data.IfPercentage);
		formatAttributeValueString = AttributeModel.Instance.GetFormatAttributeValueString(data.AttrId, propRatioValue, data.IfPercentage);
		GetText(8).SetText(formatAttributeValueString, true);
	}
}
