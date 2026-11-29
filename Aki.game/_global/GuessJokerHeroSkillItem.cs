using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GuessJokerHeroSkillItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		int sex = WorldLevelModel.Instance.Sex;
		((UUIItem)GetTexture(1)).SetUIActive(sex == 0);
		((UUIItem)GetTexture(2)).SetUIActive(sex == 1);
		Nullable jokerSkill = GuessJokerConfig.Instance.GetJokerSkill(100001);
		if (jokerSkill.HasValue)
		{
			UUIText? text = GetText(4);
			JokerSkill value = jokerSkill.Value;
			text.ShowTextNew(value.SkillName);
			UUIText? text2 = GetText(6);
			value = jokerSkill.Value;
			text2.ShowTextNew(value.SkillName);
			UUIText? text3 = GetText(7);
			value = jokerSkill.Value;
			text3.ShowTextNew(value.SkillDesc);
			RefreshDetail(isShowDetail: false);
		}
	}

	public void CloseDetail()
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
		RefreshDetail(isShowDetail: false);
	}

	private void RefreshDetail(bool isShowDetail)
	{
		GetItem(5).SetUIActive(isShowDetail);
		GetItem(3).SetUIActive(!isShowDetail);
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			RefreshDetail(isShowDetail: true);
		}
		else
		{
			RefreshDetail(isShowDetail: false);
		}
	}
}
