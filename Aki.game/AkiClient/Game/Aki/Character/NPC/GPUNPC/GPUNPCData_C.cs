using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.NPC.GPUNPC;

[UnrealObjectPath("/Game/Aki/Character/NPC/GPUNPC/GPUNPCData.GPUNPCData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class GPUNPCData_C : UBakedBoneInstanceDataAsset, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __HasCombinedBakedBoneTexture_FunctionParams
	{
		[FieldOffset(0)]
		public bool Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetTotalNumFrames_FunctionParams
	{
		[FieldOffset(0)]
		public int OutTotalNumFrames;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetMaxNumTracks_FunctionParams
	{
		[FieldOffset(0)]
		public int OutMaxNumTracks;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetMeshesFromNPCSetupData_FunctionParams
	{
		[FieldOffset(0)]
		public nint OutMainMesh;

		[FieldOffset(8)]
		public byte OutSubMeshes;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __HasSetSkeletalMesh_FunctionParams
	{
		[FieldOffset(0)]
		public bool HasSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __生成MainMesh和SubMeshes_FunctionParams
	{
		[FieldOffset(0)]
		public nint OutMainMesh;

		[FieldOffset(8)]
		public byte OutSubMeshes;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __随机起始动画时间噪声贴图_FunctionParams
	{
		[FieldOffset(0)]
		public nint OutNoiseTex;

		[FieldOffset(8)]
		public int OutNoiseIndex;
	}

	public const string __ObjectPath = "/Game/Aki/Character/NPC/GPUNPC/GPUNPCData.GPUNPCData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SkeletalMesh;

	internal static int __PropertyOffset_NpcSetupData;

	private static nint __清空非合批资源_NativeFunctionPtr;

	private static nint __HasCombinedBakedBoneTexture_NativeFunctionPtr;

	private static nint __GetTotalNumFrames_NativeFunctionPtr;

	private static nint __GetMaxNumTracks_NativeFunctionPtr;

	private static nint __GetMeshesFromNPCSetupData_NativeFunctionPtr;

	private static nint __HasSetSkeletalMesh_NativeFunctionPtr;

	private static nint __生成MainMesh和SubMeshes_NativeFunctionPtr;

	private static nint __随机起始动画时间噪声贴图_NativeFunctionPtr;

	public unsafe USkeletalMesh? SkeletalMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe PD_NpcSetupData_C? NpcSetupData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_NpcSetupData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NpcSetupData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NpcSetupData), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/NPC/GPUNPC/GPUNPCData.GPUNPCData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public GPUNPCData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public GPUNPCData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void 清空非合批资源()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __清空非合批资源_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void HasCombinedBakedBoneTexture(ref bool Result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__HasCombinedBakedBoneTexture_FunctionParams* ptr = (__HasCombinedBakedBoneTexture_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HasCombinedBakedBoneTexture_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Result = Result;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HasCombinedBakedBoneTexture_NativeFunctionPtr, (void*)ptr);
		Result = ptr->Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetTotalNumFrames(ref int OutTotalNumFrames)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetTotalNumFrames_FunctionParams* ptr = (__GetTotalNumFrames_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetTotalNumFrames_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OutTotalNumFrames = OutTotalNumFrames;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetTotalNumFrames_NativeFunctionPtr, (void*)ptr);
		OutTotalNumFrames = ptr->OutTotalNumFrames;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetMaxNumTracks(ref int OutMaxNumTracks)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetMaxNumTracks_FunctionParams* ptr = (__GetMaxNumTracks_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetMaxNumTracks_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OutMaxNumTracks = OutMaxNumTracks;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetMaxNumTracks_NativeFunctionPtr, (void*)ptr);
		OutMaxNumTracks = ptr->OutMaxNumTracks;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetMeshesFromNPCSetupData(ref USkeletalMesh? OutMainMesh, ref TArray<USkeletalMesh>? OutSubMeshes)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		__GetMeshesFromNPCSetupData_FunctionParams* ptr = (__GetMeshesFromNPCSetupData_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetMeshesFromNPCSetupData_NativeFunctionPtr), (void*)ptr, 1);
		USkeletalMesh? obj = OutMainMesh;
		ptr->OutMainMesh = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		TArray<USkeletalMesh>? obj2 = OutSubMeshes;
		if (obj2 != null)
		{
			TArrayExtensions.MoveTo<USkeletalMesh>(obj2, (nint)(&ptr->OutSubMeshes));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetMeshesFromNPCSetupData_NativeFunctionPtr, (void*)ptr);
		OutMainMesh = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMesh>(ptr->OutMainMesh);
		TArray<USkeletalMesh>? obj3 = OutSubMeshes;
		if (obj3 != null)
		{
			((UnrealProxyObject)obj3).MoveAssign((nint)(&ptr->OutSubMeshes));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetMeshesFromNPCSetupData_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void HasSetSkeletalMesh(ref bool HasSet)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__HasSetSkeletalMesh_FunctionParams* ptr = (__HasSetSkeletalMesh_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HasSetSkeletalMesh_NativeFunctionPtr), (void*)ptr, 1);
		ptr->HasSet = HasSet;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HasSetSkeletalMesh_NativeFunctionPtr, (void*)ptr);
		HasSet = ptr->HasSet;
	}

	[SkipLocalsInit]
	public unsafe virtual void 生成MainMesh和SubMeshes(ref USkeletalMesh? OutMainMesh, ref TArray<USkeletalMesh>? OutSubMeshes)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		__生成MainMesh和SubMeshes_FunctionParams* ptr = (__生成MainMesh和SubMeshes_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__生成MainMesh和SubMeshes_NativeFunctionPtr), (void*)ptr, 1);
		USkeletalMesh? obj = OutMainMesh;
		ptr->OutMainMesh = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		TArray<USkeletalMesh>? obj2 = OutSubMeshes;
		if (obj2 != null)
		{
			TArrayExtensions.MoveTo<USkeletalMesh>(obj2, (nint)(&ptr->OutSubMeshes));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __生成MainMesh和SubMeshes_NativeFunctionPtr, (void*)ptr);
		OutMainMesh = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMesh>(ptr->OutMainMesh);
		TArray<USkeletalMesh>? obj3 = OutSubMeshes;
		if (obj3 != null)
		{
			((UnrealProxyObject)obj3).MoveAssign((nint)(&ptr->OutSubMeshes));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__生成MainMesh和SubMeshes_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void 随机起始动画时间噪声贴图(ref UTexture2D? OutNoiseTex, ref int OutNoiseIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__随机起始动画时间噪声贴图_FunctionParams* ptr = (__随机起始动画时间噪声贴图_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__随机起始动画时间噪声贴图_NativeFunctionPtr), (void*)ptr, 1);
		UTexture2D? obj = OutNoiseTex;
		ptr->OutNoiseTex = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		ptr->OutNoiseIndex = OutNoiseIndex;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __随机起始动画时间噪声贴图_NativeFunctionPtr, (void*)ptr);
		OutNoiseTex = BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture2D>(ptr->OutNoiseTex);
		OutNoiseIndex = ptr->OutNoiseIndex;
	}

	protected GPUNPCData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
