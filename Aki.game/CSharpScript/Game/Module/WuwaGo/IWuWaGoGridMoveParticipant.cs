using System;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.WuwaGo;

public interface IWuWaGoGridMoveParticipant
{
	string ParticipantKey { get; }

	int? MovedRoleId { get; }

	Func<IWuWaGoGridRelocationContext, IWuWaGoWorldMoveTarget?>? CreateWorldMoveTarget { get; set; }

	Action<IWuWaGoGridRelocationContext>? BeforeGridMove { get; set; }

	Action<IWuWaGoGridRelocationContext>? CommitGridMove { get; set; }

	Func<IWuWaGoGridRelocationContext, UniTask>? AfterGridMove { get; set; }
}
