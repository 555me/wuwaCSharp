using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Parkour;

[UnrealObjectPath("/Game/Aki/Data/Parkour/SParkourConfig.SParkourConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SParkourConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Parkour/SParkourConfig.SParkourConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ConfigName;

	internal static int __PropertyOffset_IstoStart;

	internal static int __PropertyOffset_IsRequireToEnd;

	internal static int __PropertyOffset_CheckPointsRequire;

	internal static int __PropertyOffset_CheckPointResource;

	internal static int __PropertyOffset_CheckPointsDestroyRes;

	internal static int __PropertyOffset_StartResource;

	internal static int __PropertyOffset_EndResource;

	internal static int __PropertyOffset_DefaultBuffId;

	internal static int __PropertyOffset_DefaultModifiedTime;

	public unsafe FName ConfigName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfigName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfigName), value);
		}
	}

	public unsafe bool IstoStart
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IstoStart);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IstoStart) = value;
		}
	}

	public unsafe bool IsRequireToEnd
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRequireToEnd);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRequireToEnd) = value;
		}
	}

	public unsafe int CheckPointsRequire
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckPointsRequire);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckPointsRequire) = value;
		}
	}

	public TSoftObjectPtr<UEffectModelBase> CheckPointResource
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_CheckPointResource, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CheckPointResource, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelBase> CheckPointsDestroyRes
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_CheckPointsDestroyRes, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CheckPointsDestroyRes, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelBase> StartResource
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_StartResource, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_StartResource, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelBase> EndResource
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_EndResource, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_EndResource, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float DefaultBuffId
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultBuffId);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultBuffId) = value;
		}
	}

	public unsafe float DefaultModifiedTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultModifiedTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultModifiedTime) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Parkour/SParkourConfig.SParkourConfig", ref _ScriptStructPtr));
	}

	public SParkourConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SParkourConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SParkourConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SParkourConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SParkourConfig(Pointer, MemoryOwner);
	}
}
