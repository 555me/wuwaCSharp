using System;

namespace CSharpScript.Game.LevelGamePlay.GravityFlip;

public interface IGravityFlipViewOpenParam
{
	Action<int>? SelectCallback { get; set; }
}
