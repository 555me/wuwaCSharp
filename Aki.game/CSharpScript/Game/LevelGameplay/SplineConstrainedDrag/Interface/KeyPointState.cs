using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;

public class KeyPointState : IKeyPointState
{
	public required IDragActorPlayKeyPointConfig Config { get; set; }

	public required Vector Position { get; set; }

	public bool IsInside { get; set; }
}
