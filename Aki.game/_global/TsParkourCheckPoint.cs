using System;
using System.Runtime.InteropServices;
using CSharpScript.Game;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelGamePlay.Parkour;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/LevelGamePlay/Parkour/TsParkourCheckPoint.TsParkourCheckPoint_C")]
public class TsParkourCheckPoint : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetDetectSphere_FunctionParams
	{
		[FieldOffset(0)]
		public float inRadius;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GenerateFx_FunctionParams
	{
		[FieldOffset(0)]
		public nint inModelBase;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GenerateFxByPath_FunctionParams
	{
		[FieldOffset(0)]
		public FString effectPath;
	}

	[StaticVariableRuleIgnore]
	public static readonly FName PARKOUR_CHECK_POINT_PRESET = new FName("ParkourCheckPoint");

	private int EffectViewHandler;

	private bool EventRegistered;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/LevelGamePlay/Parkour/TsParkourCheckPoint.TsParkourCheckPoint_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DefaultSceneRoot;

	private static int __PropertyOffset_SphereComponent;

	private static int __PropertyOffset_CheckPointIndex;

	private static int __PropertyOffset_IndexInGroup;

	private static int __PropertyOffset_ParkourId;

	private static int __PropertyOffset_CheckTag;

	private static int __PropertyOffset_DestroyEffectModelBasePath;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe USphereComponent? SphereComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USphereComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SphereComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SphereComponent), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int CheckPointIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckPointIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckPointIndex) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int IndexInGroup
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_IndexInGroup);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_IndexInGroup) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int ParkourId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParkourId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParkourId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string CheckTag
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckTag));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckTag), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string DestroyEffectModelBasePath
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyEffectModelBasePath));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyEffectModelBasePath), value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot => BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveBeginPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsParkourCheckPoint) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveBeginPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveBeginPlay_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void ReceiveBeginPlay_Implementation()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		FindComponents();
		((UPrimitiveComponent)SphereComponent).SetCollisionProfileName(PARKOUR_CHECK_POINT_PRESET, true);
		((UPrimitiveComponent)SphereComponent).bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap = true;
		((UPrimitiveComponent)SphereComponent).bKuroPassiveCollision = true;
		RegisterEvents();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveEndPlay(EEndPlayReason endPlayReason)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsParkourCheckPoint) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveEndPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveEndPlay_Implementation(endPlayReason);
			return;
		}
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveEndPlay_FunctionParams)ptr).EndPlayReason = (TEnumAsByte<EEndPlayReason>)(byte)endPlayReason;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		RemoveEvents();
		if (EffectViewHandler != 0)
		{
			EffectSystem.Instance.StopEffectById(EffectViewHandler, "[TsParkourCheckPoint.ReceiveEndPlay]", immediately: false);
			EffectViewHandler = 0;
		}
		if (!StringUtils.IsEmpty(DestroyEffectModelBasePath))
		{
			EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)this, new Nullable(((AActor)this).D_GetTransform()), DestroyEffectModelBasePath, "[TsParkourCheckPoint.ReceiveEndPlay]");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetDetectSphere(float inRadius)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsParkourCheckPoint) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetDetectSphere"), StaticClass(), ref num, ref num2))
		{
			SetDetectSphere_Implementation(inRadius);
			return;
		}
		__SetDetectSphere_FunctionParams* ptr = (__SetDetectSphere_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->inRadius = inRadius;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetDetectSphere_Implementation(float inRadius)
	{
		SphereComponent.SetSphereRadius(inRadius, true);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void GenerateFx(UEffectModelBase inModelBase)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsParkourCheckPoint) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GenerateFx"), StaticClass(), ref num, ref num2))
		{
			GenerateFx_Implementation(inModelBase);
			return;
		}
		__GenerateFx_FunctionParams* ptr = (__GenerateFx_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->inModelBase = ((inModelBase != null) ? ((UnrealObject)inModelBase).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void GenerateFx_Implementation(UEffectModelBase inModelBase)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		string pathName = UKismetSystemLibrary.GetPathName((UObject)(object)inModelBase);
		EffectViewHandler = EffectSystem.Instance.SpawnEffect((UObject?)(object)this, new Nullable(((AActor)this).D_GetTransform()), pathName, "[TsParkourCheckPoint.GenerateFx]", new EffectContext(null, (UObject?)(object)this));
		if (!EffectSystem.Instance.IsValid(EffectViewHandler))
		{
			EffectViewHandler = 0;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void GenerateFxByPath(string effectPath)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsParkourCheckPoint) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GenerateFxByPath"), StaticClass(), ref num, ref num2))
		{
			GenerateFxByPath_Implementation(effectPath);
			return;
		}
		__GenerateFxByPath_FunctionParams* ptr = (__GenerateFxByPath_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->effectPath), effectPath);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void GenerateFxByPath_Implementation(string effectPath)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		EffectViewHandler = EffectSystem.Instance.SpawnEffect((UObject?)(object)this, new Nullable(((AActor)this).D_GetTransform()), effectPath, "[TsParkourCheckPoint.GenerateFxByPath]", new EffectContext(null, (UObject?)(object)this));
		if (!EffectSystem.Instance.IsValid(EffectViewHandler))
		{
			EffectViewHandler = 0;
		}
	}

	private void FindComponents()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (SphereComponent == null)
		{
			UActorComponent componentByClass = ((AActor)this).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USphereComponent.StaticClass()));
			SphereComponent = (USphereComponent?)(object)((componentByClass is USphereComponent) ? componentByClass : null);
		}
	}

	private void RegisterEvents()
	{
		if (!EventRegistered)
		{
			((UPrimitiveComponent)SphereComponent).OnComponentBeginOverlapNoGcAlloc.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent>)((UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp) =>
			{
				OnCollisionEnter(otherActor);
			}));
			((UPrimitiveComponent)SphereComponent).OnComponentEndOverlap.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int>)((UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp, int otherBodyIndex) =>
			{
				OnCollisionExit(otherActor);
			}));
			EventRegistered = true;
		}
	}

	private void RemoveEvents()
	{
		if (SphereComponent != null)
		{
			((FSparseDelegate)((UPrimitiveComponent)SphereComponent).OnComponentBeginOverlapNoGcAlloc).Clear();
			((FSparseDelegate)((UPrimitiveComponent)SphereComponent).OnComponentEndOverlap).Clear();
		}
		EventRegistered = false;
	}

	protected void OnCollisionEnter(AActor? otherActor)
	{
		if (!ParkourController.Instance.MatchParkourRoleConfig(ParkourId) || otherActor != RoleTriggerController.Instance.GetMyRoleTrigger())
		{
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ParkourId", ParkourId);
		buffer[1] = ("Index", CheckPointIndex);
		instance.Info((ELogModule)33, (ELogAuthor)7, "[ParkourCheckPoint]检测到玩家", (ReadOnlySpan<(string, object)>)buffer);
		if (!StringUtils.IsEmpty(CheckTag))
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			object obj;
			if (baseCharacter == null)
			{
				obj = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
				obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			}
			Entity val = (Entity)obj;
			if (val != null)
			{
				BaseTagComponent component = val.GetComponent<BaseTagComponent>();
				if (component != null)
				{
					int tagIdByName = GameplayTagUtils.GetTagIdByName(CheckTag);
					if (!component.HasTag(tagIdByName))
					{
						return;
					}
				}
			}
		}
		if (ParkourId != 0)
		{
			ParkourController.Instance.HandleParkourPoint(ParkourId, CheckPointIndex, IndexInGroup);
		}
	}

	protected void OnCollisionExit(AActor? otherActor)
	{
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/LevelGamePlay/Parkour/TsParkourCheckPoint.TsParkourCheckPoint_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsParkourCheckPoint()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsParkourCheckPoint(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsParkourCheckPoint(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		ReceiveBeginPlay_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveEndPlay_Implementation(__ReceiveEndPlay_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		EEndPlayReason endPlayReason = TEnumAsByte<EEndPlayReason>.op_Implicit(((__ReceiveEndPlay_FunctionParams)__Params).EndPlayReason);
		ReceiveEndPlay_Implementation(endPlayReason);
	}

	protected unsafe virtual void __CPPCALL_SetDetectSphere_Implementation(__SetDetectSphere_FunctionParams* __Params)
	{
		SetDetectSphere_Implementation(__Params->inRadius);
	}

	protected unsafe virtual void __CPPCALL_GenerateFx_Implementation(__GenerateFx_FunctionParams* __Params)
	{
		UEffectModelBase orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UEffectModelBase>(__Params->inModelBase);
		GenerateFx_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_GenerateFxByPath_Implementation(__GenerateFxByPath_FunctionParams* __Params)
	{
		string effectPath = FString.ToString((void*)(&__Params->effectPath));
		GenerateFxByPath_Implementation(effectPath);
	}

	static TsParkourCheckPoint()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
