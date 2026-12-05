using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRoleSelectViewOpenParam
{
	public int DefaultRoleTypeId;

	public int InstId;

	public Action<int>? OnConfirm;
}
