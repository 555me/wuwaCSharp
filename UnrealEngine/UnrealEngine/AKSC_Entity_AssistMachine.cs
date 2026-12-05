#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Entity_AssistMachine")]
[UnrealStructLayout(1384, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1384)]
public class AKSC_Entity_AssistMachine : AKSC_Entity, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Entity_AssistMachine";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnSkillReady__DelegateSignature_NativeFunctionPtr;

	public static nint __OnSkillCD__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_ListenCDSkillIndex;

	internal static int __PropertyOffset_OnSkillCD;

	private FOnSkillCD? _OnSkillCD;

	internal static int __PropertyOffset_ListenSkillReadyIndex;

	internal static int __PropertyOffset_OnSkillReady;

	private FOnSkillReady? _OnSkillReady;

	public unsafe int ListenCDSkillIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ListenCDSkillIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ListenCDSkillIndex) = value;
		}
	}

	public FOnSkillCD OnSkillCD
	{
		get
		{
			FastCheckIsValid();
			return _OnSkillCD ?? (_OnSkillCD = new FOnSkillCD(NativePtr + __PropertyOffset_OnSkillCD, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSkillCD, value?.NativePtr ?? 0);
		}
	}

	public unsafe int ListenSkillReadyIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ListenSkillReadyIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ListenSkillReadyIndex) = value;
		}
	}

	public FOnSkillReady OnSkillReady
	{
		get
		{
			FastCheckIsValid();
			return _OnSkillReady ?? (_OnSkillReady = new FOnSkillReady(NativePtr + __PropertyOffset_OnSkillReady, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSkillReady, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKSC_Entity_AssistMachine()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKSC_Entity_AssistMachine(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void SetSkillAutoCast(in int SkillIndex, EKSC_SkillAutoCast AutoCast)
	{
		fixed (int* ptr = &SkillIndex)
		{
			void* ptr2 = ptr;
			__SetSkillAutoCast_Internal(NativePtr, in SkillIndex, AutoCast);
		}
	}

	public unsafe void D_Fire(in FTransformDouble D_FireTrans, int SkillIndex)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = D_FireTrans;
		__D_Fire_Internal(NativePtr, in reference, SkillIndex);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSkillAutoCast_Internal(nint @this, in int SkillIndex, EKSC_SkillAutoCast AutoCast);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_Fire_Internal(nint @this, in FTransformDouble D_FireTrans, int SkillIndex);

	static AKSC_Entity_AssistMachine()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Entity_AssistMachine");
	}

	protected AKSC_Entity_AssistMachine(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
