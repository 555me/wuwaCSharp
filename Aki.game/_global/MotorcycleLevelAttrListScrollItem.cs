using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleLevelAttrListScrollItem : GridProxyAbstract<IMotorLevelAttrData>
{
	private class EAttrItemDefine
	{
		public const int ToggleBase = 0;

		public const int SpriteBase = 1;

		public const int AttrIconTexture = 2;

		public const int AttrNameText = 3;

		public const int AttrBaseValue = 4;

		public const int AttrAddValue = 5;

		public const int Arrow = 6;

		public const int PanelDescription = 7;

		public const int TextDescription = 8;
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	private string AttrDesc = "";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(ToggleEvent)) };
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
		((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		extendToggle.CanExecuteChange.Bind((Func<bool>)CanClickLikeToggle);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetItem(7).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.Clear();
			LevelSequencePlayer = null;
		}
	}

	public override void Refresh(IMotorLevelAttrData data, bool isSelected, int gridIndex)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorAttrConfig = MotorConfig.Instance.GetMotorAttrConfig(data.AttrId);
		if (motorAttrConfig.HasValue)
		{
			((UUIItem)GetSprite(1)).useChangeColor = !data.IsShowBg;
			MotorAttr value = motorAttrConfig.Value;
			AttrDesc = value.Desc;
			if (!StringUtils.IsBlank(AttrDesc))
			{
				GetItem(6).SetUIActive(true);
				GetText(8).ShowTextNew(AttrDesc);
			}
			else
			{
				GetItem(6).SetUIActive(false);
			}
			int curLevel = MotorcycleDevelopModel.Instance.GetCurLevel();
			value = motorAttrConfig.Value;
			bool isNumber = value.IsNumber;
			float attrValueByType = MotorcycleDevelopModel.Instance.GetAttrValueByType(data.AttrId, data.Level);
			float attrValueByType2 = MotorcycleDevelopModel.Instance.GetAttrValueByType(data.AttrId, curLevel);
			value = motorAttrConfig.Value;
			attrValueByType = (value.IsPercent ? (attrValueByType / 100f) : attrValueByType);
			value = motorAttrConfig.Value;
			attrValueByType2 = (value.IsPercent ? (attrValueByType2 / 100f) : attrValueByType2);
			float num = attrValueByType - attrValueByType2;
			string text = ((num > 0f) ? StringUtils.Format("+{0}", new string[1] { num.ToString() }) : num.ToString());
			string text2 = attrValueByType2.ToString();
			string text3 = attrValueByType.ToString();
			value = motorAttrConfig.Value;
			text = (value.IsPercent ? StringUtils.Format("{0}%", new string[1] { text }) : text);
			value = motorAttrConfig.Value;
			text3 = (value.IsPercent ? StringUtils.Format("{0}%", new string[1] { text3 }) : text3);
			value = motorAttrConfig.Value;
			text2 = (value.IsPercent ? StringUtils.Format("{0}%", new string[1] { text2 }) : text2);
			value = motorAttrConfig.Value;
			if (!StringUtils.IsBlank(value.Suffix))
			{
				value = motorAttrConfig.Value;
				string text4 = ConfigMultiTextLang.GetLocalTextNew(value.Suffix, (string)null) ?? "";
				text = StringUtils.Format("{0}{1}", new string[2] { text, text4 });
				text3 = StringUtils.Format("{0}{1}", new string[2] { text3, text4 });
				text2 = StringUtils.Format("{0}{1}", new string[2] { text2, text4 });
			}
			FColor val = FColor.FromHex("97ff86");
			FColor val2 = FColor.FromHex("c25757");
			if (!isNumber)
			{
				string text5 = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("MotorBike_Status_Speed_Lv", (string)null), new string[1] { attrValueByType.ToString() });
				text2 = ((num > 0f) ? "" : text5);
				text3 = ((num > 0f) ? "" : text5);
				text5 = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("MotorBike_Status_Speed_LvUp", (string)null), new string[2]
				{
					attrValueByType2.ToString(),
					attrValueByType.ToString()
				});
				text = text5;
			}
			GetText(4).SetText((data.Level > curLevel) ? text2 : text3, true);
			GetText(5).SetText(text, true);
			((UUIItem)GetText(5)).SetColor((data.Level > curLevel) ? val : val2);
			((UUIItem)GetText(5)).SetUIActive(data.Level > curLevel && num != 0f);
			UUIText? text6 = GetText(3);
			value = motorAttrConfig.Value;
			text6.ShowTextNew(value.Name);
			value = motorAttrConfig.Value;
			SetTextureByPath(value.Icon, GetTexture(2));
		}
	}

	private bool CanClickLikeToggle()
	{
		if (!StringUtils.IsBlank(AttrDesc))
		{
			return true;
		}
		return false;
	}

	protected void ToggleEvent(EToggleState bState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)bState == 1;
		((UUIItem)GetText(8)).SetUIActive(flag);
		GetItem(7).SetUIActive(flag);
		string sequenceName = (flag ? "Show" : "Hide");
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer.StopCurrentSequence();
			LevelSequencePlayer.PlayLevelSequenceByName(sequenceName);
		}
	}
}
