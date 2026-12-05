using System;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.CreatureTools;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Vehicle/TsBaseVehicle.TsBaseVehicle_C")]
public class TsBaseVehicle : AKuroBaseVehicle, IBPI_CreatureInterface_C, IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject, IUnrealUObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetEntityId_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetDitherEffect_FunctionParams
	{
		[FieldOffset(0)]
		public float dither;

		[FieldOffset(4)]
		public byte ditherType;
	}

	public VehicleActorComponent? VehicleActorComponent;

	private CharacterDitherEffectController? DitherEffectControllerInternal;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Vehicle/TsBaseVehicle.TsBaseVehicle_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_EntityId;

	private static int __PropertyOffset_CharRenderingComponent;

	private static int __PropertyOffset_RenderType;

	private static int __PropertyOffset_InputComponentClass;

	private FSoftClassPath? _InputComponentClass;

	private static int __PropertyOffset_PlatformActor;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int EntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe CharRenderingComponent? CharRenderingComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<CharRenderingComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharRenderingComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharRenderingComponent), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECharacterRenderingType RenderType
	{
		get
		{
			return *(ECharacterRenderingType*)(((UnrealObject)this).NativePtr + __PropertyOffset_RenderType);
		}
		set
		{
			*(ECharacterRenderingType*)(((UnrealObject)this).NativePtr + __PropertyOffset_RenderType) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FSoftClassPath InputComponentClass
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftClassPath obj = _InputComponentClass;
			if (obj == null)
			{
				FSoftClassPath val = new FSoftClassPath(((UnrealObject)this).NativePtr + __PropertyOffset_InputComponentClass, (UnrealObject)(object)this);
				FSoftClassPath val2 = val;
				_InputComponentClass = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftClassPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_InputComponentClass, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? PlatformActor => BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PlatformActor));

	public CharacterDitherEffectController DitherEffectController
	{
		get
		{
			if (DitherEffectControllerInternal == null)
			{
				DitherEffectControllerInternal = new CharacterDitherEffectController((AActor)(object)this, CharRenderingComponent);
			}
			return DitherEffectControllerInternal;
		}
		set
		{
			DitherEffectControllerInternal = value;
		}
	}

	public bool HasDitherEffectController => DitherEffectControllerInternal != null;

	public void SetEntityId(int entityId)
	{
		EntityId = entityId;
		((ABaseCharacter)this).EntityIdInternal = entityId;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual int GetEntityId()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBaseVehicle) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetEntityId"), StaticClass(), ref num, ref num2))
		{
			return GetEntityId_Implementation();
		}
		__GetEntityId_FunctionParams* ptr = (__GetEntityId_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected int GetEntityId_Implementation()
	{
		return ((IBPI_CreatureInterface_C)this).GetEntityId();
	}

	int IBPI_CreatureInterface_C.GetEntityId()
	{
		if (VehicleActorComponent != null)
		{
			return ((ObjectBase)((EntityComponent)VehicleActorComponent).Entity).Id;
		}
		return 0;
	}

	public int GetEntityIdNoBlueprint()
	{
		if (VehicleActorComponent != null)
		{
			return ((ObjectBase)((EntityComponent)VehicleActorComponent).Entity).Id;
		}
		return 0;
	}

	public Entity? GetEntityNoBlueprint()
	{
		if (VehicleActorComponent != null)
		{
			return ((EntityComponent)VehicleActorComponent).Entity;
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveDestroyed()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBaseVehicle) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveDestroyed"), StaticClass(), ref num, ref num2))
		{
			ReceiveDestroyed_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void ReceiveDestroyed_Implementation()
	{
		if (ObjectUtils.IsValid((UObject)(object)this))
		{
			InputComponentClass = null;
			VehicleActorComponent = null;
			CharRenderingComponent = null;
			DitherEffectControllerInternal = null;
		}
	}

	public void TryAddTsAbilitySystemComponent()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (((ABaseCharacter)this).AbilitySystemComponent == null)
		{
			UActorComponent val = ((AActor)this).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBaseAbilitySystemComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
			((ABaseCharacter)this).AbilitySystemComponent = (UBaseAbilitySystemComponent)(object)((val is UBaseAbilitySystemComponent) ? val : null);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetDitherEffect(float dither, ECharacterDitherType ditherType = ECharacterDitherType.Temporary)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsBaseVehicle) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetDitherEffect"), StaticClass(), ref num, ref num2))
		{
			SetDitherEffect_Implementation(dither, ditherType);
			return;
		}
		__SetDitherEffect_FunctionParams* ptr = (__SetDitherEffect_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->dither = dither;
		ptr->ditherType = (byte)ditherType;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetDitherEffect_Implementation(float dither, ECharacterDitherType ditherType = ECharacterDitherType.Temporary)
	{
		DitherEffectController.SetDitherEffect(dither, ditherType);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Vehicle/TsBaseVehicle.TsBaseVehicle_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsBaseVehicle()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsBaseVehicle(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsBaseVehicle(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_GetEntityId_Implementation(__GetEntityId_FunctionParams* __Params)
	{
		__Params->__Result = GetEntityId_Implementation();
	}

	protected virtual void __CPPCALL_ReceiveDestroyed_Implementation()
	{
		ReceiveDestroyed_Implementation();
	}

	protected unsafe virtual void __CPPCALL_SetDitherEffect_Implementation(__SetDitherEffect_FunctionParams* __Params)
	{
		ECharacterDitherType ditherType = (ECharacterDitherType)__Params->ditherType;
		SetDitherEffect_Implementation(__Params->dither, ditherType);
	}
}
