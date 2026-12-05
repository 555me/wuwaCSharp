using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public interface IRoverlikeGeneralObtainParam
{
	List<RoverlikeGainEntry> Entries { get; set; }

	bool IsLose { get; set; }
}
