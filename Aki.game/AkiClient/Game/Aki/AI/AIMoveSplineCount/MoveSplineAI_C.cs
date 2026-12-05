using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.AI.AIMoveSplineCount;

[UnrealObjectPath("/Game/Aki/AI/AIMoveSplineCount/MoveSplineAI.MoveSplineAI_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class MoveSplineAI_C : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1192)]
	protected ref struct __DCS_Demo_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;

		[FieldOffset(8)]
		public nint 跟随角色;

		[FieldOffset(16)]
		public nint 移动样条;

		[FieldOffset(24)]
		public float 当前样条位置;

		[FieldOffset(28)]
		public float 样条速度;

		[FieldOffset(32)]
		public int 飞行模式;

		[FieldOffset(36)]
		public float 操作上下偏移;

		[FieldOffset(40)]
		public float 操作左右偏移;

		[FieldOffset(44)]
		public float 转向速度;

		[FieldOffset(48)]
		public FVector 追踪坐标;

		[FieldOffset(64)]
		public nint __WorldContext;

		[FieldOffset(72)]
		public float 样条位置;

		[FieldOffset(76)]
		public float 旋转速度累加值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 944)]
	protected ref struct __元素球跟随_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;

		[FieldOffset(8)]
		public nint 特效对象;

		[FieldOffset(16)]
		public nint 跟随角色;

		[FieldOffset(24)]
		public nint 移动样条;

		[FieldOffset(32)]
		public float 当前样条位置;

		[FieldOffset(36)]
		public float 样条速度;

		[FieldOffset(40)]
		public float 旋转速度;

		[FieldOffset(44)]
		public float 旋转速度累加;

		[FieldOffset(48)]
		public bool 王府开关;

		[FieldOffset(56)]
		public nint __WorldContext;

		[FieldOffset(64)]
		public float 样条位置;

		[FieldOffset(68)]
		public float 旋转速度累加值;

		[FieldOffset(72)]
		public bool 上行下行;
	}

	public const string __ObjectPath = "/Game/Aki/AI/AIMoveSplineCount/MoveSplineAI.MoveSplineAI_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __DCS_Demo_NativeFunctionPtr;

	private static nint __元素球跟随_NativeFunctionPtr;

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/AI/AIMoveSplineCount/MoveSplineAI.MoveSplineAI_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public MoveSplineAI_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public MoveSplineAI_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe static void DCS_Demo(float DeltaSeconds, TsBaseCharacter? 跟随角色, USplineComponent? 移动样条, float 当前样条位置, float 样条速度, int 飞行模式, float 操作上下偏移, float 操作左右偏移, float 转向速度, FVector 追踪坐标, UObject? __WorldContext, ref float 样条位置, ref float 旋转速度累加值)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__DCS_Demo_FunctionParams* ptr = (__DCS_Demo_FunctionParams*)(((long)stackalloc byte[1207] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DCS_Demo_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		ptr->跟随角色 = ((跟随角色 != null) ? ((UnrealObject)跟随角色).NativePtr : IntPtr.Zero);
		ptr->移动样条 = ((移动样条 != null) ? ((UnrealObject)移动样条).NativePtr : IntPtr.Zero);
		ptr->当前样条位置 = 当前样条位置;
		ptr->样条速度 = 样条速度;
		ptr->飞行模式 = 飞行模式;
		ptr->操作上下偏移 = 操作上下偏移;
		ptr->操作左右偏移 = 操作左右偏移;
		ptr->转向速度 = 转向速度;
		Unsafe.Write(&ptr->追踪坐标, 追踪坐标);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->样条位置 = 样条位置;
		ptr->旋转速度累加值 = 旋转速度累加值;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __DCS_Demo_NativeFunctionPtr, (void*)ptr);
		样条位置 = ptr->样条位置;
		旋转速度累加值 = ptr->旋转速度累加值;
	}

	[SkipLocalsInit]
	public unsafe static void 元素球跟随(float DeltaSeconds, AActor? 特效对象, TsBaseCharacter? 跟随角色, UKuroMoveSplineComponent? 移动样条, float 当前样条位置, float 样条速度, float 旋转速度, float 旋转速度累加, bool 王府开关, UObject? __WorldContext, ref float 样条位置, ref float 旋转速度累加值, ref bool 上行下行)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__元素球跟随_FunctionParams* ptr = (__元素球跟随_FunctionParams*)(((long)stackalloc byte[959] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__元素球跟随_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		ptr->特效对象 = ((特效对象 != null) ? ((UnrealObject)特效对象).NativePtr : IntPtr.Zero);
		ptr->跟随角色 = ((跟随角色 != null) ? ((UnrealObject)跟随角色).NativePtr : IntPtr.Zero);
		ptr->移动样条 = ((移动样条 != null) ? ((UnrealObject)移动样条).NativePtr : IntPtr.Zero);
		ptr->当前样条位置 = 当前样条位置;
		ptr->样条速度 = 样条速度;
		ptr->旋转速度 = 旋转速度;
		ptr->旋转速度累加 = 旋转速度累加;
		ptr->王府开关 = 王府开关;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->样条位置 = 样条位置;
		ptr->旋转速度累加值 = 旋转速度累加值;
		ptr->上行下行 = 上行下行;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __元素球跟随_NativeFunctionPtr, (void*)ptr);
		样条位置 = ptr->样条位置;
		旋转速度累加值 = ptr->旋转速度累加值;
		上行下行 = ptr->上行下行;
	}

	protected MoveSplineAI_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
