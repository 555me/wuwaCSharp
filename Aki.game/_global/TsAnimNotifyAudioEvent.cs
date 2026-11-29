using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Extension;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyAudioEvent.TsAnimNotifyAudioEvent_C")]
public class TsAnimNotifyAudioEvent : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyAudioEvent.TsAnimNotifyAudioEvent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_AudioEvent;

	private TSoftObjectPtr<UAkAudioEvent>? _AudioEvent;

	private static int __PropertyOffset_SocketName;

	private static int __PropertyOffset_Follow;

	private static int __PropertyOffset_TagProbabilityInfo;

	private SAudioEventProbabilityCooldownInfo? _TagProbabilityInfo;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UAkAudioEvent> AudioEvent
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AudioEvent ?? (_AudioEvent = new TSoftObjectPtr<UAkAudioEvent>(((UnrealObject)this).NativePtr + __PropertyOffset_AudioEvent, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_AudioEvent, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName SocketName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SocketName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SocketName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool Follow
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Follow);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Follow) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SAudioEventProbabilityCooldownInfo TagProbabilityInfo
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TagProbabilityInfo ?? (_TagProbabilityInfo = new SAudioEventProbabilityCooldownInfo(((UnrealObject)this).NativePtr + __PropertyOffset_TagProbabilityInfo, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SAudioEventProbabilityCooldownInfo.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TagProbabilityInfo, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyAudioEvent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		if (!(AudioEvent != (TSoftObjectPtr<UAkAudioEvent>)null))
		{
			return "AudioEvent";
		}
		return "AudioEvent: " + AudioSystem.Instance.parseAudioEventPath(AudioEvent);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_Notify(USkeletalMeshComponent? meshComponent, UAnimSequenceBase? animSequence)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyAudioEvent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
		{
			return K2_Notify_Implementation(meshComponent, animSequence);
		}
		__K2_Notify_FunctionParams* ptr = (__K2_Notify_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_Notify_FunctionParams)ptr).MeshComp = ((meshComponent != null) ? ((UnrealObject)meshComponent).NativePtr : 0);
		((__K2_Notify_FunctionParams)ptr).Animation = ((animSequence != null) ? ((UnrealObject)animSequence).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_Notify_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_Notify_Implementation(USkeletalMeshComponent? meshComponent, UAnimSequenceBase? animSequence)
	{
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		if (AudioEvent == (TSoftObjectPtr<UAkAudioEvent>)null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AnimNotify", this);
			buffer[1] = ("AnimSequence", UKismetSystemLibrary.GetPathName((UObject)(object)animSequence));
			instance.Warn((ELogModule)34, (ELogAuthor)57, "[Game.AnimNotify] 无效的 AudioEvent", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		string text = ((FSoftObjectPtr)AudioEvent).ToAssetPathName();
		UObject outer = UObjectExtensions.GetOuter((UObject)(object)meshComponent);
		if (Info.Instance.IsGameRunning())
		{
			if (outer is TsBaseCharacter { CharacterActorComponent: var characterActorComponent })
			{
				text = characterActorComponent?.GetReplaceEffect(text) ?? text;
			}
		}
		else
		{
			text = EffectUtil.GetPreviewReplaceEffectPath(text);
		}
		string text2 = AudioSystem.Instance.parseAudioEventPath(text);
		if (text2 != null)
		{
			bool flag = true;
			if (((UActorComponent)meshComponent).GetOwner() is TsBaseCharacter { CharacterActorComponent: var characterActorComponent2 })
			{
				Entity val = ((characterActorComponent2 != null) ? ((EntityComponent)characterActorComponent2).Entity : null);
				if (val != null)
				{
					AudioCoolDownWithTagInfo param = new AudioCoolDownWithTagInfo
					{
						DefaultCooldownTime = TagProbabilityInfo.DefaultCooldownTime,
						DefaultProbability = TagProbabilityInfo.DefaultProbability,
						TagProbability = TagProbabilityInfo.TagProbability
					};
					flag = GameAudioModel.Instance.CheckAudioProbabilityInfo(((ObjectBase)val).Id, OneOf<int, string>.op_Implicit(text2), param);
				}
			}
			if (!flag)
			{
				return true;
			}
			PostAudioEvent(text2, meshComponent, animSequence);
		}
		return true;
	}

	private void PostAudioEvent(string eventName, USkeletalMeshComponent meshComponent, UAnimSequenceBase animSequence)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComponent).GetOwner();
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			return;
		}
		if (owner is TsBaseCharacter tsBaseCharacter)
		{
			Entity? entityNoBlueprint = tsBaseCharacter.GetEntityNoBlueprint();
			BaseTagComponent obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<BaseTagComponent>() : null);
			if (obj != null && obj.HasTag(GameplayTagDefine.EGameplayTagId["系统.活动.声骸对战.bvb镜头"]))
			{
				return;
			}
		}
		if (GlobalData.GameInstance == null)
		{
			UAkComponent akComponent = AudioSystem.Instance.GetAkComponent(OneOf<AActor, USceneComponent>.op_Implicit(owner), (Nullable)SocketName, (Action<AActor, UAkComponent>)null);
			if (akComponent != null && ((UnrealObject)akComponent).IsValid())
			{
				AudioSystem.Instance.PostEvent(eventName, akComponent, (Nullable)null);
			}
		}
		else if (Follow)
		{
			UAkComponent? akComponent2 = GameAudioController.Instance.GetAkComponent(owner, SocketName);
			if (akComponent2 != null && ((UnrealObject)akComponent2).IsValid())
			{
				GameAudioController.Instance.PostEvent(owner, eventName, SocketName);
			}
		}
		else
		{
			FTransformDouble value = ((USceneComponent)meshComponent).D_GetSocketTransform(SocketName, (ERelativeTransformSpace)0);
			AudioSystem.Instance.PostEvent(eventName, (Nullable)value, (Nullable)null);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyAudioEvent.TsAnimNotifyAudioEvent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyAudioEvent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyAudioEvent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyAudioEvent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName_Implementation());
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = K2_Notify_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
