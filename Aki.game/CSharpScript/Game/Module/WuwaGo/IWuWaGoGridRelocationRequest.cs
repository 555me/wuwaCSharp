using System.Collections.Generic;
using CSharpScript.Game.Module.WuwaGo.Movement;

namespace CSharpScript.Game.Module.WuwaGo;

public interface IWuWaGoGridRelocationRequest : IWuWaGoGridRelocationContext
{
	WuWaGoGridController GridController { get; }

	string OldKey { get; }

	string TargetKey { get; }

	IReadOnlyList<IWuWaGoGridMoveParticipant> Participants { get; }
}
