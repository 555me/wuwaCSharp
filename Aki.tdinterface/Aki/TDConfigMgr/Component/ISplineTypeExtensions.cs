using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public static class ISplineTypeExtensions
{
	public static IReadOnlyList<IBaseSplinePointType> GetPoints(this ISplineType p)
	{
		if (!(p is ICommonSpline commonSpline))
		{
			if (!(p is IParkourSpline parkourSpline))
			{
				if (!(p is IButterflySpline butterflySpline))
				{
					if (!(p is IEffectSpline effectSpline))
					{
						if (!(p is IPatrolSpline patrolSpline))
						{
							if (!(p is ILevelAISpline levelAISpline))
							{
								if (!(p is IAirPassageSpline airPassageSpline))
								{
									if (!(p is IContinuesVariableSpeedMovementSpline continuesVariableSpeedMovementSpline))
									{
										if (!(p is ITimePatrolSpline timePatrolSpline))
										{
											if (!(p is IRangeSpline rangeSpline))
											{
												if (!(p is IWaySpline waySpline))
												{
													if (!(p is IMotorSlideSpline motorSlideSpline))
													{
														if (p is ISwordRiderRailSpline swordRiderRailSpline)
														{
															return swordRiderRailSpline.Points;
														}
														throw new NotImplementedException("获取类型:" + p.GetType().Name + "的Points的字段失败");
													}
													return motorSlideSpline.Points;
												}
												return waySpline.Points;
											}
											return rangeSpline.Points;
										}
										return timePatrolSpline.Points;
									}
									return continuesVariableSpeedMovementSpline.Points;
								}
								return airPassageSpline.Points;
							}
							return levelAISpline.Points;
						}
						return patrolSpline.Points;
					}
					return effectSpline.Points;
				}
				return butterflySpline.Points;
			}
			return parkourSpline.Points;
		}
		return commonSpline.Points;
	}
}
