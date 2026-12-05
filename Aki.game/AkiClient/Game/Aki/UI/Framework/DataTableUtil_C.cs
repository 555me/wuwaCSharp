using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.AI.AIFunctionCommon.KFCS_WandersData;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Vision;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Data.Fight.Struct;
using AkiClient.Game.Aki.Data.Interaction.Struct;
using AkiClient.Game.Aki.Data.Manipulate;
using AkiClient.Game.Aki.Data.Parkour;
using AkiClient.Game.Aki.Data.Server.Struct;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Framework;

[UnrealObjectPath("/Game/Aki/UI/Framework/DataTableUtil.DataTableUtil_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class DataTableUtil_C : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1080)]
	protected ref struct __LoadDecorationConfig_FunctionParams
	{
		[FieldOffset(0)]
		public FString Row;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public bool bSucc;

		[FieldOffset(32)]
		public byte result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 152)]
	protected ref struct __GetDataTableOnEditor_FunctionParams
	{
		[FieldOffset(0)]
		public FString path;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public nint Return;
	}

	[StructLayout(LayoutKind.Explicit, Size = 304)]
	protected ref struct __LoadAiWeaponSocketConfigs_FunctionParams
	{
		[FieldOffset(0)]
		public FName RowName;

		[FieldOffset(12)]
		public int Key;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public byte Weapon;
	}

	[StructLayout(LayoutKind.Explicit, Size = 208)]
	protected ref struct __LoadAiWeaponSocket_FunctionParams
	{
		[FieldOffset(0)]
		public FName RowName;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public byte Out_Row;
	}

	[StructLayout(LayoutKind.Explicit, Size = 344)]
	protected ref struct __LoadAllAiWeaponSockets_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte Sockets;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __LoadManipulateItemConfig_FunctionParams
	{
		[FieldOffset(0)]
		public FString inRow;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public byte outConfig;

		[FieldOffset(64)]
		public bool outFound;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __LoadManipulatePrecastConfig_FunctionParams
	{
		[FieldOffset(0)]
		public FString inRow;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public byte outConfig;

		[FieldOffset(64)]
		public bool outFound;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1544)]
	protected ref struct __LoadCharacterFightInfo_FunctionParams
	{
		[FieldOffset(0)]
		public nint CharacterFightInfo;

		[FieldOffset(8)]
		public FString CharacterResourcePath;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public byte outInfo;

		[FieldOffset(776)]
		public bool outIsFound;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __LoadAllSkillMontages_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 520)]
	protected ref struct __LoadParkourConfig_FunctionParams
	{
		[FieldOffset(0)]
		public FName RowName;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public byte 输出行;

		[FieldOffset(264)]
		public bool found;
	}

	[StructLayout(LayoutKind.Explicit, Size = 120)]
	protected ref struct __LoadAllCampConfigs_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCampNum_FunctionParams
	{
		[FieldOffset(0)]
		public int Camp;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public TEnumAsByte<ECamp> Num;
	}

	[StructLayout(LayoutKind.Explicit, Size = 144)]
	protected ref struct __LoadHitMapConfig_FunctionParams
	{
		[FieldOffset(0)]
		public int MapId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte result;

		[FieldOffset(56)]
		public bool found;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __LoadCampConfig_FunctionParams
	{
		[FieldOffset(0)]
		public int CampNum;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte CampInfo;

		[FieldOffset(32)]
		public bool Found;
	}

	[StructLayout(LayoutKind.Explicit, Size = 432)]
	protected ref struct __LoadUiCameraAnimationBlendSettings_FunctionParams
	{
		[FieldOffset(0)]
		public FString RowName;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public byte __Result;

		[FieldOffset(216)]
		public bool bFound;
	}

	[StructLayout(LayoutKind.Explicit, Size = 944)]
	protected ref struct __LoadUiCameraAnimationSettings_FunctionParams
	{
		[FieldOffset(0)]
		public FString RowName;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public byte __Result;

		[FieldOffset(472)]
		public bool bFound;
	}

	[StructLayout(LayoutKind.Explicit, Size = 464)]
	protected ref struct __LoadInteractionConfig_FunctionParams
	{
		[FieldOffset(0)]
		public FString inRow;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public byte ouConfig;

		[FieldOffset(232)]
		public bool outFound;
	}

	[StructLayout(LayoutKind.Explicit, Size = 352)]
	protected ref struct __LoadVisionInfo_FunctionParams
	{
		[FieldOffset(0)]
		public FString phantomId;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public byte visionConfig;

		[FieldOffset(176)]
		public bool found;
	}

	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __LoadServerInfo_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte NewParam;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2376)]
	protected ref struct __LoadModelConfig_FunctionParams
	{
		[FieldOffset(0)]
		public FString Row;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public bool bSucc;

		[FieldOffset(32)]
		public byte result;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Framework/DataTableUtil.DataTableUtil_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __LoadDecorationConfig_NativeFunctionPtr;

	private static nint __GetDataTableOnEditor_NativeFunctionPtr;

	private static nint __LoadAiWeaponSocketConfigs_NativeFunctionPtr;

	private static nint __LoadAiWeaponSocket_NativeFunctionPtr;

	private static nint __LoadAllAiWeaponSockets_NativeFunctionPtr;

	private static nint __LoadManipulateItemConfig_NativeFunctionPtr;

	private static nint __LoadManipulatePrecastConfig_NativeFunctionPtr;

	private static nint __LoadCharacterFightInfo_NativeFunctionPtr;

	private static nint __LoadAllSkillMontages_NativeFunctionPtr;

	private static nint __LoadParkourConfig_NativeFunctionPtr;

	private static nint __LoadAllCampConfigs_NativeFunctionPtr;

	private static nint __GetCampNum_NativeFunctionPtr;

	private static nint __LoadHitMapConfig_NativeFunctionPtr;

	private static nint __LoadCampConfig_NativeFunctionPtr;

	private static nint __LoadUiCameraAnimationBlendSettings_NativeFunctionPtr;

	private static nint __LoadUiCameraAnimationSettings_NativeFunctionPtr;

	private static nint __LoadInteractionConfig_NativeFunctionPtr;

	private static nint __LoadVisionInfo_NativeFunctionPtr;

	private static nint __LoadServerInfo_NativeFunctionPtr;

	private static nint __LoadModelConfig_NativeFunctionPtr;

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/UI/Framework/DataTableUtil.DataTableUtil_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public DataTableUtil_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public DataTableUtil_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe static void LoadDecorationConfig(string Row, UObject? __WorldContext, ref bool bSucc, ref SDecorationConfig? result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadDecorationConfig_FunctionParams* ptr = (__LoadDecorationConfig_FunctionParams*)(((long)stackalloc byte[1095] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadDecorationConfig_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->Row), Row);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->bSucc = bSucc;
		if ((UnrealScriptStructProxy)(object)result != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SDecorationConfig.StaticStruct(), (nint)(&ptr->result), ((UnrealObject)result).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadDecorationConfig_NativeFunctionPtr, (void*)ptr);
		bSucc = ptr->bSucc;
		if ((UnrealScriptStructProxy)(object)result != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SDecorationConfig.StaticStruct(), ((UnrealObject)result).NativePtr, (nint)(&ptr->result), 1, false);
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadDecorationConfig_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static void GetDataTableOnEditor(string path, UObject? __WorldContext, ref UDataTable? Return)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__GetDataTableOnEditor_FunctionParams* ptr = (__GetDataTableOnEditor_FunctionParams*)(((long)stackalloc byte[167] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetDataTableOnEditor_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->path), path);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UDataTable? obj = Return;
		ptr->Return = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __GetDataTableOnEditor_NativeFunctionPtr, (void*)ptr);
		Return = BuiltinUtils.GetOrCreateUObjectByNativePointer<UDataTable>(ptr->Return);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetDataTableOnEditor_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static void LoadAiWeaponSocketConfigs(FName RowName, in int Key, UObject? __WorldContext, ref SWeaponSocketItem? Weapon)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadAiWeaponSocketConfigs_FunctionParams* ptr = (__LoadAiWeaponSocketConfigs_FunctionParams*)(((long)stackalloc byte[319] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadAiWeaponSocketConfigs_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->RowName, RowName);
		ptr->Key = Key;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		if ((UnrealScriptStructProxy)(object)Weapon != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SWeaponSocketItem.StaticStruct(), (nint)(&ptr->Weapon), ((UnrealObject)Weapon).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadAiWeaponSocketConfigs_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)Weapon != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SWeaponSocketItem.StaticStruct(), ((UnrealObject)Weapon).NativePtr, (nint)(&ptr->Weapon), 1, false);
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadAiWeaponSocketConfigs_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static void LoadAiWeaponSocket(FName RowName, UObject? __WorldContext, ref SAiWeaponSocket? Out_Row)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadAiWeaponSocket_FunctionParams* ptr = (__LoadAiWeaponSocket_FunctionParams*)(((long)stackalloc byte[223] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadAiWeaponSocket_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->RowName, RowName);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		if ((UnrealScriptStructProxy)(object)Out_Row != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SAiWeaponSocket.StaticStruct(), (nint)(&ptr->Out_Row), ((UnrealObject)Out_Row).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadAiWeaponSocket_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)Out_Row != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SAiWeaponSocket.StaticStruct(), ((UnrealObject)Out_Row).NativePtr, (nint)(&ptr->Out_Row), 1, false);
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadAiWeaponSocket_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static void LoadAllAiWeaponSockets(UObject? __WorldContext, ref TMap<int, SAiWeaponSocket>? Sockets)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadAllAiWeaponSockets_FunctionParams* ptr = (__LoadAllAiWeaponSockets_FunctionParams*)(((long)stackalloc byte[359] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadAllAiWeaponSockets_NativeFunctionPtr), (void*)ptr, 1);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		TMap<int, SAiWeaponSocket>? obj = Sockets;
		if (obj != null)
		{
			TMapExtensions.MoveTo<int, SAiWeaponSocket>(obj, (nint)(&ptr->Sockets));
		}
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadAllAiWeaponSockets_NativeFunctionPtr, (void*)ptr);
		TMap<int, SAiWeaponSocket>? obj2 = Sockets;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->Sockets));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadAllAiWeaponSockets_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static void LoadManipulateItemConfig(string inRow, UObject? __WorldContext, ref SManipulateConfig? outConfig, ref bool outFound)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadManipulateItemConfig_FunctionParams* ptr = (__LoadManipulateItemConfig_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadManipulateItemConfig_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->inRow), inRow);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		if ((UnrealScriptStructProxy)(object)outConfig != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SManipulateConfig.StaticStruct(), (nint)(&ptr->outConfig), ((UnrealObject)outConfig).NativePtr, 1, false);
		}
		ptr->outFound = outFound;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadManipulateItemConfig_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)outConfig != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SManipulateConfig.StaticStruct(), ((UnrealObject)outConfig).NativePtr, (nint)(&ptr->outConfig), 1, false);
		}
		outFound = ptr->outFound;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadManipulateItemConfig_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static void LoadManipulatePrecastConfig(string inRow, UObject? __WorldContext, ref SManipulateConfig? outConfig, ref bool outFound)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadManipulatePrecastConfig_FunctionParams* ptr = (__LoadManipulatePrecastConfig_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadManipulatePrecastConfig_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->inRow), inRow);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		if ((UnrealScriptStructProxy)(object)outConfig != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SManipulateConfig.StaticStruct(), (nint)(&ptr->outConfig), ((UnrealObject)outConfig).NativePtr, 1, false);
		}
		ptr->outFound = outFound;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadManipulatePrecastConfig_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)outConfig != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SManipulateConfig.StaticStruct(), ((UnrealObject)outConfig).NativePtr, (nint)(&ptr->outConfig), 1, false);
		}
		outFound = ptr->outFound;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadManipulatePrecastConfig_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static void LoadCharacterFightInfo(UDataTable? CharacterFightInfo, string CharacterResourcePath, UObject? __WorldContext, ref SCharacterFightInfo? outInfo, ref bool outIsFound)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadCharacterFightInfo_FunctionParams* ptr = (__LoadCharacterFightInfo_FunctionParams*)(((long)stackalloc byte[1559] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadCharacterFightInfo_NativeFunctionPtr), (void*)ptr, 1);
		ptr->CharacterFightInfo = ((CharacterFightInfo != null) ? ((UnrealObject)CharacterFightInfo).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->CharacterResourcePath), CharacterResourcePath);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		if ((UnrealScriptStructProxy)(object)outInfo != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SCharacterFightInfo.StaticStruct(), (nint)(&ptr->outInfo), ((UnrealObject)outInfo).NativePtr, 1, false);
		}
		ptr->outIsFound = outIsFound;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadCharacterFightInfo_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)outInfo != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SCharacterFightInfo.StaticStruct(), ((UnrealObject)outInfo).NativePtr, (nint)(&ptr->outInfo), 1, false);
		}
		outIsFound = ptr->outIsFound;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadCharacterFightInfo_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static TArray<SSkillMontage> LoadAllSkillMontages(UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadAllSkillMontages_FunctionParams* ptr = (__LoadAllSkillMontages_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadAllSkillMontages_NativeFunctionPtr), (void*)ptr, 1);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadAllSkillMontages_NativeFunctionPtr, (void*)ptr);
		TArray<SSkillMontage> result = new TArray<SSkillMontage>((nint)(&ptr->__Result), true, true);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadAllSkillMontages_NativeFunctionPtr), (void*)ptr, 1);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void LoadParkourConfig(FName RowName, UObject? __WorldContext, ref SParkourConfig? 输出行, ref bool found)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadParkourConfig_FunctionParams* ptr = (__LoadParkourConfig_FunctionParams*)(((long)stackalloc byte[535] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadParkourConfig_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->RowName, RowName);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		if ((UnrealScriptStructProxy)(object)输出行 != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SParkourConfig.StaticStruct(), (nint)(&ptr->输出行), ((UnrealObject)输出行).NativePtr, 1, false);
		}
		ptr->found = found;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadParkourConfig_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)输出行 != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SParkourConfig.StaticStruct(), ((UnrealObject)输出行).NativePtr, (nint)(&ptr->输出行), 1, false);
		}
		found = ptr->found;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadParkourConfig_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static TArray<SCamp> LoadAllCampConfigs(UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadAllCampConfigs_FunctionParams* ptr = (__LoadAllCampConfigs_FunctionParams*)(((long)stackalloc byte[135] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadAllCampConfigs_NativeFunctionPtr), (void*)ptr, 1);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadAllCampConfigs_NativeFunctionPtr, (void*)ptr);
		TArray<SCamp> result = new TArray<SCamp>((nint)(&ptr->__Result), true, true);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadAllCampConfigs_NativeFunctionPtr), (void*)ptr, 1);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void GetCampNum(int Camp, UObject? __WorldContext, ref ECamp Num)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__GetCampNum_FunctionParams* ptr = (__GetCampNum_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetCampNum_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Camp = Camp;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->Num, TEnumAsByte<ECamp>.op_Implicit(Num));
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __GetCampNum_NativeFunctionPtr, (void*)ptr);
		Num = TEnumAsByte<ECamp>.op_Implicit(ptr->Num);
	}

	[SkipLocalsInit]
	public unsafe static void LoadHitMapConfig(int MapId, UObject? __WorldContext, ref SHitMapping? result, ref bool found)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadHitMapConfig_FunctionParams* ptr = (__LoadHitMapConfig_FunctionParams*)(((long)stackalloc byte[159] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadHitMapConfig_NativeFunctionPtr), (void*)ptr, 1);
		ptr->MapId = MapId;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		if ((UnrealScriptStructProxy)(object)result != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SHitMapping.StaticStruct(), (nint)(&ptr->result), ((UnrealObject)result).NativePtr, 1, false);
		}
		ptr->found = found;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadHitMapConfig_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)result != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SHitMapping.StaticStruct(), ((UnrealObject)result).NativePtr, (nint)(&ptr->result), 1, false);
		}
		found = ptr->found;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadHitMapConfig_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static void LoadCampConfig(int CampNum, UObject? __WorldContext, ref SCamp? CampInfo, ref bool Found)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadCampConfig_FunctionParams* ptr = (__LoadCampConfig_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadCampConfig_NativeFunctionPtr), (void*)ptr, 1);
		ptr->CampNum = CampNum;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		if ((UnrealScriptStructProxy)(object)CampInfo != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SCamp.StaticStruct(), (nint)(&ptr->CampInfo), ((UnrealObject)CampInfo).NativePtr, 1, false);
		}
		ptr->Found = Found;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadCampConfig_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)CampInfo != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SCamp.StaticStruct(), ((UnrealObject)CampInfo).NativePtr, (nint)(&ptr->CampInfo), 1, false);
		}
		Found = ptr->Found;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadCampConfig_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static SUiCameraAnimationBlendSettings LoadUiCameraAnimationBlendSettings(string RowName, UObject? __WorldContext, ref bool bFound)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadUiCameraAnimationBlendSettings_FunctionParams* ptr = (__LoadUiCameraAnimationBlendSettings_FunctionParams*)(((long)stackalloc byte[447] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadUiCameraAnimationBlendSettings_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->RowName), RowName);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->bFound = bFound;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadUiCameraAnimationBlendSettings_NativeFunctionPtr, (void*)ptr);
		bFound = ptr->bFound;
		SUiCameraAnimationBlendSettings result = new SUiCameraAnimationBlendSettings((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadUiCameraAnimationBlendSettings_NativeFunctionPtr), (void*)ptr, 1);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static SUiCameraAnimationSettings LoadUiCameraAnimationSettings(string RowName, UObject? __WorldContext, ref bool bFound)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadUiCameraAnimationSettings_FunctionParams* ptr = (__LoadUiCameraAnimationSettings_FunctionParams*)(((long)stackalloc byte[959] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadUiCameraAnimationSettings_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->RowName), RowName);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->bFound = bFound;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadUiCameraAnimationSettings_NativeFunctionPtr, (void*)ptr);
		bFound = ptr->bFound;
		SUiCameraAnimationSettings result = new SUiCameraAnimationSettings((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadUiCameraAnimationSettings_NativeFunctionPtr), (void*)ptr, 1);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void LoadInteractionConfig(string inRow, UObject? __WorldContext, ref SInteractionConfig? ouConfig, ref bool outFound)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadInteractionConfig_FunctionParams* ptr = (__LoadInteractionConfig_FunctionParams*)(((long)stackalloc byte[479] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadInteractionConfig_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->inRow), inRow);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		if ((UnrealScriptStructProxy)(object)ouConfig != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SInteractionConfig.StaticStruct(), (nint)(&ptr->ouConfig), ((UnrealObject)ouConfig).NativePtr, 1, false);
		}
		ptr->outFound = outFound;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadInteractionConfig_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)ouConfig != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SInteractionConfig.StaticStruct(), ((UnrealObject)ouConfig).NativePtr, (nint)(&ptr->ouConfig), 1, false);
		}
		outFound = ptr->outFound;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadInteractionConfig_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static void LoadVisionInfo(string phantomId, UObject? __WorldContext, ref SVisionData? visionConfig, ref bool found)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadVisionInfo_FunctionParams* ptr = (__LoadVisionInfo_FunctionParams*)(((long)stackalloc byte[367] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadVisionInfo_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->phantomId), phantomId);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		if ((UnrealScriptStructProxy)(object)visionConfig != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SVisionData.StaticStruct(), (nint)(&ptr->visionConfig), ((UnrealObject)visionConfig).NativePtr, 1, false);
		}
		ptr->found = found;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadVisionInfo_NativeFunctionPtr, (void*)ptr);
		if ((UnrealScriptStructProxy)(object)visionConfig != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SVisionData.StaticStruct(), ((UnrealObject)visionConfig).NativePtr, (nint)(&ptr->visionConfig), 1, false);
		}
		found = ptr->found;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadVisionInfo_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static void LoadServerInfo(UObject? __WorldContext, ref TArray<SServerInfo>? NewParam)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadServerInfo_FunctionParams* ptr = (__LoadServerInfo_FunctionParams*)(((long)stackalloc byte[191] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadServerInfo_NativeFunctionPtr), (void*)ptr, 1);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		TArray<SServerInfo>? obj = NewParam;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<SServerInfo>(obj, (nint)(&ptr->NewParam));
		}
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadServerInfo_NativeFunctionPtr, (void*)ptr);
		TArray<SServerInfo>? obj2 = NewParam;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->NewParam));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadServerInfo_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static void LoadModelConfig(string Row, UObject? __WorldContext, ref bool bSucc, ref SModelConfig? result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__LoadModelConfig_FunctionParams* ptr = (__LoadModelConfig_FunctionParams*)(((long)stackalloc byte[2391] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadModelConfig_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->Row), Row);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->bSucc = bSucc;
		if ((UnrealScriptStructProxy)(object)result != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SModelConfig.StaticStruct(), (nint)(&ptr->result), ((UnrealObject)result).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __LoadModelConfig_NativeFunctionPtr, (void*)ptr);
		bSucc = ptr->bSucc;
		if ((UnrealScriptStructProxy)(object)result != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SModelConfig.StaticStruct(), ((UnrealObject)result).NativePtr, (nint)(&ptr->result), 1, false);
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__LoadModelConfig_NativeFunctionPtr), (void*)ptr, 1);
	}

	protected DataTableUtil_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
