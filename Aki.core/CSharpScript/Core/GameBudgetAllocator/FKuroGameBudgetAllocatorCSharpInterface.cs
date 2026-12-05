using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Core.GameBudgetAllocator;

public class FKuroGameBudgetAllocatorCSharpInterface
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern uint RegisterFunction(nint GCHandlePtr, in FName GroupTag, ESignificanceGroup SignificanceGroup, nint ActorPtr, bool OverrideLateUpdate, bool OverrideEnableChange, bool OverrideWasRecentlyRenderedChange, bool OverrideLocationProxy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetAllPlayerEntities(ref nint[] OutEntities);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetEntitiesInRangeWithLocation(in FVectorDouble Location, float Distance, in FName GroupName, ref nint[] OutEntities);
}
