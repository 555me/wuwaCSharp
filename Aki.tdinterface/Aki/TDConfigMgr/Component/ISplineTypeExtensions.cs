using System;
using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public static class ISplineTypeExtensions
{
	public static IReadOnlyList<IBaseSplinePointType> GetPoints(this ISplineType p)
	{
		if (!(p is IAirPassageSpline airPassageSpline))
		{
			if (!(p is IButterflySpline butterflySpline))
			{
				if (!(p is ICommonSpline commonSpline))
				{
					if (!(p is IContinuesVariableSpeedMovementSpline continuesVariableSpeedMovementSpline))
					{
						if (!(p is IDynamicCameraSpline dynamicCameraSpline))
						{
							if (!(p is IEffectSpline effectSpline))
							{
								if (!(p is ILevelAISpline levelAISpline))
								{
									if (!(p is IMotorSlideSpline motorSlideSpline))
									{
										if (!(p is IParkourSpline parkourSpline))
										{
											if (!(p is IPatrolSpline patrolSpline))
											{
												if (!(p is IRangeSpline rangeSpline))
												{
													if (!(p is ISwordRiderRailSpline swordRiderRailSpline))
													{
														if (!(p is ITimePatrolSpline timePatrolSpline))
														{
															if (p is IWaySpline waySpline)
															{
																return waySpline.Points;
															}
															throw new NotImplementedException("获取类型:" + p.GetType().Name + "的Points的字段失败");
														}
														return timePatrolSpline.Points;
													}
													return swordRiderRailSpline.Points;
												}
												return rangeSpline.Points;
											}
											return patrolSpline.Points;
										}
										return parkourSpline.Points;
									}
									return motorSlideSpline.Points;
								}
								return levelAISpline.Points;
							}
							return effectSpline.Points;
						}
						return dynamicCameraSpline.Points;
					}
					return continuesVariableSpeedMovementSpline.Points;
				}
				return commonSpline.Points;
			}
			return butterflySpline.Points;
		}
		return airPassageSpline.Points;
	}
}
