using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNvClothPlacement")]
[UnrealStructLayout(1512, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1512)]
public class AKuroNvClothPlacement : AKuroGameBudgetBlueprintActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNvClothPlacement";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bUseRandomWind;

	internal static int __PropertyOffset_RandomWindFrequency;

	internal static int __PropertyOffset_RandomWindStrength;

	internal static int __PropertyOffset_bUseValidBound;

	internal static int __PropertyOffset_ValidBound;

	internal static int __PropertyOffset_bDrawDebugSelfCollision;

	internal static int __PropertyOffset_DrawDebugSelfCollisionColor;

	public unsafe bool bUseRandomWind
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseRandomWind);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseRandomWind) = value;
		}
	}

	public unsafe float RandomWindFrequency
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RandomWindFrequency);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RandomWindFrequency) = value;
		}
	}

	public unsafe float RandomWindStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RandomWindStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RandomWindStrength) = value;
		}
	}

	public unsafe bool bUseValidBound
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseValidBound);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseValidBound) = value;
		}
	}

	public unsafe FBoxSphereBounds ValidBound
	{
		get
		{
			return *(FBoxSphereBounds*)(NativePtr + __PropertyOffset_ValidBound);
		}
		set
		{
			*(FBoxSphereBounds*)(NativePtr + __PropertyOffset_ValidBound) = value;
		}
	}

	public unsafe bool bDrawDebugSelfCollision
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDrawDebugSelfCollision);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDrawDebugSelfCollision) = value;
		}
	}

	public unsafe FLinearColor DrawDebugSelfCollisionColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_DrawDebugSelfCollisionColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_DrawDebugSelfCollisionColor) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroNvClothPlacement()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroNvClothPlacement(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetEnabled(bool Enable)
	{
		__SetEnabled_Internal(NativePtr, Enable);
	}

	public bool IsEnabled()
	{
		return __IsEnabled_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnabled_Internal(nint @this, bool Enable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsEnabled_Internal(nint @this);

	static AKuroNvClothPlacement()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroNvClothPlacement");
	}

	protected AKuroNvClothPlacement(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
