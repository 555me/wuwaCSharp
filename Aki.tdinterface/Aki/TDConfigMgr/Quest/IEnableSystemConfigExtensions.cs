using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public static class IEnableSystemConfigExtensions
{
	public static IReadOnlyList<object> GetSystemVars(this IEnableSystemConfig p)
	{
		if (!(p is IMotorRacingSystemConfig motorRacingSystemConfig))
		{
			if (p is INightmareSettlementSystemConfig nightmareSettlementSystemConfig)
			{
				return nightmareSettlementSystemConfig.SystemVars;
			}
			throw new NotImplementedException("获取类型:" + p.GetType().Name + "的SystemVars的字段失败");
		}
		return motorRacingSystemConfig.SystemVars;
	}

	public static IReadOnlyList<object> GetVars(this IEnableSystemConfig p)
	{
		if (!(p is IFlagChallengeSystemConfig flagChallengeSystemConfig))
		{
			if (!(p is IFlipperSystemConfig flipperSystemConfig))
			{
				if (!(p is IGradingSystemConfig gradingSystemConfig))
				{
					if (!(p is IKurotatoSystemConfig kurotatoSystemConfig))
					{
						if (!(p is IMotorFightSystemConfig motorFightSystemConfig))
						{
							if (!(p is IRogueTowerTrialSystemConfig rogueTowerTrialSystemConfig))
							{
								if (!(p is IRoleTowerSystemConfig roleTowerSystemConfig))
								{
									if (!(p is ISurvivorsRougeSystemConfig survivorsRougeSystemConfig))
									{
										if (p is ITrapDefenseSystemConfig trapDefenseSystemConfig)
										{
											return trapDefenseSystemConfig.Vars;
										}
										throw new NotImplementedException("获取类型:" + p.GetType().Name + "的Vars的字段失败");
									}
									return survivorsRougeSystemConfig.Vars;
								}
								return roleTowerSystemConfig.Vars;
							}
							return rogueTowerTrialSystemConfig.Vars;
						}
						return motorFightSystemConfig.Vars;
					}
					return kurotatoSystemConfig.Vars;
				}
				return gradingSystemConfig.Vars;
			}
			return flipperSystemConfig.Vars;
		}
		return flagChallengeSystemConfig.Vars;
	}
}
