using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeGeneralObtainParam : IRoverlikeGeneralObtainParam
{
	public List<RoverlikeGainEntry> Entries { get; set; } = new List<RoverlikeGainEntry>();

	public bool IsLose { get; set; }
}
