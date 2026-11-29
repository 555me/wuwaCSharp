using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleCardItem : UiPanelBase
{
	private static class ERoleCard
	{
		public const int TexIcon = 0;

		public const int TxtName = 1;

		public const int TxtLv = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public void RefreshBySurvivorRoleId(int survivorRoleId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsRole value = SurvivorsRogueConfig.Instance.GetSurvivorsRole(survivorRoleId).Value;
		int trialRoleId = value.TrialRoleId;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(trialRoleId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		RoleInfo value2 = roleConfig.Value;
		instance.SetLocalTextNew(text, value2.Name ?? "");
		value2 = roleConfig.Value;
		SetTextureShowUntilLoaded(value2.FormationRoleCard, GetTexture(0));
	}

	public void SetLevel(int level)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "SurvivorsCombat_Lv", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
	}
}
