using System;
using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public static class FKuroAIPerceptionUtils
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void StartAsyncAiPerception_Internal(nint callback, int dataId, double nowTime, nint lineElement);

	public static void StartAsyncAiPerception(in FAIAsyncPerceptionCallback? callback, int dataId, double nowTime, UTraceLineElement? lineElement)
	{
		if (callback == null || !((UnrealObject)callback).IsValid())
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)64, "[FKuroAIPerceptionUtils.StartAsyncAiPerception] callback", default(ReadOnlySpan<(string, object)>));
		}
		else if (lineElement == null || !((UnrealObject)lineElement).IsValid())
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)64, "[FKuroAIPerceptionUtils.StartAsyncAiPerception] lineElement", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			StartAsyncAiPerception_Internal(((UnrealObject)callback).NativePtr, dataId, nowTime, ((UnrealObject)lineElement).NativePtr);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Initialize_Internal(nint entityTypeQueryNames, int eEntityTypeQueryCharacter, int eEntityTypeQuerySceneItem, int eEntityTypeQueryMaxIndex, int eCharMoveStateOther, int eCharMoveStateStand, int eCharMoveStateWalk, int eCharMoveStateWalkStop, int eCharMoveStateGlide, int eCharPositionStateGround, int eSenseTargetTypeCharacter);

	public static void Initialize(in TArray<FName>? entityTypeQueryNames, int eEntityTypeQueryCharacter, int eEntityTypeQuerySceneItem, int eEntityTypeQueryMaxIndex, int eCharMoveStateOther, int eCharMoveStateStand, int eCharMoveStateWalk, int eCharMoveStateWalkStop, int eCharMoveStateGlide, int eCharPositionStateGround, int eSenseTargetTypeCharacter)
	{
		if (entityTypeQueryNames == null || !((UnrealObject)entityTypeQueryNames).IsValid())
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)64, "[FKuroAIPerceptionUtils.Initialize] EntityTypeQueryNames无效", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Initialize_Internal(((UnrealObject)entityTypeQueryNames).NativePtr, eEntityTypeQueryCharacter, eEntityTypeQuerySceneItem, eEntityTypeQueryMaxIndex, eCharMoveStateOther, eCharMoveStateStand, eCharMoveStateWalk, eCharMoveStateWalkStop, eCharMoveStateGlide, eCharPositionStateGround, eSenseTargetTypeCharacter);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Clear_Internal();

	public static void Clear()
	{
		Clear_Internal();
	}
}
