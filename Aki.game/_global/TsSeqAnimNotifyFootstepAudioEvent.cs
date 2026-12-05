using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Audio;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsSeqAnimNotifyFootstepAudioEvent.TsSeqAnimNotifyFootstepAudioEvent_C")]
public class TsSeqAnimNotifyFootstepAudioEvent : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	private const int MATERIAL_ID_WAT = 6;

	private const int MATERIAL_ID_SHR = 14;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsSeqAnimNotifyFootstepAudioEvent.TsSeqAnimNotifyFootstepAudioEvent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Variant;

	private static int __PropertyOffset_FootstepEvent;

	private TSoftObjectPtr<UAkAudioEvent>? _FootstepEvent;

	private static int __PropertyOffset_FootTraceElement;

	private static int __PropertyOffset_FootstepVariantMap;

	private TMap<E_FootstepVariant, string>? _FootstepVariantMap;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe E_FootstepVariant Variant
	{
		get
		{
			return *(E_FootstepVariant*)(((UnrealObject)this).NativePtr + __PropertyOffset_Variant);
		}
		set
		{
			*(E_FootstepVariant*)(((UnrealObject)this).NativePtr + __PropertyOffset_Variant) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UAkAudioEvent> FootstepEvent
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FootstepEvent ?? (_FootstepEvent = new TSoftObjectPtr<UAkAudioEvent>(((UnrealObject)this).NativePtr + __PropertyOffset_FootstepEvent, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_FootstepEvent, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	private unsafe UTraceLineElement? FootTraceElement
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTraceLineElement>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FootTraceElement));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FootTraceElement), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	private TMap<E_FootstepVariant, string> FootstepVariantMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FootstepVariantMap ?? (_FootstepVariantMap = new TMap<E_FootstepVariant, string>(((UnrealObject)this).NativePtr + __PropertyOffset_FootstepVariantMap, (UnrealObject)(object)this));
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSeqAnimNotifyFootstepAudioEvent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
		{
			return K2_Notify_Implementation(meshComp, animation);
		}
		__K2_Notify_FunctionParams* ptr = (__K2_Notify_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_Notify_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_Notify_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_Notify_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_Notify_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (meshComp == null)
		{
			return false;
		}
		if (((USceneComponent)meshComp).bHiddenInGame)
		{
			return false;
		}
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner == null)
		{
			return false;
		}
		if (owner.bHidden)
		{
			return false;
		}
		bool flag = false;
		BP_EWorldType worldType = UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldType((UObject)(object)owner);
		if ((int)worldType != 1 && (int)worldType != 3)
		{
			ULevelSequence selectedSequenceInEditor = SequenceUtils.GetSelectedSequenceInEditor();
			if (selectedSequenceInEditor != null)
			{
				flag = selectedSequenceInEditor.GetAnimAudio();
				if (flag)
				{
					AudioSystem.Instance.SetSwitch("footstep_texture", CharacterFootEffectComponent.EFootstepTexture.DirtSurface.ToEnumString(), owner);
					string text = ((FootstepEvent != (TSoftObjectPtr<UAkAudioEvent>)null) ? AudioSystem.Instance.parseAudioEventPath(FootstepEvent) : null);
					if (text == null)
					{
						return false;
					}
					if (!SequenceUtils.CheckIfUseAudioSeq(owner))
					{
						return false;
					}
					UAkComponent akComponent = AudioSystem.Instance.GetAkComponent(OneOf<AActor, USceneComponent>.op_Implicit(owner), (string)null, (Action<AActor, UAkComponent>)null);
					AudioSystem.Instance.PostEvent(text.ToString(), akComponent, (Nullable)null);
					return true;
				}
			}
		}
		else
		{
			ALevelSequenceActor? curLevelSeqActor = SequenceModel.Instance.CurLevelSeqActor;
			bool? flag2;
			if (curLevelSeqActor == null)
			{
				flag2 = null;
			}
			else
			{
				ULevelSequence sequence = curLevelSeqActor.GetSequence();
				flag2 = ((sequence != null) ? new bool?(sequence.GetAnimAudio()) : ((bool?)null));
			}
			bool? flag3 = flag2;
			flag = flag3 == true;
		}
		if (!flag)
		{
			return false;
		}
		((IDictionary<E_FootstepVariant, string>)FootstepVariantMap).TryAdd(E_FootstepVariant.land, "land");
		((IDictionary<E_FootstepVariant, string>)FootstepVariantMap).TryAdd(E_FootstepVariant.run, "run");
		((IDictionary<E_FootstepVariant, string>)FootstepVariantMap).TryAdd(E_FootstepVariant.runstop, "runstop");
		((IDictionary<E_FootstepVariant, string>)FootstepVariantMap).TryAdd(E_FootstepVariant.sprint, "sprint");
		((IDictionary<E_FootstepVariant, string>)FootstepVariantMap).TryAdd(E_FootstepVariant.sprintstop, "sprintstop");
		((IDictionary<E_FootstepVariant, string>)FootstepVariantMap).TryAdd(E_FootstepVariant.walk, "walk");
		((IDictionary<E_FootstepVariant, string>)FootstepVariantMap).TryAdd(E_FootstepVariant.walkstop, "walkstop");
		((IDictionary<E_FootstepVariant, string>)FootstepVariantMap).TryAdd(E_FootstepVariant.turnback, "turnback");
		FVectorDouble val = owner.D_K2_GetActorLocation();
		FootTraceElement = new UTraceLineElement();
		((UTraceBaseElement)FootTraceElement).bIsProfile = true;
		((UTraceBaseElement)FootTraceElement).bIsSingle = true;
		((UTraceBaseElement)FootTraceElement).bTraceComplex = true;
		((UTraceBaseElement)FootTraceElement).bIgnoreSelf = true;
		((UTraceBaseElement)FootTraceElement).WorldContextObject = (UObject)(object)owner;
		((UTraceBaseElement)FootTraceElement).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		((UTraceBaseElement)FootTraceElement).SetStartLocation(val.X, val.Y, val.Z);
		((UTraceBaseElement)FootTraceElement).SetEndLocation(val.X, val.Y, val.Z - 400.0);
		UKuroTraceLibrary.LineTrace(FootTraceElement, "");
		UAkComponent akComponent2 = AudioSystem.Instance.GetAkComponent(OneOf<AActor, USceneComponent>.op_Implicit(owner), (string)null, (Action<AActor, UAkComponent>)null);
		AudioSystem.Instance.SetSwitch("footstep_variant", FootstepVariantMap[Variant], owner);
		CharacterFootEffectComponent.EFootstepTexture footstepTexture = GetFootstepTexture();
		((UTraceBaseElement)FootTraceElement).Dispose();
		string text2 = ((FootstepEvent != (TSoftObjectPtr<UAkAudioEvent>)null) ? AudioSystem.Instance.parseAudioEventPath(FootstepEvent) : null);
		if (text2 == null)
		{
			return false;
		}
		if (!SequenceUtils.CheckIfUseAudioSeq(owner))
		{
			return false;
		}
		AudioSystem.Instance.SetSwitch("footstep_texture", footstepTexture.ToEnumString(), owner);
		AudioSystem.Instance.PostEvent(text2.ToString(), akComponent2, (Nullable)null);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSeqAnimNotifyFootstepAudioEvent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotify)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "SeqAnimNotifyFootstepAudioEvent";
	}

	public CharacterFootEffectComponent.EFootstepTexture GetFootstepTexture()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		UTraceLineElement? footTraceElement = FootTraceElement;
		UKuroHitResult val = ((footTraceElement != null) ? ((UTraceBaseElement)footTraceElement).HitResult : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return CharacterFootEffectComponent.EFootstepTexture.DirtSurface;
		}
		bool flag = false;
		UPhysicalMaterial val2 = UKuroRenderingRuntimeBPPluginBPLibrary.GetComponentPhysicalMaterial(TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val.Components.Get(0)));
		if (val2 != null && ((UnrealObject)val2).IsValid() && ((UnrealUObject)val2).GetName() == "WaterLightLand")
		{
			flag = true;
		}
		if (flag)
		{
			return CheckWaterSurfaceType(val);
		}
		Vector val3 = Vector.Create();
		TraceElementCommon.Instance.GetHitLocation(val, 0, (IVector)(object)val3);
		CharacterFootEffectComponent.EFootstepTexture? eFootstepTexture = null;
		FoliageAudioInfo foliageAudioInfo = AudioUtils.Instance.QueryFoliageAudioPhysicalMaterial(val3.ToUeVector(false));
		if (foliageAudioInfo.IsHitFoliage && foliageAudioInfo.PhysicalMaterial != null)
		{
			val2 = foliageAudioInfo.PhysicalMaterial;
		}
		if (val2 != null && ((UnrealObject)val2).IsValid())
		{
			eFootstepTexture = ((!(val2.SurfaceType == TEnumAsByte<EPhysicalSurface>.op_Implicit((EPhysicalSurface)6)) && !(val2.SurfaceType == TEnumAsByte<EPhysicalSurface>.op_Implicit((EPhysicalSurface)14))) ? new CharacterFootEffectComponent.EFootstepTexture?(CharacterFootEffectComponent_EFootstepTextureExtensions.FromString(((object)UKuroAudioMaterialSettings.GetFootstepTextureName(TEnumAsByte<EPhysicalSurface>.op_Implicit(val2.SurfaceType))/*cast due to constrained. prefix*/).ToString())) : new CharacterFootEffectComponent.EFootstepTexture?(CharacterFootEffectComponent.EFootstepTexture.DirtSurface));
		}
		if (!eFootstepTexture.HasValue)
		{
			eFootstepTexture = CharacterFootEffectComponent.EFootstepTexture.DirtSurface;
		}
		return eFootstepTexture.Value;
	}

	private CharacterFootEffectComponent.EFootstepTexture CheckWaterSurfaceType(UKuroHitResult? hitResult)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (hitResult == null)
		{
			return CharacterFootEffectComponent.EFootstepTexture.DirtSurface;
		}
		int hitCount = hitResult.GetHitCount();
		for (int i = 0; i < hitCount; i++)
		{
			if (UKuroCollisionLibrary.GetBodyInstance(hitResult, i).CollisionResponses.ResponseToChannels.GameTraceChannel2 == TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)2))
			{
				return CharacterFootEffectComponent.EFootstepTexture.WaterSurface;
			}
		}
		return CharacterFootEffectComponent.EFootstepTexture.DirtSurface;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsSeqAnimNotifyFootstepAudioEvent.TsSeqAnimNotifyFootstepAudioEvent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsSeqAnimNotifyFootstepAudioEvent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsSeqAnimNotifyFootstepAudioEvent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsSeqAnimNotifyFootstepAudioEvent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = K2_Notify_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName_Implementation());
	}
}
