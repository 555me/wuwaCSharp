using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class WeaponItemComponent : GridProxyAbstract<int>
{
	private int CachedSurvivorWeaponId = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickButton)) };
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		CachedSurvivorWeaponId = data;
		SurvivorsWeapon value = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(data).Value;
		SurvivorsWeaponEvolve value2 = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponDefaultEvolve(data).Value;
		SurvivorsQuality value3 = SurvivorsRogueConfig.Instance.GetQualityConfig(value2.Quality).Value;
		SetTextureByPath(value.Icon, GetTexture(2));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Name);
		((UUIItem)GetSprite(3)).SetColor(FColor.FromHex(value3.WeaponColor));
	}

	private void OnClickButton()
	{
		SurvivorsRogueWeaponCard param = SurvivorsRogueCardDataFactory.CreateGeneralWeapon(CachedSurvivorWeaponId);
		UiManager.Instance.OpenView(EUiViewName.SurvivorsCardTips, param);
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}
}
