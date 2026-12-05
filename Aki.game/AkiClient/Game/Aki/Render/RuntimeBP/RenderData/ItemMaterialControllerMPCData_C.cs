using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.RenderData;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/RenderData/ItemMaterialControllerMPCData.ItemMaterialControllerMPCData_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ItemMaterialControllerMPCData_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/RenderData/ItemMaterialControllerMPCData.ItemMaterialControllerMPCData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Vector;

	private TMap<string, FLinearColor>? _Vector;

	internal static int __PropertyOffset_Scalar;

	private TMap<string, float>? _Scalar;

	public TMap<string, FLinearColor> Vector
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Vector ?? (_Vector = new TMap<string, FLinearColor>(((UnrealObject)this).NativePtr + __PropertyOffset_Vector, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, FLinearColor>(Vector, value);
		}
	}

	public TMap<string, float> Scalar
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Scalar ?? (_Scalar = new TMap<string, float>(((UnrealObject)this).NativePtr + __PropertyOffset_Scalar, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, float>(Scalar, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/RenderData/ItemMaterialControllerMPCData.ItemMaterialControllerMPCData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ItemMaterialControllerMPCData_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ItemMaterialControllerMPCData_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected ItemMaterialControllerMPCData_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
