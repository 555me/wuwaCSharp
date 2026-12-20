using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroEffectSpecData")]
[UnrealStructLayout(24, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FKuroEffectSpecData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplay.KuroEffectSpecData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Id;

	internal static int __PropertyOffset_SpecType;

	internal static int __PropertyOffset_EffectRegularType;

	internal static int __PropertyOffset_LifeTime;

	public unsafe int Id
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Id);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Id) = value;
		}
	}

	public unsafe byte SpecType
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_SpecType);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_SpecType) = value;
		}
	}

	public unsafe byte EffectRegularType
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_EffectRegularType);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_EffectRegularType) = value;
		}
	}

	public unsafe float LifeTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LifeTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LifeTime) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.KuroEffectSpecData", ref _ScriptStructPtr);
	}

	public FKuroEffectSpecData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroEffectSpecData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroEffectSpecData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroEffectSpecData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroEffectSpecData(Pointer, MemoryOwner);
	}
}
