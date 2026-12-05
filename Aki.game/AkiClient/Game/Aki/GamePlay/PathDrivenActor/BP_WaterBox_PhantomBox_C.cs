using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.PathDrivenActor;

[UnrealObjectPath("/Game/Aki/GamePlay/PathDrivenActor/BP_WaterBox_PhantomBox.BP_WaterBox_PhantomBox_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_WaterBox_PhantomBox_C : AKuroGameBudgetBlueprintActor, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/PathDrivenActor/BP_WaterBox_PhantomBox.BP_WaterBox_PhantomBox_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KuroFastCollisionShape;

	internal static int __PropertyOffset_Trigger;

	internal static int __PropertyOffset_MeshComp;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_TrailEffectAsset;

	internal static int __PropertyOffset_StagnationMaterialDataAsset;

	internal static int __PropertyOffset_TrailEffectRelativeTransform;

	public unsafe UKuroFastCollisionShapeComponent? KuroFastCollisionShape
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroFastCollisionShapeComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroFastCollisionShape));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroFastCollisionShape), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UBoxComponent? Trigger
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Trigger));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Trigger), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? MeshComp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MeshComp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MeshComp), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> TrailEffectAsset
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_TrailEffectAsset, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_TrailEffectAsset, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<ItemMaterialControllerActorData> StagnationMaterialDataAsset
	{
		get
		{
			return new TSoftObjectPtr<ItemMaterialControllerActorData>(((UnrealObject)this).NativePtr + __PropertyOffset_StagnationMaterialDataAsset, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_StagnationMaterialDataAsset, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe FTransformDouble TrailEffectRelativeTransform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransformDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrailEffectRelativeTransform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrailEffectRelativeTransform), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/PathDrivenActor/BP_WaterBox_PhantomBox.BP_WaterBox_PhantomBox_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_WaterBox_PhantomBox_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_WaterBox_PhantomBox_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_WaterBox_PhantomBox_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
