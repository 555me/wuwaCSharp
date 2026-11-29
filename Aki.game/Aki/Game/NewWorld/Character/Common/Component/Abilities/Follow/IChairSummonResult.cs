using System.Collections.Generic;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public interface IChairSummonResult
{
	bool Success { get; set; }

	string FailReason { get; set; }

	Vector FinalLocation { get; set; }

	float Yaw { get; set; }

	List<(Vector, Vector)> DownRayLines { get; set; }
}
