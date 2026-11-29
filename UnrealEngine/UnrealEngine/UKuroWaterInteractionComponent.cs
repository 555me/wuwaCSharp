using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroWaterInteractionComponent")]
[UnrealStructLayout(2112, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2112)]
public class UKuroWaterInteractionComponent : UStaticMeshComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __HandleWaterDetectedTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;

		[FieldOffset(4)]
		public float WaterSurface;

		[FieldOffset(8)]
		public FVectorDouble Location;
	}

	public new const string __ObjectPath = "/Script/KuroGameplay.KuroWaterInteractionComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Invoker;

	public unsafe AActor? Invoker
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_Invoker));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Invoker), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroWaterInteractionComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroWaterInteractionComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void HandleWaterDetectedTick(float DeltaTime, float WaterSurface, in FVectorDouble Location)
	{
		__HandleWaterDetectedTick_Internal(NativePtr, DeltaTime, WaterSurface, in Location);
	}

	public virtual void HandleWaterDetectedStart()
	{
		__HandleWaterDetectedStart_Internal(NativePtr);
	}

	public virtual void HandleWaterDetectedEnd()
	{
		__HandleWaterDetectedEnd_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleWaterDetectedTick_Internal(nint @this, float DeltaTime, float WaterSurface, in FVectorDouble Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleWaterDetectedStart_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleWaterDetectedEnd_Internal(nint @this);

	static UKuroWaterInteractionComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroWaterInteractionComponent");
	}

	protected UKuroWaterInteractionComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
