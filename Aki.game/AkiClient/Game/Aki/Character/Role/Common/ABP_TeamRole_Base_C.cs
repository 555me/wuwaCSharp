using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Role.Common;

[UnrealObjectPath("/Game/Aki/Character/Role/Common/ABP_TeamRole_Base.ABP_TeamRole_Base_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_TeamRole_Base_C : UAnimInstance, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetPosition_FunctionParams
	{
		[FieldOffset(0)]
		public int Postion;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Role/Common/ABP_TeamRole_Base.ABP_TeamRole_Base_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Position;

	private static nint __SetPosition_NativeFunctionPtr;

	public unsafe int Position
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Position);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Position) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Role/Common/ABP_TeamRole_Base.ABP_TeamRole_Base_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_TeamRole_Base_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_TeamRole_Base_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPosition(int Postion)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetPosition_FunctionParams* ptr = (__SetPosition_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPosition_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Postion = Postion;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPosition_NativeFunctionPtr, (void*)ptr);
	}

	protected ABP_TeamRole_Base_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
