using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

public static class EPerformanceOptimizationMap
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EPerformanceOptimizationType, Type> Map = new Dictionary<EPerformanceOptimizationType, Type>
	{
		[(EPerformanceOptimizationType)0] = typeof(PlanarMoveOptimizationStrategy),
		[(EPerformanceOptimizationType)1] = typeof(DamageOptimizationStrategy)
	};
}
