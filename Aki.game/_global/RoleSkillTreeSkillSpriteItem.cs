using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleSkillTreeSkillSpriteItem : UiPanelBase
{
	private enum EComponents
	{
		IconSprite
	}

	public RoleSkillTreeSkillSpriteItem(AActor actor)
	{
		CreateThenShowByActor(actor);
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void Update(int skillId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillConfigById = RoleSkillConfig.Instance.GetSkillConfigById(skillId);
		Skill value = skillConfigById.Value;
		SetSpriteByPath(value.Icon, GetSprite(0), setSize: false);
	}
}
