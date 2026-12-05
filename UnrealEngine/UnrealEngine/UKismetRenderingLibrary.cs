using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.KismetRenderingLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKismetRenderingLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.KismetRenderingLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKismetRenderingLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKismetRenderingLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void SetCastInsetShadowForAllAttachments(UPrimitiveComponent? PrimitiveComponent, bool bCastInsetShadow, bool bLightAttachmentsAsGroup)
	{
		__SetCastInsetShadowForAllAttachments_Internal(PrimitiveComponent?.NativePtr ?? IntPtr.Zero, bCastInsetShadow, bLightAttachmentsAsGroup);
	}

	public static void ReleaseRenderTarget2D(UTextureRenderTarget2D? TextureRenderTarget)
	{
		__ReleaseRenderTarget2D_Internal(TextureRenderTarget?.NativePtr ?? IntPtr.Zero);
	}

	public static FColor ReadRenderTargetUV(UObject? WorldContextObject, UTextureRenderTarget2D? TextureRenderTarget, float U, float V)
	{
		return __ReadRenderTargetUV_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, TextureRenderTarget?.NativePtr ?? IntPtr.Zero, U, V);
	}

	public static FLinearColor ReadRenderTargetRawUV(UObject? WorldContextObject, UTextureRenderTarget2D? TextureRenderTarget, float U, float V)
	{
		return __ReadRenderTargetRawUV_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, TextureRenderTarget?.NativePtr ?? IntPtr.Zero, U, V);
	}

	public static FLinearColor ReadRenderTargetRawPixel(UObject? WorldContextObject, UTextureRenderTarget2D? TextureRenderTarget, int X, int Y, bool bAllowHDR = false)
	{
		return __ReadRenderTargetRawPixel_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, TextureRenderTarget?.NativePtr ?? IntPtr.Zero, X, Y, bAllowHDR);
	}

	public static FColor ReadRenderTargetPixel(UObject? WorldContextObject, UTextureRenderTarget2D? TextureRenderTarget, int X, int Y)
	{
		return __ReadRenderTargetPixel_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, TextureRenderTarget?.NativePtr ?? IntPtr.Zero, X, Y);
	}

	public static FSkelMeshSkinWeightInfo MakeSkinWeightInfo(int Bone0, byte Weight0, int Bone1, byte Weight1, int Bone2, byte Weight2, int Bone3, byte Weight3)
	{
		return new FSkelMeshSkinWeightInfo(__MakeSkinWeightInfo_Internal(Bone0, Weight0, Bone1, Weight1, Bone2, Weight2, Bone3, Weight3), null);
	}

	public static void KuroDrawMaterialToRenderTarget(UObject? WorldContextObject, UTextureRenderTarget2D? TextureRenderTarget, UMaterialInterface? Material)
	{
		__KuroDrawMaterialToRenderTarget_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, TextureRenderTarget?.NativePtr ?? IntPtr.Zero, Material?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsSupportedAFME();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsAFMEValid();

	public unsafe static UTexture2D? ImportFileAsTexture2D(UObject? WorldContextObject, string Filename)
	{
		FString Filename2 = FString.AllocTemp(Filename);
		UTexture2D? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture2D>(__ImportFileAsTexture2D_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Filename2));
		FString.NativeDestruct(&Filename2);
		return orCreateUObjectByNativePointer;
	}

	public static UTexture2D? ImportBufferAsTexture2D(UObject? WorldContextObject, in TArray<byte>? Buffer)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture2D>(__ImportBufferAsTexture2D_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (Buffer ?? new TArray<byte>()).NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetNumDrawPrimitives();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetNumDrawCalls();

	public unsafe static void ExportTexture2D(UObject? WorldContextObject, UTexture2D? Texture, string FilePath, string FileName)
	{
		FString FilePath2 = FString.AllocTemp(FilePath);
		FString FileName2 = FString.AllocTemp(FileName);
		__ExportTexture2D_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Texture?.NativePtr ?? IntPtr.Zero, in FilePath2, in FileName2);
		FString.NativeDestruct(&FilePath2);
		FString.NativeDestruct(&FileName2);
	}

	public unsafe static void ExportRenderTarget(UObject? WorldContextObject, UTextureRenderTarget2D? TextureRenderTarget, string FilePath, string FileName)
	{
		FString FilePath2 = FString.AllocTemp(FilePath);
		FString FileName2 = FString.AllocTemp(FileName);
		__ExportRenderTarget_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, TextureRenderTarget?.NativePtr ?? IntPtr.Zero, in FilePath2, in FileName2);
		FString.NativeDestruct(&FilePath2);
		FString.NativeDestruct(&FileName2);
	}

	public static void DrawMaterialToRenderTarget(UObject? WorldContextObject, UTextureRenderTarget2D? TextureRenderTarget, UMaterialInterface? Material)
	{
		__DrawMaterialToRenderTarget_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, TextureRenderTarget?.NativePtr ?? IntPtr.Zero, Material?.NativePtr ?? IntPtr.Zero);
	}

	public static UTextureRenderTarget2D? CreateRenderTarget2D(UObject? WorldContextObject, int Width = 256, int Height = 256, ETextureRenderTargetFormat Format = ETextureRenderTargetFormat.RTF_RGBA16f, FLinearColor? ClearColor = null, bool bAutoGenerateMipMaps = false)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTextureRenderTarget2D>(__CreateRenderTarget2D_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Width, Height, Format, ClearColor ?? new FLinearColor
		{
			R = 0f,
			G = 0f,
			B = 0f,
			A = 1f
		}, bAutoGenerateMipMaps));
	}

	public static void ConvertRenderTargetToTexture2DEditorOnly(UObject? WorldContextObject, UTextureRenderTarget2D? RenderTarget, UTexture2D? Texture)
	{
		__ConvertRenderTargetToTexture2DEditorOnly_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, RenderTarget?.NativePtr ?? IntPtr.Zero, Texture?.NativePtr ?? IntPtr.Zero);
	}

	public static void ClearRenderTarget2D(UObject? WorldContextObject, UTextureRenderTarget2D? TextureRenderTarget, FLinearColor? ClearColor = null)
	{
		__ClearRenderTarget2D_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, TextureRenderTarget?.NativePtr ?? IntPtr.Zero, ClearColor ?? new FLinearColor
		{
			R = 0f,
			G = 0f,
			B = 0f,
			A = 1f
		});
	}

	public unsafe static void BreakSkinWeightInfo(FSkelMeshSkinWeightInfo? InWeight, ref int Bone0, ref byte Weight0, ref int Bone1, ref byte Weight1, ref int Bone2, ref byte Weight2, ref int Bone3, ref byte Weight3)
	{
		fixed (int* ptr = &Bone0)
		{
			void* ptr2 = ptr;
			fixed (byte* ptr3 = &Weight0)
			{
				void* ptr4 = ptr3;
				fixed (int* ptr5 = &Bone1)
				{
					void* ptr6 = ptr5;
					fixed (byte* ptr7 = &Weight1)
					{
						void* ptr8 = ptr7;
						fixed (int* ptr9 = &Bone2)
						{
							void* ptr10 = ptr9;
							fixed (byte* ptr11 = &Weight2)
							{
								void* ptr12 = ptr11;
								fixed (int* ptr13 = &Bone3)
								{
									void* ptr14 = ptr13;
									fixed (byte* ptr15 = &Weight3)
									{
										void* ptr16 = ptr15;
										__BreakSkinWeightInfo_Internal((InWeight ?? new FSkelMeshSkinWeightInfo()).NativePtr, ref Bone0, ref Weight0, ref Bone1, ref Weight1, ref Bone2, ref Weight2, ref Bone3, ref Weight3);
									}
								}
							}
						}
					}
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastInsetShadowForAllAttachments_Internal(nint PrimitiveComponent, bool bCastInsetShadow, bool bLightAttachmentsAsGroup);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReleaseRenderTarget2D_Internal(nint TextureRenderTarget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor __ReadRenderTargetUV_Internal(nint WorldContextObject, nint TextureRenderTarget, float U, float V);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor __ReadRenderTargetRawUV_Internal(nint WorldContextObject, nint TextureRenderTarget, float U, float V);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor __ReadRenderTargetRawPixel_Internal(nint WorldContextObject, nint TextureRenderTarget, int X, int Y, bool bAllowHDR);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor __ReadRenderTargetPixel_Internal(nint WorldContextObject, nint TextureRenderTarget, int X, int Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MakeSkinWeightInfo_Internal(int Bone0, byte Weight0, int Bone1, byte Weight1, int Bone2, byte Weight2, int Bone3, byte Weight3);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroDrawMaterialToRenderTarget_Internal(nint WorldContextObject, nint TextureRenderTarget, nint Material);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ImportFileAsTexture2D_Internal(nint WorldContextObject, in FString Filename);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ImportBufferAsTexture2D_Internal(nint WorldContextObject, nint Buffer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExportTexture2D_Internal(nint WorldContextObject, nint Texture, in FString FilePath, in FString FileName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExportRenderTarget_Internal(nint WorldContextObject, nint TextureRenderTarget, in FString FilePath, in FString FileName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DrawMaterialToRenderTarget_Internal(nint WorldContextObject, nint TextureRenderTarget, nint Material);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateRenderTarget2D_Internal(nint WorldContextObject, int Width, int Height, TEnumAsByte<ETextureRenderTargetFormat> Format, FLinearColor ClearColor, bool bAutoGenerateMipMaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ConvertRenderTargetToTexture2DEditorOnly_Internal(nint WorldContextObject, nint RenderTarget, nint Texture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearRenderTarget2D_Internal(nint WorldContextObject, nint TextureRenderTarget, FLinearColor ClearColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakSkinWeightInfo_Internal(nint InWeight, ref int Bone0, ref byte Weight0, ref int Bone1, ref byte Weight1, ref int Bone2, ref byte Weight2, ref int Bone3, ref byte Weight3);

	static UKismetRenderingLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.KismetRenderingLibrary");
	}

	protected UKismetRenderingLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
