#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_BuffId")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public class UKSC_BuffId : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_BuffId";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BuffDa;

	private TMap<int, UKSC_DA_Buff>? _BuffDa;

	public TMap<int, UKSC_DA_Buff> BuffDa
	{
		get
		{
			FastCheckIsValid();
			return _BuffDa ?? (_BuffDa = new TMap<int, UKSC_DA_Buff>(NativePtr + __PropertyOffset_BuffDa, this));
		}
		set
		{
			BuffDa.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_BuffId()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_BuffId(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void ClearBuffDA()
	{
		__ClearBuffDA_Internal(NativePtr);
	}

	public void AddBuffDA(long BuffId, UKSC_DA_Buff? Data)
	{
		__AddBuffDA_Internal(NativePtr, BuffId, Data?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearBuffDA_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddBuffDA_Internal(nint @this, long BuffId, nint Data);

	static UKSC_BuffId()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_BuffId");
	}

	protected UKSC_BuffId(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
