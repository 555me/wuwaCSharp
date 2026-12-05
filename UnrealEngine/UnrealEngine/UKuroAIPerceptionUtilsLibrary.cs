using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroAIPerceptionUtilsLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAIPerceptionUtilsLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroAIPerceptionUtilsLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAIPerceptionUtilsLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAIPerceptionUtilsLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void StartAsyncAiPerception(in FAIAsyncPerceptionCallback? Callback, int DataId, double NowTime, UTraceLineElement? LineElement)
	{
		__StartAsyncAiPerception_Internal(Callback?.NativePtr ?? 0, DataId, NowTime, LineElement?.NativePtr ?? IntPtr.Zero);
	}

	public static void Initialize(in TArray<FName>? EntityTypeQueryNames, int EEntityTypeQueryCharacter, int EEntityTypeQuerySceneItem, int EEntityTypeQueryMaxIndex, int ECharMoveStateOther, int ECharMoveStateStand, int ECharMoveStateWalk, int ECharMoveStateWalkStop, int ECharMoveStateGlide, int ECharPositionStateGround, int ESenseTargetTypeCharacter)
	{
		__Initialize_Internal((EntityTypeQueryNames ?? new TArray<FName>()).NativePtr, EEntityTypeQueryCharacter, EEntityTypeQuerySceneItem, EEntityTypeQueryMaxIndex, ECharMoveStateOther, ECharMoveStateStand, ECharMoveStateWalk, ECharMoveStateWalkStop, ECharMoveStateGlide, ECharPositionStateGround, ESenseTargetTypeCharacter);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Clear();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartAsyncAiPerception_Internal(nint Callback, int DataId, double NowTime, nint LineElement);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Initialize_Internal(nint EntityTypeQueryNames, int EEntityTypeQueryCharacter, int EEntityTypeQuerySceneItem, int EEntityTypeQueryMaxIndex, int ECharMoveStateOther, int ECharMoveStateStand, int ECharMoveStateWalk, int ECharMoveStateWalkStop, int ECharMoveStateGlide, int ECharPositionStateGround, int ESenseTargetTypeCharacter);

	static UKuroAIPerceptionUtilsLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroAIPerceptionUtilsLibrary");
	}

	protected UKuroAIPerceptionUtilsLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
