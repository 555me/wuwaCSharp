using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Core.Fight;

[UnrealObjectPath("/Game/Aki/Core/Fight/BPL_Fight.BPL_Fight_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BPL_Fight_C : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __反应伤害倍率计算_FunctionParams
	{
		[FieldOffset(0)]
		public float 角色1反应精通;

		[FieldOffset(4)]
		public float 角色2反应精通;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __删除材质效果_FunctionParams
	{
		[FieldOffset(0)]
		public nint 设置对象_;

		[FieldOffset(8)]
		public int Handle_;

		[FieldOffset(12)]
		public bool PlayWithEnd;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __设置材质效果_FunctionParams
	{
		[FieldOffset(0)]
		public nint 设置对象;

		[FieldOffset(8)]
		public nint 材质配置;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public int Handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 192)]
	protected ref struct __获取目标周围坐标点_FunctionParams
	{
		[FieldOffset(0)]
		public FRotator 目标旋转;

		[FieldOffset(16)]
		public FVectorDouble 目标坐标;

		[FieldOffset(40)]
		public float 旋转;

		[FieldOffset(44)]
		public float 仰角;

		[FieldOffset(48)]
		public float 长度;

		[FieldOffset(56)]
		public nint __WorldContext;

		[FieldOffset(64)]
		public FVectorDouble 坐标点;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __计算向量曲线值_FunctionParams
	{
		[FieldOffset(0)]
		public float 已经经过时间;

		[FieldOffset(4)]
		public float 总时间;

		[FieldOffset(8)]
		public nint 向量曲线;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public FVector 向量值;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __计算曲线值_FunctionParams
	{
		[FieldOffset(0)]
		public float 已经过时间;

		[FieldOffset(4)]
		public float 总时间;

		[FieldOffset(8)]
		public nint 曲线;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public float 百分比;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __角度转化_FunctionParams
	{
		[FieldOffset(0)]
		public float Input;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float Output;
	}

	[StructLayout(LayoutKind.Explicit, Size = 424)]
	protected ref struct __射线检测_FunctionParams
	{
		[FieldOffset(0)]
		public nint Context;

		[FieldOffset(8)]
		public FVectorDouble Start;

		[FieldOffset(32)]
		public FVectorDouble End;

		[FieldOffset(56)]
		public TEnumAsByte<ETraceTypeQuery> TraceChannel;

		[FieldOffset(57)]
		public bool bTraceComplex;

		[FieldOffset(58)]
		public TEnumAsByte<EDrawDebugTrace> DrawDebugType;

		[FieldOffset(59)]
		public bool bIgnoreSelf;

		[FieldOffset(60)]
		public FLinearColor TraceColor;

		[FieldOffset(76)]
		public FLinearColor TraceHitColor;

		[FieldOffset(92)]
		public float DrawTime;

		[FieldOffset(96)]
		public nint __WorldContext;

		[FieldOffset(104)]
		public byte OutHit;

		[FieldOffset(252)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 192)]
	protected ref struct __获取Actor周围坐标点_FunctionParams
	{
		[FieldOffset(0)]
		public nint Actor;

		[FieldOffset(8)]
		public float 旋转;

		[FieldOffset(12)]
		public float 仰角;

		[FieldOffset(16)]
		public float 长度;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FVectorDouble 坐标点;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __是否有标签_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FGameplayTag 标签;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __清除标签_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FGameplayTag 标签;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __添加标签_FunctionParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FGameplayTag 标签;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/Core/Fight/BPL_Fight.BPL_Fight_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __反应伤害倍率计算_NativeFunctionPtr;

	private static nint __删除材质效果_NativeFunctionPtr;

	private static nint __设置材质效果_NativeFunctionPtr;

	private static nint __获取目标周围坐标点_NativeFunctionPtr;

	private static nint __计算向量曲线值_NativeFunctionPtr;

	private static nint __计算曲线值_NativeFunctionPtr;

	private static nint __角度转化_NativeFunctionPtr;

	private static nint __射线检测_NativeFunctionPtr;

	private static nint __获取Actor周围坐标点_NativeFunctionPtr;

	private static nint __是否有标签_NativeFunctionPtr;

	private static nint __清除标签_NativeFunctionPtr;

	private static nint __添加标签_NativeFunctionPtr;

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Core/Fight/BPL_Fight.BPL_Fight_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BPL_Fight_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BPL_Fight_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe static void 反应伤害倍率计算(float 角色1反应精通, float 角色2反应精通, UObject? __WorldContext, ref float Result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__反应伤害倍率计算_FunctionParams* ptr = (__反应伤害倍率计算_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__反应伤害倍率计算_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色1反应精通 = 角色1反应精通;
		ptr->角色2反应精通 = 角色2反应精通;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->Result = Result;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __反应伤害倍率计算_NativeFunctionPtr, (void*)ptr);
		Result = ptr->Result;
	}

	[SkipLocalsInit]
	public unsafe static void 删除材质效果(TsBaseCharacter? 设置对象_, int Handle_, bool PlayWithEnd, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__删除材质效果_FunctionParams* ptr = (__删除材质效果_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__删除材质效果_NativeFunctionPtr), (void*)ptr, 1);
		ptr->设置对象_ = ((设置对象_ != null) ? ((UnrealObject)设置对象_).NativePtr : IntPtr.Zero);
		ptr->Handle_ = Handle_;
		ptr->PlayWithEnd = PlayWithEnd;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __删除材质效果_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe static void 设置材质效果(TsBaseCharacter? 设置对象, PD_CharacterControllerData_C? 材质配置, UObject? __WorldContext, ref int Handle)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__设置材质效果_FunctionParams* ptr = (__设置材质效果_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置材质效果_NativeFunctionPtr), (void*)ptr, 1);
		ptr->设置对象 = ((设置对象 != null) ? ((UnrealObject)设置对象).NativePtr : IntPtr.Zero);
		ptr->材质配置 = ((材质配置 != null) ? ((UnrealObject)材质配置).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->Handle = Handle;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __设置材质效果_NativeFunctionPtr, (void*)ptr);
		Handle = ptr->Handle;
	}

	[SkipLocalsInit]
	public unsafe static void 获取目标周围坐标点(FRotator 目标旋转, FVectorDouble 目标坐标, float 旋转, float 仰角, float 长度, UObject? __WorldContext, ref FVectorDouble 坐标点)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__获取目标周围坐标点_FunctionParams* ptr = (__获取目标周围坐标点_FunctionParams*)(((long)stackalloc byte[207] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取目标周围坐标点_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->目标旋转, 目标旋转);
		Unsafe.Write(&ptr->目标坐标, 目标坐标);
		ptr->旋转 = 旋转;
		ptr->仰角 = 仰角;
		ptr->长度 = 长度;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->坐标点, 坐标点);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __获取目标周围坐标点_NativeFunctionPtr, (void*)ptr);
		坐标点 = ptr->坐标点;
	}

	[SkipLocalsInit]
	public unsafe static void 计算向量曲线值(float 已经经过时间, float 总时间, UCurveVector? 向量曲线, UObject? __WorldContext, ref FVector 向量值)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__计算向量曲线值_FunctionParams* ptr = (__计算向量曲线值_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__计算向量曲线值_NativeFunctionPtr), (void*)ptr, 1);
		ptr->已经经过时间 = 已经经过时间;
		ptr->总时间 = 总时间;
		ptr->向量曲线 = ((向量曲线 != null) ? ((UnrealObject)向量曲线).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->向量值, 向量值);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __计算向量曲线值_NativeFunctionPtr, (void*)ptr);
		向量值 = ptr->向量值;
	}

	[SkipLocalsInit]
	public unsafe static void 计算曲线值(float 已经过时间, float 总时间, UCurveFloat? 曲线, UObject? __WorldContext, ref float 百分比)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__计算曲线值_FunctionParams* ptr = (__计算曲线值_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__计算曲线值_NativeFunctionPtr), (void*)ptr, 1);
		ptr->已经过时间 = 已经过时间;
		ptr->总时间 = 总时间;
		ptr->曲线 = ((曲线 != null) ? ((UnrealObject)曲线).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->百分比 = 百分比;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __计算曲线值_NativeFunctionPtr, (void*)ptr);
		百分比 = ptr->百分比;
	}

	[SkipLocalsInit]
	public unsafe static void 角度转化(float Input, UObject? __WorldContext, ref float Output)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__角度转化_FunctionParams* ptr = (__角度转化_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__角度转化_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Input = Input;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->Output = Output;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __角度转化_NativeFunctionPtr, (void*)ptr);
		Output = ptr->Output;
	}

	[SkipLocalsInit]
	public unsafe static bool 射线检测(UObject? Context, FVectorDouble Start, FVectorDouble End, ETraceTypeQuery TraceChannel, bool bTraceComplex, EDrawDebugTrace DrawDebugType, bool bIgnoreSelf, FLinearColor TraceColor, FLinearColor TraceHitColor, float DrawTime, UObject? __WorldContext, ref FHitResult? OutHit)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__射线检测_FunctionParams* ptr = (__射线检测_FunctionParams*)(((long)stackalloc byte[439] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__射线检测_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Context = ((Context != null) ? ((UnrealObject)Context).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->Start, Start);
		Unsafe.Write(&ptr->End, End);
		Unsafe.Write(&ptr->TraceChannel, TEnumAsByte<ETraceTypeQuery>.op_Implicit(TraceChannel));
		ptr->bTraceComplex = bTraceComplex;
		Unsafe.Write(&ptr->DrawDebugType, TEnumAsByte<EDrawDebugTrace>.op_Implicit(DrawDebugType));
		ptr->bIgnoreSelf = bIgnoreSelf;
		Unsafe.Write(&ptr->TraceColor, TraceColor);
		Unsafe.Write(&ptr->TraceHitColor, TraceHitColor);
		ptr->DrawTime = DrawTime;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		if ((UnrealScriptStructProxy)(object)OutHit != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), (nint)(&ptr->OutHit), ((UnrealObject)OutHit).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __射线检测_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)OutHit != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), ((UnrealObject)OutHit).NativePtr, (nint)(&ptr->OutHit), 1, false);
		}
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void 获取Actor周围坐标点(AActor? Actor, float 旋转, float 仰角, float 长度, UObject? __WorldContext, ref FVectorDouble 坐标点)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__获取Actor周围坐标点_FunctionParams* ptr = (__获取Actor周围坐标点_FunctionParams*)(((long)stackalloc byte[207] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__获取Actor周围坐标点_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Actor = ((Actor != null) ? ((UnrealObject)Actor).NativePtr : IntPtr.Zero);
		ptr->旋转 = 旋转;
		ptr->仰角 = 仰角;
		ptr->长度 = 长度;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->坐标点, 坐标点);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __获取Actor周围坐标点_NativeFunctionPtr, (void*)ptr);
		坐标点 = ptr->坐标点;
	}

	[SkipLocalsInit]
	public unsafe static bool 是否有标签(TsBaseCharacter? 角色, FGameplayTag 标签, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__是否有标签_FunctionParams* ptr = (__是否有标签_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__是否有标签_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->标签, 标签);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __是否有标签_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void 清除标签(TsBaseCharacter? 角色, FGameplayTag 标签, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__清除标签_FunctionParams* ptr = (__清除标签_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__清除标签_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->标签, 标签);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __清除标签_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe static void 添加标签(TsBaseCharacter? 角色, FGameplayTag 标签, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__添加标签_FunctionParams* ptr = (__添加标签_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__添加标签_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->标签, 标签);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __添加标签_NativeFunctionPtr, (void*)ptr);
	}

	protected BPL_Fight_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
