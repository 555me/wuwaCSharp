using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RoverRogueInstState
{
	[OriginalName("RoverRogueInstNotStart")]
	RoverRogueInstNotStart,
	[OriginalName("RoverRogueInstRunning")]
	RoverRogueInstRunning,
	[OriginalName("RoverRogueInstFinished")]
	RoverRogueInstFinished,
	[OriginalName("RoverRogueInstQuit")]
	RoverRogueInstQuit,
	[OriginalName("RoverRogueInstDead")]
	RoverRogueInstDead
}
