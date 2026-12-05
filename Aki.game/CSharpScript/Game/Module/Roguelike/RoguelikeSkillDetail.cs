using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSkillDetail : UiPanelBase
{
	private static class ERoguelikeSkillDetailDefine
	{
		public const int TxtSkillName = 0;

		public const int SprSkillIcon = 1;

		public const int PanelCurLevel = 2;

		public const int TxtCurLevel = 3;

		public const int TxtCurDesc = 4;

		public const int PanelNextItem = 5;

		public const int TxtNextLevel = 6;

		public const int TxtNextDesc = 7;

		public const int TxtCost = 8;

		public const int BtnUpgrade = 9;

		public const int TxtBtnUpgrade = 10;

		public const int CostPanel = 11;

		public const int TexCostIcon = 12;

		public const int PanelMaxLevel = 13;

		public const int PanelActivateCondition = 14;

		public const int TxtActivateCondition = 15;

		public const int PanelCost = 16;

		public const int TexSkillIcon = 17;
	}

	public Nullable Data;

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickBtnUpgrade));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
	}

	private void OnClickBtnUpgrade()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		RogueParam value = RoguelikeModel.Instance.GetParamConfigBySeasonId().Value;
		int skillPoint = value.SkillPoint;
		int? num = InventoryModel.Instance.GetItemCountByConfigId(skillPoint);
		Dictionary<int, int> roguelikeSkillDataMap = RoguelikeModel.Instance.RoguelikeSkillDataMap;
		RogueTalentTree value2 = Data.Value;
		int num2 = roguelikeSkillDataMap[value2.Id];
		int num3;
		if (Data.HasValue && num2 >= 0)
		{
			value2 = Data.Value;
			if (num2 < value2.ConsuleLength)
			{
				value2 = Data.Value;
				num3 = value2.Consule(num2);
				goto IL_00ab;
			}
		}
		num3 = 0;
		goto IL_00ab;
		IL_00ab:
		if (num3 > num.Value)
		{
			ScrollingTipsController.Instance.ShowTipsById("Roguelike_Skill_Point_Not_Enough");
			return;
		}
		Nullable data = Data;
		RoguelikeController instance = RoguelikeController.Instance;
		value2 = Data.Value;
		UniTaskExtensions.ContinueWith(instance.RoguelikeTalentLevelUpRequest(value2.Id), (Action)(() =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			Refresh(Data.Value);
			RoguelikeConfig instance2 = RoguelikeConfig.Instance;
			RogueTalentTree value3 = data.Value;
			Nullable rogueTalentTreeDescConfig = instance2.GetRogueTalentTreeDescConfig(value3.Describe);
			LevelUpSuccessEffectData levelUpSuccessEffectData = new LevelUpSuccessEffectData
			{
				Title = "Text_ResonanceUnlockSuccess_Text"
			};
			List<SingleText> list = new List<SingleText>();
			SingleText singleText = new SingleText();
			RogueTalentTreeDesc value4 = rogueTalentTreeDescConfig.Value;
			singleText.TextId = value4.BaseDesc;
			value4 = rogueTalentTreeDescConfig.Value;
			singleText.Params = value4.Params();
			list.Add(singleText);
			levelUpSuccessEffectData.TextList = list;
			ILevelUpSuccessEffectData data2 = levelUpSuccessEffectData;
			RoleLevelUpSuccessController.Instance.OpenSuccessEffectView(data2);
		}));
	}

	public void Refresh(RogueTalentTree data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		int num = RoguelikeModel.Instance.RoguelikeSkillDataMap[data.Id];
		Nullable rogueTalentTreeDescConfig = RoguelikeConfig.Instance.GetRogueTalentTreeDescConfig(data.Describe);
		bool isMax = num >= data.ConsuleLength;
		RogueTalentTreeDesc value = rogueTalentTreeDescConfig.Value;
		string talentIcon = value.TalentIcon;
		bool flag = talentIcon.Contains("Atlas");
		UUITexture texture = GetTexture(17);
		((UUIItem)texture).SetUIActive(!flag);
		UUISprite sprite = GetSprite(1);
		((UUIItem)sprite).SetUIActive(flag);
		if (flag)
		{
			SetSpriteByPath(talentIcon, sprite, setSize: false);
		}
		else
		{
			SetTextureByPath(talentIcon, texture);
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		value = rogueTalentTreeDescConfig.Value;
		instance.SetLocalTextNew(text, value.TalentName);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "Text_LevelNumber_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(4);
		value = rogueTalentTreeDescConfig.Value;
		string baseDesc = value.BaseDesc;
		value = rogueTalentTreeDescConfig.Value;
		instance2.SetLocalTextNew(text2, baseDesc, value.Params());
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "Text_LevelNumber_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(num + 1));
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text3 = GetText(7);
		value = rogueTalentTreeDescConfig.Value;
		string baseDesc2 = value.BaseDesc;
		value = rogueTalentTreeDescConfig.Value;
		instance3.SetLocalTextNew(text3, baseDesc2, value.Params());
		Nullable paramConfigBySeasonId = RoguelikeModel.Instance.GetParamConfigBySeasonId();
		RoguelikeConfig instance4 = RoguelikeConfig.Instance;
		RogueParam value2 = paramConfigBySeasonId.Value;
		Nullable rogueCurrencyConfig = instance4.GetRogueCurrencyConfig(value2.SkillPoint);
		RoguelikeModel instance5 = RoguelikeModel.Instance;
		value2 = paramConfigBySeasonId.Value;
		int roguelikeCurrency = instance5.GetRoguelikeCurrency(value2.SkillPoint);
		int? num2 = ((num >= 0 && num < data.ConsuleLength) ? new int?(data.Consule(num)) : ((int?)null));
		bool num3 = num2.HasValue && roguelikeCurrency >= num2.Value;
		UUIText text4 = GetText(8);
		text4.SetText(num2?.ToString() ?? "", true);
		if (num3)
		{
			Nullable val = ((UUIItem)text4).changeColor;
			((UUIItem)text4).SetChangeColor(false, ref val);
		}
		else
		{
			Nullable val = ((UUIItem)text4).changeColor;
			((UUIItem)text4).SetChangeColor(true, ref val);
		}
		RogueCurrency value3 = rogueCurrencyConfig.Value;
		SetTextureByPath(value3.IconSmall, GetTexture(12));
		UpdateDetail(num, isMax);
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
