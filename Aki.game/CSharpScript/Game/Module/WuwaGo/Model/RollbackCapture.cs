using System;

namespace CSharpScript.Game.Module.WuwaGo.Model;

public class RollbackCapture : IRollbackCapture
{
	public required Action RestoreAction;

	public void Restore()
	{
		RestoreAction();
	}
}
