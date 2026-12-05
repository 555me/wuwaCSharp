using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.GASBPLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UGASBPLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetAttributeValue_FunctionParams
	{
		[FieldOffset(0)]
		public nint AttributeSet;

		[FieldOffset(8)]
		public nint InStruct;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IterateStructAndAssignAttributeSet_FunctionParams
	{
		[FieldOffset(0)]
		public nint AttributeSet;

		[FieldOffset(8)]
		public nint Data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __AddDataTableRowByName_EditorOnly_FunctionParams
	{
		[FieldOffset(0)]
		public nint DataTable;

		[FieldOffset(8)]
		public FName Name;

		[FieldOffset(24)]
		public nint Data;

		[FieldOffset(32)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/KuroGAS.GASBPLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __SetAttributeValue_NativeFunctionPtr;

	private static nint __IterateStructAndAssignAttributeSet_NativeFunctionPtr;

	private static nint __AddDataTableRowByName_EditorOnly_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UGASBPLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGASBPLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static bool SetRootComponent(AActor? TargetActor, USceneComponent? NewRootComponent)
	{
		return __SetRootComponent_Internal(TargetActor?.NativePtr ?? IntPtr.Zero, NewRootComponent?.NativePtr ?? IntPtr.Zero);
	}

	public static void SetNeedSyncAttributes(in TSet<int>? SourceNeedSyncAttributes)
	{
		__SetNeedSyncAttributes_Internal((SourceNeedSyncAttributes ?? new TSet<int>()).NativeSetPtr);
	}

	[SkipLocalsInit]
	public unsafe static void SetAttributeValue(UBaseAttributeSet? AttributeSet, UStruct? InStruct)
	{
		__SetAttributeValue_FunctionParams* ptr = (__SetAttributeValue_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetAttributeValue_NativeFunctionPtr, ptr);
		ptr->AttributeSet = AttributeSet?.NativePtr ?? IntPtr.Zero;
		ptr->InStruct = InStruct?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetAttributeValue_NativeFunctionPtr, ptr);
	}

	public static void RemoveTagFromActor(UAbilitySystemComponent? Asc, int InTagHash, int MarkTagHash)
	{
		__RemoveTagFromActor_Internal(Asc?.NativePtr ?? IntPtr.Zero, InTagHash, MarkTagHash);
	}

	public static void RemoveBuffByTagFromActor(UAbilitySystemComponent? Asc, int InTagHash, int MarkTagHash)
	{
		__RemoveBuffByTagFromActor_Internal(Asc?.NativePtr ?? IntPtr.Zero, InTagHash, MarkTagHash);
	}

	public static void RemoveAllGameplayEffects(UAbilitySystemComponent? ASC)
	{
		__RemoveAllGameplayEffects_Internal(ASC?.NativePtr ?? IntPtr.Zero);
	}

	public static void RemoveAllDurationGameplayEffects(UAbilitySystemComponent? ASC)
	{
		__RemoveAllDurationGameplayEffects_Internal(ASC?.NativePtr ?? IntPtr.Zero);
	}

	public static bool RemoveActiveBuff(UAbilitySystemComponent? Asc, int HandleId, int StacksToRemove)
	{
		return __RemoveActiveBuff_Internal(Asc?.NativePtr ?? IntPtr.Zero, HandleId, StacksToRemove);
	}

	public static FGameplayTagContainer MakeGameplayTagContainerFromTagHash(int TagHash)
	{
		return new FGameplayTagContainer(__MakeGameplayTagContainerFromTagHash_Internal(TagHash), null);
	}

	[SkipLocalsInit]
	public unsafe static void IterateStructAndAssignAttributeSet(UBaseAttributeSet? AttributeSet, UStruct? Data)
	{
		__IterateStructAndAssignAttributeSet_FunctionParams* ptr = (__IterateStructAndAssignAttributeSet_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IterateStructAndAssignAttributeSet_NativeFunctionPtr, ptr);
		ptr->AttributeSet = AttributeSet?.NativePtr ?? IntPtr.Zero;
		ptr->Data = Data?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IterateStructAndAssignAttributeSet_NativeFunctionPtr, ptr);
	}

	public static bool IsActiveGameplayEffectInhibited(FActiveGameplayEffectHandle? ActiveHandle)
	{
		return __IsActiveGameplayEffectInhibited_Internal((ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsActiveBuffInhibited(int HandleId);

	public unsafe static string GetUglyTag(string Str)
	{
		FString Str2 = FString.AllocTemp(Str);
		string result = FString.ToStringAndDeleteNativePtr(__GetUglyTag_Internal(in Str2));
		FString.NativeDestruct(&Str2);
		return result;
	}

	public static void GetOwnedGameplayTags(UAbilitySystemComponent? ASC, ref FGameplayTagContainer? TargetContainer)
	{
		__GetOwnedGameplayTags_Internal(ASC?.NativePtr ?? IntPtr.Zero, (TargetContainer ?? new FGameplayTagContainer()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long GetNetworkGameplayTagNodeIndexHash();

	public static void GetGameplayTags(ref TMap<int, FGameplayTag>? Tags)
	{
		__GetGameplayTags_Internal((Tags ?? new TMap<int, FGameplayTag>()).NativeMapPtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetGameplayTagId(in FGameplayTag Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FGameplayTag GetGameplayTagFromTagHash(int TagHash);

	public static void GetGameplayCueNotify(in FGameplayTag GameplayTag, ref FSoftObjectPath? OutSoftObjectPath)
	{
		__GetGameplayCueNotify_Internal(in GameplayTag, (OutSoftObjectPath ?? new FSoftObjectPath()).NativePtr);
	}

	public unsafe static string GetGameplayAbilitySystemActivatableAbilitiesDebugString(UAbilitySystemComponent? ASC)
	{
		return FString.ToStringAndDeleteNativePtr(__GetGameplayAbilitySystemActivatableAbilitiesDebugString_Internal(ASC?.NativePtr ?? IntPtr.Zero));
	}

	public static FActiveGameplayEffectHandle GetGameplayAbilitySourceGE(UGameplayAbility? GameplayAbility)
	{
		return new FActiveGameplayEffectHandle(__GetGameplayAbilitySourceGE_Internal(GameplayAbility?.NativePtr ?? IntPtr.Zero), null);
	}

	public static FName GetAssetPath(UObject? Object)
	{
		return __GetAssetPath_Internal(Object?.NativePtr ?? IntPtr.Zero);
	}

	public static void GetAllTagsByParentTags(UAbilitySystemComponent? ASC, in FGameplayTag Query, ref FGameplayTagContainer? Result)
	{
		__GetAllTagsByParentTags_Internal(ASC?.NativePtr ?? IntPtr.Zero, in Query, (Result ?? new FGameplayTagContainer()).NativePtr);
	}

	public static int GetActiveGameplayEffectServerId(FActiveGameplayEffectHandle? ActiveHandle)
	{
		return __GetActiveGameplayEffectServerId_Internal((ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr);
	}

	public static float GetActiveGameplayEffectPeriod(FActiveGameplayEffectHandle? ActiveHandle)
	{
		return __GetActiveGameplayEffectPeriod_Internal((ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr);
	}

	public static float GetActiveGameplayEffectHandleLevel(in FActiveGameplayEffectHandle? Handle)
	{
		return __GetActiveGameplayEffectHandleLevel_Internal((Handle ?? new FActiveGameplayEffectHandle()).NativePtr);
	}

	public static AActor? GetActiveGameplayEffectHandleInstigator(in FActiveGameplayEffectHandle? Handle)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetActiveGameplayEffectHandleInstigator_Internal((Handle ?? new FActiveGameplayEffectHandle()).NativePtr));
	}

	public static long GetActiveGameplayEffectHandleGeId(in FActiveGameplayEffectHandle? Handle)
	{
		return __GetActiveGameplayEffectHandleGeId_Internal((Handle ?? new FActiveGameplayEffectHandle()).NativePtr);
	}

	public static FGameplayTagContainer GetActiveGameplayEffectGrantedTags(FActiveGameplayEffectHandle? ActiveHandle)
	{
		return new FGameplayTagContainer(__GetActiveGameplayEffectGrantedTags_Internal((ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr), null);
	}

	public unsafe static string GetActiveGameplayEffectDebugString(FActiveGameplayEffectHandle? ActiveHandle)
	{
		return FString.ToStringAndDeleteNativePtr(__GetActiveGameplayEffectDebugString_Internal((ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr));
	}

	public static FGameplayTagContainer GetActiveGameplayEffectAssetTags(FActiveGameplayEffectHandle? ActiveHandle)
	{
		return new FGameplayTagContainer(__GetActiveGameplayEffectAssetTags_Internal((ActiveHandle ?? new FActiveGameplayEffectHandle()).NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetActiveBuffTotalDuration(int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetActiveBuffStackCount(int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetActiveBuffServerId(int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetActiveBuffRemainingDuration(int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetActiveBuffPeriod(int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetActiveBuffLevel(int HandleId);

	public static AActor? GetActiveBuffInstigator(int HandleId)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetActiveBuffInstigator_Internal(HandleId));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long GetActiveBuffId(int HandleId);

	public static FGameplayTagContainer GetActiveBuffGrantedTags(int HandleId)
	{
		return new FGameplayTagContainer(__GetActiveBuffGrantedTags_Internal(HandleId), null);
	}

	public unsafe static string GetActiveBuffDebugString(int HandleId)
	{
		return FString.ToStringAndDeleteNativePtr(__GetActiveBuffDebugString_Internal(HandleId));
	}

	public unsafe static string GetActiveBuffDebugAttributeString(int HandleId)
	{
		return FString.ToStringAndDeleteNativePtr(__GetActiveBuffDebugAttributeString_Internal(HandleId));
	}

	public static FGameplayTagContainer GetActiveBuffAssetTags(int HandleId)
	{
		return new FGameplayTagContainer(__GetActiveBuffAssetTags_Internal(HandleId), null);
	}

	public unsafe static int FnvHash(string Str)
	{
		FString Str2 = FString.AllocTemp(Str);
		int result = __FnvHash_Internal(in Str2);
		FString.NativeDestruct(&Str2);
		return result;
	}

	public unsafe static TArray<FAssetData> FindAllBlueprintAsset(FName BaseClassName, string Path = "/Game")
	{
		FString Path2 = FString.AllocTemp(Path);
		TArray<FAssetData> result = new TArray<FAssetData>(__FindAllBlueprintAsset_Internal(BaseClassName, in Path2), null);
		FString.NativeDestruct(&Path2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EnsureGameplayTagDataTableLoaded();

	public static int AddTagToActor(UAbilitySystemComponent? Asc, int InTagHash, int MarkTagHash)
	{
		return __AddTagToActor_Internal(Asc?.NativePtr ?? IntPtr.Zero, InTagHash, MarkTagHash);
	}

	public static void AddGameplayTag(ref FGameplayTagContainer? TagContainer, int TagHash)
	{
		__AddGameplayTag_Internal((TagContainer ?? new FGameplayTagContainer()).NativePtr, TagHash);
	}

	[SkipLocalsInit]
	public unsafe static bool AddDataTableRowByName_EditorOnly(UDataTable? DataTable, FName Name, UStruct? Data)
	{
		__AddDataTableRowByName_EditorOnly_FunctionParams* ptr = (__AddDataTableRowByName_EditorOnly_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddDataTableRowByName_EditorOnly_NativeFunctionPtr, ptr);
		ptr->DataTable = DataTable?.NativePtr ?? IntPtr.Zero;
		ptr->Name = Name;
		ptr->Data = Data?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AddDataTableRowByName_EditorOnly_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetRootComponent_Internal(nint TargetActor, nint NewRootComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNeedSyncAttributes_Internal(nint SourceNeedSyncAttributes);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveTagFromActor_Internal(nint Asc, int InTagHash, int MarkTagHash);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveBuffByTagFromActor_Internal(nint Asc, int InTagHash, int MarkTagHash);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveAllGameplayEffects_Internal(nint ASC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveAllDurationGameplayEffects_Internal(nint ASC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveActiveBuff_Internal(nint Asc, int HandleId, int StacksToRemove);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MakeGameplayTagContainerFromTagHash_Internal(int TagHash);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsActiveGameplayEffectInhibited_Internal(nint ActiveHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetUglyTag_Internal(in FString Str);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetOwnedGameplayTags_Internal(nint ASC, nint TargetContainer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetGameplayTags_Internal(nint Tags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetGameplayCueNotify_Internal(in FGameplayTag GameplayTag, nint OutSoftObjectPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetGameplayAbilitySystemActivatableAbilitiesDebugString_Internal(nint ASC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGameplayAbilitySourceGE_Internal(nint GameplayAbility);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetAssetPath_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllTagsByParentTags_Internal(nint ASC, in FGameplayTag Query, nint Result);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetActiveGameplayEffectServerId_Internal(nint ActiveHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetActiveGameplayEffectPeriod_Internal(nint ActiveHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetActiveGameplayEffectHandleLevel_Internal(nint Handle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActiveGameplayEffectHandleInstigator_Internal(nint Handle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __GetActiveGameplayEffectHandleGeId_Internal(nint Handle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActiveGameplayEffectGrantedTags_Internal(nint ActiveHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetActiveGameplayEffectDebugString_Internal(nint ActiveHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActiveGameplayEffectAssetTags_Internal(nint ActiveHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActiveBuffInstigator_Internal(int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActiveBuffGrantedTags_Internal(int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetActiveBuffDebugString_Internal(int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetActiveBuffDebugAttributeString_Internal(int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActiveBuffAssetTags_Internal(int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __FnvHash_Internal(in FString Str);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindAllBlueprintAsset_Internal(FName BaseClassName, in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AddTagToActor_Internal(nint Asc, int InTagHash, int MarkTagHash);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddGameplayTag_Internal(nint TagContainer, int TagHash);

	static UGASBPLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.GASBPLibrary");
	}

	protected UGASBPLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
