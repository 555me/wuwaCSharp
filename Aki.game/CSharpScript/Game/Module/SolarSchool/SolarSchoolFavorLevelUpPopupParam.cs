using System;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolFavorLevelUpPopupParam
{
	public int RoleId;

	public int PreviousLevel;

	public int FinalLevel;

	public Action? CloseCallback;
}
