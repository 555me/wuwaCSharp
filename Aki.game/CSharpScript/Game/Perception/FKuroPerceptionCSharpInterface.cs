using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Perception;

public class FKuroPerceptionCSharpInterface
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern uint AddStaticPerceptionRange(in FVectorDouble Center, float Range, uint Group, nint GCHandlePtr, bool bEnterCondition, bool bOnEnter, bool bOnLeave);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern uint AddDynamicPerceptionRange(uint Token, float Range, uint Group, nint GCHandlePtr, bool bGetLocationProxy, bool bEnterCondition, bool bOnEnter, bool bOnLeave);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern uint RegisterPlayerPerceptionEvent(float EnterDistance, float LeaveDistance, uint Token, in FVectorDouble LocationOffset, nint GCHandlePtr, bool bOnEnter, bool bOnLeave, bool bEnterCondition, bool bOnDestroy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetEntitiesInPlayerPerceptionRange(float Range, uint Group, ref nint[] OutEntities);
}
