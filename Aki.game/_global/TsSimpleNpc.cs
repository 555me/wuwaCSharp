using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using Cysharp.Threading.Tasks;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/SimpleNpc/Blueprint/TsSimpleNpc.TsSimpleNpc_C")]
public class TsSimpleNpc : AKuroEffectActor, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> endPlayReason;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __DebugSetNpcDitherValue_FunctionParams
	{
		[FieldOffset(0)]
		public float value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ShowDialog_FunctionParams
	{
		[FieldOffset(0)]
		public FString text;

		[FieldOffset(16)]
		public float removeSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __TryPlayMontage_FunctionParams
	{
		[FieldOffset(0)]
		public FString montagePath;

		[FieldOffset(16)]
		public bool __Result;
	}

	private const string PROFILE_KEY = "SimpleNpc_FindFloor";

	private const float DEFAULT_HALF_HEIGHT = 85f;

	private const float DEFAULT_RADIUS = 25f;

	private const float DEFAULT_MESH_YAW = -90f;

	private const float FIND_FLOOR_RAY_LENGTH = 500f;

	private const float MIN_EDITOR_MOVE_CHANGED = 900f;

	private const int LOGIC_TICK_INTERVAL = 100;

	private int DaLoadGeneration;

	private bool IsNpcCombineAssetLoaded;

	public double TempDistanceSquared;

	public float CurDither;

	public bool IsNotUnload;

	private SimpleNpcFlowLogic? FlowLogic;

	private Vector? TempLocation;

	private Vector? CachedLocation;

	private UAnimInstance? TempAnimInstance;

	private UAnimationAsset? TempAnimAsset;

	private string? TempDaPath;

	private bool NeedResetCollision;

	private bool IsDirty;

	private Nullable StartLocation;

	private Vector? StartLocationProxy;

	private int InstanceId;

	private CharacterDitherEffectController? DitherEffectControllerInternal;

	private bool? IsInLogicRangeInternal;

	private TimerHandle? RegisterLoopTimerId;

	private float LastGameSeconds;

	private bool IsModelLoadedInternal;

	private static int InstanceCount;

	private static int DeleteCount;

	private static UTraceSphereElement? SphereTrace;

	private bool? IsShowShadow;

	private bool? IsTickEnabled;

	private TArray<UActorComponent>? CachedComponents;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/SimpleNpc/Blueprint/TsSimpleNpc.TsSimpleNpc_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_CapsuleCollision;

	private static int __PropertyOffset_Mesh;

	private static int __PropertyOffset_CharRenderingComponent;

	private static int __PropertyOffset_DA;

	private FSoftObjectPath? _DA;

	private static int __PropertyOffset_InitialHiddenAttachTypes;

	private TArray<string>? _InitialHiddenAttachTypes;

	private static int __PropertyOffset_DisappearOnSunny;

	private static int __PropertyOffset_DisappearOnCloudy;

	private static int __PropertyOffset_DisappearOnRainy;

	private static int __PropertyOffset_DisappearOnThunderRain;

	private static int __PropertyOffset_DisappearOnSnowy;

	private static int __PropertyOffset_LodLevel;

	private static int __PropertyOffset_DebugDitherValue;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UCapsuleComponent? CapsuleCollision
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCapsuleComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapsuleCollision));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapsuleCollision), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe USkeletalMeshComponent? Mesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Mesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Mesh), (IUnrealUObject)(object)value);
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
	public FSoftObjectPath DA
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _DA;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_DA, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_DA = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DA, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<string> InitialHiddenAttachTypes
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _InitialHiddenAttachTypes ?? (_InitialHiddenAttachTypes = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_InitialHiddenAttachTypes, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(InitialHiddenAttachTypes, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DisappearOnSunny
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisappearOnSunny);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisappearOnSunny) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DisappearOnCloudy
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisappearOnCloudy);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisappearOnCloudy) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DisappearOnRainy
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisappearOnRainy);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisappearOnRainy) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DisappearOnThunderRain
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisappearOnThunderRain);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisappearOnThunderRain) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DisappearOnSnowy
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisappearOnSnowy);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisappearOnSnowy) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int LodLevel
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LodLevel);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LodLevel) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float DebugDitherValue
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDitherValue);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDitherValue) = value;
		}
	}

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
	}

	public bool IsHiding => !IsNotUnload;

	public FVectorDouble SelfLocation
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return StartLocation.Value;
		}
	}

	public Vector SelfLocationProxy => StartLocationProxy;

	public bool IsInLogicRange => IsInLogicRangeInternal.Value;

	public bool IsLodShow
	{
		get
		{
			if (!Info.Instance.IsGameRunning())
			{
				return true;
			}
			return (int)GameSettingsDeviceRender.Instance.GameQualitySettingLevel >= LodLevel;
		}
	}

	static TsSimpleNpc()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void EditorInit()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleNpc) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("EditorInit"), StaticClass(), ref num, ref num2))
		{
			EditorInit_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void EditorInit_Implementation()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		((AKuroEffectActor)this).bEditorTickBySelected = true;
		CachedLocation = Vector.Create();
		TempLocation = Vector.Create();
		Vector? cachedLocation = CachedLocation;
		FVectorDouble val = ((AActor)this).D_K2_GetActorLocation();
		cachedLocation.FromUeVector(ref val);
		if (Mesh != null)
		{
			TempAnimInstance = Mesh.AnimScriptInstance;
			TempAnimAsset = Mesh.AnimationData.AnimToPlay;
		}
		TempDaPath = ((object)DA.AssetPathName/*cast due to constrained. prefix*/).ToString();
		LoadModel();
		if (!((AActor)this).Tags.Contains(CharacterNameDefines.Instance.PFT_NO_SPAWN))
		{
			((AActor)this).Tags.Add(CharacterNameDefines.Instance.PFT_NO_SPAWN);
		}
		((AKuroEffectActor)this).bSetActorComponentTickEnabledByFocus = true;
		((AKuroEffectActor)this).EditorSetActorComponentsTickEnabled(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void EditorTick(float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleNpc) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("EditorTick"), StaticClass(), ref num, ref num2))
		{
			EditorTick_Implementation(deltaSeconds);
			return;
		}
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__EditorTick_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void EditorTick_Implementation(float deltaSeconds)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (TempLocation == null)
		{
			((AKuroEffectActor)this).EditorInit();
			return;
		}
		Vector? tempLocation = TempLocation;
		FVectorDouble val = ((AActor)this).D_K2_GetActorLocation();
		tempLocation.FromUeVector(ref val);
		if (Vector.DistSquared(CachedLocation, TempLocation) > 900.0)
		{
			CachedLocation.DeepCopy(TempLocation);
			IsDirty = true;
			return;
		}
		if (Mesh != null)
		{
			if (Mesh.AnimationMode == TEnumAsByte<EAnimationMode>.op_Implicit((EAnimationMode)0))
			{
				TempAnimAsset = null;
				if (Mesh.AnimScriptInstance != TempAnimInstance)
				{
					TempAnimInstance = Mesh.AnimScriptInstance;
					IsDirty = true;
					return;
				}
			}
			else if (Mesh.AnimationMode == TEnumAsByte<EAnimationMode>.op_Implicit((EAnimationMode)1))
			{
				TempAnimInstance = null;
				if (Mesh.AnimationData.AnimToPlay != TempAnimAsset)
				{
					TempAnimAsset = Mesh.AnimationData.AnimToPlay;
					IsDirty = true;
					return;
				}
			}
		}
		if (TempDaPath != ((object)DA.AssetPathName/*cast due to constrained. prefix*/).ToString())
		{
			TempDaPath = ((object)DA.AssetPathName/*cast due to constrained. prefix*/).ToString();
			IsDirty = true;
		}
		else if (IsDirty)
		{
			IsDirty = false;
			LoadModel();
			UKuroStaticLibrary.SetActorModify((AActor)(object)this);
		}
		else if (NeedResetCollision)
		{
			NeedResetCollision = false;
			SetDefaultCollision();
			ResetMeshLocation();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveBeginPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleNpc) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveBeginPlay"), StaticClass(), ref num, ref num2))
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
		InitData();
	}

	public void InitData()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		FindComponents();
		InitCollisionInfo();
		InitBaseInfo();
		InitRenderInfo();
		InitDaInfo();
		SetTickEnabled(value: false);
		SetMainShadowEnabled(value: false);
		SimpleNpcController.Instance.Add(this);
		((AActor)this).Tags.Add(CharacterNameDefines.Instance.NO_SLIDE);
	}

	private void InitCollisionInfo()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		((UPrimitiveComponent)CapsuleCollision).bCanCharacterStandOn = false;
		((UPrimitiveComponent)CapsuleCollision).CanCharacterStepUpOn = TEnumAsByte<ECanBeCharacterBase>.op_Implicit((ECanBeCharacterBase)0);
		((UPrimitiveComponent)CapsuleCollision).SetCollisionObjectType((ECollisionChannel)0);
		((UPrimitiveComponent)CapsuleCollision).SetCollisionResponseToAllChannels((ECollisionResponse)0);
		CollisionUtils.Instance.SetCollisionResponseToPawn(CapsuleCollision, EPawnChannel.All, (ECollisionResponse)2);
	}

	private void InitBaseInfo()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		FlowLogic = new SimpleNpcFlowLogic(this);
		StartLocation = ((AActor)this).D_K2_GetActorLocation();
		StartLocationProxy = Vector.Create((IVector)(object)StartLocation);
		IsInLogicRangeInternal = false;
		RegisterLoopTimerId = null;
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null)
		{
			Vector actorLocationProxy = baseCharacter.CharacterActorComponent.ActorLocationProxy;
			TempDistanceSquared = Vector.DistSquared(StartLocationProxy, actorLocationProxy);
		}
		InstanceId = ++InstanceCount;
		if (GlobalData.IsPlayInEditor)
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)30, "创建SimpleNpc", new ReadOnlySpan<(string, object)>(("Id", (object)InstanceId)));
		}
	}

	private void InitRenderInfo()
	{
		CharRenderingComponent.Init(ECharacterRenderingType.Npc);
		((AActor)this).SetPrimitiveEntityType(2u);
		SetAnimUROParams();
	}

	private void InitDaInfo()
	{
		if (ObjectUtils.SoftObjectPathIsValid(DA))
		{
			IsNotUnload = true;
			IsModelLoadedInternal = false;
			return;
		}
		IsModelLoadedInternal = true;
		if (!GlobalData.IsPlayInEditor)
		{
			CacheComponents();
			CloseSkeletalMeshShadow();
		}
		CharRenderingComponent.UpdateNpcDitherComponent();
		SimpleNpcController.Instance.CheckNpcShowState(this, isInit: true);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ReceiveEndPlay(TEnumAsByte<EEndPlayReason> endPlayReason)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleNpc) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveEndPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveEndPlay_Implementation(endPlayReason);
			return;
		}
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&ptr->endPlayReason, endPlayReason);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void ReceiveEndPlay_Implementation(TEnumAsByte<EEndPlayReason> endPlayReason)
	{
		DaLoadGeneration++;
		if (IsNpcCombineAssetLoaded)
		{
			NpcCombineLoader.Clear((AActor?)(object)this);
			IsNpcCombineAssetLoaded = false;
		}
		SimpleNpcController.Instance.Remove(this);
		if (RegisterLoopTimerId != null)
		{
			TimerSystem.Instance.Remove(RegisterLoopTimerId);
			RegisterLoopTimerId = null;
		}
		if (FlowLogic != null)
		{
			FlowLogic.Dispose();
			FlowLogic = null;
		}
		DA = null;
		DitherEffectControllerInternal = null;
		CachedComponents = null;
		if (GlobalData.IsPlayInEditor)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", InstanceId);
			buffer[1] = ("DeleteCount", ++DeleteCount);
			instance.Info((ELogModule)83, (ELogAuthor)30, "销毁SimpleNpc", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void FindComponents()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (CapsuleCollision == null || !((UnrealObject)CapsuleCollision).IsValid())
		{
			UActorComponent componentByClass = ((AActor)this).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UCapsuleComponent.StaticClass()));
			CapsuleCollision = (UCapsuleComponent?)(object)((componentByClass is UCapsuleComponent) ? componentByClass : null);
		}
		if (Mesh == null || !((UnrealObject)Mesh).IsValid())
		{
			UActorComponent componentByClass2 = ((AActor)this).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
			Mesh = (USkeletalMeshComponent?)(object)((componentByClass2 is USkeletalMeshComponent) ? componentByClass2 : null);
		}
		if (CharRenderingComponent == null || !((UnrealObject)CharRenderingComponent).IsValid())
		{
			CharRenderingComponent = ((AActor)this).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(global::CharRenderingComponent.StaticClass())) as CharRenderingComponent;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void LoadModel()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleNpc) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("LoadModel"), StaticClass(), ref num, ref num2))
		{
			LoadModel_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void LoadModel_Implementation()
	{
		FindComponents();
		IsNotUnload = true;
		LoadModelByDA();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void DebugSetNpcDitherValue(float value)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleNpc) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("DebugSetNpcDitherValue"), StaticClass(), ref num, ref num2))
		{
			DebugSetNpcDitherValue_Implementation(value);
			return;
		}
		__DebugSetNpcDitherValue_FunctionParams* ptr = (__DebugSetNpcDitherValue_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void DebugSetNpcDitherValue_Implementation(float value)
	{
		SetDitherEffect(value, ECharacterDitherType.Fight);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetDefaultCollision()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleNpc) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetDefaultCollision"), StaticClass(), ref num, ref num2))
		{
			SetDefaultCollision_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void SetDefaultCollision_Implementation()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent? mesh = Mesh;
		if (((mesh != null) ? ((USkinnedMeshComponent)mesh).SkeletalMesh : null) != null)
		{
			FBoxSphereBounds bounds = ((USkinnedMeshComponent)Mesh).SkeletalMesh.GetBounds();
			CapsuleCollision.CapsuleHalfHeight = bounds.BoxExtent.GetMax();
			CapsuleCollision.CapsuleRadius = 25f;
		}
		else
		{
			CapsuleCollision.CapsuleHalfHeight = 85f;
			CapsuleCollision.CapsuleRadius = 25f;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ResetMeshLocation()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleNpc) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ResetMeshLocation"), StaticClass(), ref num, ref num2))
		{
			ResetMeshLocation_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ResetMeshLocation_Implementation()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		FHitResult val = new FHitResult();
		USkeletalMeshComponent? mesh = Mesh;
		FRotator val2 = new FRotator(0f, -90f, 0f);
		FVectorDouble val3 = new FVectorDouble(0.0, 0.0, (double)(0f - CapsuleCollision.CapsuleHalfHeight));
		FVector val4 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
		FTransformDouble val5 = new FTransformDouble(ref val2, ref val3, ref val4);
		((USceneComponent)mesh).D_K2_SetRelativeTransform(ref val5, false, ref val, false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void FindFloor()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleNpc) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("FindFloor"), StaticClass(), ref num, ref num2))
		{
			FindFloor_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void FindFloor_Implementation()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		FindComponents();
		float scaledCapsuleHalfHeight = CapsuleCollision.GetScaledCapsuleHalfHeight();
		float scaledCapsuleRadius = CapsuleCollision.GetScaledCapsuleRadius();
		FVectorDouble val = ((AActor)this).D_K2_GetActorLocation();
		FVector val2 = new FVector((float)val.X, (float)val.Y, (float)val.Z - 500f - (scaledCapsuleHalfHeight - scaledCapsuleRadius));
		if (SphereTrace == null)
		{
			SphereTrace = new UTraceSphereElement();
			((UTraceBaseElement)SphereTrace).bIsSingle = true;
			((UTraceBaseElement)SphereTrace).bIgnoreSelf = true;
			((UTraceBaseElement)SphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		}
		UTraceSphereElement sphereTrace = SphereTrace;
		((UTraceBaseElement)sphereTrace).WorldContextObject = (UObject)(object)this;
		sphereTrace.Radius = scaledCapsuleRadius;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)sphereTrace, (IVector)(object)val);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)sphereTrace, (IVector)(object)val2);
		bool flag = TraceElementCommon.Instance.SphereTrace(sphereTrace, "SimpleNpc_FindFloor");
		UKuroHitResult hitResult = ((UTraceBaseElement)sphereTrace).HitResult;
		if (flag && hitResult.bBlockingHit)
		{
			FVectorDouble val3 = new FVectorDouble();
			TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)val3);
			val3.Z += scaledCapsuleHalfHeight - scaledCapsuleRadius;
			FHitResult val4 = new FHitResult();
			((AActor)this).D_K2_SetActorLocation(val3, false, ref val4, false);
		}
	}

	public bool LoadModelByDA()
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		int generation = ++DaLoadGeneration;
		if (CapsuleCollision == null || Mesh == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("InstanceId", InstanceId);
			buffer[1] = ("RequestGeneration", generation);
			buffer[2] = ("HasCapsule", CapsuleCollision != null);
			buffer[3] = ("HasMesh", Mesh != null);
			instance.Warn((ELogModule)29, (ELogAuthor)125, "[NpcCombine] SimpleNpc 无法请求 DA：缺少基础组件", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!ObjectUtils.SoftObjectPathIsValid(DA))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("InstanceId", InstanceId);
			buffer2[1] = ("RequestGeneration", generation);
			instance2.Warn((ELogModule)29, (ELogAuthor)125, "[NpcCombine] SimpleNpc 无法请求 DA：软引用无效", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		string assetPath = ((object)DA.AssetPathName/*cast due to constrained. prefix*/).ToString();
		if (string.IsNullOrEmpty(assetPath))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("InstanceId", InstanceId);
			buffer3[1] = ("RequestGeneration", generation);
			instance3.Warn((ELogModule)29, (ELogAuthor)125, "[NpcCombine] SimpleNpc 无法请求 DA：路径为空", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		Log.Instance.CheckDebug();
		ResourceSystem.Instance.LoadAsync<UObject>(assetPath, (Action<UObject, string>)((UObject? daConfig, string _) =>
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			if (((UnrealObject)this).IsValid() && generation == DaLoadGeneration && ObjectUtils.SoftObjectPathIsValid(DA) && !(((object)DA.AssetPathName/*cast due to constrained. prefix*/).ToString() != assetPath) && IsNotUnload && HandleLoadedDaConfig(daConfig))
			{
				bool? isInLogicRangeInternal = IsInLogicRangeInternal;
				if (isInLogicRangeInternal.HasValue)
				{
					bool valueOrDefault = isInLogicRangeInternal == true;
					SetTickEnabled(valueOrDefault);
					SetMainShadowEnabled(valueOrDefault);
				}
			}
		}), 100, "js_undefined");
		return true;
	}

	private bool HandleLoadedDaConfig(UObject? daConfig, bool isEditor = false)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		if (daConfig == null || !((UnrealObject)daConfig).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("InstanceId", InstanceId);
			buffer[1] = ("Actor", ((UnrealUObject)this).GetPathName());
			ref(string, object) reference = ref buffer[2];
			FSoftObjectPath dA = DA;
			reference = ("DA", (dA != null) ? ((object)dA.AssetPathName/*cast due to constrained. prefix*/).ToString() : null);
			buffer[3] = ("IsEditor", isEditor);
			instance.Error((ELogModule)29, (ELogAuthor)125, "[NpcCombine] SimpleNpc DA 为空或加载失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (CapsuleCollision == null || Mesh == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("InstanceId", InstanceId);
			buffer2[1] = ("DA", ((UnrealUObject)daConfig).GetPathName());
			buffer2[2] = ("HasCapsule", CapsuleCollision != null);
			buffer2[3] = ("HasMesh", Mesh != null);
			instance2.Error((ELogModule)29, (ELogAuthor)125, "[NpcCombine] SimpleNpc DA 已加载，但基础组件缺失", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		UKuroNpcCombineAsset val = (UKuroNpcCombineAsset)(object)((daConfig is UKuroNpcCombineAsset) ? daConfig : null);
		if (val != null)
		{
			if (Log.Instance.CheckInfo())
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
				buffer3[0] = ("InstanceId", InstanceId);
				buffer3[1] = ("Actor", ((UnrealUObject)this).GetPathName());
				buffer3[2] = ("DA", ((UnrealUObject)val).GetPathName());
				buffer3[3] = ("IsEditor", isEditor);
				buffer3[4] = ("RequestGeneration", DaLoadGeneration);
				instance3.Info((ELogModule)29, (ELogAuthor)125, "[NpcCombine] SimpleNpc 进入新 DA 组装分支", (ReadOnlySpan<(string, object)>)buffer3);
			}
			if (!NpcCombineLoader.Load((AActor)(object)this, Mesh, val, ((USceneComponent)CapsuleCollision).GetRelativeTransform(), (IEnumerable<string>?)InitialHiddenAttachTypes))
			{
				return false;
			}
			IsNpcCombineAssetLoaded = true;
		}
		else
		{
			if (!(daConfig is PD_NpcSetupData_C config))
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer4 = default;
				buffer4[0] = ("InstanceId", InstanceId);
				buffer4[1] = ("Actor", ((UnrealUObject)this).GetPathName());
				buffer4[2] = ("DA", ((UnrealUObject)daConfig).GetPathName());
				buffer4[3] = ("ActualType", ((object)daConfig).GetType().Name);
				buffer4[4] = ("ExpectedType", "UKuroNpcCombineAsset / PD_NpcSetupData_C");
				instance4.Error((ELogModule)29, (ELogAuthor)125, "[NpcCombine] SimpleNpc DA 类型不支持", (ReadOnlySpan<(string, object)>)buffer4);
				return false;
			}
			if (IsNpcCombineAssetLoaded)
			{
				NpcCombineLoader.Clear((AActor?)(object)this);
				IsNpcCombineAssetLoaded = false;
			}
			CombineMeshTool.LoadDaConfig((AActor?)(object)this, ((USceneComponent)CapsuleCollision).GetRelativeTransform(), Mesh, config);
		}
		if (!isEditor)
		{
			CharRenderingComponent.UpdateNpcDitherComponent();
			SimpleNpcController.Instance.CheckNpcShowState(this, isInit: true);
		}
		if (!GlobalData.IsPlayInEditor)
		{
			CacheComponents();
			CloseSkeletalMeshShadow();
		}
		NeedResetCollision = true;
		if (IsNpcCombineAssetLoaded && Log.Instance.CheckInfo())
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer5 = default;
			buffer5[0] = ("InstanceId", InstanceId);
			buffer5[1] = ("Actor", ((UnrealUObject)this).GetPathName());
			buffer5[2] = ("DA", ((UnrealUObject)daConfig).GetPathName());
			buffer5[3] = ("IsEditor", isEditor);
			buffer5[4] = ("NeedResetCollision", NeedResetCollision);
			instance5.Info((ELogModule)29, (ELogAuthor)125, "[NpcCombine] SimpleNpc 新 DA 加载流程完成", (ReadOnlySpan<(string, object)>)buffer5);
		}
		return true;
	}

	public void StartFlowLogic()
	{
		if (FlowLogic != null)
		{
			FlowLogic.StartFlowLogic();
		}
	}

	public void SetDitherEffect(float dither, ECharacterDitherType ditherType = ECharacterDitherType.Temporary)
	{
		DitherEffectController.SetDitherEffect(dither, ditherType);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ShowDialog(string text, float removeSeconds = -1f)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleNpc) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ShowDialog"), StaticClass(), ref num, ref num2))
		{
			ShowDialog_Implementation(text, removeSeconds);
			return;
		}
		__ShowDialog_FunctionParams* ptr = (__ShowDialog_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->text), text);
		ptr->removeSeconds = removeSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void ShowDialog_Implementation(string text, float removeSeconds = -1f)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (FlowLogic != null)
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(FlowLogic.AddHeadView(), (Action)(() =>
			{
				FlowLogic.ShowDialog(text, removeSeconds);
			})));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void HideDialog()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleNpc) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("HideDialog"), StaticClass(), ref num, ref num2))
		{
			HideDialog_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void HideDialog_Implementation()
	{
		if (FlowLogic != null)
		{
			FlowLogic.HideDialog();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool TryPlayMontage(string montagePath)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleNpc) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("TryPlayMontage"), StaticClass(), ref num, ref num2))
		{
			return TryPlayMontage_Implementation(montagePath);
		}
		__TryPlayMontage_FunctionParams* ptr = (__TryPlayMontage_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->montagePath), montagePath);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool TryPlayMontage_Implementation(string montagePath)
	{
		if (FlowLogic == null)
		{
			return false;
		}
		return FlowLogic.TryPlayMontage(montagePath);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void StopMontage()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSimpleNpc) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("StopMontage"), StaticClass(), ref num, ref num2))
		{
			StopMontage_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void StopMontage_Implementation()
	{
		if (FlowLogic != null)
		{
			FlowLogic.StopMontage();
		}
	}

	public void FilterFlowWorldState()
	{
		FlowLogic?.FilterFlowWorldState();
	}

	public void ChangeLogicRangeState(bool isInLogicRange)
	{
		if (IsInLogicRangeInternal != isInLogicRange)
		{
			if (isInLogicRange)
			{
				if (!IsModelLoadedInternal)
				{
					SimpleNpcLoadController.Instance.AddSimpleNpc(this);
					IsModelLoadedInternal = true;
				}
				SetLogicTickRunning(isRun: true);
			}
			else
			{
				SetLogicTickRunning(isRun: false);
			}
		}
		IsInLogicRangeInternal = isInLogicRange;
	}

	private void SetLogicTickRunning(bool isRun)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		if (isRun)
		{
			if (RegisterLoopTimerId == null)
			{
				LastGameSeconds = (float)Time.Instance.WorldTimeSeconds;
				RegisterLoopTimerId = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
				{
					OnLogicTick();
				}), 100f, 1f, (Stat)null, (string)null, true);
			}
		}
		else if (RegisterLoopTimerId != null)
		{
			if (TimerSystem.Instance.Has(RegisterLoopTimerId))
			{
				TimerSystem.Instance.Remove(RegisterLoopTimerId);
			}
			RegisterLoopTimerId = null;
			if (FlowLogic != null)
			{
				FlowLogic.ForceStopFlow();
			}
		}
	}

	private void OnLogicTick()
	{
		double worldTimeSeconds = Time.Instance.WorldTimeSeconds;
		double num = worldTimeSeconds - (double)LastGameSeconds;
		LastGameSeconds = (float)worldTimeSeconds;
		if (FlowLogic != null)
		{
			FlowLogic.Tick((float)num);
		}
	}

	private void CacheComponents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CachedComponents = ((AActor)this).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UActorComponent.StaticClass()));
	}

	public void SetTickEnabled(bool value)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (value == IsTickEnabled)
		{
			return;
		}
		IsTickEnabled = value;
		TArray<UActorComponent> val = (TArray<UActorComponent>)((CachedComponents != null) ? ((object)CachedComponents) : ((object)((AActor)this).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UActorComponent.StaticClass()))));
		int i = 0;
		for (int num = val.Num(); i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			if (val2 != null)
			{
				val2.SetComponentTickEnabled(value);
			}
		}
	}

	private void CloseSkeletalMeshShadow()
	{
		if (CachedComponents == null)
		{
			Log.Instance.Error((ELogModule)189, (ELogAuthor)25, "You must call CloseSkeletalMeshShadow after CacheComponents", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int i = 0;
		for (int num = CachedComponents.Num(); i < num; i++)
		{
			UActorComponent val = CachedComponents.Get(i);
			if (val != null)
			{
				USkeletalMeshComponent val2 = (USkeletalMeshComponent)(object)((val is USkeletalMeshComponent) ? val : null);
				if (val2 != null)
				{
					((UPrimitiveComponent)val2).SetCastShadow(false);
				}
			}
		}
	}

	public void SetMainShadowEnabled(bool value)
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (value == IsShowShadow)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Value", value);
			buffer[1] = ("IsShowShadow", IsShowShadow);
			instance.Info((ELogModule)9, (ELogAuthor)25, "SetShadowEnabled, value === IsShowShadow", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("Value", value);
		buffer2[1] = ("IsShowShadow", IsShowShadow);
		instance2.Info((ELogModule)9, (ELogAuthor)25, "SetShadowEnabled, value !== IsShowShadow", (ReadOnlySpan<(string, object)>)buffer2);
		IsShowShadow = value;
		TArray<UActorComponent> val = (TArray<UActorComponent>)((CachedComponents != null) ? ((object)CachedComponents) : ((object)((AActor)this).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UActorComponent.StaticClass()))));
		if (val == null)
		{
			return;
		}
		int i = 0;
		for (int num = val.Num(); i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			if (val2 != null && val2 is USkinnedMeshComponent && !(val2 is USkeletalMeshComponent))
			{
				((UPrimitiveComponent)((val2 is USkinnedMeshComponent) ? val2 : null)).SetCastShadow(value);
				Log.Instance.Info((ELogModule)9, (ELogAuthor)25, "SetShadowEnabled, SetCastShadow", new ReadOnlySpan<(string, object)>(("Value", (object)value)));
			}
		}
	}

	private void SetAnimUROParams()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		FAnimUpdateRateParameters val = new FAnimUpdateRateParameters();
		val.bShouldUseLodMap = true;
		int num = ((USkinnedMeshComponent)Mesh).LODInfo.Num();
		val.LODToFrameSkipMap.Empty(0);
		for (int i = 0; i < num; i++)
		{
			val.LODToFrameSkipMap.Add(i, (i >= 2) ? (i - 1) : 0);
		}
		val.BaseNonRenderedUpdateRate = 8;
		val.MaxEvalRateForInterpolation = num;
		EVisibilityBasedAnimTickOption visibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)3;
		FAnimUpdateRateParameters val2 = val;
		TArray<UActorComponent> val3 = ((AActor)this).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		for (int j = 0; j < val3.Num(); j++)
		{
			UActorComponent val4 = val3.Get(j);
			UActorComponent obj = ((val4 is USkeletalMeshComponent) ? val4 : null);
			((USkinnedMeshComponent)obj).bEnableUpdateRateOptimizations = true;
			((USkinnedMeshComponent)obj).SetAnimUpdateRateParameters(ref val2);
			((USkinnedMeshComponent)obj).VisibilityBasedAnimTickOption = visibilityBasedAnimTickOption;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		InstanceCount = 0;
		DeleteCount = 0;
		SphereTrace = null;
	}

	public static void ResetStaticDefaultValue()
	{
		InstanceCount = 0;
		DeleteCount = 0;
		SphereTrace = null;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/SimpleNpc/Blueprint/TsSimpleNpc.TsSimpleNpc_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsSimpleNpc()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsSimpleNpc(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsSimpleNpc(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_EditorInit_Implementation()
	{
		EditorInit_Implementation();
	}

	protected unsafe virtual void __CPPCALL_EditorTick_Implementation(__EditorTick_FunctionParams* __Params)
	{
		EditorTick_Implementation(((__EditorTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected virtual void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		ReceiveBeginPlay_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveEndPlay_Implementation(__ReceiveEndPlay_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ReceiveEndPlay_Implementation(__Params->endPlayReason);
	}

	protected virtual void __CPPCALL_LoadModel_Implementation()
	{
		LoadModel_Implementation();
	}

	protected unsafe virtual void __CPPCALL_DebugSetNpcDitherValue_Implementation(__DebugSetNpcDitherValue_FunctionParams* __Params)
	{
		DebugSetNpcDitherValue_Implementation(__Params->value);
	}

	protected virtual void __CPPCALL_SetDefaultCollision_Implementation()
	{
		SetDefaultCollision_Implementation();
	}

	protected virtual void __CPPCALL_ResetMeshLocation_Implementation()
	{
		ResetMeshLocation_Implementation();
	}

	protected virtual void __CPPCALL_FindFloor_Implementation()
	{
		FindFloor_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ShowDialog_Implementation(__ShowDialog_FunctionParams* __Params)
	{
		string text = FString.ToString((void*)(&__Params->text));
		ShowDialog_Implementation(text, __Params->removeSeconds);
	}

	protected virtual void __CPPCALL_HideDialog_Implementation()
	{
		HideDialog_Implementation();
	}

	protected unsafe virtual void __CPPCALL_TryPlayMontage_Implementation(__TryPlayMontage_FunctionParams* __Params)
	{
		string montagePath = FString.ToString((void*)(&__Params->montagePath));
		__Params->__Result = TryPlayMontage_Implementation(montagePath);
	}

	protected virtual void __CPPCALL_StopMontage_Implementation()
	{
		StopMontage_Implementation();
	}
}
