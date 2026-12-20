using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic.Skills;

public static class SkillFactory
{
	public static ISkill? Create(in MatchThreeSkill cfg)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		MatchThreeSkill val = cfg;
		switch ((ESkillType)val.Type)
		{
		case ESkillType.AllureSmall:
			return new AllureSmallSkill(cfg);
		case ESkillType.AllureBig:
			return new AllureBigSkill(cfg);
		case ESkillType.ChainSmall:
		case ESkillType.ChainBig:
			return new ChainSkill(cfg);
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			val = cfg;
			reference = ("Type", val.Type);
			ref(string, object) reference2 = ref buffer[1];
			val = cfg;
			reference2 = ("Id", val.Id);
			instance.Error((ELogModule)349, (ELogAuthor)88, "未知技能类型", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		}
	}
}
