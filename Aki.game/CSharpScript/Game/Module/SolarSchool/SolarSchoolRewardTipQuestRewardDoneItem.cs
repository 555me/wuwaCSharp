using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolRewardTipQuestRewardDoneItem : SolarSchoolRewardTipIconTextItemBase
{
	public override void InitData()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (!(Data == null))
		{
			SetTextureByPath(UiResourceConfig.Instance.GetResourcePath("T_SolarSchoolIconDone"), GetTexture(3));
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "SolarSchool_QuestPanel_Left1");
			UUIText text = GetText(2);
			LguiUtil.Instance.SetLocalTextNew(text, "SolarSchool_QuestPanel_Left2", new _003C_003Ez__ReadOnlySingleElementList<object>(Data.Delta.ToString()));
			if (text != null)
			{
				Nullable val = ((UUIItem)text).changeColor;
				((UUIItem)text).SetChangeColor(true, ref val);
			}
		}
	}
}
