using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolRewardTipPropItem : SolarSchoolRewardTipIconTextItemBase
{
	public override void InitData()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((Data == null) ? ((Nullable)null) : SolarSchoolConfig.Instance.GetItem(Data.TargetId));
		if (val.HasValue)
		{
			SolarSchoolItem value = val.Value;
			SetTextureByPath(value.Icon, GetTexture(3));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			value = val.Value;
			instance.SetLocalTextNew(text, value.Name);
			UUIText text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(SolarSchoolRewardTipItemBase.FormatDelta(Data.Delta), true);
			}
			if (text2 != null)
			{
				Nullable val2 = ((UUIItem)text2).changeColor;
				((UUIItem)text2).SetChangeColor(true, ref val2);
			}
		}
	}
}
