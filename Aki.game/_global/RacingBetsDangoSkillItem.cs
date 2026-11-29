using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RacingBetsDangoSkillItem : GridProxyAbstract<RacingBetsDungeonDangoInfo>
{
	private class EComponent
	{
		public const int DangoIcon = 0;

		public const int SkillName = 1;

		public const int SkillDesc = 2;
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

	public override void Refresh(RacingBetsDungeonDangoInfo data, bool isSelected, int gridIndex)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		DangoData dangoData = DangoManager.Instance.GetDangoData(data.DangoId);
		SetTextureShowUntilLoaded(dangoData.Icon, GetTexture(0));
		Nullable skillConfig = dangoData.GetSkillConfig();
		if (skillConfig.HasValue)
		{
			UUIText? text = GetText(1);
			DangoSkill value;
			if (text != null)
			{
				value = skillConfig.Value;
				text.ShowTextNew(value.Name);
			}
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				value = skillConfig.Value;
				text2.ShowTextNew(value.Desc);
			}
		}
	}
}
