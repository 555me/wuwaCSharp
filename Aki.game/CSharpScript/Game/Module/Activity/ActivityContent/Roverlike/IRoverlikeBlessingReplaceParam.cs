using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public interface IRoverlikeBlessingReplaceParam
{
	int CurBlessId { get; set; }

	int NewBlessId { get; set; }

	ERoverlikeBlessingReplaceType Type { get; set; }

	Action? OnConfirm { get; set; }
}
