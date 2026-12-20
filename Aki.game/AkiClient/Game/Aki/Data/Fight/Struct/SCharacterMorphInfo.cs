using System;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Fight.Struct;

[UnrealObjectPath("/Game/Aki/Data/Fight/Struct/SCharacterMorphInfo.SCharacterMorphInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCharacterMorphInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/Struct/SCharacterMorphInfo.SCharacterMorphInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ModelId;

	internal static int __PropertyOffset_PartHitEffect;

	internal static int __PropertyOffset_DtBaseMovementSetting;

	internal static int __PropertyOffset_DtCameraConfig;

	internal static int __PropertyOffset_InputComponentClass;

	private FSoftClassPath? _InputComponentClass;

	internal static int __PropertyOffset_ComponentFloatParams;

	private TMap<string, float>? _ComponentFloatParams;

	internal static int __PropertyOffset_ComponentVectorParams;

	private TMap<string, FVector>? _ComponentVectorParams;

	internal static int __PropertyOffset_ComponentStringParams;

	private TMap<string, string>? _ComponentStringParams;

	internal static int __PropertyOffset_MontageSubPathNames;

	private TArray<string>? _MontageSubPathNames;

	internal static int __PropertyOffset_BpInputMap;

	private TMap<TEnumAsByte<ECharacterLoadType>, FSoftClassPath>? _BpInputMap;

	public unsafe int ModelId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModelId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ModelId) = value;
		}
	}

	public TSoftObjectPtr<UPrimaryDataAsset> PartHitEffect
	{
		get
		{
			return new TSoftObjectPtr<UPrimaryDataAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_PartHitEffect, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_PartHitEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UDataTable> DtBaseMovementSetting
	{
		get
		{
			return new TSoftObjectPtr<UDataTable>(((UnrealObject)this).NativePtr + __PropertyOffset_DtBaseMovementSetting, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_DtBaseMovementSetting, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UDataTable> DtCameraConfig
	{
		get
		{
			return new TSoftObjectPtr<UDataTable>(((UnrealObject)this).NativePtr + __PropertyOffset_DtCameraConfig, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_DtCameraConfig, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public FSoftClassPath InputComponentClass
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftClassPath obj = _InputComponentClass;
			if (obj == null)
			{
				FSoftClassPath val = new FSoftClassPath(((UnrealObject)this).NativePtr + __PropertyOffset_InputComponentClass, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FSoftClassPath val2 = val;
				_InputComponentClass = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftClassPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_InputComponentClass, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TMap<string, float> ComponentFloatParams
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ComponentFloatParams ?? (_ComponentFloatParams = new TMap<string, float>(((UnrealObject)this).NativePtr + __PropertyOffset_ComponentFloatParams, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<string, float>(ComponentFloatParams, value);
		}
	}

	public TMap<string, FVector> ComponentVectorParams
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ComponentVectorParams ?? (_ComponentVectorParams = new TMap<string, FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_ComponentVectorParams, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<string, FVector>(ComponentVectorParams, value);
		}
	}

	public TMap<string, string> ComponentStringParams
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ComponentStringParams ?? (_ComponentStringParams = new TMap<string, string>(((UnrealObject)this).NativePtr + __PropertyOffset_ComponentStringParams, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<string, string>(ComponentStringParams, value);
		}
	}

	public TArray<string> MontageSubPathNames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MontageSubPathNames ?? (_MontageSubPathNames = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_MontageSubPathNames, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(MontageSubPathNames, value);
		}
	}

	public TMap<TEnumAsByte<ECharacterLoadType>, FSoftClassPath> BpInputMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BpInputMap ?? (_BpInputMap = new TMap<TEnumAsByte<ECharacterLoadType>, FSoftClassPath>(((UnrealObject)this).NativePtr + __PropertyOffset_BpInputMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<ECharacterLoadType>, FSoftClassPath>(BpInputMap, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/Struct/SCharacterMorphInfo.SCharacterMorphInfo", ref _ScriptStructPtr));
	}

	public SCharacterMorphInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCharacterMorphInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCharacterMorphInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCharacterMorphInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCharacterMorphInfo(Pointer, MemoryOwner);
	}
}
