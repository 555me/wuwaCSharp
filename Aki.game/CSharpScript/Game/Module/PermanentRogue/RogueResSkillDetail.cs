using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResSkillDetail : UiPanelBase
{
	public Nullable Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(8, typeof(UUIText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUITexture)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIText)),
			(16, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnClickBtnUpgrade)) };
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText("", true);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText("", true);
		}
		UUIText? text3 = GetText(4);
		if (text3 != null)
		{
			text3.SetText("", true);
		}
		UUIText? text4 = GetText(6);
		if (text4 != null)
		{
			text4.SetText("", true);
		}
		UUIText? text5 = GetText(7);
		if (text5 != null)
		{
			text5.SetText("", true);
		}
		UUIText? text6 = GetText(8);
		if (text6 != null)
		{
			text6.SetText("", true);
		}
	}

	private void OnClickBtnUpgrade()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		RogueResTalentTree value = Data.Value;
		RogueResTalentTree value2 = ConfigRogueResTalentTreeById.GetConfig(value.Id, true).Value;
		RogueResTheme value3 = ConfigRogueResThemeById.GetConfig(value2.SeasonId, true).Value;
		int currency = ActivityPermanentRogueModel.Instance.GetCurrency(value3.SkillItem);
		ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
		value = Data.Value;
		int skillLevelById = instance.GetSkillLevelById(value.Id);
		int num;
		if (Data.HasValue && skillLevelById >= 0)
		{
			value = Data.Value;
			if (skillLevelById < value.ConsuleLength)
			{
				value = Data.Value;
				num = value.Consule(skillLevelById);
				goto IL_00ac;
			}
		}
		num = 0;
		goto IL_00ac;
		IL_00ac:
		if (num > currency)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_200003_Text");
			return;
		}
		ActivityPermanentRogueController instance2 = ActivityPermanentRogueController.Instance;
		value = Data.Value;
		UniTaskExtensions.ContinueWith(instance2.RequestRogueResTalentSkillLevel(value.Id), (Action)(() =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			Refresh(Data.Value);
			RogueResTalentTree value4 = Data.Value;
			RogueResTalentTreeDesc value5 = ConfigRogueResTalentTreeDescById.GetConfig(value4.Describe, true).Value;
			SingleText item = new SingleText
			{
				TextId = value5.TalentDesc,
				Params = value5.Args()
			};
			LevelUpSuccessEffectData data = new LevelUpSuccessEffectData
			{
				Title = "Text_ResonanceUnlockSuccess_Text",
				TextList = new List<SingleText> { item }
			};
			RoleLevelUpSuccessController.Instance.OpenSuccessEffectView(data);
		}));
	}

	public void Refresh(RogueResTalentTree data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		int skillLevelById = ActivityPermanentRogueModel.Instance.GetSkillLevelById(data.Id);
		RogueResTalentTreeDesc value = ConfigRogueResTalentTreeDescById.GetConfig(data.Describe, true).Value;
		bool flag = skillLevelById >= data.ConsuleLength;
		SetSpriteByPath(value.TalentIcon, GetSprite(1), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), value.TalentName);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "Text_LevelNumber_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(skillLevelById));
		int num = ((skillLevelById > 0) ? (skillLevelById - 1) : 0);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), value.TalentDesc, new _003C_003Ez__ReadOnlySingleElementList<object>((num >= 0 && num < value.ArgsLength) ? value.Args(num) : null));
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "Text_LevelNumber_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(skillLevelById + 1));
		int num2 = (flag ? (skillLevelById - 1) : skillLevelById);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), value.TalentDesc, new _003C_003Ez__ReadOnlySingleElementList<object>((num2 >= 0 && num2 < value.ArgsLength) ? value.Args(num2) : null));
		RogueResTalentTree value2 = Data.Value;
		RogueResTalentTree value3 = ConfigRogueResTalentTreeById.GetConfig(value2.Id, true).Value;
		RogueResTheme value4 = ConfigRogueResThemeById.GetConfig(value3.SeasonId, true).Value;
		Nullable config = ConfigRogueResCurrencyById.GetConfig(value4.SkillItem, true);
		int currency = ActivityPermanentRogueModel.Instance.GetCurrency(value4.SkillItem);
		int num3 = ((skillLevelById >= 0 && skillLevelById < data.ConsuleLength) ? data.Consule(skillLevelById) : 0);
		bool flag2 = currency >= num3;
		UUIText text = GetText(8);
		text.SetText(num3.ToString(), true);
		if (flag2)
		{
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(false, ref val);
		}
		else
		{
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(true, ref val);
		}
		RogueResCurrency value5 = config.Value;
		SetTextureByPath(value5.IconSmall, GetTexture(12));
		UpdateDetail(skillLevelById, flag);
	}

	public void UpdateDetail(int level, bool isMax)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (level < 0)
		{
			GetItem(2).SetUIActive(false);
			GetItem(5).SetUIActive(false);
			GetItem(16).SetUIActive(false);
			((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(false);
			GetItem(14).SetUIActive(true);
			GetItem(13).SetUIActive(false);
		}
		else if (level == 0)
		{
			GetItem(2).SetUIActive(false);
			GetItem(5).SetUIActive(false);
			GetItem(16).SetUIActive(true);
			((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(true);
			GetItem(14).SetUIActive(false);
			GetItem(13).SetUIActive(false);
		}
		else
		{
			GetItem(2).SetUIActive(!isMax);
			GetItem(5).SetUIActive(!isMax);
			GetItem(16).SetUIActive(!isMax);
			((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(!isMax);
			GetItem(14).SetUIActive(false);
			GetItem(13).SetUIActive(isMax);
		}
	}
}
