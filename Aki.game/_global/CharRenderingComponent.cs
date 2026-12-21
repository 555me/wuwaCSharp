using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Vehicle.Motor.Diy.HeadLight.Common.Component;
using AkiClient.Game.Aki.Render.RuntimeBP.Character;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Components;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;
using AkiClient.Game.Aki.Render.RuntimeBP.DecalShadow;
using AkiClient.Game.Aki.Render.RuntimeBP.Interaction;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Render;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Character/Manager/CharRenderingComponent.CharRenderingComponent_C")]
public class CharRenderingComponent : UKuroCharRenderingComponent, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __QuickInitAndAddData_FunctionParams
	{
		[FieldOffset(0)]
		public nint data;

		[FieldOffset(8)]
		public nint meshActor;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __QuickInitAndAddDataWithMeshComponent_FunctionParams
	{
		[FieldOffset(0)]
		public nint data;

		[FieldOffset(8)]
		public nint meshComponent;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __QuickInitAndAddDataGroup_FunctionParams
	{
		[FieldOffset(0)]
		public nint data;

		[FieldOffset(8)]
		public nint meshActor;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __QuickInitAndAddDataGroupWithMeshComponent_FunctionParams
	{
		[FieldOffset(0)]
		public nint data;

		[FieldOffset(8)]
		public nint meshComponent;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __Init_FunctionParams
	{
		[FieldOffset(0)]
		public byte renderType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetLogicOwner_FunctionParams
	{
		[FieldOffset(0)]
		public nint owner;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AddComponent_FunctionParams
	{
		[FieldOffset(0)]
		public FString skelName;

		[FieldOffset(16)]
		public nint skeletalComp;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AddComponentWithEmptyMaterial_FunctionParams
	{
		[FieldOffset(0)]
		public FString skelName;

		[FieldOffset(16)]
		public nint skeletalComp;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RemoveComponent_FunctionParams
	{
		[FieldOffset(0)]
		public FString skelName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __AddComponentByCase_FunctionParams
	{
		[FieldOffset(0)]
		public byte caseType;

		[FieldOffset(8)]
		public nint skeletalComp;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __RemoveComponentByCase_FunctionParams
	{
		[FieldOffset(0)]
		public byte caseType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __AddComponentInnerV2_FunctionParams
	{
		[FieldOffset(0)]
		public FString skelName;

		[FieldOffset(16)]
		public nint skeletalComp;

		[FieldOffset(24)]
		public bool useEmptyMaterial;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RemoveComponentInnerV2_FunctionParams
	{
		[FieldOffset(0)]
		public FString skelName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetSkeletalMeshComponent_FunctionParams
	{
		[FieldOffset(0)]
		public FString skelName;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetSkeletalMeshComponentBodyName_FunctionParams
	{
		[FieldOffset(0)]
		public nint skeletalComp;

		[FieldOffset(8)]
		public FName __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __CheckInit_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetDebug_FunctionParams
	{
		[FieldOffset(0)]
		public bool value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetDebugInfo_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetInWater_FunctionParams
	{
		[FieldOffset(0)]
		public float depthThreshold;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetInAudioShr_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __AddMaterialControllerDataGroup_FunctionParams
	{
		[FieldOffset(0)]
		public nint data;

		[FieldOffset(8)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AddMaterialControllerDataGroupWithAnimObject_FunctionParams
	{
		[FieldOffset(0)]
		public nint data;

		[FieldOffset(8)]
		public nint animObject;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __RemoveMaterialControllerDataGroup_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __RemoveMaterialControllerDataGroupWithEnding_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __AddMaterialControllerDataWithAnimObject_FunctionParams
	{
		[FieldOffset(0)]
		public nint data;

		[FieldOffset(8)]
		public nint animObject;

		[FieldOffset(16)]
		public nint userData;

		[FieldOffset(24)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __AddMaterialControllerData_FunctionParams
	{
		[FieldOffset(0)]
		public nint data;

		[FieldOffset(8)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __RemoveMaterialControllerData_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetEffectPause_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(4)]
		public bool paused;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __RemoveMaterialControllerDataWithEnding_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetDitherEffect_FunctionParams
	{
		[FieldOffset(0)]
		public float ditherRate;

		[FieldOffset(4)]
		public byte ditherType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetDisableFightDither_FunctionParams
	{
		[FieldOffset(0)]
		public bool disable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetDitherUseHeadMaskHideEffect_FunctionParams
	{
		[FieldOffset(0)]
		public bool enable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetOpacityConsiderVisibility_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetMaterialPropertyFloat_FunctionParams
	{
		[FieldOffset(0)]
		public byte bodyType;

		[FieldOffset(4)]
		public float sectionIndex;

		[FieldOffset(8)]
		public byte slotType;

		[FieldOffset(16)]
		public FString propertyName;

		[FieldOffset(32)]
		public float value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SetMaterialPropertyColor_FunctionParams
	{
		[FieldOffset(0)]
		public byte bodyType;

		[FieldOffset(4)]
		public float sectionIndex;

		[FieldOffset(8)]
		public byte slotType;

		[FieldOffset(16)]
		public FString propertyName;

		[FieldOffset(32)]
		public FLinearColor value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __SetMaterialPropertyFloatV2_FunctionParams
	{
		[FieldOffset(0)]
		public FName name;

		[FieldOffset(12)]
		public float value;

		[FieldOffset(16)]
		public byte bodyType;

		[FieldOffset(17)]
		public byte slotType;

		[FieldOffset(18)]
		public byte meshPart;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __AddFloatUpdateParamPermanentByIndexV2_FunctionParams
	{
		[FieldOffset(0)]
		public FName name;

		[FieldOffset(12)]
		public float value;

		[FieldOffset(16)]
		public FName bodyName;

		[FieldOffset(28)]
		public float materialIndex;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetMaterialPropertyColorV2_FunctionParams
	{
		[FieldOffset(0)]
		public FName name;

		[FieldOffset(12)]
		public FLinearColor value;

		[FieldOffset(28)]
		public byte bodyType;

		[FieldOffset(29)]
		public byte slotType;

		[FieldOffset(30)]
		public byte meshPart;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetMaterialReplaceV2_FunctionParams
	{
		[FieldOffset(0)]
		public nint material;

		[FieldOffset(8)]
		public byte bodyType;

		[FieldOffset(9)]
		public byte slotType;

		[FieldOffset(10)]
		public byte meshPart;
	}

	[StructLayout(LayoutKind.Explicit, Size = 3)]
	protected ref struct __RemoveExternalMaterialReplaceV2_FunctionParams
	{
		[FieldOffset(0)]
		public byte bodyType;

		[FieldOffset(1)]
		public byte slotType;

		[FieldOffset(2)]
		public byte meshPart;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetStarScarEnergy_FunctionParams
	{
		[FieldOffset(0)]
		public float value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetCapsuleDither_FunctionParams
	{
		[FieldOffset(0)]
		public float value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetDecalShadowEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool enable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetShouldCastShadow_FunctionParams
	{
		[FieldOffset(0)]
		public bool castShadow;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetEffectProgress_FunctionParams
	{
		[FieldOffset(0)]
		public float progress;

		[FieldOffset(4)]
		public int handleId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetEffectGroupProgress_FunctionParams
	{
		[FieldOffset(0)]
		public float progress;

		[FieldOffset(4)]
		public int groupHandleId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ShouldTickAfterGoDown_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveSeqTick_FunctionParams
	{
		[FieldOffset(0)]
		public float deltaSeconds;
	}

	public ECharacterRenderingType? RenderType;

	public List<CharRenderBase>? AllRenderComps;

	public Dictionary<int, CharRenderBase>? AllRenderCompsMap;

	public bool IsInit;

	public bool IsStartInvoke;

	public float DeltaTime;

	public bool IsOnMobile;

	public Dictionary<int, CharMaterialControlRuntimeDataGroup>? AllMaterialControlRuntimeDataGroupMap;

	public int IndexCount;

	private List<int>? TempRemoveList;

	private List<int>? SequenceHandleIds;

	private bool IsDebug;

	private AActor? CachedOwner;

	private string CachedOwnerName = "";

	private Entity? CachedOwnerEntity;

	protected AActor? LogicOwner;

	protected bool IsLogicOwnerTsEffectActor;

	public bool IsUiUpdate;

	public bool UseMaterialContainerV2 = true;

	public bool CanUpdate = true;

	public static int[] MotionVelocitySquared;

	public static EMaterialShadingRate[] MotionMeshShadingRate;

	public static bool DisableForDebug;

	private USkeletalMeshComponent? Proxy;

	private BP_MotorExtraComponent_C? MotorExtraComp;

	private bool DisableFightDither;

	private float FightDitherRateCache = 1f;

	public static bool GlobalDisableDitherEffect;

	protected bool OnRoleGoDownFinishEventAdded;

	protected Action? RemoveInteractionOnRoleGoDownFinish;

	private bool? IsInDebugModeInternal;

	private bool? IsRecordInternal;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Character/Manager/CharRenderingComponent.CharRenderingComponent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_InteractionConfig;

	private static int __PropertyOffset_DecalShadowConfig;

	private static int __PropertyOffset_MonsterUseBodyEffect;

	private static int __PropertyOffset_UseProxy;

	private static int __PropertyOffset_ProxyMaterialsOverride;

	private TArray<UMaterialInterface>? _ProxyMaterialsOverride;

	private static int __PropertyOffset_ProxyRenderInMainPass;

	private static int __PropertyOffset_ProxyRenderShadow;

	private static int __PropertyOffset_ProxyRenderTrail;

	private static int __PropertyOffset_DitherRemap;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe PDA_InteractionPlayerConfig_C? InteractionConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PDA_InteractionPlayerConfig_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionConfig), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe PDA_DecalShadowConfig_C? DecalShadowConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PDA_DecalShadowConfig_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DecalShadowConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DecalShadowConfig), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool MonsterUseBodyEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MonsterUseBodyEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MonsterUseBodyEffect) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool UseProxy
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseProxy);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseProxy) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<UMaterialInterface> ProxyMaterialsOverride
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ProxyMaterialsOverride ?? (_ProxyMaterialsOverride = new TArray<UMaterialInterface>(((UnrealObject)this).NativePtr + __PropertyOffset_ProxyMaterialsOverride, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool ProxyRenderInMainPass
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProxyRenderInMainPass);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProxyRenderInMainPass) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool ProxyRenderShadow
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProxyRenderShadow);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProxyRenderShadow) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool ProxyRenderTrail
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProxyRenderTrail);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProxyRenderTrail) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float DitherRemap
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DitherRemap);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DitherRemap) = value;
		}
	}

	private bool IsInDebugMode
	{
		get
		{
			if (!Info.Instance.IsGameRunning())
			{
				IsInDebugModeInternal = WorldModel.Instance.IsStandalone || IsRecord || GlobalData.IsPlayInEditor;
			}
			else if (!IsInDebugModeInternal.HasValue)
			{
				IsInDebugModeInternal = GameModeModel.Instance.IsSilentLogin || WorldModel.Instance.IsStandalone || IsRecord || GlobalData.IsPlayInEditor;
			}
			return IsInDebugModeInternal.Value;
		}
	}

	private bool IsRecord
	{
		get
		{
			if (!IsRecordInternal.HasValue)
			{
				IsRecordInternal = ((UActorComponent)this).GetOwner() is AKuroRecordCharacter;
			}
			return IsRecordInternal.Value;
		}
	}

	private void PreBodyInfoRuntimeInitEvent(FName bodyName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		PreBodyInfoRuntimeInit(bodyName);
	}

	private void PostBodyInfoRuntimeInitEvent(FName bodyName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		PostBodyInfoRuntimeInit(bodyName);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual float QuickInitAndAddData(UObject data, ASkeletalMeshActor? meshActor = null)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("QuickInitAndAddData"), StaticClass(), ref num, ref num2))
		{
			return QuickInitAndAddData_Implementation(data, meshActor);
		}
		__QuickInitAndAddData_FunctionParams* ptr = (__QuickInitAndAddData_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->data = ((data != null) ? ((UnrealObject)data).NativePtr : 0);
		ptr->meshActor = ((meshActor != null) ? ((UnrealObject)meshActor).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		float _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected float QuickInitAndAddData_Implementation(UObject data, ASkeletalMeshActor? meshActor = null)
	{
		RenderStats.Init();
		if (!CheckInit())
		{
			Init(ECharacterRenderingType.Sequence);
		}
		if (!(((UActorComponent)this).GetOwner() is TsBaseCharacter) && meshActor != null)
		{
			AddComponentByCase(ECharacterControllerCaseType.BodyCase0, (UMeshComponent?)(object)meshActor.SkeletalMeshComponent);
		}
		int num = AddMaterialControllerData(data);
		SequenceHandleIds.Add(num);
		return num;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual float QuickInitAndAddDataWithMeshComponent(UObject data, UMeshComponent? meshComponent = null)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("QuickInitAndAddDataWithMeshComponent"), StaticClass(), ref num, ref num2))
		{
			return QuickInitAndAddDataWithMeshComponent_Implementation(data, meshComponent);
		}
		__QuickInitAndAddDataWithMeshComponent_FunctionParams* ptr = (__QuickInitAndAddDataWithMeshComponent_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->data = ((data != null) ? ((UnrealObject)data).NativePtr : 0);
		ptr->meshComponent = ((meshComponent != null) ? ((UnrealObject)meshComponent).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		float _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected float QuickInitAndAddDataWithMeshComponent_Implementation(UObject data, UMeshComponent? meshComponent = null)
	{
		RenderStats.Init();
		if (!CheckInit())
		{
			Init(ECharacterRenderingType.Sequence);
		}
		if (!(((UActorComponent)this).GetOwner() is TsBaseCharacter) && meshComponent != null)
		{
			AddComponentByCase(ECharacterControllerCaseType.BodyCase0, meshComponent);
		}
		int num = AddMaterialControllerData(data);
		SequenceHandleIds.Add(num);
		return num;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual float QuickInitAndAddDataGroup(UObject data, ASkeletalMeshActor? meshActor = null)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("QuickInitAndAddDataGroup"), StaticClass(), ref num, ref num2))
		{
			return QuickInitAndAddDataGroup_Implementation(data, meshActor);
		}
		__QuickInitAndAddDataGroup_FunctionParams* ptr = (__QuickInitAndAddDataGroup_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->data = ((data != null) ? ((UnrealObject)data).NativePtr : 0);
		ptr->meshActor = ((meshActor != null) ? ((UnrealObject)meshActor).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		float _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected float QuickInitAndAddDataGroup_Implementation(UObject data, ASkeletalMeshActor? meshActor = null)
	{
		RenderStats.Init();
		if (!CheckInit())
		{
			Init(ECharacterRenderingType.Sequence);
		}
		if (!(((UActorComponent)this).GetOwner() is TsBaseCharacter) && meshActor != null)
		{
			AddComponentByCase(ECharacterControllerCaseType.BodyCase0, (UMeshComponent?)(object)meshActor.SkeletalMeshComponent);
		}
		int num = AddMaterialControllerDataGroup(data);
		SequenceHandleIds.Add(num);
		return num;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual float QuickInitAndAddDataGroupWithMeshComponent(UObject data, UMeshComponent? meshComponent = null)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("QuickInitAndAddDataGroupWithMeshComponent"), StaticClass(), ref num, ref num2))
		{
			return QuickInitAndAddDataGroupWithMeshComponent_Implementation(data, meshComponent);
		}
		__QuickInitAndAddDataGroupWithMeshComponent_FunctionParams* ptr = (__QuickInitAndAddDataGroupWithMeshComponent_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->data = ((data != null) ? ((UnrealObject)data).NativePtr : 0);
		ptr->meshComponent = ((meshComponent != null) ? ((UnrealObject)meshComponent).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		float _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected float QuickInitAndAddDataGroupWithMeshComponent_Implementation(UObject data, UMeshComponent? meshComponent = null)
	{
		RenderStats.Init();
		if (!CheckInit())
		{
			Init(ECharacterRenderingType.Sequence);
		}
		if (!(((UActorComponent)this).GetOwner() is TsBaseCharacter) && meshComponent != null)
		{
			AddComponentByCase(ECharacterControllerCaseType.BodyCase0, meshComponent);
		}
		int num = AddMaterialControllerDataGroup(data);
		SequenceHandleIds.Add(num);
		return num;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void Init(ECharacterRenderingType renderType)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("Init"), StaticClass(), ref num, ref num2))
		{
			Init_Implementation(renderType);
			return;
		}
		__Init_FunctionParams* ptr = (__Init_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->renderType = (byte)renderType;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void Init_Implementation(ECharacterRenderingType renderType)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Invalid comparison between Unknown and I4
		if (!((UnrealObject)this).IsValid())
		{
			return;
		}
		bool flag = false;
		CachedOwner = ((UActorComponent)this).GetOwner();
		CachedOwnerName = ((UnrealUObject)CachedOwner).GetName();
		if (CachedOwner is TsBaseCharacter tsBaseCharacter)
		{
			CachedOwnerEntity = tsBaseCharacter.GetEntityNoBlueprint();
		}
		if (IsInit)
		{
			Log.Instance.Info((ELogModule)77, (ELogAuthor)13, "材质控制器已初始化", new ReadOnlySpan<(string, object)>(("Actor", (object)CachedOwnerName)));
			flag = true;
		}
		if (renderType == ECharacterRenderingType.Error)
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)13, "错误：初始化参数错误. 初始化类型不应为Error", new ReadOnlySpan<(string, object)>(("Actor", (object)CachedOwnerName)));
			flag = true;
		}
		if (flag)
		{
			return;
		}
		if (renderType == ECharacterRenderingType.Effect)
		{
			IsUiUpdate = GlobalData.IsUiSceneOpen;
		}
		if (renderType == ECharacterRenderingType.Npc && CachedOwner is TsBaseCharacter tsBaseCharacter2 && ((ACharacter)tsBaseCharacter2).Mesh != null)
		{
			((UPrimitiveComponent)((ACharacter)tsBaseCharacter2).Mesh).IsSpecialForLocalLightShadow = true;
		}
		DeltaTime = 0f;
		IsOnMobile = (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldFeatureLevel((UObject)(object)GlobalData.World) == 0;
		AllRenderComps = new List<CharRenderBase>();
		AllRenderCompsMap = new Dictionary<int, CharRenderBase>();
		IsInit = false;
		IsStartInvoke = false;
		RenderType = renderType;
		TempRemoveList = new List<int>();
		SequenceHandleIds = new List<int>();
		IsDebug = false;
		CharRenderBase[] renderComps = GetRenderComps();
		foreach (CharRenderBase charRenderBase in renderComps)
		{
			if (AllRenderCompsMap.ContainsKey(charRenderBase.GetComponentId()))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Actor", CachedOwnerName);
				buffer[1] = ("渲染模块ID", charRenderBase.GetComponentId());
				instance.Error((ELogModule)77, (ELogAuthor)13, "错误:重复添加渲染模块 ID", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				AllRenderCompsMap[charRenderBase.GetComponentId()] = charRenderBase;
				AllRenderComps.Add(charRenderBase);
				charRenderBase.Awake(this);
			}
		}
		IsInit = true;
		IsStartInvoke = false;
		IndexCount = 0;
		AllMaterialControlRuntimeDataGroupMap = new Dictionary<int, CharMaterialControlRuntimeDataGroup>();
		InvokeStart();
	}

	private CharRenderBase? AddRenderCompDynamic(CharRenderBase comp)
	{
		if (!IsInit)
		{
			return null;
		}
		if (AllRenderCompsMap.ContainsKey(comp.GetComponentId()))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", CachedOwnerName);
			buffer[1] = ("渲染模块ID", comp.GetComponentId());
			instance.Error((ELogModule)77, (ELogAuthor)13, "错误:动态重复添加渲染模块 ID", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		comp.Awake(this);
		AllRenderCompsMap[comp.GetComponentId()] = comp;
		AllRenderComps.Add(comp);
		try
		{
			comp.Start();
		}
		catch
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Actor", ((UActorComponent)this).GetOwner());
			buffer2[1] = ("组件ID", comp.GetComponentId());
			instance2.Error((ELogModule)77, (ELogAuthor)26, "错误:动态添加组件初始化错误:", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		if (!comp.GetIsInitSuc())
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("Actor", ((UActorComponent)this).GetOwner());
			buffer3[1] = ("组件ID", comp.GetComponentId());
			instance3.Error((ELogModule)77, (ELogAuthor)26, "错误:动态添加组件初始化错误:", (ReadOnlySpan<(string, object)>)buffer3);
			return null;
		}
		return comp;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetLogicOwner(AActor? owner)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetLogicOwner"), StaticClass(), ref num, ref num2))
		{
			SetLogicOwner_Implementation(owner);
			return;
		}
		__SetLogicOwner_FunctionParams* ptr = (__SetLogicOwner_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->owner = ((owner != null) ? ((UnrealObject)owner).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetLogicOwner_Implementation(AActor? owner)
	{
		LogicOwner = owner;
		if (LogicOwner != null)
		{
			IsLogicOwnerTsEffectActor = LogicOwner is AEffectSystemActor;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddComponent(string skelName, UMeshComponent skeletalComp)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddComponent"), StaticClass(), ref num, ref num2))
		{
			AddComponent_Implementation(skelName, skeletalComp);
			return;
		}
		__AddComponent_FunctionParams* ptr = (__AddComponent_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->skelName), skelName);
		ptr->skeletalComp = ((skeletalComp != null) ? ((UnrealObject)skeletalComp).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddComponent_Implementation(string skelName, UMeshComponent skeletalComp)
	{
		if (IsInDebugMode)
		{
			Log.Instance.Warn((ELogModule)77, (ELogAuthor)41, "【DEPRECATED】请使用AddComponentByCase接口", default(ReadOnlySpan<(string, object)>));
		}
		AddComponentInner(skelName, skeletalComp, useEmptyMaterial: false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddComponentWithEmptyMaterial(string skelName, UMeshComponent skeletalComp)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddComponentWithEmptyMaterial"), StaticClass(), ref num, ref num2))
		{
			AddComponentWithEmptyMaterial_Implementation(skelName, skeletalComp);
			return;
		}
		__AddComponentWithEmptyMaterial_FunctionParams* ptr = (__AddComponentWithEmptyMaterial_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->skelName), skelName);
		ptr->skeletalComp = ((skeletalComp != null) ? ((UnrealObject)skeletalComp).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddComponentWithEmptyMaterial_Implementation(string skelName, UMeshComponent skeletalComp)
	{
		AddComponentInner(skelName, skeletalComp, useEmptyMaterial: true);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void RemoveComponent(string skelName)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemoveComponent"), StaticClass(), ref num, ref num2))
		{
			RemoveComponent_Implementation(skelName);
			return;
		}
		__RemoveComponent_FunctionParams* ptr = (__RemoveComponent_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->skelName), skelName);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void RemoveComponent_Implementation(string skelName)
	{
		if (IsInDebugMode)
		{
			Log.Instance.Warn((ELogModule)77, (ELogAuthor)41, "【DEPRECATED】请使用RemoveComponentByCase接口", default(ReadOnlySpan<(string, object)>));
		}
		RemoveComponentInner(skelName);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddComponentByCase(ECharacterControllerCaseType caseType, UMeshComponent? skeletalComp)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddComponentByCase"), StaticClass(), ref num, ref num2))
		{
			AddComponentByCase_Implementation(caseType, skeletalComp);
			return;
		}
		__AddComponentByCase_FunctionParams* ptr = (__AddComponentByCase_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->caseType = (byte)caseType;
		ptr->skeletalComp = ((skeletalComp != null) ? ((UnrealObject)skeletalComp).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddComponentByCase_Implementation(ECharacterControllerCaseType caseType, UMeshComponent? skeletalComp)
	{
		if (skeletalComp == null)
		{
			Log.Instance.Warn((ELogModule)77, (ELogAuthor)13, "添加的MeshComponent是失效的", new ReadOnlySpan<(string, object)>(("Actor", (object)CachedOwner)));
			return;
		}
		string text = RenderConfig.MaterialControlAllCaseArray[(uint)caseType];
		if (text != null)
		{
			AddComponentInner(text, skeletalComp, useEmptyMaterial: false);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void RemoveComponentByCase(ECharacterControllerCaseType caseType)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemoveComponentByCase"), StaticClass(), ref num, ref num2))
		{
			RemoveComponentByCase_Implementation(caseType);
			return;
		}
		__RemoveComponentByCase_FunctionParams* ptr = (__RemoveComponentByCase_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->caseType = (byte)caseType;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void RemoveComponentByCase_Implementation(ECharacterControllerCaseType caseType)
	{
		string text = RenderConfig.MaterialControlAllCaseArray[(uint)caseType];
		if (text != null)
		{
			RemoveComponentInner(text);
		}
	}

	public void AddComponentInner(string skelName, UMeshComponent skeletalComp, bool useEmptyMaterial)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		if (UseMaterialContainerV2)
		{
			AddComponentInnerV2(skelName, skeletalComp, useEmptyMaterial);
		}
		else
		{
			CharMaterialContainer charMaterialContainer = GetComponent(1) as CharMaterialContainer;
			CharMaterialController charMaterialController = GetComponent(2) as CharMaterialController;
			bool flag = false;
			charMaterialController?.RemoveSkeletalMeshMaterialControllerData(skelName);
			if (charMaterialContainer != null)
			{
				charMaterialContainer.RemoveSkeletalComponent(skelName);
				flag = charMaterialContainer.AddSkeletalComponent((USkeletalMeshComponent)skeletalComp, skelName, useEmptyMaterial);
			}
			if (!flag)
			{
				Log.Instance.Warn((ELogModule)77, (ELogAuthor)13, "添加的MeshComponent是失效的!", new ReadOnlySpan<(string, object)>(("Actor", (object)CachedOwner)));
			}
		}
		AddComponentForDecalShadow(skelName, (UPrimitiveComponent)(object)skeletalComp);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddComponentInnerV2(string skelName, UMeshComponent skeletalComp, bool useEmptyMaterial)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddComponentInnerV2"), StaticClass(), ref num, ref num2))
		{
			AddComponentInnerV2_Implementation(skelName, skeletalComp, useEmptyMaterial);
			return;
		}
		__AddComponentInnerV2_FunctionParams* ptr = (__AddComponentInnerV2_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->skelName), skelName);
		ptr->skeletalComp = ((skeletalComp != null) ? ((UnrealObject)skeletalComp).NativePtr : 0);
		ptr->useEmptyMaterial = useEmptyMaterial;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddComponentInnerV2_Implementation(string skelName, UMeshComponent skeletalComp, bool useEmptyMaterial)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.RemoveSkeletalComponent(skelName);
			charMaterialContainerV.AddSkeletalComponent((USkeletalMeshComponent)skeletalComp, skelName, useEmptyMaterial);
		}
	}

	public void RemoveComponentInner(string skelName)
	{
		if (UseMaterialContainerV2)
		{
			RemoveComponentInnerV2(skelName);
		}
		else
		{
			CharMaterialContainer charMaterialContainer = GetComponent(1) as CharMaterialContainer;
			if (GetComponent(2) is CharMaterialController charMaterialController)
			{
				charMaterialController.RemoveSkeletalMeshMaterialControllerData(skelName);
			}
			if (charMaterialContainer != null && !charMaterialContainer.RemoveSkeletalComponent(skelName))
			{
				Log.Instance.Warn((ELogModule)77, (ELogAuthor)13, "无法找到要删除的MeshComponent", new ReadOnlySpan<(string, object)>(("Actor", (object)((UActorComponent)this).GetOwner())));
			}
		}
		RemoveComponentFromDecalShadow(skelName);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void RemoveComponentInnerV2(string skelName)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemoveComponentInnerV2"), StaticClass(), ref num, ref num2))
		{
			RemoveComponentInnerV2_Implementation(skelName);
			return;
		}
		__RemoveComponentInnerV2_FunctionParams* ptr = (__RemoveComponentInnerV2_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->skelName), skelName);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void RemoveComponentInnerV2_Implementation(string skelName)
	{
		if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.RemoveSkeletalComponent(skelName);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual USkeletalMeshComponent? GetSkeletalMeshComponent(string skelName)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetSkeletalMeshComponent"), StaticClass(), ref num, ref num2))
		{
			return GetSkeletalMeshComponent_Implementation(skelName);
		}
		__GetSkeletalMeshComponent_FunctionParams* ptr = (__GetSkeletalMeshComponent_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->skelName), skelName);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return orCreateUObjectByNativePointer;
	}

	protected USkeletalMeshComponent? GetSkeletalMeshComponent_Implementation(string skelName)
	{
		if (UseMaterialContainerV2)
		{
			if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
			{
				return charMaterialContainerV.GetSkeletalComponent(skelName);
			}
		}
		else if (GetComponent(1) is CharMaterialContainer charMaterialContainer)
		{
			return ((charMaterialContainer.AllBodyInfoList != null && charMaterialContainer.AllBodyInfoList.ContainsKey(skelName)) ? charMaterialContainer.AllBodyInfoList[skelName] : null)?.SkeletalComp;
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual FName GetSkeletalMeshComponentBodyName(USkeletalMeshComponent skeletalComp)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetSkeletalMeshComponentBodyName"), StaticClass(), ref num, ref num2))
		{
			return GetSkeletalMeshComponentBodyName_Implementation(skeletalComp);
		}
		__GetSkeletalMeshComponentBodyName_FunctionParams* ptr = (__GetSkeletalMeshComponentBodyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->skeletalComp = ((skeletalComp != null) ? ((UnrealObject)skeletalComp).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		FName _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected FName GetSkeletalMeshComponentBodyName_Implementation(USkeletalMeshComponent skeletalComp)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (UseMaterialContainerV2 && GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			return charMaterialContainerV.GetSkeletalMeshComponentBodyName(skeletalComp);
		}
		return FName.NAME_None;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool CheckInit()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("CheckInit"), StaticClass(), ref num, ref num2))
		{
			return CheckInit_Implementation();
		}
		__CheckInit_FunctionParams* ptr = (__CheckInit_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool CheckInit_Implementation()
	{
		return IsInit;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetDebug(bool value)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetDebug"), StaticClass(), ref num, ref num2))
		{
			SetDebug_Implementation(value);
			return;
		}
		__SetDebug_FunctionParams* ptr = (__SetDebug_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetDebug_Implementation(bool value)
	{
		IsDebug = value;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual PD_MaterialDebug_C? GetDebugInfo()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetDebugInfo"), StaticClass(), ref num, ref num2))
		{
			return GetDebugInfo_Implementation();
		}
		__GetDebugInfo_FunctionParams* ptr = (__GetDebugInfo_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		PD_MaterialDebug_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<PD_MaterialDebug_C>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return orCreateUObjectByNativePointer;
	}

	protected PD_MaterialDebug_C? GetDebugInfo_Implementation()
	{
		if (!(GetComponent(2) is CharMaterialController charMaterialController))
		{
			return null;
		}
		if (IsDebug)
		{
			charMaterialController.EnableDebug = true;
			return charMaterialController.DebugInfo;
		}
		charMaterialController.EnableDebug = false;
		return null;
	}

	public CharRenderBase? GetComponent(int componentId)
	{
		if (IsInit && AllRenderCompsMap.ContainsKey(componentId))
		{
			return AllRenderCompsMap[componentId];
		}
		return null;
	}

	public void Tick(float delta)
	{
		Update(delta);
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
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveEndPlay"), StaticClass(), ref num, ref num2))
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

	protected virtual void ReceiveEndPlay_Implementation(EEndPlayReason endPlayReason)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)endPlayReason != 2)
		{
			Destroy();
		}
	}

	public float GetDeltaTime()
	{
		return DeltaTime;
	}

	public float GetTimeDilation(LogicalTimeDilationOut outVal)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		float num = (RenderModuleController.Instance.IsGamePaused ? 0f : RenderModuleController.Instance.GlobalTimeDilation);
		if (num == 0f)
		{
			return 0f;
		}
		if (LogicOwner != null && IsLogicOwnerTsEffectActor)
		{
			AEffectSystemActor val = (AEffectSystemActor)LogicOwner;
			num *= val.GetTimeScale();
		}
		else
		{
			Entity? cachedOwnerEntity = CachedOwnerEntity;
			CharacterTimeScaleComponent characterTimeScaleComponent = ((cachedOwnerEntity != null) ? cachedOwnerEntity.GetComponent<CharacterTimeScaleComponent>() : null);
			if (characterTimeScaleComponent != null)
			{
				float num2 = CachedOwnerEntity.TimeDilation * characterTimeScaleComponent.CurrentTimeScale;
				if (num2 > 1f)
				{
					num *= num2;
				}
				outVal.LogicalTimeDilation = num2;
			}
		}
		return num;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool GetInWater(float depthThreshold = 2f)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetInWater"), StaticClass(), ref num, ref num2))
		{
			return GetInWater_Implementation(depthThreshold);
		}
		__GetInWater_FunctionParams* ptr = (__GetInWater_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->depthThreshold = depthThreshold;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool GetInWater_Implementation(float depthThreshold = 2f)
	{
		return (GetComponent(5) as CharSceneInteraction)?.GetInWater(depthThreshold) ?? false;
	}

	public float GetWaterHitLocationZ()
	{
		if (GetComponent(5) is CharSceneInteraction charSceneInteraction)
		{
			return (float)charSceneInteraction.GetWaterHitLocationZ();
		}
		return 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool GetInAudioShr()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetInAudioShr"), StaticClass(), ref num, ref num2))
		{
			return GetInAudioShr_Implementation();
		}
		__GetInAudioShr_FunctionParams* ptr = (__GetInAudioShr_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool GetInAudioShr_Implementation()
	{
		if (!(GetComponent(5) is CharSceneInteraction charSceneInteraction))
		{
			return false;
		}
		return charSceneInteraction.GetInAudioShr();
	}

	public FName GetAudioShrTag()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (!(GetComponent(5) is CharSceneInteraction charSceneInteraction))
		{
			return FNameUtil.NONE;
		}
		return charSceneInteraction.GetAudioShrTag();
	}

	public ECharacterRenderingType? GetRenderType()
	{
		return RenderType;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ResetAllRenderingState()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ResetAllRenderingState"), StaticClass(), ref num, ref num2))
		{
			ResetAllRenderingState_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ResetAllRenderingState_Implementation()
	{
		foreach (CharRenderBase allRenderComp in AllRenderComps)
		{
			if (allRenderComp.GetIsInitSuc())
			{
				allRenderComp.OnResetRenderState();
			}
		}
		foreach (int key in AllMaterialControlRuntimeDataGroupMap.Keys)
		{
			EventSystem.Instance.EmitWithTarget(this, EEventName.OnRemoveMaterialControllerGroup, key);
		}
		AllMaterialControlRuntimeDataGroupMap?.Clear();
	}

	public void PreBodyInfoRuntimeInit(FName bodyName)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (CharRenderBase allRenderComp in AllRenderComps)
		{
			if (allRenderComp.GetIsInitSuc())
			{
				allRenderComp.PreBodyInfoRuntimeInit(bodyName);
			}
		}
	}

	public void PostBodyInfoRuntimeInit(FName bodyName)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (CharRenderBase allRenderComp in AllRenderComps)
		{
			if (allRenderComp.GetIsInitSuc())
			{
				allRenderComp.PostBodyInfoRuntimeInit(bodyName);
			}
		}
	}

	public void ResetAllRenderingStateForDebug()
	{
		if (GetComponent(2) is CharMaterialController charMaterialController && charMaterialController.AllMaterialControlRuntimeDataMap.Count > 0)
		{
			charMaterialController.PrintCurrentInfo();
			ResetAllRenderingState();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual int AddMaterialControllerDataGroup(UObject? data)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddMaterialControllerDataGroup"), StaticClass(), ref num, ref num2))
		{
			return AddMaterialControllerDataGroup_Implementation(data);
		}
		__AddMaterialControllerDataGroup_FunctionParams* ptr = (__AddMaterialControllerDataGroup_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->data = ((data != null) ? ((UnrealObject)data).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected int AddMaterialControllerDataGroup_Implementation(UObject? data)
	{
		return (int)AddMaterialControllerDataGroupWithAnimObject(data);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual float AddMaterialControllerDataGroupWithAnimObject(UObject? data, USkeletalMeshComponent? animObject = null)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddMaterialControllerDataGroupWithAnimObject"), StaticClass(), ref num, ref num2))
		{
			return AddMaterialControllerDataGroupWithAnimObject_Implementation(data, animObject);
		}
		__AddMaterialControllerDataGroupWithAnimObject_FunctionParams* ptr = (__AddMaterialControllerDataGroupWithAnimObject_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->data = ((data != null) ? ((UnrealObject)data).NativePtr : 0);
		ptr->animObject = ((animObject != null) ? ((UnrealObject)animObject).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		float _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected float AddMaterialControllerDataGroupWithAnimObject_Implementation(UObject? data, USkeletalMeshComponent? animObject = null)
	{
		if (!(data is PD_CharacterControllerDataGroup_C pD_CharacterControllerDataGroup_C))
		{
			return -1f;
		}
		int num = ++IndexCount;
		int num2 = 0;
		num2 = ((!UseMaterialContainerV2) ? (GetComponent(2) as CharMaterialController).AllMaterialControlRuntimeDataMap.Count : (GetComponent(14) as CharMaterialControllerV2).GetEffectCount());
		if (num2 > 20)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Actor", ((UActorComponent)this).GetOwner());
			buffer[1] = ("添加的材质控制器名称", data);
			buffer[2] = ("ID", num);
			instance.Error((ELogModule)77, (ELogAuthor)13, "材质控制器添加失败，超过单个角色的材质控制器队列数量，检查是否进行了材质控制器移除和材质控制器特效的持续时间", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (pD_CharacterControllerDataGroup_C.CleanOriginEffect)
		{
			CleanOriginEffect();
		}
		CharMaterialControlRuntimeDataGroup charMaterialControlRuntimeDataGroup = new CharMaterialControlRuntimeDataGroup();
		charMaterialControlRuntimeDataGroup.Init(this, pD_CharacterControllerDataGroup_C, animObject);
		AllMaterialControlRuntimeDataGroupMap[num] = charMaterialControlRuntimeDataGroup;
		EventSystem.Instance.EmitWithTarget<UObject, int>(this, EEventName.OnAddMaterialControllerGroup, data, num);
		return num;
	}

	public void CleanOriginEffect()
	{
		if (GetComponent(14) is CharMaterialControllerV2 charMaterialControllerV)
		{
			charMaterialControllerV.CleanOriginEffectByOtherData();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void RemoveMaterialControllerDataGroup(int handle)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemoveMaterialControllerDataGroup"), StaticClass(), ref num, ref num2))
		{
			RemoveMaterialControllerDataGroup_Implementation(handle);
			return;
		}
		__RemoveMaterialControllerDataGroup_FunctionParams* ptr = (__RemoveMaterialControllerDataGroup_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->handle = handle;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void RemoveMaterialControllerDataGroup_Implementation(int handle)
	{
		if (AllMaterialControlRuntimeDataGroupMap.TryGetValue(handle, out CharMaterialControlRuntimeDataGroup value))
		{
			value.EndState();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void RemoveMaterialControllerDataGroupWithEnding(int handle)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemoveMaterialControllerDataGroupWithEnding"), StaticClass(), ref num, ref num2))
		{
			RemoveMaterialControllerDataGroupWithEnding_Implementation(handle);
			return;
		}
		__RemoveMaterialControllerDataGroupWithEnding_FunctionParams* ptr = (__RemoveMaterialControllerDataGroupWithEnding_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->handle = handle;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void RemoveMaterialControllerDataGroupWithEnding_Implementation(int handle)
	{
		if (AllMaterialControlRuntimeDataGroupMap.TryGetValue(handle, out CharMaterialControlRuntimeDataGroup value))
		{
			value.EndStateWithEnding();
		}
	}

	public AActor? GetCachedOwner()
	{
		return CachedOwner;
	}

	public string GetCachedOwnerName()
	{
		return CachedOwnerName;
	}

	public Entity? GetCachedOwnerEntity()
	{
		return CachedOwnerEntity;
	}

	private int AddMaterialControllerDataInner(PD_CharacterControllerData_C? data, UObject? userData = null, USkeletalMeshComponent? animObject = null)
	{
		if (data == null)
		{
			return -1;
		}
		if (((UKuroMaterialControllerDataAsset)data).CleanOriginEffect)
		{
			CleanOriginEffect();
		}
		int num = -1;
		if (UseMaterialContainerV2)
		{
			num = AddMaterialControllerDataInnerV2(data, userData, animObject);
		}
		else
		{
			if (!(GetComponent(2) is CharMaterialController charMaterialController))
			{
				return -1;
			}
			if (DisableForDebug)
			{
				ResetAllRenderingStateForDebug();
				return -1;
			}
			num = charMaterialController.AddMaterialControllerData(data, userData);
		}
		EventSystem.Instance.EmitWithTarget<PD_CharacterControllerData_C, UObject, int>(this, EEventName.OnAddMaterialController, data, userData, num);
		return num;
	}

	public void OnRemoveMaterialController(int handle)
	{
	}

	private int AddMaterialControllerDataInnerV2(PD_CharacterControllerData_C data, UObject? userData = null, USkeletalMeshComponent? animObject = null)
	{
		if (!(GetComponent(14) is CharMaterialControllerV2 charMaterialControllerV))
		{
			return -1;
		}
		return charMaterialControllerV.AddMaterialControllerData(data, userData, animObject);
	}

	public int AddMaterialControllerDataWithUserData(UObject? data, UObject? userData)
	{
		PD_CharacterControllerData_C data2 = data as PD_CharacterControllerData_C;
		return AddMaterialControllerDataInner(data2, userData);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual float AddMaterialControllerDataWithAnimObject(UObject? data, USkeletalMeshComponent? animObject, UObject? userData = null)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddMaterialControllerDataWithAnimObject"), StaticClass(), ref num, ref num2))
		{
			return AddMaterialControllerDataWithAnimObject_Implementation(data, animObject, userData);
		}
		__AddMaterialControllerDataWithAnimObject_FunctionParams* ptr = (__AddMaterialControllerDataWithAnimObject_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->data = ((data != null) ? ((UnrealObject)data).NativePtr : 0);
		ptr->animObject = ((animObject != null) ? ((UnrealObject)animObject).NativePtr : 0);
		ptr->userData = ((userData != null) ? ((UnrealObject)userData).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		float _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected float AddMaterialControllerDataWithAnimObject_Implementation(UObject? data, USkeletalMeshComponent? animObject, UObject? userData = null)
	{
		PD_CharacterControllerData_C data2 = data as PD_CharacterControllerData_C;
		return AddMaterialControllerDataInner(data2, userData, animObject);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual int AddMaterialControllerData(UObject? data)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddMaterialControllerData"), StaticClass(), ref num, ref num2))
		{
			return AddMaterialControllerData_Implementation(data);
		}
		__AddMaterialControllerData_FunctionParams* ptr = (__AddMaterialControllerData_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->data = ((data != null) ? ((UnrealObject)data).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected int AddMaterialControllerData_Implementation(UObject? data)
	{
		PD_CharacterControllerData_C data2 = data as PD_CharacterControllerData_C;
		return AddMaterialControllerDataInner(data2);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void RemoveMaterialControllerData(int handle)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemoveMaterialControllerData"), StaticClass(), ref num, ref num2))
		{
			RemoveMaterialControllerData_Implementation(handle);
			return;
		}
		__RemoveMaterialControllerData_FunctionParams* ptr = (__RemoveMaterialControllerData_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->handle = handle;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void RemoveMaterialControllerData_Implementation(int handle)
	{
		if (UseMaterialContainerV2)
		{
			if (GetComponent(14) is CharMaterialControllerV2 charMaterialControllerV)
			{
				charMaterialControllerV.RemoveMaterialControllerData(handle);
			}
		}
		else if (GetComponent(2) is CharMaterialController charMaterialController)
		{
			charMaterialController.RemoveMaterialControllerData(handle);
		}
	}

	public void RemoveAllUnloopedEffects()
	{
		if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.RemoveAllUnloopedEffects();
		}
	}

	public void UpdateMaterialEffectsOnly()
	{
		if (UseMaterialContainerV2 && GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.UpdateEffectsOnly();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetEffectPause(int handle, bool paused)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetEffectPause"), StaticClass(), ref num, ref num2))
		{
			SetEffectPause_Implementation(handle, paused);
			return;
		}
		__SetEffectPause_FunctionParams* ptr = (__SetEffectPause_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->handle = handle;
		ptr->paused = paused;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetEffectPause_Implementation(int handle, bool paused)
	{
		if (UseMaterialContainerV2 && GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.SetEffectPause(handle, paused);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void RemoveMaterialControllerDataWithEnding(int handle)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemoveMaterialControllerDataWithEnding"), StaticClass(), ref num, ref num2))
		{
			RemoveMaterialControllerDataWithEnding_Implementation(handle);
			return;
		}
		__RemoveMaterialControllerDataWithEnding_FunctionParams* ptr = (__RemoveMaterialControllerDataWithEnding_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->handle = handle;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void RemoveMaterialControllerDataWithEnding_Implementation(int handle)
	{
		if (UseMaterialContainerV2)
		{
			if (GetComponent(14) is CharMaterialControllerV2 charMaterialControllerV)
			{
				charMaterialControllerV.RemoveMaterialControllerDataWithEnding(handle);
			}
		}
		else if (GetComponent(2) is CharMaterialController charMaterialController)
		{
			charMaterialController.RemoveMaterialControllerDataWithEnding(handle);
		}
	}

	public void UpdateNpcDitherComponent()
	{
		if (IsInit)
		{
			if (RenderType != ECharacterRenderingType.Npc)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Owner", CachedOwnerName);
				buffer[1] = ("EntityId", ((ObjectBase)(CachedOwnerEntity?)).Id);
				buffer[2] = ("实际类型", RenderType);
				instance.Error((ELogModule)77, (ELogAuthor)26, "NPC更新不是NPC类型", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (GetComponent(3) is CharDitherEffect charDitherEffect)
			{
				charDitherEffect.UpdateNpcDitherComponent();
			}
		}
	}

	public void SetjaegerParameterModify(FLinearColor Dyecolor0, FLinearColor Dyecolor1, FLinearColor Dyecolor2, FLinearColor Dyecolor3, string JaegerPartName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		CharJaegerParameterModify charJaegerParameterModify = GetComponent(16) as CharJaegerParameterModify;
		try
		{
			charJaegerParameterModify.SetModifyParams(new JaegerParameter(Dyecolor0, Dyecolor1, Dyecolor2, Dyecolor3), JaegerPartName);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)24, (ELogAuthor)123, "CharacterRenderingComponent.jaegerParameterModify执行异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetDitherEffect(float ditherRate, ECharacterDitherType ditherType)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetDitherEffect"), StaticClass(), ref num, ref num2))
		{
			SetDitherEffect_Implementation(ditherRate, ditherType);
			return;
		}
		__SetDitherEffect_FunctionParams* ptr = (__SetDitherEffect_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->ditherRate = ditherRate;
		ptr->ditherType = (byte)ditherType;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetDitherEffect_Implementation(float ditherRate, ECharacterDitherType ditherType)
	{
		if (!(GetComponent(3) is CharDitherEffect charDitherEffect))
		{
			return;
		}
		float num = ditherRate;
		if (ditherType == ECharacterDitherType.Fight)
		{
			FightDitherRateCache = ditherRate;
			num = (DisableFightDither ? 1f : ditherRate);
		}
		num = (GlobalDisableDitherEffect ? 1f : num);
		num = MathUtils.Instance.Clamp(num / (1f - DitherRemap), 0f, 1f);
		try
		{
			charDitherEffect.SetDitherEffect(num, ditherType);
			SetBodyEffectOpacity(charDitherEffect.GetDitherRate());
			SetDecalShadowOpacity(charDitherEffect.GetDitherRate());
			SetRealTimeShadowOpacity(charDitherEffect.GetDitherRate());
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)24, (ELogAuthor)26, "CharacterRenderingComponent.SetDitherEffect执行异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetDisableFightDither(bool disable)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetDisableFightDither"), StaticClass(), ref num, ref num2))
		{
			SetDisableFightDither_Implementation(disable);
			return;
		}
		__SetDisableFightDither_FunctionParams* ptr = (__SetDisableFightDither_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->disable = disable;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetDisableFightDither_Implementation(bool disable)
	{
		DisableFightDither = disable;
		SetDitherEffect(FightDitherRateCache, ECharacterDitherType.Fight);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetDitherApplyAll()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetDitherApplyAll"), StaticClass(), ref num, ref num2))
		{
			SetDitherApplyAll_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void SetDitherApplyAll_Implementation()
	{
		if (GetComponent(3) is CharDitherEffect charDitherEffect)
		{
			charDitherEffect.SetDitherMask(Array.Empty<EKuroCharMeshPart>(), onlyDitherInMainPass: false);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetDitherApplyHeadsOnly()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetDitherApplyHeadsOnly"), StaticClass(), ref num, ref num2))
		{
			SetDitherApplyHeadsOnly_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void SetDitherApplyHeadsOnly_Implementation()
	{
		if (GetComponent(3) is CharDitherEffect charDitherEffect)
		{
			charDitherEffect.SetDitherMask(RenderConfig.MeshPartsHeadArray, onlyDitherInMainPass: true);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetDitherUseHeadMaskHideEffect(bool enable)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetDitherUseHeadMaskHideEffect"), StaticClass(), ref num, ref num2))
		{
			SetDitherUseHeadMaskHideEffect_Implementation(enable);
			return;
		}
		__SetDitherUseHeadMaskHideEffect_FunctionParams* ptr = (__SetDitherUseHeadMaskHideEffect_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->enable = enable;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetDitherUseHeadMaskHideEffect_Implementation(bool enable)
	{
		if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.EnableTickGetHeadPosInAllMeshes(enable);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void TempRemoveDither()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("TempRemoveDither"), StaticClass(), ref num, ref num2))
		{
			TempRemoveDither_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void TempRemoveDither_Implementation()
	{
		if (GetComponent(3) is CharDitherEffect charDitherEffect)
		{
			charDitherEffect.TempRemoveDither();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void TempRecoverDither()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("TempRecoverDither"), StaticClass(), ref num, ref num2))
		{
			TempRecoverDither_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void TempRecoverDither_Implementation()
	{
		if (GetComponent(3) is CharDitherEffect charDitherEffect)
		{
			charDitherEffect.TempRecoverDither();
		}
	}

	public void RegisterBodyEffect(int handle)
	{
		if (!IsInit)
		{
			return;
		}
		CharBodyEffect charBodyEffect = GetComponent(9) as CharBodyEffect;
		if (charBodyEffect == null)
		{
			charBodyEffect = AddRenderCompDynamic(new CharBodyEffect()) as CharBodyEffect;
			if (charBodyEffect == null)
			{
				return;
			}
		}
		charBodyEffect.RegisterEffect(handle);
	}

	public void UnregisterBodyEffect(int handle)
	{
		if (GetComponent(9) is CharBodyEffect charBodyEffect)
		{
			charBodyEffect.UnregisterEffect(handle);
		}
	}

	protected void SetBodyEffectOpacity(float opacity)
	{
		if (GetComponent(9) is CharBodyEffect charBodyEffect)
		{
			charBodyEffect.SetOpacity(opacity);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual float GetOpacityConsiderVisibility()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetOpacityConsiderVisibility"), StaticClass(), ref num, ref num2))
		{
			return GetOpacityConsiderVisibility_Implementation();
		}
		__GetOpacityConsiderVisibility_FunctionParams* ptr = (__GetOpacityConsiderVisibility_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		float _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected float GetOpacityConsiderVisibility_Implementation()
	{
		if (!(GetComponent(9) is CharBodyEffect charBodyEffect))
		{
			return 1f;
		}
		return charBodyEffect.GetOpacityConsiderVisibility();
	}

	public void AddInteraction(PDA_InteractionPlayerConfig_C? data, float updateInternalScale = 1f)
	{
		if (data != null)
		{
			if (GetComponent(5) is CharSceneInteraction charSceneInteraction && !charSceneInteraction.GetIsPossed())
			{
				charSceneInteraction.PossCharacter(data, updateInternalScale);
			}
			if (GetComponent(11) is CharGrassInteraction charGrassInteraction)
			{
				charGrassInteraction.SetConfig(data);
			}
			if (!OnRoleGoDownFinishEventAdded && CachedOwnerEntity != null)
			{
				RemoveInteractionOnRoleGoDownFinish = RemoveInteraction;
				EventSystem.Instance.AddWithTarget(CachedOwnerEntity, EEventName.OnRoleGoDownFinish, RemoveInteractionOnRoleGoDownFinish);
				OnRoleGoDownFinishEventAdded = true;
			}
		}
	}

	public void RemoveInteraction()
	{
		if (GetComponent(5) is CharSceneInteraction charSceneInteraction)
		{
			charSceneInteraction.UnpossCharacter();
		}
		if (GetComponent(11) is CharGrassInteraction charGrassInteraction)
		{
			charGrassInteraction.SetEnabled(enabled: false);
		}
	}

	public void AddMotorExtraCompInner(PD_MotorExtraComponentData_C? data)
	{
		if (MotorExtraComp == null || !((UnrealObject)MotorExtraComp).IsValid())
		{
			MotorExtraComp = new BP_MotorExtraComponent_C();
		}
		MotorExtraComp?.AddAllMotorExtraComponent_Func((UObject?)(object)data, ((UActorComponent)this).GetOwner());
	}

	public void AddMotorExtraComp(UObject? data)
	{
		PD_MotorExtraComponentData_C data2 = data as PD_MotorExtraComponentData_C;
		AddMotorExtraCompInner(data2);
	}

	public void RemoveMotorExtraComp()
	{
		if (MotorExtraComp != null && ((UnrealObject)MotorExtraComp).IsValid())
		{
			MotorExtraComp.RemoveAllMotorExtraComponent_Func();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetMaterialPropertyFloat(ECharacterBodySpecifiedType bodyType, float sectionIndex, ECharacterSlotSpecifiedType slotType, string propertyName, float value)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetMaterialPropertyFloat"), StaticClass(), ref num, ref num2))
		{
			SetMaterialPropertyFloat_Implementation(bodyType, sectionIndex, slotType, propertyName, value);
			return;
		}
		__SetMaterialPropertyFloat_FunctionParams* ptr = (__SetMaterialPropertyFloat_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->bodyType = (byte)bodyType;
		ptr->sectionIndex = sectionIndex;
		ptr->slotType = (byte)slotType;
		FString.CopyFrom((void*)(&ptr->propertyName), propertyName);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetMaterialPropertyFloat_Implementation(ECharacterBodySpecifiedType bodyType, float sectionIndex, ECharacterSlotSpecifiedType slotType, string propertyName, float value)
	{
		if (GetComponent(6) is CharPropertyModifier charPropertyModifier)
		{
			charPropertyModifier.SetPropertyFloat(bodyType, (int)sectionIndex, slotType, FNameUtil.GetDynamicFName(propertyName), value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetMaterialPropertyColor(ECharacterBodySpecifiedType bodyType, float sectionIndex, ECharacterSlotSpecifiedType slotType, string propertyName, FLinearColor value)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetMaterialPropertyColor"), StaticClass(), ref num, ref num2))
		{
			SetMaterialPropertyColor_Implementation(bodyType, sectionIndex, slotType, propertyName, value);
			return;
		}
		__SetMaterialPropertyColor_FunctionParams* ptr = (__SetMaterialPropertyColor_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->bodyType = (byte)bodyType;
		ptr->sectionIndex = sectionIndex;
		ptr->slotType = (byte)slotType;
		FString.CopyFrom((void*)(&ptr->propertyName), propertyName);
		Unsafe.Write(&ptr->value, value);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetMaterialPropertyColor_Implementation(ECharacterBodySpecifiedType bodyType, float sectionIndex, ECharacterSlotSpecifiedType slotType, string propertyName, FLinearColor value)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (GetComponent(6) is CharPropertyModifier charPropertyModifier)
		{
			charPropertyModifier.SetPropertyColor(bodyType, (int)sectionIndex, slotType, FNameUtil.GetDynamicFName(propertyName), value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetMaterialPropertyFloatV2(FName name, float value, EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, EKuroCharMeshPart meshPart)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected I4, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected I4, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected I4, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetMaterialPropertyFloatV2"), StaticClass(), ref num, ref num2))
		{
			SetMaterialPropertyFloatV2_Implementation(name, value, bodyType, slotType, meshPart);
			return;
		}
		__SetMaterialPropertyFloatV2_FunctionParams* ptr = (__SetMaterialPropertyFloatV2_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&ptr->name, name);
		ptr->value = value;
		ptr->bodyType = (byte)(int)bodyType;
		ptr->slotType = (byte)(int)slotType;
		ptr->meshPart = (byte)(int)meshPart;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetMaterialPropertyFloatV2_Implementation(FName name, float value, EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, EKuroCharMeshPart meshPart)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.SetFloatUpdateParamPermanent(name, value, bodyType, slotType, meshPart);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AddFloatUpdateParamPermanentByIndexV2(FName name, float value, FName bodyName, float materialIndex)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddFloatUpdateParamPermanentByIndexV2"), StaticClass(), ref num, ref num2))
		{
			AddFloatUpdateParamPermanentByIndexV2_Implementation(name, value, bodyName, materialIndex);
			return;
		}
		__AddFloatUpdateParamPermanentByIndexV2_FunctionParams* ptr = (__AddFloatUpdateParamPermanentByIndexV2_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&ptr->name, name);
		ptr->value = value;
		Unsafe.Write(&ptr->bodyName, bodyName);
		ptr->materialIndex = materialIndex;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddFloatUpdateParamPermanentByIndexV2_Implementation(FName name, float value, FName bodyName, float materialIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.AddFloatUpdateParamPermanentByIndex(name, value, bodyName, (int)materialIndex);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetMaterialPropertyColorV2(FName name, FLinearColor value, EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, EKuroCharMeshPart meshPart)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected I4, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected I4, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected I4, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetMaterialPropertyColorV2"), StaticClass(), ref num, ref num2))
		{
			SetMaterialPropertyColorV2_Implementation(name, value, bodyType, slotType, meshPart);
			return;
		}
		__SetMaterialPropertyColorV2_FunctionParams* ptr = (__SetMaterialPropertyColorV2_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&ptr->name, name);
		Unsafe.Write(&ptr->value, value);
		ptr->bodyType = (byte)(int)bodyType;
		ptr->slotType = (byte)(int)slotType;
		ptr->meshPart = (byte)(int)meshPart;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetMaterialPropertyColorV2_Implementation(FName name, FLinearColor value, EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, EKuroCharMeshPart meshPart)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.SetColorUpdateParamPermanent(name, value, bodyType, slotType, meshPart);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetMaterialReplaceV2(UMaterialInterface material, EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, EKuroCharMeshPart meshPart)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected I4, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected I4, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected I4, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetMaterialReplaceV2"), StaticClass(), ref num, ref num2))
		{
			SetMaterialReplaceV2_Implementation(material, bodyType, slotType, meshPart);
			return;
		}
		__SetMaterialReplaceV2_FunctionParams* ptr = (__SetMaterialReplaceV2_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->material = ((material != null) ? ((UnrealObject)material).NativePtr : 0);
		ptr->bodyType = (byte)(int)bodyType;
		ptr->slotType = (byte)(int)slotType;
		ptr->meshPart = (byte)(int)meshPart;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetMaterialReplaceV2_Implementation(UMaterialInterface material, EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, EKuroCharMeshPart meshPart)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.SetExternalMaterialReplace(material, bodyType, slotType, meshPart);
		}
	}

	public void SetMaterialReplaceV2ByIndex(UMaterialInterface material, FName bodyName, int materialIndex)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.SetExternalMaterialReplaceByIndex(material, bodyName, materialIndex);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void RemoveExternalMaterialReplaceV2(EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, EKuroCharMeshPart meshPart)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected I4, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected I4, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected I4, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemoveExternalMaterialReplaceV2"), StaticClass(), ref num, ref num2))
		{
			RemoveExternalMaterialReplaceV2_Implementation(bodyType, slotType, meshPart);
			return;
		}
		__RemoveExternalMaterialReplaceV2_FunctionParams* ptr = (__RemoveExternalMaterialReplaceV2_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->bodyType = (byte)(int)bodyType;
		ptr->slotType = (byte)(int)slotType;
		ptr->meshPart = (byte)(int)meshPart;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void RemoveExternalMaterialReplaceV2_Implementation(EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, EKuroCharMeshPart meshPart)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.RemoveExternalMaterialReplace(bodyType, slotType, meshPart);
		}
	}

	public void RemoveExternalMaterialReplaceV2ByIndex(FName bodyName, int materialIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.RemoveExternalMaterialReplaceByIndex(bodyName, materialIndex);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetStarScarEnergy(float value)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetStarScarEnergy"), StaticClass(), ref num, ref num2))
		{
			SetStarScarEnergy_Implementation(value);
			return;
		}
		__SetStarScarEnergy_FunctionParams* ptr = (__SetStarScarEnergy_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetStarScarEnergy_Implementation(float value)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (UseMaterialContainerV2)
		{
			if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
			{
				charMaterialContainerV.SetFloatUpdateParamPermanent(RenderConfig.StarScarEnergyControl, value, (EKuroCharBodySpecifiedType)1, (EKuroCharSlotSpecifiedType)2, (EKuroCharMeshPart)11);
			}
		}
		else if (GetComponent(1) is CharMaterialContainer charMaterialContainer)
		{
			charMaterialContainer.SetStarScarEnergy(value);
		}
	}

	public void SetNoWater(bool value)
	{
		if (UseMaterialContainerV2)
		{
			if (GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
			{
				charMaterialContainerV.SetNoWater(value);
			}
		}
		else if (GetComponent(1) is CharMaterialContainer charMaterialContainer)
		{
			charMaterialContainer.SetNoWater(value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetCapsuleDither(float value)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetCapsuleDither"), StaticClass(), ref num, ref num2))
		{
			SetCapsuleDither_Implementation(value);
			return;
		}
		__SetCapsuleDither_FunctionParams* ptr = (__SetCapsuleDither_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetCapsuleDither_Implementation(float value)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetDecalShadowEnabled(bool enable)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetDecalShadowEnabled"), StaticClass(), ref num, ref num2))
		{
			SetDecalShadowEnabled_Implementation(enable);
			return;
		}
		__SetDecalShadowEnabled_FunctionParams* ptr = (__SetDecalShadowEnabled_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->enable = enable;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetDecalShadowEnabled_Implementation(bool enable)
	{
		if (GetComponent(10) is CharDecalShadow charDecalShadow)
		{
			if (enable)
			{
				charDecalShadow.EnableDecalShadow();
			}
			else
			{
				charDecalShadow.DisableDecalShadow();
			}
		}
	}

	public void SetRealTimeShadowEnabled(bool enable)
	{
		if (GetComponent(10) is CharDecalShadow charDecalShadow)
		{
			if (enable)
			{
				charDecalShadow.EnableRealTimeShadow();
			}
			else
			{
				charDecalShadow.DisableRealTimeShadow();
			}
		}
	}

	public bool IsRealTimeShadowEnabled()
	{
		if (GetComponent(10) is CharDecalShadow charDecalShadow)
		{
			return charDecalShadow.IsRealTimeShadowEnabled;
		}
		return false;
	}

	public bool IsDecalShadowEnabled()
	{
		if (GetComponent(10) is CharDecalShadow charDecalShadow)
		{
			return charDecalShadow.IsDecalShadowEnabled;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void DisableAllShadowByDecalShadowComponent()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("DisableAllShadowByDecalShadowComponent"), StaticClass(), ref num, ref num2))
		{
			DisableAllShadowByDecalShadowComponent_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void DisableAllShadowByDecalShadowComponent_Implementation()
	{
		if (GetComponent(10) is CharDecalShadow charDecalShadow)
		{
			charDecalShadow.DisableAllShadow();
		}
	}

	protected void AddComponentForDecalShadow(string name, UPrimitiveComponent comp)
	{
		if (GetComponent(10) is CharDecalShadow charDecalShadow)
		{
			charDecalShadow.AddPrimitiveComponent(name, comp);
		}
	}

	protected void RemoveComponentFromDecalShadow(string name)
	{
		if (GetComponent(10) is CharDecalShadow charDecalShadow)
		{
			charDecalShadow.RemovePrimitiveComponent(name);
		}
	}

	protected void SetDecalShadowOpacity(float opacity)
	{
		if (GetComponent(10) is CharDecalShadow charDecalShadow)
		{
			charDecalShadow.SetDecalShadowOpacity(opacity);
		}
	}

	protected void SetRealTimeShadowOpacity(float opacity)
	{
		if (GetComponent(10) is CharDecalShadow charDecalShadow)
		{
			charDecalShadow.SetRealTimeShadowOpacity(opacity);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetShouldCastShadow(bool castShadow)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetShouldCastShadow"), StaticClass(), ref num, ref num2))
		{
			SetShouldCastShadow_Implementation(castShadow);
			return;
		}
		__SetShouldCastShadow_FunctionParams* ptr = (__SetShouldCastShadow_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->castShadow = castShadow;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetShouldCastShadow_Implementation(bool castShadow)
	{
		if (GetComponent(10) is CharDecalShadow charDecalShadow)
		{
			charDecalShadow.SetShouldCastShadow(castShadow);
		}
	}

	public void Update(float delta)
	{
		if (!CanUpdate || !((UnrealObject)this).IsValid())
		{
			return;
		}
		if (DisableForDebug)
		{
			ResetAllRenderingStateForDebug();
		}
		DeltaTime = delta;
		if (IsInit)
		{
			foreach (CharMaterialControlRuntimeDataGroup value in AllMaterialControlRuntimeDataGroupMap.Values)
			{
				if (!value.IsDead)
				{
					LogicalTimeDilationOut outVal = new LogicalTimeDilationOut
					{
						LogicalTimeDilation = 1f
					};
					value.BeforeUpdateState(delta, GetTimeDilation(outVal));
				}
			}
			foreach (CharRenderBase allRenderComp in AllRenderComps)
			{
				if (allRenderComp.GetIsInitSuc())
				{
					allRenderComp.Update();
				}
			}
			foreach (CharRenderBase allRenderComp2 in AllRenderComps)
			{
				if (allRenderComp2.GetIsInitSuc())
				{
					allRenderComp2.LateUpdate();
				}
			}
			DataGroupAfterUpdate(delta);
		}
		((UKuroCharRenderingComponent)this).UpdateHitMesh(delta);
	}

	public void DataGroupAfterUpdate(float delta)
	{
		foreach (int key in AllMaterialControlRuntimeDataGroupMap.Keys)
		{
			CharMaterialControlRuntimeDataGroup charMaterialControlRuntimeDataGroup = AllMaterialControlRuntimeDataGroupMap[key];
			charMaterialControlRuntimeDataGroup.AfterUpdateState(delta);
			if (charMaterialControlRuntimeDataGroup.IsDead)
			{
				TempRemoveList.Add(key);
			}
		}
		if (TempRemoveList != null && TempRemoveList.Count > 0)
		{
			for (int i = 0; i < TempRemoveList.Count; i++)
			{
				int num = TempRemoveList[i];
				AllMaterialControlRuntimeDataGroupMap.Remove(num);
				GlobalData.BpEventManager.材质播放结束时.Broadcast(num);
				EventSystem.Instance.EmitWithTarget(this, EEventName.OnRemoveMaterialControllerGroup, num);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Actor", ((UActorComponent)this).GetOwner());
				buffer[1] = ("ID", num);
				instance.Info((ELogModule)77, (ELogAuthor)41, "移除材质控制器组:", (ReadOnlySpan<(string, object)>)buffer);
			}
			TempRemoveList.Clear();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetEffectProgress(float progress, int handleId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetEffectProgress"), StaticClass(), ref num, ref num2))
		{
			SetEffectProgress_Implementation(progress, handleId);
			return;
		}
		__SetEffectProgress_FunctionParams* ptr = (__SetEffectProgress_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->progress = progress;
		ptr->handleId = handleId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetEffectProgress_Implementation(float progress, int handleId)
	{
		if (UseMaterialContainerV2)
		{
			if (GetComponent(14) is CharMaterialControllerV2 charMaterialControllerV)
			{
				charMaterialControllerV.SetEffectProgress(progress, handleId);
			}
		}
		else if (GetComponent(2) is CharMaterialController charMaterialController)
		{
			charMaterialController.SetEffectProgress(progress, handleId);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetEffectGroupProgress(float progress, int groupHandleId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetEffectGroupProgress"), StaticClass(), ref num, ref num2))
		{
			SetEffectGroupProgress_Implementation(progress, groupHandleId);
			return;
		}
		__SetEffectGroupProgress_FunctionParams* ptr = (__SetEffectGroupProgress_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->progress = progress;
		ptr->groupHandleId = groupHandleId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetEffectGroupProgress_Implementation(float progress, int groupHandleId)
	{
		if (AllMaterialControlRuntimeDataGroupMap.TryGetValue(groupHandleId, out CharMaterialControlRuntimeDataGroup value))
		{
			value.SetEffectProgress(progress);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void RefreshMaterialController()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RefreshMaterialController"), StaticClass(), ref num, ref num2))
		{
			RefreshMaterialController_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void RefreshMaterialController_Implementation()
	{
		if (UseMaterialContainerV2 && GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			charMaterialContainerV.ForceUpdateOnce();
		}
	}

	public bool IsMaterialControllerDataValid(int handleId)
	{
		if (UseMaterialContainerV2)
		{
			if (!(GetComponent(14) is CharMaterialControllerV2 charMaterialControllerV))
			{
				return false;
			}
			return charMaterialControllerV.GetRuntimeMaterialControllerValid(handleId);
		}
		if (!(GetComponent(2) is CharMaterialController charMaterialController))
		{
			return false;
		}
		return charMaterialController.GetRuntimeMaterialControllerValid(handleId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void Destroy()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("Destroy"), StaticClass(), ref num, ref num2))
		{
			Destroy_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void Destroy_Implementation()
	{
		if (!IsInit)
		{
			return;
		}
		ResetAllRenderingState();
		foreach (CharRenderBase allRenderComp in AllRenderComps)
		{
			allRenderComp.Destroy();
		}
		AllRenderComps = new List<CharRenderBase>();
		AllRenderCompsMap.Clear();
		IsInit = false;
		IsStartInvoke = false;
		RenderType = ECharacterRenderingType.Error;
		if (CachedOwnerEntity != null && RemoveInteractionOnRoleGoDownFinish != null)
		{
			EventSystem.Instance.RemoveWithTarget(CachedOwnerEntity, EEventName.OnRoleGoDownFinish, RemoveInteractionOnRoleGoDownFinish);
			OnRoleGoDownFinishEventAdded = false;
		}
		if (!RenderModuleController.Instance.RemoveCharRenderShell(this))
		{
			Log.Instance.Warn((ELogModule)77, (ELogAuthor)13, "材质控制器销毁失败", new ReadOnlySpan<(string, object)>(("Actor", (object)((UActorComponent)this).GetOwner())));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void OnFinalizedLevelSequence()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnFinalizedLevelSequence"), StaticClass(), ref num, ref num2))
		{
			OnFinalizedLevelSequence_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void OnFinalizedLevelSequence_Implementation()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		foreach (int sequenceHandleId in SequenceHandleIds)
		{
			RemoveMaterialControllerData(sequenceHandleId);
			RemoveMaterialControllerDataGroup(sequenceHandleId);
		}
		SequenceHandleIds = new List<int>();
		USkeletalMeshComponent mesh = ((ACharacter)((UActorComponent)this).GetOwner()).Mesh;
		((UPrimitiveComponent)mesh).SetCustomPrimitiveDataFloat(0, 0f);
		((UPrimitiveComponent)mesh).SetCustomPrimitiveDataFloat(1, 0f);
		((UPrimitiveComponent)mesh).ExposeToCinematicsCustomLightFactor = 0f;
		((UPrimitiveComponent)mesh).ExposeToCinematicsCustomLightYaw = 0f;
	}

	private CharRenderBase[] GetRenderComps()
	{
		UseMaterialContainerV2 = RenderConfig.UseMaterialContainerV2;
		return RenderUtil.GetRenderComps(RenderType.Value, UseMaterialContainerV2, MonsterUseBodyEffect);
	}

	private void InvokeStart()
	{
		if (IsStartInvoke)
		{
			return;
		}
		IsStartInvoke = true;
		foreach (CharRenderBase allRenderComp in AllRenderComps)
		{
			try
			{
				allRenderComp.Start();
			}
			catch
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Actor", ((UActorComponent)this).GetOwner());
				buffer[1] = ("组件ID", allRenderComp.GetComponentId());
				instance.Error((ELogModule)77, (ELogAuthor)26, "错误:组件初始化错误:", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		foreach (CharRenderBase allRenderComp2 in AllRenderComps)
		{
			if (!allRenderComp2.GetIsInitSuc())
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Actor", ((UActorComponent)this).GetOwner());
				buffer2[1] = ("组件ID", allRenderComp2.GetComponentId());
				instance2.Error((ELogModule)77, (ELogAuthor)13, "错误:组件初始化错误:", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
		if (!IsRecord && Info.Instance.IsGameRunning())
		{
			RenderModuleController.Instance.AddCharRenderShell(this);
		}
		if (UseProxy && CachedOwner is TsBaseCharacter tsBaseCharacter && ((ACharacter)tsBaseCharacter).Mesh != null)
		{
			AddProxy(((ACharacter)tsBaseCharacter).Mesh);
		}
		UKuroMaterialControllerComponent sureMaterialController = ((UKuroCharRenderingComponent)this).GetSureMaterialController();
		if (sureMaterialController != null)
		{
			FKuroMaterialControllerPreBodyInfoRuntimeReInit val = DelegateUtils.ToManualReleaseDelegate<FKuroMaterialControllerPreBodyInfoRuntimeReInit>((Delegate)new Action<FName>(PreBodyInfoRuntimeInitEvent));
			sureMaterialController.RegisterPreBodyInfoRuntimeInitEvent(ref val);
		}
		if (sureMaterialController != null)
		{
			FKuroMaterialControllerPostBodyInfoRuntimeReInit val2 = DelegateUtils.ToManualReleaseDelegate<FKuroMaterialControllerPostBodyInfoRuntimeReInit>((Delegate)new Action<FName>(PostBodyInfoRuntimeInitEvent));
			sureMaterialController.RegisterPostBodyInfoRuntimeInitEvent(ref val2);
		}
	}

	private void AddProxy(USkeletalMeshComponent comp)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (CachedOwner == null)
		{
			return;
		}
		AActor? cachedOwner = CachedOwner;
		TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass());
		FTransform val2 = new FTransform();
		Proxy = (USkeletalMeshComponent)cachedOwner.AddComponentByClass(val, false, ref val2, false, new FName("Proxy"));
		((USkinnedMeshComponent)Proxy).SetSkeletalMesh(((USkinnedMeshComponent)comp).SkeletalMesh, true);
		((USkinnedMeshComponent)Proxy).SetMasterPoseComponent((USkinnedMeshComponent)(object)comp, false);
		((USkinnedMeshComponent)Proxy).bUseBoundsFromMasterPoseComponent = true;
		((UPrimitiveComponent)Proxy).SetRenderInMainPass(ProxyRenderInMainPass);
		((UPrimitiveComponent)Proxy).SetCastShadow(ProxyRenderShadow);
		((UPrimitiveComponent)Proxy).SetRenderKuroTrail(ProxyRenderTrail);
		((USceneComponent)Proxy).K2_AttachToComponent((USceneComponent)(object)comp, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)0, true, true);
		if (ProxyMaterialsOverride != null && ProxyMaterialsOverride.Num() > 0)
		{
			int i = 0;
			for (int num = ProxyMaterialsOverride.Num(); i < num; i++)
			{
				((UPrimitiveComponent)Proxy).SetMaterial(i, ProxyMaterialsOverride.Get(i));
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual bool ShouldTickAfterGoDown()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ShouldTickAfterGoDown"), StaticClass(), ref num, ref num2))
		{
			return ShouldTickAfterGoDown_Implementation();
		}
		__ShouldTickAfterGoDown_FunctionParams* ptr = (__ShouldTickAfterGoDown_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected bool ShouldTickAfterGoDown_Implementation()
	{
		if (UseMaterialContainerV2 && GetComponent(13) is CharMaterialContainerV2 charMaterialContainerV)
		{
			return charMaterialContainerV.GetAnyUnloopEffect();
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveBeginPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveBeginPlay"), StaticClass(), ref num, ref num2))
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
		((UActorComponent)this).SetComponentTickEnabled(IsRecord);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveTick(float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTick"), StaticClass(), ref num, ref num2))
		{
			ReceiveTick_Implementation(deltaSeconds);
			return;
		}
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveTick_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveTick_Implementation(float deltaSeconds)
	{
		if (IsRecord)
		{
			Update(deltaSeconds);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ReceiveSeqTick(float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CharRenderingComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveSeqTick"), StaticClass(), ref num, ref num2))
		{
			ReceiveSeqTick_Implementation(deltaSeconds);
			return;
		}
		__ReceiveSeqTick_FunctionParams* ptr = (__ReceiveSeqTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->deltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void ReceiveSeqTick_Implementation(float deltaSeconds)
	{
		if (!Info.Instance.IsGameRunning())
		{
			Update(deltaSeconds);
		}
	}

	public void AddHitMeshInfoByPath(string dataPath, Nullable hitPart, Vector impactPoint, Rotator hitRotator)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble transform = UKismetMathLibrary.MakeTransformDouble(impactPoint.ToUeVector(false), hitRotator.ToUeRotator(), Vector.OneVector);
		ResourceSystem.Instance.LoadAsync<PDA_HitMeshData_C>(dataPath, (Action<PDA_HitMeshData_C, string>)((PDA_HitMeshData_C? asset, string _) =>
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			if (asset != null)
			{
				CharRenderingComponent charRenderingComponent = this;
				USkeletalMesh? hitSkeletalMesh = asset.HitSkeletalMesh;
				ref FTransformDouble reference = ref transform;
				FName val = hitPart ?? FName.NAME_None;
				float lastTime = asset.LastTime;
				FTransform hitSkeletalMeshTransform = asset.HitSkeletalMeshTransform;
				((UKuroCharRenderingComponent)charRenderingComponent).AddHitMeshOnSocket(hitSkeletalMesh, ref reference, val, lastTime, ref hitSkeletalMeshTransform);
			}
		}), 100, "js_undefined");
	}

	static CharRenderingComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		GlobalDisableDitherEffect = false;
		MotionMeshShadingRate = new EMaterialShadingRate[2]
		{
			(EMaterialShadingRate)3,
			(EMaterialShadingRate)6
		};
		MotionVelocitySquared = new int[2] { 40000, 250000 };
		DisableForDebug = false;
	}

	public static void ResetStaticDefaultValue()
	{
		GlobalDisableDitherEffect = false;
		MotionMeshShadingRate = null;
		MotionVelocitySquared = null;
		DisableForDebug = false;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Character/Manager/CharRenderingComponent.CharRenderingComponent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public CharRenderingComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public CharRenderingComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected CharRenderingComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_QuickInitAndAddData_Implementation(__QuickInitAndAddData_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		ASkeletalMeshActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<ASkeletalMeshActor>(__Params->meshActor);
		__Params->__Result = QuickInitAndAddData_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_QuickInitAndAddDataWithMeshComponent_Implementation(__QuickInitAndAddDataWithMeshComponent_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		UMeshComponent orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->meshComponent);
		__Params->__Result = QuickInitAndAddDataWithMeshComponent_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_QuickInitAndAddDataGroup_Implementation(__QuickInitAndAddDataGroup_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		ASkeletalMeshActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<ASkeletalMeshActor>(__Params->meshActor);
		__Params->__Result = QuickInitAndAddDataGroup_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_QuickInitAndAddDataGroupWithMeshComponent_Implementation(__QuickInitAndAddDataGroupWithMeshComponent_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		UMeshComponent orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->meshComponent);
		__Params->__Result = QuickInitAndAddDataGroupWithMeshComponent_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_Init_Implementation(__Init_FunctionParams* __Params)
	{
		ECharacterRenderingType renderType = (ECharacterRenderingType)__Params->renderType;
		Init_Implementation(renderType);
	}

	protected unsafe virtual void __CPPCALL_SetLogicOwner_Implementation(__SetLogicOwner_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->owner);
		SetLogicOwner_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_AddComponent_Implementation(__AddComponent_FunctionParams* __Params)
	{
		string skelName = FString.ToString((void*)(&__Params->skelName));
		UMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->skeletalComp);
		AddComponent_Implementation(skelName, orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_AddComponentWithEmptyMaterial_Implementation(__AddComponentWithEmptyMaterial_FunctionParams* __Params)
	{
		string skelName = FString.ToString((void*)(&__Params->skelName));
		UMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->skeletalComp);
		AddComponentWithEmptyMaterial_Implementation(skelName, orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_RemoveComponent_Implementation(__RemoveComponent_FunctionParams* __Params)
	{
		string skelName = FString.ToString((void*)(&__Params->skelName));
		RemoveComponent_Implementation(skelName);
	}

	protected unsafe virtual void __CPPCALL_AddComponentByCase_Implementation(__AddComponentByCase_FunctionParams* __Params)
	{
		ECharacterControllerCaseType caseType = (ECharacterControllerCaseType)__Params->caseType;
		UMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->skeletalComp);
		AddComponentByCase_Implementation(caseType, orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_RemoveComponentByCase_Implementation(__RemoveComponentByCase_FunctionParams* __Params)
	{
		ECharacterControllerCaseType caseType = (ECharacterControllerCaseType)__Params->caseType;
		RemoveComponentByCase_Implementation(caseType);
	}

	protected unsafe virtual void __CPPCALL_AddComponentInnerV2_Implementation(__AddComponentInnerV2_FunctionParams* __Params)
	{
		string skelName = FString.ToString((void*)(&__Params->skelName));
		UMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->skeletalComp);
		AddComponentInnerV2_Implementation(skelName, orCreateUObjectByNativePointer, __Params->useEmptyMaterial);
	}

	protected unsafe virtual void __CPPCALL_RemoveComponentInnerV2_Implementation(__RemoveComponentInnerV2_FunctionParams* __Params)
	{
		string skelName = FString.ToString((void*)(&__Params->skelName));
		RemoveComponentInnerV2_Implementation(skelName);
	}

	protected unsafe virtual void __CPPCALL_GetSkeletalMeshComponent_Implementation(__GetSkeletalMeshComponent_FunctionParams* __Params)
	{
		string skelName = FString.ToString((void*)(&__Params->skelName));
		nint* num = &__Params->__Result;
		USkeletalMeshComponent? skeletalMeshComponent_Implementation = GetSkeletalMeshComponent_Implementation(skelName);
		*num = ((skeletalMeshComponent_Implementation != null) ? ((UnrealObject)skeletalMeshComponent_Implementation).NativePtr : 0);
	}

	protected unsafe virtual void __CPPCALL_GetSkeletalMeshComponentBodyName_Implementation(__GetSkeletalMeshComponentBodyName_FunctionParams* __Params)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__Params->skeletalComp);
		Unsafe.Write(&__Params->__Result, GetSkeletalMeshComponentBodyName_Implementation(orCreateUObjectByNativePointer));
	}

	protected unsafe virtual void __CPPCALL_CheckInit_Implementation(__CheckInit_FunctionParams* __Params)
	{
		__Params->__Result = CheckInit_Implementation();
	}

	protected unsafe virtual void __CPPCALL_SetDebug_Implementation(__SetDebug_FunctionParams* __Params)
	{
		SetDebug_Implementation(__Params->value);
	}

	protected unsafe virtual void __CPPCALL_GetDebugInfo_Implementation(__GetDebugInfo_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		PD_MaterialDebug_C? debugInfo_Implementation = GetDebugInfo_Implementation();
		*num = ((debugInfo_Implementation != null) ? ((UnrealObject)debugInfo_Implementation).NativePtr : 0);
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

	protected unsafe virtual void __CPPCALL_GetInWater_Implementation(__GetInWater_FunctionParams* __Params)
	{
		__Params->__Result = GetInWater_Implementation(__Params->depthThreshold);
	}

	protected unsafe virtual void __CPPCALL_GetInAudioShr_Implementation(__GetInAudioShr_FunctionParams* __Params)
	{
		__Params->__Result = GetInAudioShr_Implementation();
	}

	protected virtual void __CPPCALL_ResetAllRenderingState_Implementation()
	{
		ResetAllRenderingState_Implementation();
	}

	protected unsafe virtual void __CPPCALL_AddMaterialControllerDataGroup_Implementation(__AddMaterialControllerDataGroup_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		__Params->__Result = AddMaterialControllerDataGroup_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_AddMaterialControllerDataGroupWithAnimObject_Implementation(__AddMaterialControllerDataGroupWithAnimObject_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		USkeletalMeshComponent orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__Params->animObject);
		__Params->__Result = AddMaterialControllerDataGroupWithAnimObject_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_RemoveMaterialControllerDataGroup_Implementation(__RemoveMaterialControllerDataGroup_FunctionParams* __Params)
	{
		RemoveMaterialControllerDataGroup_Implementation(__Params->handle);
	}

	protected unsafe virtual void __CPPCALL_RemoveMaterialControllerDataGroupWithEnding_Implementation(__RemoveMaterialControllerDataGroupWithEnding_FunctionParams* __Params)
	{
		RemoveMaterialControllerDataGroupWithEnding_Implementation(__Params->handle);
	}

	protected unsafe virtual void __CPPCALL_AddMaterialControllerDataWithAnimObject_Implementation(__AddMaterialControllerDataWithAnimObject_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		USkeletalMeshComponent orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__Params->animObject);
		UObject orCreateUObjectByNativePointer3 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->userData);
		__Params->__Result = AddMaterialControllerDataWithAnimObject_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, orCreateUObjectByNativePointer3);
	}

	protected unsafe virtual void __CPPCALL_AddMaterialControllerData_Implementation(__AddMaterialControllerData_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		__Params->__Result = AddMaterialControllerData_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe virtual void __CPPCALL_RemoveMaterialControllerData_Implementation(__RemoveMaterialControllerData_FunctionParams* __Params)
	{
		RemoveMaterialControllerData_Implementation(__Params->handle);
	}

	protected unsafe virtual void __CPPCALL_SetEffectPause_Implementation(__SetEffectPause_FunctionParams* __Params)
	{
		SetEffectPause_Implementation(__Params->handle, __Params->paused);
	}

	protected unsafe virtual void __CPPCALL_RemoveMaterialControllerDataWithEnding_Implementation(__RemoveMaterialControllerDataWithEnding_FunctionParams* __Params)
	{
		RemoveMaterialControllerDataWithEnding_Implementation(__Params->handle);
	}

	protected unsafe virtual void __CPPCALL_SetDitherEffect_Implementation(__SetDitherEffect_FunctionParams* __Params)
	{
		ECharacterDitherType ditherType = (ECharacterDitherType)__Params->ditherType;
		SetDitherEffect_Implementation(__Params->ditherRate, ditherType);
	}

	protected unsafe virtual void __CPPCALL_SetDisableFightDither_Implementation(__SetDisableFightDither_FunctionParams* __Params)
	{
		SetDisableFightDither_Implementation(__Params->disable);
	}

	protected virtual void __CPPCALL_SetDitherApplyAll_Implementation()
	{
		SetDitherApplyAll_Implementation();
	}

	protected virtual void __CPPCALL_SetDitherApplyHeadsOnly_Implementation()
	{
		SetDitherApplyHeadsOnly_Implementation();
	}

	protected unsafe virtual void __CPPCALL_SetDitherUseHeadMaskHideEffect_Implementation(__SetDitherUseHeadMaskHideEffect_FunctionParams* __Params)
	{
		SetDitherUseHeadMaskHideEffect_Implementation(__Params->enable);
	}

	protected virtual void __CPPCALL_TempRemoveDither_Implementation()
	{
		TempRemoveDither_Implementation();
	}

	protected virtual void __CPPCALL_TempRecoverDither_Implementation()
	{
		TempRecoverDither_Implementation();
	}

	protected unsafe virtual void __CPPCALL_GetOpacityConsiderVisibility_Implementation(__GetOpacityConsiderVisibility_FunctionParams* __Params)
	{
		__Params->__Result = GetOpacityConsiderVisibility_Implementation();
	}

	protected unsafe virtual void __CPPCALL_SetMaterialPropertyFloat_Implementation(__SetMaterialPropertyFloat_FunctionParams* __Params)
	{
		ECharacterBodySpecifiedType bodyType = (ECharacterBodySpecifiedType)__Params->bodyType;
		ECharacterSlotSpecifiedType slotType = (ECharacterSlotSpecifiedType)__Params->slotType;
		string propertyName = FString.ToString((void*)(&__Params->propertyName));
		SetMaterialPropertyFloat_Implementation(bodyType, __Params->sectionIndex, slotType, propertyName, __Params->value);
	}

	protected unsafe virtual void __CPPCALL_SetMaterialPropertyColor_Implementation(__SetMaterialPropertyColor_FunctionParams* __Params)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		ECharacterBodySpecifiedType bodyType = (ECharacterBodySpecifiedType)__Params->bodyType;
		ECharacterSlotSpecifiedType slotType = (ECharacterSlotSpecifiedType)__Params->slotType;
		string propertyName = FString.ToString((void*)(&__Params->propertyName));
		SetMaterialPropertyColor_Implementation(bodyType, __Params->sectionIndex, slotType, propertyName, __Params->value);
	}

	protected unsafe virtual void __CPPCALL_SetMaterialPropertyFloatV2_Implementation(__SetMaterialPropertyFloatV2_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		EKuroCharBodySpecifiedType bodyType = (EKuroCharBodySpecifiedType)__Params->bodyType;
		EKuroCharSlotSpecifiedType slotType = (EKuroCharSlotSpecifiedType)__Params->slotType;
		EKuroCharMeshPart meshPart = (EKuroCharMeshPart)__Params->meshPart;
		SetMaterialPropertyFloatV2_Implementation(__Params->name, __Params->value, bodyType, slotType, meshPart);
	}

	protected unsafe virtual void __CPPCALL_AddFloatUpdateParamPermanentByIndexV2_Implementation(__AddFloatUpdateParamPermanentByIndexV2_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		AddFloatUpdateParamPermanentByIndexV2_Implementation(__Params->name, __Params->value, __Params->bodyName, __Params->materialIndex);
	}

	protected unsafe virtual void __CPPCALL_SetMaterialPropertyColorV2_Implementation(__SetMaterialPropertyColorV2_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		EKuroCharBodySpecifiedType bodyType = (EKuroCharBodySpecifiedType)__Params->bodyType;
		EKuroCharSlotSpecifiedType slotType = (EKuroCharSlotSpecifiedType)__Params->slotType;
		EKuroCharMeshPart meshPart = (EKuroCharMeshPart)__Params->meshPart;
		SetMaterialPropertyColorV2_Implementation(__Params->name, __Params->value, bodyType, slotType, meshPart);
	}

	protected unsafe virtual void __CPPCALL_SetMaterialReplaceV2_Implementation(__SetMaterialReplaceV2_FunctionParams* __Params)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UMaterialInterface orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInterface>(__Params->material);
		EKuroCharBodySpecifiedType bodyType = (EKuroCharBodySpecifiedType)__Params->bodyType;
		EKuroCharSlotSpecifiedType slotType = (EKuroCharSlotSpecifiedType)__Params->slotType;
		EKuroCharMeshPart meshPart = (EKuroCharMeshPart)__Params->meshPart;
		SetMaterialReplaceV2_Implementation(orCreateUObjectByNativePointer, bodyType, slotType, meshPart);
	}

	protected unsafe virtual void __CPPCALL_RemoveExternalMaterialReplaceV2_Implementation(__RemoveExternalMaterialReplaceV2_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		EKuroCharBodySpecifiedType bodyType = (EKuroCharBodySpecifiedType)__Params->bodyType;
		EKuroCharSlotSpecifiedType slotType = (EKuroCharSlotSpecifiedType)__Params->slotType;
		EKuroCharMeshPart meshPart = (EKuroCharMeshPart)__Params->meshPart;
		RemoveExternalMaterialReplaceV2_Implementation(bodyType, slotType, meshPart);
	}

	protected unsafe virtual void __CPPCALL_SetStarScarEnergy_Implementation(__SetStarScarEnergy_FunctionParams* __Params)
	{
		SetStarScarEnergy_Implementation(__Params->value);
	}

	protected unsafe virtual void __CPPCALL_SetCapsuleDither_Implementation(__SetCapsuleDither_FunctionParams* __Params)
	{
		SetCapsuleDither_Implementation(__Params->value);
	}

	protected unsafe virtual void __CPPCALL_SetDecalShadowEnabled_Implementation(__SetDecalShadowEnabled_FunctionParams* __Params)
	{
		SetDecalShadowEnabled_Implementation(__Params->enable);
	}

	protected virtual void __CPPCALL_DisableAllShadowByDecalShadowComponent_Implementation()
	{
		DisableAllShadowByDecalShadowComponent_Implementation();
	}

	protected unsafe virtual void __CPPCALL_SetShouldCastShadow_Implementation(__SetShouldCastShadow_FunctionParams* __Params)
	{
		SetShouldCastShadow_Implementation(__Params->castShadow);
	}

	protected unsafe virtual void __CPPCALL_SetEffectProgress_Implementation(__SetEffectProgress_FunctionParams* __Params)
	{
		SetEffectProgress_Implementation(__Params->progress, __Params->handleId);
	}

	protected unsafe virtual void __CPPCALL_SetEffectGroupProgress_Implementation(__SetEffectGroupProgress_FunctionParams* __Params)
	{
		SetEffectGroupProgress_Implementation(__Params->progress, __Params->groupHandleId);
	}

	protected virtual void __CPPCALL_RefreshMaterialController_Implementation()
	{
		RefreshMaterialController_Implementation();
	}

	protected virtual void __CPPCALL_Destroy_Implementation()
	{
		Destroy_Implementation();
	}

	protected virtual void __CPPCALL_OnFinalizedLevelSequence_Implementation()
	{
		OnFinalizedLevelSequence_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ShouldTickAfterGoDown_Implementation(__ShouldTickAfterGoDown_FunctionParams* __Params)
	{
		__Params->__Result = ShouldTickAfterGoDown_Implementation();
	}

	protected virtual void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		ReceiveBeginPlay_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveTick_Implementation(__ReceiveTick_FunctionParams* __Params)
	{
		ReceiveTick_Implementation(((__ReceiveTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected unsafe virtual void __CPPCALL_ReceiveSeqTick_Implementation(__ReceiveSeqTick_FunctionParams* __Params)
	{
		ReceiveSeqTick_Implementation(__Params->deltaSeconds);
	}
}
