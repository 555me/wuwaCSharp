using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Render;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Scene/Item/MaterialController/ItemMaterialDebugActor.ItemMaterialDebugActor_C")]
public class ItemMaterialDebugActor : AKuroEffectActor, IUnrealUObject, IUnrealObject
{
	public int GlobalNum;

	public ItemMaterialGlobalController? GlobalItemMaterialController;

	public List<ItemMaterialActorController> Controllers = new List<ItemMaterialActorController>();

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Scene/Item/MaterialController/ItemMaterialDebugActor.ItemMaterialDebugActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Actor;

	private static int __PropertyOffset_SimpleScalarNameTest;

	private static int __PropertyOffset_SimpleScalarValueTest;

	private static int __PropertyOffset_SimpleVectorNameTest;

	private static int __PropertyOffset_SimpleVectorValueTest;

	private static int __PropertyOffset_GlobalMaterialData;

	private static int __PropertyOffset_MaterialData;

	private static int __PropertyOffset_ActorMaterialControllerNum;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? Actor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Actor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Actor), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName SimpleScalarNameTest
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SimpleScalarNameTest));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SimpleScalarNameTest), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float SimpleScalarValueTest
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SimpleScalarValueTest);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SimpleScalarValueTest) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName SimpleVectorNameTest
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SimpleVectorNameTest));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SimpleVectorNameTest), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FLinearColor SimpleVectorValueTest
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SimpleVectorValueTest));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SimpleVectorValueTest), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ItemMaterialControllerGlobalData? GlobalMaterialData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ItemMaterialControllerGlobalData>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalMaterialData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_GlobalMaterialData), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ItemMaterialControllerActorData? MaterialData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ItemMaterialControllerActorData>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialData), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ActorMaterialControllerNum
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActorMaterialControllerNum);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActorMaterialControllerNum) = value;
		}
	}

	public override void EditorTick(float deltaSecond)
	{
		ItemMaterialManager.Instance.Tick(deltaSecond * 1000f);
		SimpleMaterialControllerUpdate();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void DisableAllActorData()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(ItemMaterialDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("DisableAllActorData"), StaticClass(), ref num, ref num2))
		{
			DisableAllActorData_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void DisableAllActorData_Implementation()
	{
		ItemMaterialManager.Instance.DisableAllActorData();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void DisableActorData()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(ItemMaterialDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("DisableActorData"), StaticClass(), ref num, ref num2))
		{
			DisableActorData_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void DisableActorData_Implementation()
	{
		ItemMaterialManager.Instance.DisableActorData((int)ActorMaterialControllerNum);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void EnableActorData()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(ItemMaterialDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("EnableActorData"), StaticClass(), ref num, ref num2))
		{
			EnableActorData_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void EnableActorData_Implementation()
	{
		if (Controllers == null)
		{
			Controllers = new List<ItemMaterialActorController>();
		}
		if (Actor != null && MaterialData != null)
		{
			ItemMaterialManager.Instance.AddMaterialData(Actor, MaterialData);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SimpleMaterialControllerDisable()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(ItemMaterialDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SimpleMaterialControllerDisable"), StaticClass(), ref num, ref num2))
		{
			SimpleMaterialControllerDisable_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void SimpleMaterialControllerDisable_Implementation()
	{
		ItemMaterialManager.Instance.DisableSimpleMaterialController((int)ActorMaterialControllerNum);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SimpleMaterialControllerUpdate()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(ItemMaterialDebugActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SimpleMaterialControllerUpdate"), StaticClass(), ref num, ref num2))
		{
			SimpleMaterialControllerUpdate_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void SimpleMaterialControllerUpdate_Implementation()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (Actor != null && SimpleScalarNameTest != FName.op_Implicit((string)null) && SimpleScalarValueTest != 0f && SimpleVectorNameTest != FName.op_Implicit((string)null))
		{
			_ = SimpleVectorValueTest;
			Dictionary<FName, float> dictionary = new Dictionary<FName, float>();
			Dictionary<FName, FLinearColor> dictionary2 = new Dictionary<FName, FLinearColor>();
			dictionary[SimpleScalarNameTest] = SimpleScalarValueTest;
			dictionary2[SimpleVectorNameTest] = SimpleVectorValueTest;
			ItemMaterialManager.Instance.AddSimpleMaterialController(Actor, dictionary, dictionary2);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Scene/Item/MaterialController/ItemMaterialDebugActor.ItemMaterialDebugActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ItemMaterialDebugActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ItemMaterialDebugActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected ItemMaterialDebugActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_DisableAllActorData_Implementation()
	{
		DisableAllActorData_Implementation();
	}

	protected virtual void __CPPCALL_DisableActorData_Implementation()
	{
		DisableActorData_Implementation();
	}

	protected virtual void __CPPCALL_EnableActorData_Implementation()
	{
		EnableActorData_Implementation();
	}

	protected virtual void __CPPCALL_SimpleMaterialControllerDisable_Implementation()
	{
		SimpleMaterialControllerDisable_Implementation();
	}

	protected virtual void __CPPCALL_SimpleMaterialControllerUpdate_Implementation()
	{
		SimpleMaterialControllerUpdate_Implementation();
	}
}
