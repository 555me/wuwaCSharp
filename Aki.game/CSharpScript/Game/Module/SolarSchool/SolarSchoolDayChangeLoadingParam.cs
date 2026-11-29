using System;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolDayChangeLoadingParam
{
	public string SequenceName = string.Empty;

	public int StartDayIndex;

	public int TargetDayIndex;

	public Action? DateChangeCallback;

	public Action? CoverReadyCallback;
}
