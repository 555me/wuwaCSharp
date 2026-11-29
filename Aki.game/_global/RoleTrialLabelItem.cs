using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTrialLabelItem : UiPanelBase
{
	private enum EComponentType
	{
		FrameImg,
		IconImg,
		TrialTxt
	}

	private readonly Dictionary<int, string> trialRoleHexColor = new Dictionary<int, string>
	{
		{ 1, "ffffff" },
		{ 2, "fffca0" },
		{ 3, "bcf3ff" }
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText))
		};
	}

	public void Refresh(int roleId)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (!RoleUtils.IsTrialRole(roleId))
		{
			return;
		}
		ETrialRoleType trialRoleType = RoleUtils.GetTrialRoleType(roleId);
		if (trialRoleType != ETrialRoleType.None)
		{
			FColor color = FColor.FromHex(trialRoleHexColor.TryGetValue((int)trialRoleType, out string value) ? value : trialRoleHexColor[1]);
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(color);
			}
			UUIText? text = GetText(2);
			if (text != null)
			{
				((UUIItem)text).SetColor(color);
			}
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(RoleUtils.GetTrialRoleLabelIconByType(trialRoleType));
			SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
		}
	}
}
