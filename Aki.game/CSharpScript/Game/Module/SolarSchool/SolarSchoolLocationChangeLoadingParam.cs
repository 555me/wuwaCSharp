using System;
using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolLocationChangeLoadingParam
{
	public AvgLocationChange Config;

	public SolarSchoolVisualNovelTransition Transition;

	public Action CoveredCallback;
}
