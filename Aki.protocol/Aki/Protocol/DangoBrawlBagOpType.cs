using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DangoBrawlBagOpType
{
	[OriginalName("NormalChange")]
	NormalChange,
	[OriginalName("ToBench")]
	ToBench,
	[OriginalName("BenchToNormal")]
	BenchToNormal
}
