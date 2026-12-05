using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PhantomBattleCardDurableDealType
{
	[OriginalName("BackHeap")]
	BackHeap,
	[OriginalName("Destroy")]
	Destroy
}
