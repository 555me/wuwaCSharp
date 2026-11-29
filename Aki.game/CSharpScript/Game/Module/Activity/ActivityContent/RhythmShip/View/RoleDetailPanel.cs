using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

internal class RoleDetailPanel : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	public void RefreshPanel()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		if (RhythmShipModel.Instance.RhythmShipLevelRole <= 0)
		{
			GetItem(5).SetUIActive(true);
			GetItem(0).SetUIActive(false);
			return;
		}
		GetItem(5).SetUIActive(false);
		GetItem(0).SetUIActive(true);
		Nullable rhythmRoleById = RhythmShipConfig.Instance.GetRhythmRoleById(RhythmShipModel.Instance.RhythmShipLevelRole);
		if (rhythmRoleById.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			RhythmRole value = rhythmRoleById.Value;
			instance.SetLocalTextNew(text, value.RoleNameText);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(4);
			value = rhythmRoleById.Value;
			instance2.SetLocalTextNew(text2, value.RoleDesText);
			value = rhythmRoleById.Value;
			SetTextureByPath(value.RoleHeadTexture, GetTexture(1));
			value = rhythmRoleById.Value;
			if (!string.IsNullOrEmpty(value.SkillIcon))
			{
				GetItem(6).SetUIActive(true);
				value = rhythmRoleById.Value;
				SetTextureByPath(value.SkillIcon, GetTexture(2));
			}
			else
			{
				GetItem(6).SetUIActive(false);
			}
		}
	}
}
