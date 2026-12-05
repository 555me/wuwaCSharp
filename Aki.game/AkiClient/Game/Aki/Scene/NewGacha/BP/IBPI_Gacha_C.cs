using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Scene.NewGacha.BP;

[UnrealObjectPath("/Game/Aki/Scene/NewGacha/BP/BPI_Gacha.BPI_Gacha_C")]
public interface IBPI_Gacha_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ShowroomStart_FunctionParams
	{
		[FieldOffset(0)]
		public int Frame;

		[FieldOffset(4)]
		public float Subtime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OutroStart_FunctionParams
	{
		[FieldOffset(0)]
		public int Frame;

		[FieldOffset(4)]
		public float Subtime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __InteractStart_FunctionParams
	{
		[FieldOffset(0)]
		public int Frame;

		[FieldOffset(4)]
		public float Subtime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __IntroStart_FunctionParams
	{
		[FieldOffset(0)]
		public int Frame;

		[FieldOffset(4)]
		public float Subtime;
	}

	const string __ObjectPath = "/Game/Aki/Scene/NewGacha/BP/BPI_Gacha.BPI_Gacha_C";

	[SkipLocalsInit]
	unsafe void ShowroomStart(int Frame, float Subtime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ShowroomStart_FunctionParams* ptr = (__ShowroomStart_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_Gacha_C_ReflectionImplementationFields.__ShowroomStart_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Frame = Frame;
		ptr->Subtime = Subtime;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_Gacha_C_ReflectionImplementationFields.__ShowroomStart_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void OutroStart(int Frame, float Subtime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OutroStart_FunctionParams* ptr = (__OutroStart_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_Gacha_C_ReflectionImplementationFields.__OutroStart_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Frame = Frame;
		ptr->Subtime = Subtime;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_Gacha_C_ReflectionImplementationFields.__OutroStart_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void InteractStart(int Frame, float Subtime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InteractStart_FunctionParams* ptr = (__InteractStart_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_Gacha_C_ReflectionImplementationFields.__InteractStart_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Frame = Frame;
		ptr->Subtime = Subtime;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_Gacha_C_ReflectionImplementationFields.__InteractStart_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void IntroStart(int Frame, float Subtime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__IntroStart_FunctionParams* ptr = (__IntroStart_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_Gacha_C_ReflectionImplementationFields.__IntroStart_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Frame = Frame;
		ptr->Subtime = Subtime;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_Gacha_C_ReflectionImplementationFields.__IntroStart_NativeFunctionPtr, (void*)ptr);
	}
}
