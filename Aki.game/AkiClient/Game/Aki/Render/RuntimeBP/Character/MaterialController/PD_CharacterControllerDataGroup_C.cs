using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/MaterialController/PD_CharacterControllerDataGroup.PD_CharacterControllerDataGroup_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PD_CharacterControllerDataGroup_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Character/MaterialController/PD_CharacterControllerDataGroup.PD_CharacterControllerDataGroup_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DataMap;

	private TMap<PD_CharacterControllerData_C, float>? _DataMap;

	internal static int __PropertyOffset_IgnoreTimeDilation;

	internal static int __PropertyOffset_CleanOriginEffect;

	public TMap<PD_CharacterControllerData_C, float> DataMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DataMap ?? (_DataMap = new TMap<PD_CharacterControllerData_C, float>(((UnrealObject)this).NativePtr + __PropertyOffset_DataMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<PD_CharacterControllerData_C, float>(DataMap, value);
		}
	}

	public unsafe bool IgnoreTimeDilation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreTimeDilation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreTimeDilation) = value;
		}
	}

	public unsafe bool CleanOriginEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CleanOriginEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CleanOriginEffect) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Character/MaterialController/PD_CharacterControllerDataGroup.PD_CharacterControllerDataGroup_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PD_CharacterControllerDataGroup_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PD_CharacterControllerDataGroup_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PD_CharacterControllerDataGroup_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
