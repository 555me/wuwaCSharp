using System;

namespace Aki.Game.NewWorld.Character.Role.Mecha.Stunt;

public sealed class MechStuntSkillDriver
{
	public int? ResolveSkillId(EMechStuntType stuntType)
	{
		int? result = stuntType switch
		{
			EMechStuntType.Dive => (int?)71014301, 
			EMechStuntType.ClimbFly => 71014201, 
			EMechStuntType.LevelFly => 71014001, 
			EMechStuntType.HighSpeed => 71014101, 
			EMechStuntType.Water => 71014401, 
			EMechStuntType.Burrow => 71014502, 
			_ => null, 
		};
		if (!result.HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "机甲特技技能ID解析失败,未支持的特技类型", new ReadOnlySpan<(string, object)>(("StuntType", (object)stuntType)));
		}
		return result;
	}
}
