using System;

namespace CSharpScript.Game.LevelGamePlay.GravityFlip;

public class GravityFlipViewOpenParam : IGravityFlipViewOpenParam
{
	public Action<int>? SelectCallback { get; set; }
}
