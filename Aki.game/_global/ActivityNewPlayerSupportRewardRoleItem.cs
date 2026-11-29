using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ActivityNewPlayerSupportRewardRoleItem : GridProxyAbstract<int>
{
	private static class EComponentType
	{
		public const int RoleTex = 0;

		public const int IconSprite = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISprite))
		};
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = TrialRoleConfig.Instance?.GetTrialRoleConfig(data);
		TrialRoleInfo value = val.Value;
		int parentId = value.ParentId;
		UUITexture texture = GetTexture(0);
		RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(parentId).Value;
		string card = value2.Card;
		SetRoleIcon(card, texture, parentId);
		value = val.Value;
		string trialRoleLabelIconByType = RoleUtils.GetTrialRoleLabelIconByType((ETrialRoleType)value.Type);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(trialRoleLabelIconByType);
		SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
	}
}
