using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeBlessingReplaceParam : IRoverlikeBlessingReplaceParam
{
	public int CurBlessId { get; set; }

	public int NewBlessId { get; set; }

	public ERoverlikeBlessingReplaceType Type { get; set; }

	public Action? OnConfirm { get; set; }
}
