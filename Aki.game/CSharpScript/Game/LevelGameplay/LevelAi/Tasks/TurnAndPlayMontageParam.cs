using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

internal class TurnAndPlayMontageParam : ActionParams
{
	public int EntityId { get; set; }

	public IVector Pos { get; set; }

	public int MontageId { get; set; }

	public bool? IsAbpMontage { get; set; }

	public float LoopDuration { get; set; }

	public int RepeatTimes { get; set; }
}
