using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PhBaCostType
{
	[OriginalName("PhBaCostDefault")]
	PhBaCostDefault = 0,
	[OriginalName("PhBaCost1")]
	PhBaCost1 = 1,
	[OriginalName("PhBaCost3")]
	PhBaCost3 = 3,
	[OriginalName("PhBaCost4")]
	PhBaCost4 = 4
}
