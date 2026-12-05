using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class RoleItemComponent : UiPanelBase
{
	private int CachedSurvivorRoleId = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickRoleIcon)) };
	}

	private void OnClickRoleIcon()
	{
		SurvivorsRogueCharacterCard param = SurvivorsRogueCardDataFactory.CreateGeneralCharacter(CachedSurvivorRoleId);
		UiManager.Instance.OpenView(EUiViewName.SurvivorsCardTips, param);
	}

	protected override void OnStart()
	{
	}

	public void Refresh(int survivorRoleId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		CachedSurvivorRoleId = survivorRoleId;
		SurvivorsRole value = SurvivorsRogueConfig.Instance.GetSurvivorsRole(survivorRoleId).Value;
		int trialRoleId = value.TrialRoleId;
		RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(trialRoleId).Value;
		string roleHeadIconCircle = value2.RoleHeadIconCircle;
		SetTextureShowUntilLoaded(roleHeadIconCircle, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(4), value2.Name);
	}
}
