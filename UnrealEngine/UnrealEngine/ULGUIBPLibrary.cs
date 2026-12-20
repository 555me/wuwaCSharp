using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIBPLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class ULGUIBPLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIBPLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIBPLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIBPLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static ULTweener? WidthTo(UUIItem? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WidthTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? UILocalPositionTo(UUIItem? target, FVector endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__UILocalPositionTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void TryInitUIActorsMap();

	public static ULTweener? StretchTopTo(UUIItem? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__StretchTopTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? StretchRightTo(UUIItem? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__StretchRightTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? StretchLeftTo(UUIItem? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__StretchLeftTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? StretchBottomTo(UUIItem? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__StretchBottomTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static void SortItemsWithFlattenHierarchyIndex(ref TArray<UUIItem>? Items, bool bUpSorted)
	{
		__SortItemsWithFlattenHierarchyIndex_Internal((Items ?? new TArray<UUIItem>()).NativePtr, bUpSorted);
	}

	public static TArray<AActor> SortActorsWithDistance(in TArray<AActor>? ActorList, AController? Controller)
	{
		return new TArray<AActor>(__SortActorsWithDistance_Internal((ActorList ?? new TArray<AActor>()).NativePtr, Controller?.NativePtr ?? IntPtr.Zero), null);
	}

	public static ULGUIPointerEventData? SimulationLineTraceOnCenterScreen(UObject? WorldContext, ref TArray<UUIItem>? TraceOnlyItems)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIPointerEventData>(__SimulationLineTraceOnCenterScreen_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, (TraceOnlyItems ?? new TArray<UUIItem>()).NativePtr));
	}

	public static ULGUIPointerEventData? SimulationLineTrace(in FVector2D Pos, UObject? WorldContext, ref TArray<UUIItem>? TraceOnlyItems)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIPointerEventData>(__SimulationLineTrace_Internal(in Pos, WorldContext?.NativePtr ?? IntPtr.Zero, (TraceOnlyItems ?? new TArray<UUIItem>()).NativePtr));
	}

	public void SetWorldUISceneRendering(bool Value)
	{
		__SetWorldUISceneRendering_Internal(NativePtr, Value);
	}

	public static void SetUIRenderable(UUIItem? UIItem, bool bNewRenderable)
	{
		__SetUIRenderable_Internal(UIItem?.NativePtr ?? IntPtr.Zero, bNewRenderable);
	}

	public static void SetUIHierarchyIndex(AActor? Target, int index)
	{
		__SetUIHierarchyIndex_Internal(Target?.NativePtr ?? IntPtr.Zero, index);
	}

	public static void SetUIAlpha(AActor? Target, float InAlpha)
	{
		__SetUIAlpha_Internal(Target?.NativePtr ?? IntPtr.Zero, InAlpha);
	}

	public static void SetUIActive(AActor? Target, bool Acitve)
	{
		__SetUIActive_Internal(Target?.NativePtr ?? IntPtr.Zero, Acitve);
	}

	public static void SetRootActorMemoryTag(UUIItem? UIItem, FName MemoryTag)
	{
		__SetRootActorMemoryTag_Internal(UIItem?.NativePtr ?? IntPtr.Zero, MemoryTag);
	}

	public static void SetLGUIUISceneRendering(AActor? Actor, bool IsUISceneRendering)
	{
		__SetLGUIUISceneRendering_Internal(Actor?.NativePtr ?? IntPtr.Zero, IsUISceneRendering);
	}

	public static void SetIsFullScreenUIRendering(UObject? WorldContextObject, bool Value)
	{
		__SetIsFullScreenUIRendering_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Value);
	}

	public static void SetGlobalBlurUIItem(UUIItem? UIItem, UWorld? World)
	{
		__SetGlobalBlurUIItem_Internal(UIItem?.NativePtr ?? IntPtr.Zero, World?.NativePtr ?? IntPtr.Zero);
	}

	public static void SetAllTextFont(UObject? WorldContext, ULGUIFontData_BaseObject? FontData)
	{
		__SetAllTextFont_Internal(WorldContext?.NativePtr ?? IntPtr.Zero, FontData?.NativePtr ?? IntPtr.Zero);
	}

	public static void RetainPrefabDiscreteSpriteAtlasesExtraRef(UPrefabAsset? PrefabAsset, ref TArray<FSoftObjectPath>? InAtlasSprites, ref TArray<FSoftObjectPath>? NotInAtlasSprites)
	{
		__RetainPrefabDiscreteSpriteAtlasesExtraRef_Internal(PrefabAsset?.NativePtr ?? IntPtr.Zero, (InAtlasSprites ?? new TArray<FSoftObjectPath>()).NativePtr, (NotInAtlasSprites ?? new TArray<FSoftObjectPath>()).NativePtr);
	}

	public static bool RetainDiscreteSpriteAtlasesExtraRef(in FSoftObjectPath? AtlasPath, ULGUISpriteData_BaseObject? Sprite)
	{
		return __RetainDiscreteSpriteAtlasesExtraRef_Internal((AtlasPath ?? new FSoftObjectPath()).NativePtr, Sprite?.NativePtr ?? IntPtr.Zero);
	}

	public static void ResetGlobalBlurUIItem(UWorld? World)
	{
		__ResetGlobalBlurUIItem_Internal(World?.NativePtr ?? IntPtr.Zero);
	}

	public static void RemoveInstanceComponent(AActor? Actor, UActorComponent? Component)
	{
		__RemoveInstanceComponent_Internal(Actor?.NativePtr ?? IntPtr.Zero, Component?.NativePtr ?? IntPtr.Zero);
	}

	public static void ReleaseDiscreteSpriteAtlasesExtraRef(in FSoftObjectPath? SpriteAtlas)
	{
		__ReleaseDiscreteSpriteAtlasesExtraRef_Internal((SpriteAtlas ?? new FSoftObjectPath()).NativePtr);
	}

	public static void ReleaseBatchDiscreteSpriteAtlasesExtraRef(in TArray<FSoftObjectPath>? InAtlasSprites)
	{
		__ReleaseBatchDiscreteSpriteAtlasesExtraRef_Internal((InAtlasSprites ?? new TArray<FSoftObjectPath>()).NativePtr);
	}

	public unsafe static void PrintUIItemLog(string Content, UUIItem? UIItem, int LogDepth = 5)
	{
		FString Content2 = FString.AllocTemp(Content);
		__PrintUIItemLog_Internal(in Content2, UIItem?.NativePtr ?? IntPtr.Zero, LogDepth);
		FString.NativeDestruct(&Content2);
	}

	public static ULTweener? PivotTo(UUIItem? target, FVector2D endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__PivotTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static AActor? LoadPrefabWithAsset(UObject? WorldContextObject, UPrefabAsset? PrefabAsset, USceneComponent? InParent)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__LoadPrefabWithAsset_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, PrefabAsset?.NativePtr ?? IntPtr.Zero, InParent?.NativePtr ?? IntPtr.Zero));
	}

	public static void LGUIExecuteInputAxis(FKey? inputKey, float value)
	{
		__LGUIExecuteInputAxis_Internal((inputKey ?? new FKey()).NativePtr, value);
	}

	public static void LGUIExecuteInputAction(FKey? inputKey, bool pressOrRelease)
	{
		__LGUIExecuteInputAction_Internal((inputKey ?? new FKey()).NativePtr, pressOrRelease);
	}

	public static void LGUIExecuteControllerInputAxis(FKey? inputKey, float value)
	{
		__LGUIExecuteControllerInputAxis_Internal((inputKey ?? new FKey()).NativePtr, value);
	}

	public static void LGUIExecuteControllerInputAction(FKey? inputKey, bool pressOrRelease)
	{
		__LGUIExecuteControllerInputAction_Internal((inputKey ?? new FKey()).NativePtr, pressOrRelease);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsInAudioEditMode();

	public static ULTweener? HeightTo(UUIItem? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__HeightTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static bool GetWorldUISceneRendering(UObject? WorldContextObject)
	{
		return __GetWorldUISceneRendering_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static FVector GetUIWorldPosForceUpdate(UUIItem? UIItem)
	{
		return __GetUIWorldPosForceUpdate_Internal(UIItem?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static UUIItem? GetUIItemWithRelativePath(UUIItem? ParentItem, string RelativePath)
	{
		FString RelativePath2 = FString.AllocTemp(RelativePath);
		UUIItem? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIItem>(__GetUIItemWithRelativePath_Internal(ParentItem?.NativePtr ?? IntPtr.Zero, in RelativePath2));
		FString.NativeDestruct(&RelativePath2);
		return orCreateUObjectByNativePointer;
	}

	public unsafe static UUIItem? GetUIItemWithPath(UObject? WorldContextObject, string FullItemPath)
	{
		FString FullItemPath2 = FString.AllocTemp(FullItemPath);
		UUIItem? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIItem>(__GetUIItemWithPath_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in FullItemPath2));
		FString.NativeDestruct(&FullItemPath2);
		return orCreateUObjectByNativePointer;
	}

	public static FVector2D GetUIItemPositionInViewPort(UObject? WorldContextObject, UUIItem? Item, bool bIsScaledByBPI = false)
	{
		return __GetUIItemPositionInViewPort_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Item?.NativePtr ?? IntPtr.Zero, bIsScaledByBPI);
	}

	public unsafe static UTexture2D? GetTexture2DFromImage(string ImagePath, int ImageFormatValue)
	{
		FString ImagePath2 = FString.AllocTemp(ImagePath);
		UTexture2D? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture2D>(__GetTexture2DFromImage_Internal(in ImagePath2, ImageFormatValue));
		FString.NativeDestruct(&ImagePath2);
		return orCreateUObjectByNativePointer;
	}

	public unsafe static long GetStringHashValue(string Str)
	{
		FString Str2 = FString.AllocTemp(Str);
		long result = __GetStringHashValue_Internal(in Str2);
		FString.NativeDestruct(&Str2);
		return result;
	}

	public unsafe static void GetSpriteUV(in FLGUISpriteInfo? SpriteInfo, ref float UV0X, ref float UV0Y, ref float UV3X, ref float UV3Y)
	{
		fixed (float* ptr = &UV0X)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &UV0Y)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &UV3X)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &UV3Y)
					{
						void* ptr8 = ptr7;
						__GetSpriteUV_Internal((SpriteInfo ?? new FLGUISpriteInfo()).NativePtr, ref UV0X, ref UV0Y, ref UV3X, ref UV3Y);
					}
				}
			}
		}
	}

	public unsafe static void GetSpriteSize(in FLGUISpriteInfo? SpriteInfo, ref int width, ref int height)
	{
		fixed (int* ptr = &width)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &height)
			{
				void* ptr4 = ptr3;
				__GetSpriteSize_Internal((SpriteInfo ?? new FLGUISpriteInfo()).NativePtr, ref width, ref height);
			}
		}
	}

	public unsafe static void GetSpriteBorderUV(in FLGUISpriteInfo? SpriteInfo, ref float borderUV0X, ref float borderUV0Y, ref float borderUV3X, ref float borderUV3Y)
	{
		fixed (float* ptr = &borderUV0X)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &borderUV0Y)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &borderUV3X)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &borderUV3Y)
					{
						void* ptr8 = ptr7;
						__GetSpriteBorderUV_Internal((SpriteInfo ?? new FLGUISpriteInfo()).NativePtr, ref borderUV0X, ref borderUV0Y, ref borderUV3X, ref borderUV3Y);
					}
				}
			}
		}
	}

	public unsafe static void GetSpriteBorderSize(in FLGUISpriteInfo? SpriteInfo, ref int borderLeft, ref int borderRight, ref int borderTop, ref int borderBottom)
	{
		fixed (int* ptr = &borderLeft)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &borderRight)
			{
				void* ptr4 = ptr3;
				fixed (int* ptr5 = &borderTop)
				{
					void* ptr6 = ptr5;
					fixed (int* ptr7 = &borderBottom)
					{
						void* ptr8 = ptr7;
						__GetSpriteBorderSize_Internal((SpriteInfo ?? new FLGUISpriteInfo()).NativePtr, ref borderLeft, ref borderRight, ref borderTop, ref borderBottom);
					}
				}
			}
		}
	}

	public static TArray<UUIItem> GetSortedItemsWithFlattenHierarchyIndex(in TArray<UUIItem>? Items, bool bUpSorted)
	{
		return new TArray<UUIItem>(__GetSortedItemsWithFlattenHierarchyIndex_Internal((Items ?? new TArray<UUIItem>()).NativePtr, bUpSorted), null);
	}

	public static FName GetRootActorMemoryTag(UUIItem? UIItem)
	{
		return __GetRootActorMemoryTag_Internal(UIItem?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static string GetRelativePathWithRoot(UUIItem? Target, UUIItem? Root)
	{
		return FString.ToStringAndDeleteNativePtr(__GetRelativePathWithRoot_Internal(Target?.NativePtr ?? IntPtr.Zero, Root?.NativePtr ?? IntPtr.Zero));
	}

	public static UUIItem? GetPrefabRoot(UUIItem? InUiItem)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIItem>(__GetPrefabRoot_Internal(InUiItem?.NativePtr ?? IntPtr.Zero));
	}

	public static TMap<FSoftObjectPath, ULGUISpriteData_BaseObject> GetPrefabRefDiscreteSpriteAtlases(UPrefabAsset? PrefabAsset)
	{
		return new TMap<FSoftObjectPath, ULGUISpriteData_BaseObject>(__GetPrefabRefDiscreteSpriteAtlases_Internal(PrefabAsset?.NativePtr ?? IntPtr.Zero), null);
	}

	public static FSoftObjectPath GetNotInDynamicAtlasDiscreteAtlas(ULGUISpriteData_BaseObject? SpriteData)
	{
		return new FSoftObjectPath(__GetNotInDynamicAtlasDiscreteAtlas_Internal(SpriteData?.NativePtr ?? IntPtr.Zero), null);
	}

	public unsafe static bool GetFullPathOfActor(UObject? WorldContextObject, AActor? Actor, ref string PathString)
	{
		FString PathString2 = FString.AllocTemp(PathString);
		bool result = __GetFullPathOfActor_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Actor?.NativePtr ?? IntPtr.Zero, ref PathString2);
		PathString = FString.ToString(in PathString2);
		FString.NativeDestruct(&PathString2);
		return result;
	}

	public static UActorComponent? GetCorrespondingEditorComponent(UActorComponent? PIEComponent, TSubclassOf<UActorComponent> ComponentClass)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(__GetCorrespondingEditorComponent_Internal(PIEComponent?.NativePtr ?? IntPtr.Zero, ComponentClass._NativePtr));
	}

	public static TArray<UActorComponent> GetComponentsInChildrenWithHirerarchyIndex(AUIBaseActor? InActor, TSubclassOf<UActorComponent> ComponentClass, bool IncludeSelf)
	{
		return new TArray<UActorComponent>(__GetComponentsInChildrenWithHirerarchyIndex_Internal(InActor?.NativePtr ?? IntPtr.Zero, ComponentClass._NativePtr, IncludeSelf), null);
	}

	public static TArray<UActorComponent> GetComponentsInChildren(AActor? InActor, TSubclassOf<UActorComponent> ComponentClass, bool IncludeSelf)
	{
		return new TArray<UActorComponent>(__GetComponentsInChildren_Internal(InActor?.NativePtr ?? IntPtr.Zero, ComponentClass._NativePtr, IncludeSelf), null);
	}

	public static UActorComponent? GetComponentInParent(AActor? InActor, TSubclassOf<UActorComponent> ComponentClass, bool IncludeSelf = true)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(__GetComponentInParent_Internal(InActor?.NativePtr ?? IntPtr.Zero, ComponentClass._NativePtr, IncludeSelf));
	}

	public static UActorComponent? GetComponentInChildren(AActor? InActor, TSubclassOf<UActorComponent> ComponentClass, bool IncludeSelf)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(__GetComponentInChildren_Internal(InActor?.NativePtr ?? IntPtr.Zero, ComponentClass._NativePtr, IncludeSelf));
	}

	public static TArray<AActor> GetAllAttachChildrenOfActor(AActor? Actor, bool bIncludeAllChildren = true)
	{
		return new TArray<AActor>(__GetAllAttachChildrenOfActor_Internal(Actor?.NativePtr ?? IntPtr.Zero, bIncludeAllChildren), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void FreeUnusedResourcesInRenderTargetPool();

	public static AActor? DuplicateActor(AActor? Target, USceneComponent? Parent)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__DuplicateActor_Internal(Target?.NativePtr ?? IntPtr.Zero, Parent?.NativePtr ?? IntPtr.Zero));
	}

	public static void DestroyActorWithHierarchy(AActor? Target, bool WithHierarchy = true)
	{
		__DestroyActorWithHierarchy_Internal(Target?.NativePtr ?? IntPtr.Zero, WithHierarchy);
	}

	public unsafe static bool DeleteFile(string Path)
	{
		FString Path2 = FString.AllocTemp(Path);
		bool result = __DeleteFile_Internal(in Path2);
		FString.NativeDestruct(&Path2);
		return result;
	}

	public static void DeleteActor(AActor? Target, bool WithHierarchy = true)
	{
		__DeleteActor_Internal(Target?.NativePtr ?? IntPtr.Zero, WithHierarchy);
	}

	public static UTexture2D? CreateTextureFromScreenShot(bool bContainsUI = true)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture2D>(__CreateTextureFromScreenShot_Internal(bContainsUI));
	}

	public unsafe static UTexture2D? CreateTexture2DFromPath(string ImagePath, string TextureName, int ImageFormatValue)
	{
		FString ImagePath2 = FString.AllocTemp(ImagePath);
		FString TextureName2 = FString.AllocTemp(TextureName);
		UTexture2D? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture2D>(__CreateTexture2DFromPath_Internal(in ImagePath2, in TextureName2, ImageFormatValue));
		FString.NativeDestruct(&ImagePath2);
		FString.NativeDestruct(&TextureName2);
		return orCreateUObjectByNativePointer;
	}

	public static UTexture2D? CreateTexture2DFromColors(int Width, int Height, in TArray<FColor>? Colors)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture2D>(__CreateTexture2DFromColors_Internal(Width, Height, (Colors ?? new TArray<FColor>()).NativePtr));
	}

	public static UTexture2D? CreateTexture2DFromBuffer(int startPositionX, int endPositionX, int startPositionY, int endPositionY)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture2D>(__CreateTexture2DFromBuffer_Internal(startPositionX, endPositionX, startPositionY, endPositionY));
	}

	public static void CopySequenceBindingFromParent(UUIItem? Target, in FSoftObjectPath? LevelSequencePath)
	{
		__CopySequenceBindingFromParent_Internal(Target?.NativePtr ?? IntPtr.Zero, (LevelSequencePath ?? new FSoftObjectPath()).NativePtr);
	}

	public static FVector2D ConvertWorldPosToLGUIPos(APlayerController? PlayerController, in FVectorDouble WorldPosition)
	{
		return __ConvertWorldPosToLGUIPos_Internal(PlayerController?.NativePtr ?? IntPtr.Zero, in WorldPosition);
	}

	public static ULTweener? ColorTo(UUIItem? target, FColor endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__ColorTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? ColorFrom(UUIItem? target, FColor startValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__ColorFrom_Internal(target?.NativePtr ?? IntPtr.Zero, startValue, duration, delay, ease));
	}

	public unsafe static void ClipBoardPaste(ref string Target)
	{
		FString Target2 = FString.AllocTemp(Target);
		__ClipBoardPaste_Internal(ref Target2);
		Target = FString.ToString(in Target2);
		FString.NativeDestruct(&Target2);
	}

	public unsafe static void ClipBoardCopy(string Str)
	{
		FString Str2 = FString.AllocTemp(Str);
		__ClipBoardCopy_Internal(in Str2);
		FString.NativeDestruct(&Str2);
	}

	public static void ClearInstanceComponents(AActor? Actor, bool bDestroyComponents)
	{
		__ClearInstanceComponents_Internal(Actor?.NativePtr ?? IntPtr.Zero, bDestroyComponents);
	}

	public static TArray<AActor> BatchDuplicateActors(AActor? Src, int Num, USceneComponent? Parent)
	{
		return new TArray<AActor>(__BatchDuplicateActors_Internal(Src?.NativePtr ?? IntPtr.Zero, Num, Parent?.NativePtr ?? IntPtr.Zero), null);
	}

	public static ULTweener? AnchorOffsetYTo(UUIItem? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__AnchorOffsetYTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? AnchorOffsetXTo(UUIItem? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__AnchorOffsetXTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? AnchorOffsetTo(UUIItem? target, FVector2D endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__AnchorOffsetTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? AlphaTo(UUIItem? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__AlphaTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? AlphaFrom(UUIItem? target, float startValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__AlphaFrom_Internal(target?.NativePtr ?? IntPtr.Zero, startValue, duration, delay, ease));
	}

	public static void AddInstanceComponent(AActor? Actor, UActorComponent? Component)
	{
		__AddInstanceComponent_Internal(Actor?.NativePtr ?? IntPtr.Zero, Component?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WidthTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __UILocalPositionTo_Internal(nint target, FVector endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __StretchTopTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __StretchRightTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __StretchLeftTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __StretchBottomTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SortItemsWithFlattenHierarchyIndex_Internal(nint Items, bool bUpSorted);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SortActorsWithDistance_Internal(nint ActorList, nint Controller);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SimulationLineTraceOnCenterScreen_Internal(nint WorldContext, nint TraceOnlyItems);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SimulationLineTrace_Internal(in FVector2D Pos, nint WorldContext, nint TraceOnlyItems);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldUISceneRendering_Internal(nint @this, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIRenderable_Internal(nint UIItem, bool bNewRenderable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIHierarchyIndex_Internal(nint Target, int index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIAlpha_Internal(nint Target, float InAlpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIActive_Internal(nint Target, bool Acitve);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRootActorMemoryTag_Internal(nint UIItem, FName MemoryTag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLGUIUISceneRendering_Internal(nint Actor, bool IsUISceneRendering);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsFullScreenUIRendering_Internal(nint WorldContextObject, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGlobalBlurUIItem_Internal(nint UIItem, nint World);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllTextFont_Internal(nint WorldContext, nint FontData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RetainPrefabDiscreteSpriteAtlasesExtraRef_Internal(nint PrefabAsset, nint InAtlasSprites, nint NotInAtlasSprites);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RetainDiscreteSpriteAtlasesExtraRef_Internal(nint AtlasPath, nint Sprite);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetGlobalBlurUIItem_Internal(nint World);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveInstanceComponent_Internal(nint Actor, nint Component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReleaseDiscreteSpriteAtlasesExtraRef_Internal(nint SpriteAtlas);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReleaseBatchDiscreteSpriteAtlasesExtraRef_Internal(nint InAtlasSprites);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PrintUIItemLog_Internal(in FString Content, nint UIItem, int LogDepth);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __PivotTo_Internal(nint target, FVector2D endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LoadPrefabWithAsset_Internal(nint WorldContextObject, nint PrefabAsset, nint InParent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LGUIExecuteInputAxis_Internal(nint inputKey, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LGUIExecuteInputAction_Internal(nint inputKey, bool pressOrRelease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LGUIExecuteControllerInputAxis_Internal(nint inputKey, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LGUIExecuteControllerInputAction_Internal(nint inputKey, bool pressOrRelease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __HeightTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetWorldUISceneRendering_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetUIWorldPosForceUpdate_Internal(nint UIItem);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetUIItemWithRelativePath_Internal(nint ParentItem, in FString RelativePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetUIItemWithPath_Internal(nint WorldContextObject, in FString FullItemPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetUIItemPositionInViewPort_Internal(nint WorldContextObject, nint Item, bool bIsScaledByBPI);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTexture2DFromImage_Internal(in FString ImagePath, int ImageFormatValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __GetStringHashValue_Internal(in FString Str);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetSpriteUV_Internal(nint SpriteInfo, ref float UV0X, ref float UV0Y, ref float UV3X, ref float UV3Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetSpriteSize_Internal(nint SpriteInfo, ref int width, ref int height);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetSpriteBorderUV_Internal(nint SpriteInfo, ref float borderUV0X, ref float borderUV0Y, ref float borderUV3X, ref float borderUV3Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetSpriteBorderSize_Internal(nint SpriteInfo, ref int borderLeft, ref int borderRight, ref int borderTop, ref int borderBottom);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSortedItemsWithFlattenHierarchyIndex_Internal(nint Items, bool bUpSorted);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetRootActorMemoryTag_Internal(nint UIItem);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetRelativePathWithRoot_Internal(nint Target, nint Root);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPrefabRoot_Internal(nint InUiItem);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPrefabRefDiscreteSpriteAtlases_Internal(nint PrefabAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNotInDynamicAtlasDiscreteAtlas_Internal(nint SpriteData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetFullPathOfActor_Internal(nint WorldContextObject, nint Actor, ref FString PathString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCorrespondingEditorComponent_Internal(nint PIEComponent, nint ComponentClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetComponentsInChildrenWithHirerarchyIndex_Internal(nint InActor, nint ComponentClass, bool IncludeSelf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetComponentsInChildren_Internal(nint InActor, nint ComponentClass, bool IncludeSelf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetComponentInParent_Internal(nint InActor, nint ComponentClass, bool IncludeSelf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetComponentInChildren_Internal(nint InActor, nint ComponentClass, bool IncludeSelf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAllAttachChildrenOfActor_Internal(nint Actor, bool bIncludeAllChildren);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __DuplicateActor_Internal(nint Target, nint Parent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyActorWithHierarchy_Internal(nint Target, bool WithHierarchy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DeleteFile_Internal(in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DeleteActor_Internal(nint Target, bool WithHierarchy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateTextureFromScreenShot_Internal(bool bContainsUI);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateTexture2DFromPath_Internal(in FString ImagePath, in FString TextureName, int ImageFormatValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateTexture2DFromColors_Internal(int Width, int Height, nint Colors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateTexture2DFromBuffer_Internal(int startPositionX, int endPositionX, int startPositionY, int endPositionY);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CopySequenceBindingFromParent_Internal(nint Target, nint LevelSequencePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __ConvertWorldPosToLGUIPos_Internal(nint PlayerController, in FVectorDouble WorldPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ColorTo_Internal(nint target, FColor endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ColorFrom_Internal(nint target, FColor startValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClipBoardPaste_Internal(ref FString Target);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClipBoardCopy_Internal(in FString Str);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearInstanceComponents_Internal(nint Actor, bool bDestroyComponents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __BatchDuplicateActors_Internal(nint Src, int Num, nint Parent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AnchorOffsetYTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AnchorOffsetXTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AnchorOffsetTo_Internal(nint target, FVector2D endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AlphaTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AlphaFrom_Internal(nint target, float startValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddInstanceComponent_Internal(nint Actor, nint Component);

	static ULGUIBPLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIBPLibrary");
	}

	protected ULGUIBPLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
