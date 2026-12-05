using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCrowdAi.KuroCrowdAiBoidInstanceSequenceProxy")]
[UnrealStructLayout(1064, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1064)]
public class AKuroCrowdAiBoidInstanceSequenceProxy : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroCrowdAi.KuroCrowdAiBoidInstanceSequenceProxy";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RootSceneComponent;

	public unsafe USceneComponent? RootSceneComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_RootSceneComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RootSceneComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroCrowdAiBoidInstanceSequenceProxy()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroCrowdAiBoidInstanceSequenceProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void StopAnimation(int AnimationIndex, bool bImmediately)
	{
		__StopAnimation_Internal(NativePtr, AnimationIndex, bImmediately);
	}

	public void PlayAnimation(int AnimationIndex, float PlayRate, float StartPos, bool bIsLoop)
	{
		__PlayAnimation_Internal(NativePtr, AnimationIndex, PlayRate, StartPos, bIsLoop);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAnimation_Internal(nint @this, int AnimationIndex, bool bImmediately);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayAnimation_Internal(nint @this, int AnimationIndex, float PlayRate, float StartPos, bool bIsLoop);

	static AKuroCrowdAiBoidInstanceSequenceProxy()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCrowdAi.KuroCrowdAiBoidInstanceSequenceProxy");
	}

	protected AKuroCrowdAiBoidInstanceSequenceProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
