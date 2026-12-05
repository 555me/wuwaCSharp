using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.SkillButtonUi.Custom;

public class SkillButtonCustomHandleOverrideAttributeColorByTag : SkillButtonCustomHandleBase
{
	public override void Refresh()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (SkillButtonData == null || TagIds.Count == 0 || TagIds.Count != Params.Count)
		{
			return;
		}
		BaseTagComponent gameplayTagComponent = SkillButtonData.GameplayTagComponent;
		Nullable customOverrideFrameSpriteColor = SkillButtonData.GetCustomOverrideFrameSpriteColor();
		Nullable customOverrideMaxAttributeColor = SkillButtonData.GetCustomOverrideMaxAttributeColor();
		for (int i = 0; i < TagIds.Count; i++)
		{
			if (gameplayTagComponent != null && gameplayTagComponent.HasTag(TagIds[i]))
			{
				FColor value = FColor.FromHex(Params[i]);
				FLinearColor value2 = new FLinearColor(ref value);
				if (!customOverrideFrameSpriteColor.HasValue || !customOverrideMaxAttributeColor.HasValue || !value.Equals(customOverrideFrameSpriteColor.Value) || !value2.Equals(customOverrideMaxAttributeColor.Value))
				{
					SkillButtonData.SetCustomOverrideFrameSpriteColor(value);
					SkillButtonData.SetCustomOverrideMaxAttributeColor(value2);
					CustomHdModifyMark = true;
					CustomHdMarkFrom = 8;
				}
				return;
			}
		}
		if (customOverrideFrameSpriteColor.HasValue || customOverrideMaxAttributeColor.HasValue)
		{
			SkillButtonData.SetCustomOverrideFrameSpriteColor(null);
			SkillButtonData.SetCustomOverrideMaxAttributeColor(null);
			CustomHdModifyMark = true;
			CustomHdMarkFrom = 8;
		}
	}

	public override void RefreshByTagChanged()
	{
		Refresh();
	}
}
