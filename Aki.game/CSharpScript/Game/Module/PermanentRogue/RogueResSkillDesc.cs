using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResSkillDesc : UiPanelBase
{
	public Nullable Data;

	public int Index;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		Refresh();
	}

	public void Refresh()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (Data.HasValue)
		{
			RogueResTalentTree value = Data.Value;
			Nullable config = ConfigRogueResTalentTreeDescById.GetConfig(value.Describe, true);
			ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
			value = Data.Value;
			int skillLevelById = instance.GetSkillLevelById(value.Id);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(1);
			RogueResTalentTreeDesc value2 = config.Value;
			string talentDesc = value2.TalentDesc;
			value2 = config.Value;
			instance2.SetLocalTextNew(text, talentDesc, new _003C_003Ez__ReadOnlySingleElementList<object>(value2.Args(skillLevelById - 1)));
			if (Index % 2 == 1)
			{
				((UUIItem)GetSprite(2)).useChangeColor = true;
			}
		}
	}
}
