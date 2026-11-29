using System;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolBehaviorExecuteParam
{
	public int BehaviorId;

	public int Level;

	public bool Success;

	public Action? OnSettle;

	public Action? OnFinish;
}
