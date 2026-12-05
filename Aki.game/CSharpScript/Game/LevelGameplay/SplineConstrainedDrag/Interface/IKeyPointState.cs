using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;

public interface IKeyPointState
{
	IDragActorPlayKeyPointConfig Config { get; set; }

	Vector Position { get; set; }

	bool IsInside { get; set; }
}
