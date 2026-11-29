using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleLevelAttrItem : GridProxyAbstract<IMotorLevelAttrData>
{
	private class EMotorLevelAttrItemComponent
	{
		public const int BgItem = 0;

		public const int TexIcon = 1;

		public const int TxtAttrName = 2;

		public const int TxtAttrValue = 3;

		public const int SprAdditionBg = 4;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite))
		};
	}

	private string GetEnoughColorStr(bool isEnough, string value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(isEnough ? "<color=#97ff86>" : "<color=#c25757>");
		stringBuilder.Append(value);
		stringBuilder.Append("</color>");
		return stringBuilder.ToString();
	}

	public override void Refresh(IMotorLevelAttrData data, bool isSelected, int gridIndex)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorAttrConfig = MotorConfig.Instance.GetMotorAttrConfig(data.AttrId);
		if (!motorAttrConfig.HasValue)
		{
			return;
		}
		string text = "";
		int curLevel = MotorcycleDevelopModel.Instance.GetCurLevel();
		bool flag = curLevel < data.Level && data.IsSpecial;
		((UUIItem)GetSprite(4)).SetUIActive(flag);
		GetItem(0).SetUIActive(!flag && data.IsShowBg);
		MotorAttr value = motorAttrConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(1));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text2 = GetText(2);
		value = motorAttrConfig.Value;
		instance.SetLocalTextNew(text2, value.Name);
		value = motorAttrConfig.Value;
		bool isNumber = value.IsNumber;
		float attrValueByType = MotorcycleDevelopModel.Instance.GetAttrValueByType(data.AttrId, data.Level);
		float attrValueByType2 = MotorcycleDevelopModel.Instance.GetAttrValueByType(data.AttrId, curLevel);
		if (data.IsSpecial)
		{
			attrValueByType2 = MotorcycleDevelopModel.Instance.GetAttrValueByType(data.AttrId, data.Level - 1);
		}
		value = motorAttrConfig.Value;
		attrValueByType = (value.IsPercent ? (attrValueByType / 100f) : attrValueByType);
		value = motorAttrConfig.Value;
		attrValueByType2 = (value.IsPercent ? (attrValueByType2 / 100f) : attrValueByType2);
		float num = attrValueByType - attrValueByType2;
		string text3 = ((num > 0f) ? StringUtils.Format("+{0}", new string[1] { num.ToString() }) : num.ToString());
		string text4 = attrValueByType2.ToString();
		string text5 = attrValueByType.ToString();
		value = motorAttrConfig.Value;
		text3 = (value.IsPercent ? StringUtils.Format("{0}%", new string[1] { text3 }) : text3);
		value = motorAttrConfig.Value;
		text4 = (value.IsPercent ? StringUtils.Format("{0}%", new string[1] { text4 }) : text4);
		value = motorAttrConfig.Value;
		text5 = (value.IsPercent ? StringUtils.Format("{0}%", new string[1] { text5 }) : text5);
		if (num == 0f)
		{
			text = (isNumber ? text5 : StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("MotorBike_Status_Speed_Lv", (string)null), new string[1] { text5 }));
		}
		else
		{
			bool flag2 = data.Level > curLevel;
			if (!isNumber)
			{
				string value2 = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("MotorBike_Status_Speed_LvUp", (string)null), new string[2] { text4, text5 });
				string text6 = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("MotorBike_Status_Speed_Lv", (string)null), new string[1] { text5 });
				value2 = GetEnoughColorStr(flag2, value2);
				text = (flag2 ? value2 : text6);
			}
			else
			{
				text3 = GetEnoughColorStr(flag2, text3);
				text = (flag2 ? StringUtils.Format("{0}{1}", new string[2] { text4, text3 }) : text5);
			}
		}
		GetText(3).SetText(text, true);
	}
}
