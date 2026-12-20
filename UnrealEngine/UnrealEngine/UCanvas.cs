using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Canvas")]
[UnrealStructLayout(736, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 736)]
public class UCanvas : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.Canvas";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OrgX;

	internal static int __PropertyOffset_OrgY;

	internal static int __PropertyOffset_ClipX;

	internal static int __PropertyOffset_ClipY;

	internal static int __PropertyOffset_DrawColor;

	internal static int __PropertyOffset_bCenterX;

	internal static byte __PropertyMask_bCenterX;

	internal static int __PropertyOffset_bCenterY;

	internal static byte __PropertyMask_bCenterY;

	internal static int __PropertyOffset_bNoSmooth;

	internal static byte __PropertyMask_bNoSmooth;

	internal static int __PropertyOffset_SizeX;

	internal static int __PropertyOffset_SizeY;

	internal static int __PropertyOffset_ColorModulate;

	internal static int __PropertyOffset_DefaultTexture;

	internal static int __PropertyOffset_GradientTexture0;

	public unsafe float OrgX
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrgX);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrgX) = value;
		}
	}

	public unsafe float OrgY
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrgY);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrgY) = value;
		}
	}

	public unsafe float ClipX
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ClipX);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ClipX) = value;
		}
	}

	public unsafe float ClipY
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ClipY);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ClipY) = value;
		}
	}

	public unsafe FColor DrawColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_DrawColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_DrawColor) = value;
		}
	}

	public unsafe bool bCenterX
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCenterX) & __PropertyMask_bCenterX) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCenterX) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCenterX) & ~__PropertyMask_bCenterX) | (value ? __PropertyMask_bCenterX : 0));
		}
	}

	public unsafe bool bCenterY
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCenterY) & __PropertyMask_bCenterY) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCenterY) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCenterY) & ~__PropertyMask_bCenterY) | (value ? __PropertyMask_bCenterY : 0));
		}
	}

	public unsafe bool bNoSmooth
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNoSmooth) & __PropertyMask_bNoSmooth) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNoSmooth) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNoSmooth) & ~__PropertyMask_bNoSmooth) | (value ? __PropertyMask_bNoSmooth : 0));
		}
	}

	public unsafe int SizeX
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SizeX);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SizeX) = value;
		}
	}

	public unsafe int SizeY
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SizeY);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SizeY) = value;
		}
	}

	public unsafe FPlane ColorModulate
	{
		get
		{
			return *(FPlane*)(NativePtr + __PropertyOffset_ColorModulate);
		}
		set
		{
			*(FPlane*)(NativePtr + __PropertyOffset_ColorModulate) = value;
		}
	}

	public unsafe UTexture2D? DefaultTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_DefaultTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DefaultTexture), value);
		}
	}

	public unsafe UTexture2D? GradientTexture0
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_GradientTexture0));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_GradientTexture0), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCanvas()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCanvas(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public FVector K2_Project(FVector WorldLocation)
	{
		return __K2_Project_Internal(NativePtr, WorldLocation);
	}

	public void K2_DrawPolygon(UTexture? RenderTexture, FVector2D ScreenPosition, FVector2D? Radius = null, int NumberOfSides = 3, FLinearColor? RenderColor = null)
	{
		__K2_DrawPolygon_Internal(NativePtr, RenderTexture?.NativePtr ?? IntPtr.Zero, ScreenPosition, Radius ?? new FVector2D
		{
			X = 1f,
			Y = 1f
		}, NumberOfSides, RenderColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		});
	}

	public void K2_DrawMaterial(UMaterialInterface? RenderMaterial, FVector2D ScreenPosition, FVector2D ScreenSize, FVector2D CoordinatePosition, FVector2D? CoordinateSize = null, float Rotation = 0f, FVector2D? PivotPoint = null)
	{
		__K2_DrawMaterial_Internal(NativePtr, RenderMaterial?.NativePtr ?? IntPtr.Zero, ScreenPosition, ScreenSize, CoordinatePosition, CoordinateSize ?? new FVector2D
		{
			X = 1f,
			Y = 1f
		}, Rotation, PivotPoint ?? new FVector2D
		{
			X = 0.5f,
			Y = 0.5f
		});
	}

	public void K2_DrawLine(FVector2D ScreenPositionA = default(FVector2D), FVector2D ScreenPositionB = default(FVector2D), float Thickness = 1f, FLinearColor? RenderColor = null)
	{
		__K2_DrawLine_Internal(NativePtr, ScreenPositionA, ScreenPositionB, Thickness, RenderColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		});
	}

	public void K2_DrawBox(FVector2D ScreenPosition, FVector2D ScreenSize, float Thickness = 1f, FLinearColor? RenderColor = null)
	{
		__K2_DrawBox_Internal(NativePtr, ScreenPosition, ScreenSize, Thickness, RenderColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		});
	}

	public void K2_DrawBorder(UTexture? BorderTexture, UTexture? BackgroundTexture, UTexture? LeftBorderTexture, UTexture? RightBorderTexture, UTexture? TopBorderTexture, UTexture? BottomBorderTexture, FVector2D ScreenPosition, FVector2D ScreenSize, FVector2D CoordinatePosition, FVector2D? CoordinateSize = null, FLinearColor? RenderColor = null, FVector2D? BorderScale = null, FVector2D? BackgroundScale = null, float Rotation = 0f, FVector2D? PivotPoint = null, FVector2D CornerSize = default(FVector2D))
	{
		__K2_DrawBorder_Internal(NativePtr, BorderTexture?.NativePtr ?? IntPtr.Zero, BackgroundTexture?.NativePtr ?? IntPtr.Zero, LeftBorderTexture?.NativePtr ?? IntPtr.Zero, RightBorderTexture?.NativePtr ?? IntPtr.Zero, TopBorderTexture?.NativePtr ?? IntPtr.Zero, BottomBorderTexture?.NativePtr ?? IntPtr.Zero, ScreenPosition, ScreenSize, CoordinatePosition, CoordinateSize ?? new FVector2D
		{
			X = 1f,
			Y = 1f
		}, RenderColor ?? new FLinearColor
		{
			R = 1f,
			G = 1f,
			B = 1f,
			A = 1f
		}, BorderScale ?? new FVector2D
		{
			X = 0.1f,
			Y = 0.1f
		}, BackgroundScale ?? new FVector2D
		{
			X = 0.1f,
			Y = 0.1f
		}, Rotation, PivotPoint ?? new FVector2D
		{
			X = 0.5f,
			Y = 0.5f
		}, CornerSize);
	}

	public unsafe void K2_Deproject(FVector2D ScreenPosition, ref FVector WorldOrigin, ref FVector WorldDirection)
	{
		fixed (FVector* ptr = &WorldOrigin)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &WorldDirection)
			{
				void* ptr4 = ptr3;
				__K2_Deproject_Internal(NativePtr, ScreenPosition, ref WorldOrigin, ref WorldDirection);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __K2_Project_Internal(nint @this, FVector WorldLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_DrawPolygon_Internal(nint @this, nint RenderTexture, FVector2D ScreenPosition, FVector2D Radius, int NumberOfSides, FLinearColor RenderColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_DrawMaterial_Internal(nint @this, nint RenderMaterial, FVector2D ScreenPosition, FVector2D ScreenSize, FVector2D CoordinatePosition, FVector2D CoordinateSize, float Rotation, FVector2D PivotPoint);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_DrawLine_Internal(nint @this, FVector2D ScreenPositionA, FVector2D ScreenPositionB, float Thickness, FLinearColor RenderColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_DrawBox_Internal(nint @this, FVector2D ScreenPosition, FVector2D ScreenSize, float Thickness, FLinearColor RenderColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_DrawBorder_Internal(nint @this, nint BorderTexture, nint BackgroundTexture, nint LeftBorderTexture, nint RightBorderTexture, nint TopBorderTexture, nint BottomBorderTexture, FVector2D ScreenPosition, FVector2D ScreenSize, FVector2D CoordinatePosition, FVector2D CoordinateSize, FLinearColor RenderColor, FVector2D BorderScale, FVector2D BackgroundScale, float Rotation, FVector2D PivotPoint, FVector2D CornerSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_Deproject_Internal(nint @this, FVector2D ScreenPosition, ref FVector WorldOrigin, ref FVector WorldDirection);

	static UCanvas()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Canvas");
	}

	protected UCanvas(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
