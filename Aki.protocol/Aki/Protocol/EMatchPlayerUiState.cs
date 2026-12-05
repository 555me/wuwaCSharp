using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EMatchPlayerUiState
{
	[OriginalName("Wait")]
	Wait = 0,
	[OriginalName("Confirm")]
	Confirm = 2,
	[OriginalName("Matching")]
	Matching = 3,
	[OriginalName("Ready")]
	Ready = 4,
	[OriginalName("Selecting")]
	Selecting = 5,
	[OriginalName("Teleporting")]
	Teleporting = 6,
	[OriginalName("Max")]
	Max = 7
}
