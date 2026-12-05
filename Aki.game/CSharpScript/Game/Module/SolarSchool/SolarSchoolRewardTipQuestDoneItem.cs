using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolRewardTipQuestDoneItem : SolarSchoolRewardTipIconTextItemBase
{
	public override void InitData()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((Data == null) ? ((Nullable)null) : SolarSchoolConfig.Instance.GetQuest(Data.TargetId));
		if (val.HasValue)
		{
			SetTextureByPath(UiResourceConfig.Instance.GetResourcePath("T_SolarSchoolIconDone"), GetTexture(3));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			SolarSchoolQuest value = val.Value;
			instance.SetLocalTextNew(text, value.Name);
			UUIText text2 = GetText(2);
			LguiUtil.Instance.SetLocalTextNew(text2, "SolarSchool_QuestPanel_Left");
			if (text2 != null)
			{
				Nullable val2 = ((UUIItem)text2).changeColor;
				((UUIItem)text2).SetChangeColor(true, ref val2);
			}
		}
	}
}
