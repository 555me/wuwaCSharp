using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolRewardTipFavorItem : SolarSchoolRewardTipIconTextItemBase
{
	public override void InitData()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((Data == null) ? ((Nullable)null) : SolarSchoolConfig.Instance.GetRole(Data.TargetId));
		if (val.HasValue)
		{
			SolarSchoolRole value = val.Value;
			SetTextureByPath(value.HeadIcon, GetTexture(3));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			value = val.Value;
			instance.SetLocalTextNew(text, value.Name);
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(SolarSchoolRewardTipItemBase.FormatDelta(Data.Delta), true);
			}
		}
	}
}
