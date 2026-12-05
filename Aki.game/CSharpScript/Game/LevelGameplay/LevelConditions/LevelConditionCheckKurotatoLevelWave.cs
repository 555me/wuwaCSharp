using Aki.Config;
using CSharpScript.Game.Module.Kurotato;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckKurotatoLevelWave : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("LevelId");
		string limitParams2 = inConditionInfo.GetLimitParams("Wave");
		if (limitParams == null || limitParams2 == null)
		{
			return false;
		}
		KurotatoModel instance = KurotatoModel.Instance;
		if (instance.GetCurLevelId() == int.Parse(limitParams))
		{
			return instance.CurWaveNum == int.Parse(limitParams2);
		}
		return false;
	}
}
