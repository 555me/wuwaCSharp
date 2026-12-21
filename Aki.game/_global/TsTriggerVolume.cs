using System;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.GamePlay.TriggerItems;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Season;
using CSharpScript.Game.NewWorld.TriggerItems.Model;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/TriggerItems/TsTriggerVolume.TsTriggerVolume_C")]
public class TsTriggerVolume : AKuroEffectActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AddBuffInner_FunctionParams
	{
		[FieldOffset(0)]
		public long buffId;
	}

	private static readonly ECollisionChannel KuroTriggerType = KuroCollisionChannel.KuroTrigger;

	private int CountInTrigger;

	private int SeasonPlayerOverlapCount;

	public TimerHandle? BuffTimerId;

	private Action? HandleWorldDone;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/TriggerItems/TsTriggerVolume.TsTriggerVolume_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_TriggerItem;

	private static int __PropertyOffset_TriggerItems;

	private TArray<ABrush>? _TriggerItems;

	private static int __PropertyOffset_TriggerType;

	private static int __PropertyOffset_TriggerGroup;

	private static int __PropertyOffset_TriggerId;

	private static int __PropertyOffset_ConditionGroupId;

	private static int __PropertyOffset_EventGroupId;

	private static int __PropertyOffset_ExitEventGroupId;

	private static int __PropertyOffset_IsPlayer;

	private static int __PropertyOffset_TriggerItemEffectData;

	private TSoftObjectPtr<UEffectModelBase>? _TriggerItemEffectData;

	private static int __PropertyOffset_NotScale;

	private static int __PropertyOffset_IgnoreBullet;

	private static int __PropertyOffset_HitCd;

	private static int __PropertyOffset_HitEffectData;

	private TSoftObjectPtr<UEffectModelBase>? _HitEffectData;

	private static int __PropertyOffset_HitDataName;

	private static int __PropertyOffset_IsBlockCamera;

	private static int __PropertyOffset_AreaId;

	private static int __PropertyOffset_SeasonAreaId;

	private static int __PropertyOffset_IsAutoTriggerEffect;

	private static int __PropertyOffset_EffectCd;

	private static int __PropertyOffset_ToleranceDistance;

	private static int __PropertyOffset_EnterAkEvent;

	private static int __PropertyOffset_ExitAkEvent;

	private static int __PropertyOffset_IsChangeFootStep;

	private static int __PropertyOffset_FootStepMaterialId;

	private static int __PropertyOffset_BuffIds;

	private TArray<long>? _BuffIds;

	private static int __PropertyOffset_IsRemoveBuffIds;

	private static int __PropertyOffset_PropsIds;

	private TArray<int>? _PropsIds;

	private static int __PropertyOffset_AddBuffType;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ABrush? TriggerItem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ABrush>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerItem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerItem), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<ABrush> TriggerItems
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TriggerItems ?? (_TriggerItems = new TArray<ABrush>(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerItems, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AkiClient.Game.Aki.GamePlay.TriggerItems.ETriggerType TriggerType
	{
		get
		{
			return *(AkiClient.Game.Aki.GamePlay.TriggerItems.ETriggerType*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerType);
		}
		set
		{
			*(AkiClient.Game.Aki.GamePlay.TriggerItems.ETriggerType*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerType) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float TriggerGroup
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerGroup);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerGroup) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float TriggerId
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerId);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string ConditionGroupId
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConditionGroupId));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConditionGroupId), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string EventGroupId
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EventGroupId));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EventGroupId), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string ExitEventGroupId
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitEventGroupId));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitEventGroupId), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsPlayer
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPlayer);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPlayer) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UEffectModelBase> TriggerItemEffectData
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TriggerItemEffectData ?? (_TriggerItemEffectData = new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_TriggerItemEffectData, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_TriggerItemEffectData, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool NotScale
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NotScale);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NotScale) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IgnoreBullet
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreBullet);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreBullet) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float HitCd
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitCd);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitCd) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UEffectModelBase> HitEffectData
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HitEffectData ?? (_HitEffectData = new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_HitEffectData, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_HitEffectData, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string HitDataName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitDataName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HitDataName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsBlockCamera
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBlockCamera);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBlockCamera) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int AreaId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AreaId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AreaId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int SeasonAreaId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeasonAreaId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SeasonAreaId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsAutoTriggerEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutoTriggerEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsAutoTriggerEffect) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float EffectCd
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectCd);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectCd) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ToleranceDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToleranceDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToleranceDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UAkAudioEvent? EnterAkEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterAkEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterAkEvent), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UAkAudioEvent? ExitAkEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitAkEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitAkEvent), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsChangeFootStep
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsChangeFootStep);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsChangeFootStep) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int FootStepMaterialId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FootStepMaterialId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FootStepMaterialId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<long> BuffIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BuffIds ?? (_BuffIds = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_BuffIds, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsRemoveBuffIds
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRemoveBuffIds);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsRemoveBuffIds) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<int> PropsIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PropsIds ?? (_PropsIds = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_PropsIds, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int AddBuffType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AddBuffType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AddBuffType) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveBeginPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveBeginPlay"), StaticClass(), ref num, ref num2))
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
		((AActor)this).SetActorTickEnabled(false);
		InitTriggerItem(TriggerItem);
		for (int i = 0; i < TriggerItems.Num(); i++)
		{
			InitTriggerItem(TriggerItems.Get(i));
		}
		HandleWorldDone = OnWorldDone;
		GameModeModel instance = GameModeModel.Instance;
		if (instance == null || !instance.WorldDone)
		{
			GlobalData.BpEventManager.WorldDoneNotify.Remove(HandleWorldDone);
			GlobalData.BpEventManager.WorldDoneNotify.Add(HandleWorldDone);
		}
		else
		{
			OnWorldDone();
		}
		if (TriggerGroup != 0f && TriggerId != 0f)
		{
			TriggerVolumeModel.Instance.AddTriggerVolume((int)TriggerGroup, (int)TriggerId, this);
		}
		if (AreaId != 0)
		{
			AreaModel.Instance.AddArea(AreaId, this);
		}
		if (SeasonAreaId != 0)
		{
			SeasonController.Instance.RegisterVolume(this);
		}
		AddBuff();
	}

	protected virtual void OnWorldDone()
	{
		if (AreaId != 0)
		{
			bool valueOrDefault = AreaModel.Instance.GetAreaState(AreaId) == true;
			SetEnable(valueOrDefault);
		}
		RegistEvents(TriggerItem);
		for (int i = 0; i < TriggerItems.Num(); i++)
		{
			RegistEvents(TriggerItems.Get(i));
		}
	}

	protected virtual void InitTriggerItem(ABrush inTrigger)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (inTrigger != null && TriggerType == AkiClient.Game.Aki.GamePlay.TriggerItems.ETriggerType.Events)
		{
			((UPrimitiveComponent)inTrigger.BrushComponent).SetCollisionObjectType(KuroTriggerType);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveEndPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveEndPlay_Implementation(EndPlayReason);
			return;
		}
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveEndPlay_FunctionParams)ptr).EndPlayReason = (TEnumAsByte<EEndPlayReason>)(byte)EndPlayReason;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		RemoveEvents(TriggerItem);
		for (int i = 0; i < TriggerItems.Num(); i++)
		{
			RemoveEvents(TriggerItems.Get(i));
		}
		if (TriggerGroup != 0f && TriggerId != 0f)
		{
			TriggerVolumeModel.Instance?.RemoveTriggerVolume((int)TriggerGroup, (int)TriggerId);
		}
		if (AreaId != 0)
		{
			if (CountInTrigger > 0)
			{
				HandleAreaLeave(RoleTriggerController.Instance.GetMyRoleTrigger(), null);
			}
			else
			{
				AreaModel.Instance?.LeaveOverlappingArea(AreaId, this);
			}
			AreaModel.Instance?.RemoveArea(AreaId);
		}
		if (SeasonAreaId != 0)
		{
			if (SeasonPlayerOverlapCount > 0)
			{
				SeasonController.Instance.HandleVolumeExit(this);
				SeasonPlayerOverlapCount = 0;
			}
			SeasonController.Instance.UnregisterVolume(this);
		}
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
		if (((object)this).GetType() == typeof(TsTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTick"), StaticClass(), ref num, ref num2))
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
	}

	private void RegistEvents(ABrush inTrigger)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		CountInTrigger = 0;
		if (inTrigger == null || !((UnrealObject)inTrigger).IsValid())
		{
			return;
		}
		TArray<AActor> val = new TArray<AActor>();
		((AActor)inTrigger).GetOverlappingActors(ref val, default(TSubclassOf<AActor>));
		if (val.Num() > 0)
		{
			int i = 0;
			for (int num = val.Num(); i < num; i++)
			{
				AActor otherActor = val.Get(i);
				OnCollisionEnterFunc(otherActor, null);
			}
		}
		((AActor)inTrigger).OnActorBeginOverlap.Add((Action<AActor, AActor>)((AActor? overlapped, AActor? otherActor2) =>
		{
			OnCollisionEnterFunc(otherActor2, overlapped);
		}));
		((AActor)inTrigger).OnActorEndOverlap.Add((Action<AActor, AActor>)((AActor? overlapped, AActor? otherActor2) =>
		{
			OnCollisionExitFunc(otherActor2, overlapped);
		}));
	}

	private void RemoveEvents(ABrush inTrigger)
	{
		if (inTrigger != null)
		{
			((FSparseDelegate)((AActor)inTrigger).OnActorBeginOverlap).Clear();
			((FSparseDelegate)((AActor)inTrigger).OnActorEndOverlap).Clear();
			((FSparseDelegate)((AActor)inTrigger).OnActorHit).Clear();
		}
		GlobalData.BpEventManager.WorldDoneNotify.Remove(HandleWorldDone);
	}

	protected virtual void OnCollisionEnterFunc(AActor? otherActor, AActor? overlapped)
	{
		if (SeasonAreaId != 0 && otherActor != null && CheckBeginOverlapRoleTrigger(otherActor))
		{
			SeasonPlayerOverlapCount++;
			if (SeasonPlayerOverlapCount == 1)
			{
				SeasonController.Instance.HandleVolumeEnter(this);
			}
		}
		if (CheckCondition(otherActor))
		{
			CountInTrigger++;
			if (AreaId != 0 && CountInTrigger == 1)
			{
				HandleAreaEnter(otherActor, overlapped);
			}
			if (Global.BaseCharacter != null && EnterAkEvent != null)
			{
				PostAkEvent(otherActor, EnterAkEvent);
			}
		}
	}

	protected virtual void OnCollisionExitFunc(AActor? otherActor, AActor? overlapped)
	{
		if (CheckBeginOverlapRoleTrigger(otherActor))
		{
			EventSystem.Instance.Emit<AActor>(EEventName.OnTriggerVolumeExit, (AActor)(object)this);
			if (SeasonAreaId != 0 && SeasonPlayerOverlapCount > 0)
			{
				SeasonPlayerOverlapCount--;
				if (SeasonPlayerOverlapCount == 0)
				{
					SeasonController.Instance.HandleVolumeExit(this);
				}
			}
		}
		if (CheckCondition(otherActor))
		{
			CountInTrigger--;
			if (AreaId != 0 && CountInTrigger <= 0)
			{
				HandleAreaLeave(otherActor, overlapped);
				CountInTrigger = 0;
			}
			if (ExitAkEvent != null)
			{
				PostAkEvent(otherActor, ExitAkEvent);
			}
		}
	}

	private bool CheckCondition(AActor actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return false;
		}
		if (IsPlayer || TriggerType == AkiClient.Game.Aki.GamePlay.TriggerItems.ETriggerType.NotOpened || EnterAkEvent != null || ExitAkEvent != null)
		{
			bool flag = CheckBeginOverlapRoleTrigger(actor);
			if (!flag)
			{
				return false;
			}
			return flag;
		}
		if (!(actor is TsBaseCharacter) && !(actor is TsBaseItem))
		{
			return false;
		}
		return true;
	}

	private void SetEnable(bool value)
	{
		if (TriggerItem != null)
		{
			((AActor)TriggerItem).SetActorEnableCollision(value);
		}
		for (int i = 0; i < TriggerItems.Num(); i++)
		{
			ABrush val = TriggerItems.Get(i);
			if (val != null)
			{
				((AActor)val).SetActorEnableCollision(value);
			}
		}
	}

	private void HandleAreaEnter(AActor otherActor, AActor? overlapped)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (otherActor == RoleTriggerController.Instance.GetMyRoleTrigger())
		{
			Log.Instance.Info((ELogModule)137, (ELogAuthor)7, "[AreaController.EnterOverlap_TstriggerVolume] 进入区域", new ReadOnlySpan<(string, object)>(("EnterArea", (object)AreaId)));
			AreaModel.Instance?.EnterOverlappingArea(AreaId, this);
			AreaController instance = AreaController.Instance;
			Nullable areaInfo = AreaModel.Instance.AreaInfo;
			int? preAreaId;
			if (!areaInfo.HasValue)
			{
				preAreaId = null;
			}
			else
			{
				Area valueOrDefault = areaInfo.GetValueOrDefault();
				preAreaId = valueOrDefault.AreaId;
			}
			instance.EnterAreaRequest(preAreaId, AreaId, ensureChange: true, "AreaController.EnterOverlap_TstriggerVolume");
		}
	}

	private void HandleAreaLeave(AActor otherActor, AActor? overlapped)
	{
		if (otherActor == RoleTriggerController.Instance.GetMyRoleTrigger())
		{
			Log.Instance.Info((ELogModule)137, (ELogAuthor)7, "[AreaController.EndOverlap_TstriggerVolume] 离开区域", new ReadOnlySpan<(string, object)>(("LeaveArea", (object)AreaId)));
			AreaModel.Instance?.LeaveOverlappingArea(AreaId, this);
			AreaController.Instance.EndOverlap(AreaId, forceLeaveLocalOverlap: false);
		}
	}

	public void ToggleArea(bool inEnable)
	{
		SetEnable(inEnable);
	}

	private void PostAkEvent(AActor actor, UAkAudioEvent @event)
	{
		if (actor == RoleTriggerController.Instance.GetMyRoleTrigger())
		{
			string pathName = UKismetSystemLibrary.GetPathName((UObject)(object)@event);
			AudioController.Instance.PostEvent(pathName, (AActor)null, (PlayResult)null, (int?)null, (FOnAkPostEventCallback)null, (bool?)null, true, "");
		}
	}

	private void AddBuff()
	{
		TArray<long> buffIds = BuffIds;
		if (buffIds != null && buffIds.IsValidIndex(0))
		{
			AddBuffInner(BuffIds.Get(0));
			TryReportSelfBuffDamageLog();
		}
	}

	private bool CheckBeginOverlapRoleTrigger(AActor otherActor)
	{
		if (otherActor == RoleTriggerController.Instance.GetMyRoleTrigger())
		{
			return true;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void AddBuffInner(long buffId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AddBuffInner"), StaticClass(), ref num, ref num2))
		{
			AddBuffInner_Implementation(buffId);
			return;
		}
		__AddBuffInner_FunctionParams* ptr = (__AddBuffInner_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->buffId = buffId;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void AddBuffInner_Implementation(long buffId)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void TryReportSelfBuffDamageLog()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTriggerVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("TryReportSelfBuffDamageLog"), StaticClass(), ref num, ref num2))
		{
			TryReportSelfBuffDamageLog_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void TryReportSelfBuffDamageLog_Implementation()
	{
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/TriggerItems/TsTriggerVolume.TsTriggerVolume_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTriggerVolume()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTriggerVolume(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTriggerVolume(nint NativeObjectPtr)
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

	protected unsafe virtual void __CPPCALL_ReceiveTick_Implementation(__ReceiveTick_FunctionParams* __Params)
	{
		ReceiveTick_Implementation(((__ReceiveTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected unsafe virtual void __CPPCALL_AddBuffInner_Implementation(__AddBuffInner_FunctionParams* __Params)
	{
		AddBuffInner_Implementation(__Params->buffId);
	}

	protected virtual void __CPPCALL_TryReportSelfBuffDamageLog_Implementation()
	{
		TryReportSelfBuffDamageLog_Implementation();
	}

	static TsTriggerVolume()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
