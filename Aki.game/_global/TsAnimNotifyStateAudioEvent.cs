using System;
using System.Collections.Generic;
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
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAudioEvent.TsAnimNotifyStateAudioEvent_C")]
public class TsAnimNotifyStateAudioEvent : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private const int DEFAULT_FADE_DURATION = 500;

	private float NotifyDuration;

	private readonly Dictionary<AActor, int> HandleMap = new Dictionary<AActor, int>();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAudioEvent.TsAnimNotifyStateAudioEvent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_AudioEvent;

	private TSoftObjectPtr<UAkAudioEvent>? _AudioEvent;

	private static int __PropertyOffset_SocketName;

	private static int __PropertyOffset_Follow;

	private static int __PropertyOffset_KeepAlive;

	private static int __PropertyOffset_FadeDuration;

	private static int __PropertyOffset_FadeCurve;

	private static int __PropertyOffset_TrailingAudioEvent;

	private TSoftObjectPtr<UAkAudioEvent>? _TrailingAudioEvent;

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
	public unsafe bool KeepAlive
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeepAlive);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeepAlive) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int FadeDuration
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeDuration);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeDuration) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EAudioFadeCurve FadeCurve
	{
		get
		{
			return (EAudioFadeCurve)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeCurve));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeCurve) = (sbyte)(int)value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UAkAudioEvent> TrailingAudioEvent
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TrailingAudioEvent ?? (_TrailingAudioEvent = new TSoftObjectPtr<UAkAudioEvent>(((UnrealObject)this).NativePtr + __PropertyOffset_TrailingAudioEvent, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_TrailingAudioEvent, 1);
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateAudioEvent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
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
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComponent, UAnimSequenceBase? animSequence, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateAudioEvent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComponent, animSequence, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComponent != null) ? ((UnrealObject)meshComponent).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animSequence != null) ? ((UnrealObject)animSequence).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComponent, UAnimSequenceBase? animSequence, float totalDuration)
	{
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		NotifyDuration = totalDuration;
		if (AudioEvent == (TSoftObjectPtr<UAkAudioEvent>)null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AnimNotify", this);
			buffer[1] = ("AnimSequence", UKismetSystemLibrary.GetPathName((UObject)(object)animSequence));
			instance.Warn((ELogModule)34, (ELogAuthor)57, "[Game.AnimNotifyState] 无效的 AudioEvent", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		string text = ((FSoftObjectPtr)AudioEvent).ToAssetPathName();
		UObject outer = UObjectExtensions.GetOuter((UObject)(object)meshComponent);
		if (Info.Instance.IsGameRunning())
		{
			if (outer is TsBaseCharacter)
			{
				Entity? entityNoBlueprint = (outer as TsBaseCharacter).GetEntityNoBlueprint();
				BaseTagComponent obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<BaseTagComponent>() : null);
				if (obj != null && obj.HasTag(GameplayTagDefine.EGameplayTagId["系统.活动.声骸对战.bvb镜头"]))
				{
					return false;
				}
				text = (outer as TsBaseCharacter).CharacterActorComponent?.GetReplaceEffect(text) ?? text;
			}
		}
		else
		{
			text = EffectUtil.GetPreviewReplaceEffectPath(text);
		}
		string text2 = ((AudioEvent != (TSoftObjectPtr<UAkAudioEvent>)null) ? AudioSystem.Instance.parseAudioEventPath(text) : null);
		if (text2 != null)
		{
			bool flag = true;
			if (((UActorComponent)meshComponent).GetOwner() is TsBaseCharacter { CharacterActorComponent: var characterActorComponent })
			{
				Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
				if (val != null)
				{
					flag = GameAudioModel.Instance.CheckAudioProbabilityInfo(((ObjectBase)val).Id, OneOf<int, string>.op_Implicit(text2), new AudioCoolDownWithTagInfo
					{
						DefaultProbability = TagProbabilityInfo.DefaultProbability,
						DefaultCooldownTime = TagProbabilityInfo.DefaultCooldownTime,
						TagProbability = TagProbabilityInfo.TagProbability
					});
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

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComponent, UAnimSequenceBase? animSequence)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateAudioEvent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComponent, animSequence);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComponent != null) ? ((UnrealObject)meshComponent).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animSequence != null) ? ((UnrealObject)animSequence).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComponent, UAnimSequenceBase? animSequence)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (KeepAlive && ((UAnimNotifyState)this).CurrentTimeLength > NotifyDuration)
		{
			return false;
		}
		if (meshComponent == null)
		{
			return false;
		}
		AActor owner = ((UActorComponent)meshComponent).GetOwner();
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			return false;
		}
		if (GlobalData.GameInstance == null)
		{
			if (HandleMap.TryGetValue(owner, out var value) && value != 0)
			{
				AudioSystem.Instance.ExecuteAction(value, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = FadeDuration,
					TransitionFadeCurve = FadeCurve
				});
				HandleMap.Remove(owner);
			}
			return true;
		}
		if (!HandleMap.TryGetValue(owner, out var value2) || value2 == 0)
		{
			return true;
		}
		AudioSystem.Instance.ExecuteAction(value2, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
		{
			TransitionDuration = FadeDuration,
			TransitionFadeCurve = FadeCurve
		});
		HandleMap.Remove(owner);
		GameAudioController.Instance.RemoveEvent(owner, value2);
		string text = ((TrailingAudioEvent != (TSoftObjectPtr<UAkAudioEvent>)null) ? AudioSystem.Instance.parseAudioEventPath(TrailingAudioEvent) : null);
		if (text != null)
		{
			PostAudioEvent(text, meshComponent, animSequence);
		}
		return true;
	}

	private void PostAudioEvent(string eventName, USkeletalMeshComponent meshComponent, UAnimSequenceBase animSequence)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComponent).GetOwner();
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			return;
		}
		if (GlobalData.GameInstance == null)
		{
			UAkComponent akComponent = AudioSystem.Instance.GetAkComponent(OneOf<AActor, USceneComponent>.op_Implicit(owner), (Nullable)SocketName, (Action<AActor, UAkComponent>)null);
			if (akComponent != null && ((UnrealObject)akComponent).IsValid())
			{
				int num = AudioSystem.Instance.PostEvent(eventName, akComponent, (Nullable)null);
				if (num != 0)
				{
					StopExistingHandle(owner);
					HandleMap[owner] = num;
				}
			}
		}
		else if (Follow)
		{
			int num2 = GameAudioController.Instance.PostEvent(owner, eventName, SocketName);
			if (num2 != 0)
			{
				StopExistingHandle(owner);
				HandleMap[owner] = num2;
			}
		}
		else
		{
			FTransformDouble value = ((USceneComponent)meshComponent).D_GetSocketTransform(SocketName, (ERelativeTransformSpace)0);
			int num3 = AudioSystem.Instance.PostEvent(eventName, (Nullable)value, (Nullable)null);
			if (num3 != 0)
			{
				StopExistingHandle(owner);
				HandleMap[owner] = num3;
			}
		}
	}

	private void StopExistingHandle(AActor owner)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (HandleMap.TryGetValue(owner, out var value) && value != 0)
		{
			AudioSystem.Instance.ExecuteAction(value, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = FadeDuration,
				TransitionFadeCurve = FadeCurve
			});
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAudioEvent.TsAnimNotifyStateAudioEvent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateAudioEvent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateAudioEvent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateAudioEvent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
