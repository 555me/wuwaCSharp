using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroInteractionEffect.KuroBushIEParameter")]
[UnrealStructLayout(72, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 72)]
public class FKuroBushIEParameter : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroInteractionEffect.KuroBushIEParameter";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SpawnCountScale;

	internal static int __PropertyOffset_SpawnSizeScale;

	internal static int __PropertyOffset_SpawnBoxExtent;

	internal static int __PropertyOffset_SpawnBoxOffset;

	internal static int __PropertyOffset_UVIndexBegin;

	internal static int __PropertyOffset_UVIndexEnd;

	internal static int __PropertyOffset_SoaringSpawnSizeScale;

	internal static int __PropertyOffset_SoaringSpawnCountScale;

	internal static int __PropertyOffset_SoaringSpeedScale;

	internal static int __PropertyOffset_SoaringLifeTimeScale;

	internal static int __PropertyOffset_TreeEffectTypeIndex;

	internal static int __PropertyOffset_BushEffectTypeIndex;

	internal static int __PropertyOffset_LeafTextureIndex;

	internal static int __PropertyOffset_LUTTextureIndex;

	public unsafe float SpawnCountScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpawnCountScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpawnCountScale) = value;
		}
	}

	public unsafe float SpawnSizeScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpawnSizeScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpawnSizeScale) = value;
		}
	}

	public unsafe FVector SpawnBoxExtent
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_SpawnBoxExtent);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_SpawnBoxExtent) = value;
		}
	}

	public unsafe FVector SpawnBoxOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_SpawnBoxOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_SpawnBoxOffset) = value;
		}
	}

	public unsafe int UVIndexBegin
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_UVIndexBegin);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_UVIndexBegin) = value;
		}
	}

	public unsafe int UVIndexEnd
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_UVIndexEnd);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_UVIndexEnd) = value;
		}
	}

	public unsafe float SoaringSpawnSizeScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SoaringSpawnSizeScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SoaringSpawnSizeScale) = value;
		}
	}

	public unsafe float SoaringSpawnCountScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SoaringSpawnCountScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SoaringSpawnCountScale) = value;
		}
	}

	public unsafe float SoaringSpeedScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SoaringSpeedScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SoaringSpeedScale) = value;
		}
	}

	public unsafe float SoaringLifeTimeScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SoaringLifeTimeScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SoaringLifeTimeScale) = value;
		}
	}

	public unsafe int TreeEffectTypeIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TreeEffectTypeIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TreeEffectTypeIndex) = value;
		}
	}

	public unsafe int BushEffectTypeIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BushEffectTypeIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BushEffectTypeIndex) = value;
		}
	}

	public unsafe int LeafTextureIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LeafTextureIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LeafTextureIndex) = value;
		}
	}

	public unsafe int LUTTextureIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LUTTextureIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LUTTextureIndex) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroInteractionEffect.KuroBushIEParameter", ref _ScriptStructPtr);
	}

	public FKuroBushIEParameter()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroBushIEParameter(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroBushIEParameter(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroBushIEParameter(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroBushIEParameter(Pointer, MemoryOwner);
	}
}
