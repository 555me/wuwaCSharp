#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimSequenceBase")]
[UnrealStructLayout(440, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 440)]
public abstract class UAnimSequenceBase : UAnimationAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.AnimSequenceBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Notifies;

	private TArray<FAnimNotifyEvent>? _Notifies;

	internal static int __PropertyOffset_SequenceLength;

	internal static int __PropertyOffset_RateScale;

	internal static int __PropertyOffset_AnimOrigin;

	public TArray<FAnimNotifyEvent> Notifies
	{
		get
		{
			FastCheckIsValid();
			return _Notifies ?? (_Notifies = new TArray<FAnimNotifyEvent>(NativePtr + __PropertyOffset_Notifies, this));
		}
		set
		{
			Notifies.CopyAssign(value);
		}
	}

	public unsafe float SequenceLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SequenceLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SequenceLength) = value;
		}
	}

	public unsafe float RateScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RateScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RateScale) = value;
		}
	}

	public unsafe FName AnimOrigin
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_AnimOrigin);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_AnimOrigin) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public float GetPlayLength()
	{
		return __GetPlayLength_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetPlayLength_Internal(nint @this);

	static UAnimSequenceBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.AnimSequenceBase");
	}

	protected UAnimSequenceBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UAnimSequenceBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
