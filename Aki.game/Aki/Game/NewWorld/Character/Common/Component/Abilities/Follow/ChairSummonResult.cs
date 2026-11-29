using System.Collections.Generic;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class ChairSummonResult : IChairSummonResult
{
	public bool Success { get; set; }

	public string FailReason { get; set; } = "";

	public required Vector FinalLocation { get; set; }

	public float Yaw { get; set; }

	public List<(Vector, Vector)> DownRayLines { get; set; } = new List<(Vector, Vector)>();
}
