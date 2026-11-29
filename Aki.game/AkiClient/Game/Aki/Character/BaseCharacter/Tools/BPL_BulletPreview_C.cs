using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Tools;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Tools/BPL_BulletPreview.BPL_BulletPreview_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BPL_BulletPreview_C : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4160)]
	protected ref struct __ShowBulletPreview_FunctionParams
	{
		[FieldOffset(0)]
		public FString 子弹表路径;

		[FieldOffset(16)]
		public FName 子弹ID;

		[FieldOffset(32)]
		public nint 拥有者;

		[FieldOffset(40)]
		public nint meshComp;

		[FieldOffset(48)]
		public nint __WorldContext;

		[FieldOffset(56)]
		public nint Ret;
	}

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Tools/BPL_BulletPreview.BPL_BulletPreview_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __ShowBulletPreview_NativeFunctionPtr;

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/Tools/BPL_BulletPreview.BPL_BulletPreview_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BPL_BulletPreview_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BPL_BulletPreview_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe static void ShowBulletPreview(string 子弹表路径, FName 子弹ID, AActor? 拥有者, USkeletalMeshComponent? meshComp, UObject? __WorldContext, ref AActor? Ret)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__ShowBulletPreview_FunctionParams* ptr = (__ShowBulletPreview_FunctionParams*)(((long)stackalloc byte[4175] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ShowBulletPreview_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->子弹表路径), 子弹表路径);
		Unsafe.Write(&ptr->子弹ID, 子弹ID);
		ptr->拥有者 = ((拥有者 != null) ? ((UnrealObject)拥有者).NativePtr : IntPtr.Zero);
		ptr->meshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		AActor? obj = Ret;
		ptr->Ret = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __ShowBulletPreview_NativeFunctionPtr, (void*)ptr);
		Ret = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(ptr->Ret);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__ShowBulletPreview_NativeFunctionPtr), (void*)ptr, 1);
	}

	protected BPL_BulletPreview_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
