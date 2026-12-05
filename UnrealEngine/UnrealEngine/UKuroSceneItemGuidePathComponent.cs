using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComponent.KuroSceneItemGuidePathComponent")]
[UnrealStructLayout(288, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 288)]
public class UKuroSceneItemGuidePathComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 68)]
	protected ref struct __StartTick_FunctionParams
	{
		[FieldOffset(0)]
		public FLinearColor Normal;

		[FieldOffset(16)]
		public FLinearColor ChangeCoefficient;

		[FieldOffset(32)]
		public FLinearColor Finish;

		[FieldOffset(48)]
		public FName ParameterName;

		[FieldOffset(60)]
		public float TotalCountDown;

		[FieldOffset(64)]
		public float CurCountDown;
	}

	public new const string __ObjectPath = "/Script/KuroComponent.KuroSceneItemGuidePathComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_HasFinishTag;

	internal static int __PropertyOffset_HasActiveTag;

	internal static int __PropertyOffset_NiagaraComponent;

	private static nint __StartTick_NativeFunctionPtr;

	public unsafe bool HasFinishTag
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HasFinishTag);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HasFinishTag) = value;
		}
	}

	public unsafe bool HasActiveTag
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HasActiveTag);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HasActiveTag) = value;
		}
	}

	public unsafe UNiagaraComponent? NiagaraComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(NativePtr + __PropertyOffset_NiagaraComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NiagaraComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSceneItemGuidePathComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSceneItemGuidePathComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void StartTick(FLinearColor Normal, FLinearColor ChangeCoefficient, FLinearColor Finish, FName ParameterName, float TotalCountDown, float CurCountDown)
	{
		__StartTick_FunctionParams* ptr = (__StartTick_FunctionParams*)(((long)stackalloc byte[83] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartTick_NativeFunctionPtr, ptr);
		ptr->Normal = Normal;
		ptr->ChangeCoefficient = ChangeCoefficient;
		ptr->Finish = Finish;
		ptr->ParameterName = ParameterName;
		ptr->TotalCountDown = TotalCountDown;
		ptr->CurCountDown = CurCountDown;
		UnrealReflectionUtils.CallUFunction(NativePtr, __StartTick_NativeFunctionPtr, ptr);
	}

	static UKuroSceneItemGuidePathComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroComponent.KuroSceneItemGuidePathComponent");
	}

	protected UKuroSceneItemGuidePathComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
