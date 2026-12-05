using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GuessJokerSkillActivateItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int MaskButton = 0;

		public const int RoleTexture = 1;

		public const int SkillIconTexture = 2;

		public const int DescText = 3;

		public const int ValueText = 4;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
	}

	public void Refresh(int skillId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable jokerSkill = GuessJokerConfig.Instance.GetJokerSkill(skillId);
		if (jokerSkill.HasValue)
		{
			JokerSkill value = jokerSkill.Value;
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.ShowTextNew(value.SkillName);
			}
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				text2.ShowTextNew(value.ShortSkillDesc);
			}
			SetTextureByPath(value.SkillIconPath, GetTexture(2));
			if (value.SkillPlayTextureLength == 1)
			{
				SetTextureByPath(value.SkillPlayTexture(0), GetTexture(1));
				return;
			}
			string path = ((WorldLevelModel.Instance.Sex == 1) ? value.SkillPlayTexture(0) : value.SkillPlayTexture(1));
			SetTextureByPath(path, GetTexture(1));
		}
	}
}
