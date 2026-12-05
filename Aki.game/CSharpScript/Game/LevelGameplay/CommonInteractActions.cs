using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay;

public class CommonInteractActions : IInteractActions
{
	public CommonInteractActions()
	{
		((IInteractType)this).Type = (EInteractOption)1;
	}
}
