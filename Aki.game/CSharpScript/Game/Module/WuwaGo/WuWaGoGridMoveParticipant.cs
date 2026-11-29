using System;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.WuwaGo;

public class WuWaGoGridMoveParticipant : IWuWaGoGridMoveParticipant
{
	public required string ParticipantKey { get; init; }

	public int? MovedRoleId { get; init; }

	public Func<IWuWaGoGridRelocationContext, IWuWaGoWorldMoveTarget?>? CreateWorldMoveTarget { get; set; }

	public Action<IWuWaGoGridRelocationContext>? BeforeGridMove { get; set; }

	public Action<IWuWaGoGridRelocationContext>? CommitGridMove { get; set; }

	public Func<IWuWaGoGridRelocationContext, UniTask>? AfterGridMove { get; set; }
}
