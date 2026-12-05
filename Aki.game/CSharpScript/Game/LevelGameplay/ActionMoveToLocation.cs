using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay;

public class ActionMoveToLocation : ActionParams
{
	public Vector? ToLocation;

	public int MoveState;

	public bool IsNavigation;

	public bool IsFly;

	public bool DebugMode;

	public float MoveSpeed;
}
