using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskAnimalCliffJump.TsTaskAnimalCliffJump_C")]
public class TsTaskAnimalCliffJump : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const string DEFAULT_TAKEOFF_ENTITY_KEY = "CliffJumpTakeoff";

	private const string DEFAULT_LAND_ENTITY_KEY = "CliffJumpLand";

	private Entity? Entity;

	private CharacterActorComponent? CharActorComp;

	private CharacterMoveComponent? MoveComp;

	private CharacterCatapultComponent? CatapultComp;

	private CharacterAnimationComponent? AnimComp;

	private BasePerformComponent? PerformComp;

	private RangeComponent? LandingRange;

	private UAnimMontage? CurrentMontage;

	private string MontagePath = "";

	private readonly Vector StartPoint = Vector.Create();

	private readonly Vector ApexPoint = Vector.Create();

	private float RiseSectionLength;

	private float LandSectionLength;

	private float BaseMontagePlayRate = 1f;

	private TimerHandle? LandingTimer;

	private int MontageLoadId = -1;

	private int MontageActionId = -1;

	private ERootMotionMode SavedRootMotionMode = (ERootMotionMode)3;

	private bool IsRootMotionSuppressed;

	private bool IsLandAnimationStarted;

	private bool IsLandAnimationFinished;

	private bool IsJumping;

	private double ActualLandLeadTime;

	private float ActualRiseDuration;

	private int Version;

	private readonly Vector LandingPoint = Vector.Create();

	private FFindFloorResult FloorResult = new FFindFloorResult();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskAnimalCliffJump.TsTaskAnimalCliffJump_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_TakeoffEntityKey;

	private static int __PropertyOffset_LandEntityKey;

	private static int __PropertyOffset_Montage;

	private TSoftObjectPtr<UAnimMontage>? _Montage;

	private static int __PropertyOffset_RiseHeight;

	private static int __PropertyOffset_RiseDuration;

	private static int __PropertyOffset_LandLeadTime;

	private static int __PropertyOffset_Gravity;

	private static int __PropertyOffset_CheckTrajectory;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string TakeoffEntityKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TakeoffEntityKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TakeoffEntityKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string LandEntityKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LandEntityKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LandEntityKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UAnimMontage> Montage
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Montage ?? (_Montage = new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_Montage, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_Montage, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float RiseHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RiseHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RiseHeight) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float RiseDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RiseDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RiseDuration) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float LandLeadTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LandLeadTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LandLeadTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Gravity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Gravity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Gravity) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool CheckTrajectory
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckTrajectory);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckTrajectory) = value;
		}
	}

	private string LandEntityBlackboardKey
	{
		get
		{
			if (!string.IsNullOrEmpty(LandEntityKey))
			{
				return LandEntityKey;
			}
			return "CliffJumpLand";
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override void ReceiveExecuteAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		int version = ++Version;
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController?.CharActorComp == null)
		{
			Log instance = Log.Instance;
			object item;
			if (ownerController == null)
			{
				item = null;
			}
			else
			{
				UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
				item = val.GetName();
			}
			(string, object) reference = ("Type", item);
			instance.Error((ELogModule)27, (ELogAuthor)116, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			Finish(bSuccess: false);
			return;
		}
		Entity = ((EntityComponent)aiController.CharActorComp).Entity;
		CharActorComp = aiController.CharActorComp;
		Entity? entity = Entity;
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			Finish(bSuccess: false);
			return;
		}
		string takeoffKey = (string.IsNullOrEmpty(TakeoffEntityKey) ? "CliffJumpTakeoff" : TakeoffEntityKey);
		if (!ResolveLanding(Entity, takeoffKey, LandingPoint, out RangeComponent landingRange))
		{
			Finish(bSuccess: false);
			return;
		}
		TSoftObjectPtr<UAnimMontage> montage = Montage;
		string text = ((montage != null) ? ((FSoftObjectPtr)montage).ToAssetPathName() : null) ?? "";
		if (string.IsNullOrEmpty(text))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)Entity).Id);
			buffer[1] = ("BehaviorTree", ((UBTNode)this).TreeAsset);
			instance2.Warn((ELogModule)27, (ELogAuthor)116, "跳崖未配置蒙太奇", (ReadOnlySpan<(string, object)>)buffer);
			Finish(bSuccess: false);
			return;
		}
		if (RiseHeight <= 0f || Gravity <= 0f)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)Entity).Id);
			buffer2[1] = ("RiseHeight", RiseHeight);
			buffer2[2] = ("Gravity", Gravity);
			instance3.Error((ELogModule)176, (ELogAuthor)116, "[CliffJump] 参数非法", (ReadOnlySpan<(string, object)>)buffer2);
			Finish(bSuccess: false);
			return;
		}
		MoveComp = Entity.GetComponent<CharacterMoveComponent>();
		CatapultComp = Entity.GetComponent<CharacterCatapultComponent>();
		AnimComp = Entity.GetComponent<CharacterAnimationComponent>();
		PerformComp = Entity.GetComponent<BasePerformComponent>();
		MontagePath = text;
		LandingRange = landingRange;
		ActualRiseDuration = ((RiseDuration > 0f) ? RiseDuration : ((float)Math.Sqrt(2.0 * (double)RiseHeight / (double)Gravity)));
		RiseSectionLength = 0f;
		LandSectionLength = 0f;
		BaseMontagePlayRate = 1f;
		IsLandAnimationStarted = false;
		IsLandAnimationFinished = false;
		bool loadCompleted = false;
		int montageLoadId = ResourceSystem.Instance.LoadAsync<UAnimMontage>(MontagePath, (Action<UAnimMontage, string>)((UAnimMontage? montage2, string _) =>
		{
			loadCompleted = true;
			if (version == Version)
			{
				MontageLoadId = -1;
				OnMontageLoaded(montage2, version);
			}
		}), 100, "js_undefined");
		if (!loadCompleted && version == Version)
		{
			MontageLoadId = montageLoadId;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override void ReceiveTickAI(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		if (IsJumping && !IsCatapultMovement() && IsLandAnimationFinished)
		{
			IsJumping = false;
			Finish(AiRangeHelper.SimpleRangeContains(LandingRange, (IVector)(object)CharActorComp.ActorLocationProxy) && HasWalkableFloor());
		}
	}

	protected override void OnClear()
	{
		Version++;
		StopCatapult();
		StopTimers();
		StopMontage();
		RestoreRootMotion();
		CurrentMontage = null;
		LandingRange = null;
		IsLandAnimationStarted = false;
		IsLandAnimationFinished = false;
		MoveComp = null;
		CatapultComp = null;
		AnimComp = null;
		PerformComp = null;
		CharActorComp = null;
		Entity = null;
		MontagePath = "";
		IsJumping = false;
	}

	private void OnMontageLoaded(UAnimMontage? montage, int version)
	{
		if (version != Version)
		{
			return;
		}
		if (montage == null || !((UnrealObject)montage).IsValid() || !InitSections(montage) || !montage.bEnableAutoBlendOut)
		{
			Fail("[CliffJump] 蒙太奇不合规");
		}
		else if (PreMovement())
		{
			SuppressRootMotion();
			BasePerformComponent performComp = PerformComp;
			int num = performComp.VolatileMontagePlay(EPerformMode.Ecology, montage, (UAnimMontage? playingMontage) =>
			{
				OnMontagePlay(playingMontage, version);
			}, (UAnimMontage? endedMontage, bool interrupted) =>
			{
				OnMontageEnd(endedMontage, interrupted, version);
			});
			if (version != Version)
			{
				performComp.VolatileMontageStop(EPerformMode.Ecology, num, EStopMethod.BlendOut);
			}
			else
			{
				MontageActionId = num;
			}
		}
	}

	private void OnMontagePlay(UAnimMontage? montage, int version)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (version == Version)
		{
			if (montage == null)
			{
				Fail("[CliffJump] 蒙太奇播放失败");
				return;
			}
			CurrentMontage = montage;
			UAnimInstance mainAnimInstance = AnimComp.MainAnimInstance;
			BaseMontagePlayRate = mainAnimInstance.Montage_GetPlayRate(montage);
			float num = BaseMontagePlayRate * ((UAnimSequenceBase)montage).RateScale;
			float num2 = (float)((double)RiseSectionLength / ((double)ActualRiseDuration * (double)((UAnimSequenceBase)montage).RateScale));
			double num3 = (double)LandSectionLength / (double)num;
			ActualLandLeadTime = ((LandLeadTime > 0f) ? Math.Min(LandLeadTime, num3) : num3);
			mainAnimInstance.Montage_SetPlayRate(montage, num2);
			CharacterNameDefines instance = CharacterNameDefines.Instance;
			mainAnimInstance.Montage_SetNextSection(instance.START_SECTION, instance.LOOP_SECTION, montage);
			mainAnimInstance.Montage_SetNextSection(instance.LOOP_SECTION, instance.LOOP_SECTION, montage);
			mainAnimInstance.Montage_SetNextSection(instance.END_SECTION, instance.NULL_SECTION, montage);
			mainAnimInstance.Montage_JumpToSection(instance.START_SECTION, montage);
			BeginMovement(version);
		}
	}

	private void OnMontageEnd(UAnimMontage? montage, bool interrupted, int version)
	{
		if (version == Version)
		{
			if (interrupted || !IsLandAnimationStarted)
			{
				Fail("[CliffJump] 蒙太奇在着陆完成前结束或被打断");
				return;
			}
			IsLandAnimationFinished = true;
			MontageActionId = -1;
		}
	}

	private bool PreMovement()
	{
		StartPoint.DeepCopy(CharActorComp.ActorLocationProxy);
		double num = StartPoint.Z + (double)RiseHeight;
		if (LandingPoint.Z >= num)
		{
			Fail("[CliffJump] 落点不得高于起跳轨迹顶点");
			return false;
		}
		double num2 = Math.Sqrt(2.0 * (num - LandingPoint.Z) / (double)Gravity);
		double num3 = (double)ActualRiseDuration / ((double)ActualRiseDuration + num2);
		ApexPoint.Set(StartPoint.X + (LandingPoint.X - StartPoint.X) * num3, StartPoint.Y + (LandingPoint.Y - StartPoint.Y) * num3, num);
		CatapultComp.SetConfig(ActualRiseDuration, StartPoint, ApexPoint, LandingPoint, "", Gravity, CharActorComp.ActorRotationProxy);
		CatapultComp.LockRotator = false;
		CatapultComp.CatapultUnit.Init();
		if (CheckTrajectory && !CatapultComp.IsTrajectoryClear(LandingRange))
		{
			Fail("[CliffJump] 起跳轨迹被阻挡");
			return false;
		}
		CharActorComp.ClearInput();
		return true;
	}

	private void BeginMovement(int version)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		CatapultComp.StartCatapult(() =>
		{
			OnRiseFinished(version);
		});
		double num = Math.Max(ActualRiseDuration, (double)CatapultComp.CatapultUnit.TimeLength - ActualLandLeadTime);
		LandingTimer = TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
		{
			StartLanding(delta, version);
		}), (float)Math.Max(20.0, num * 1000.0), (Stat)null, "AnimalCliffJump landing", false, 1f);
		IsJumping = true;
	}

	private void OnRiseFinished(int version)
	{
		if (version != Version || IsLandAnimationStarted)
		{
			return;
		}
		CharacterAnimationComponent? animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.Montage_SetPlayRate(CurrentMontage, BaseMontagePlayRate);
			}
		}
	}

	private void StartLanding(float delta, int version)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (version != Version)
		{
			return;
		}
		LandingTimer = null;
		if (!IsLandAnimationStarted)
		{
			IsLandAnimationStarted = true;
			UAnimInstance? obj = AnimComp?.MainAnimInstance;
			if (obj != null)
			{
				obj.Montage_SetPlayRate(CurrentMontage, BaseMontagePlayRate);
			}
			if (obj != null)
			{
				obj.Montage_JumpToSection(CharacterNameDefines.Instance.END_SECTION, CurrentMontage);
			}
		}
	}

	private bool IsCatapultMovement()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		CharacterMoveComponent? moveComp = MoveComp;
		Nullable val;
		if (moveComp == null)
		{
			val = null;
		}
		else
		{
			UCharacterMovementComponent? characterMovement = moveComp.CharacterMovement;
			val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
		}
		Nullable val2 = val;
		TEnumAsByte<EMovementMode> val3 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6);
		if (val2.HasValue && val2.GetValueOrDefault() == val3)
		{
			return MoveComp.CharacterMovement.CustomMovementMode == 6;
		}
		return false;
	}

	private bool HasWalkableFloor()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		MoveComp.CharacterMovement.D_K2_FindFloor(CharActorComp.ActorLocationProxy.ToUeVector(false), ref FloorResult);
		if ((UnrealScriptStructProxy)(object)FloorResult != (UnrealScriptStructProxy)null)
		{
			FFindFloorResult floorResult = FloorResult;
			if (floorResult != null && floorResult.bBlockingHit)
			{
				return floorResult.bWalkableFloor;
			}
			return false;
		}
		return false;
	}

	private void StopCatapult()
	{
		if (IsJumping)
		{
			CatapultComp?.StopCatapult();
		}
	}

	private void Fail(string? message = null)
	{
		if (message != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", CreatureModel.Instance.GetCreaturePbDataId(((ObjectBase)Entity).Id));
			buffer[1] = ("Location", CharActorComp?.ActorLocationProxy);
			instance.Warn((ELogModule)176, (ELogAuthor)116, message, (ReadOnlySpan<(string, object)>)buffer);
		}
		Finish(bSuccess: false);
	}

	private bool InitSections(UAnimMontage montage)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		double num = -1.0;
		double num2 = -1.0;
		double num3 = -1.0;
		TArray<FCompositeSection> compositeSections = montage.CompositeSections;
		int num4 = compositeSections.Num();
		for (int i = 0; i < num4; i++)
		{
			FCompositeSection val = compositeSections.Get(i);
			FName sectionName = val.SectionName;
			if (sectionName.Equals(CharacterNameDefines.Instance.START_SECTION))
			{
				num = ((FAnimLinkableElement)val).LinkValue;
				continue;
			}
			sectionName = val.SectionName;
			if (sectionName.Equals(CharacterNameDefines.Instance.LOOP_SECTION))
			{
				num2 = ((FAnimLinkableElement)val).LinkValue;
				continue;
			}
			sectionName = val.SectionName;
			if (sectionName.Equals(CharacterNameDefines.Instance.END_SECTION))
			{
				num3 = ((FAnimLinkableElement)val).LinkValue;
			}
		}
		if (num < 0.0 || num >= num2 || num2 >= num3)
		{
			return false;
		}
		double num5 = num2 - num;
		double num6 = (double)((UAnimSequenceBase)montage).SequenceLength - num3;
		if (num5 <= 1E-08 || num6 <= 0.0)
		{
			return false;
		}
		RiseSectionLength = (float)num5;
		LandSectionLength = (float)num6;
		return true;
	}

	private void StopMontage()
	{
		int montageLoadId = MontageLoadId;
		MontageLoadId = -1;
		if (montageLoadId >= 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(montageLoadId);
		}
		int montageActionId = MontageActionId;
		MontageActionId = -1;
		if (montageActionId >= 0)
		{
			PerformComp?.VolatileMontageStop(EPerformMode.Ecology, montageActionId, EStopMethod.BlendOut);
		}
	}

	private void SuppressRootMotion()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance val = AnimComp?.MainAnimInstance;
		if (val != null)
		{
			SavedRootMotionMode = TEnumAsByte<ERootMotionMode>.op_Implicit(val.RootMotionMode);
			val.SetRootMotionMode((ERootMotionMode)1);
			IsRootMotionSuppressed = true;
		}
	}

	private void RestoreRootMotion()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (IsRootMotionSuppressed)
		{
			IsRootMotionSuppressed = false;
			UAnimInstance val = AnimComp?.MainAnimInstance;
			if (val != null)
			{
				val.SetRootMotionMode(SavedRootMotionMode);
			}
			AnimComp?.ConsumeRootMotion();
		}
	}

	private void StopTimers()
	{
		TimerHandle? landingTimer = LandingTimer;
		if (landingTimer != null)
		{
			landingTimer.Remove();
		}
		LandingTimer = null;
	}

	private bool ResolveLanding(Entity entity, string takeoffKey, Vector landingPoint, out RangeComponent? landingRange)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Invalid comparison between Unknown and I4
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Invalid comparison between Unknown and I4
		landingRange = null;
		int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)entity).Id, takeoffKey);
		if (!entityIdByEntity.HasValue || entityIdByEntity.Value == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)entity).Id);
			buffer[1] = ("Key", takeoffKey);
			instance.Warn((ELogModule)27, (ELogAuthor)116, "跳崖找不到起跳区域实体", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		WorldEntity worldEntity = CreatureModel.Instance.GetEntityById(entityIdByEntity.Value)?.Entity;
		if (worldEntity != null && ((ObjectBase)worldEntity).Valid && ((Entity)worldEntity).Active)
		{
			CreatureDataComponent component = ((Entity)worldEntity).GetComponent<CreatureDataComponent>();
			if (component != null)
			{
				BaseInfoComponent? baseInfo = component.GetBaseInfo();
				Nullable val;
				if (baseInfo == null)
				{
					val = null;
				}
				else
				{
					IEntityCategory category = baseInfo.Category;
					val = ((category != null) ? category.MechanismType : ((Nullable)null));
				}
				Nullable val2 = val;
				if ((int)val2.GetValueOrDefault() == 12)
				{
					RangeComponent component2 = ((Entity)worldEntity).GetComponent<RangeComponent>();
					if (component2 == null)
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("EntityId", ((ObjectBase)entity).Id);
						buffer2[1] = ("TakeoffEntityId", entityIdByEntity.Value);
						instance2.Warn((ELogModule)27, (ELogAuthor)116, "跳崖起跳区域实体不是有效的起跳范围", (ReadOnlySpan<(string, object)>)buffer2);
						return false;
					}
					if (CharActorComp == null || !AiRangeHelper.SimpleRangeContains(component2, (IVector)(object)CharActorComp.ActorLocationProxy))
					{
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
						buffer3[0] = ("EntityId", ((ObjectBase)entity).Id);
						buffer3[1] = ("TakeoffEntityId", entityIdByEntity.Value);
						buffer3[2] = ("Location", CharActorComp?.ActorLocationProxy);
						instance3.Warn((ELogModule)27, (ELogAuthor)116, "动物不在起跳区域内，取消跳崖", (ReadOnlySpan<(string, object)>)buffer3);
						return false;
					}
					int? entityIdByEntity2 = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)entity).Id, LandEntityBlackboardKey);
					WorldEntity worldEntity2 = ((!entityIdByEntity2.HasValue) ? null : CreatureModel.Instance.GetEntityById(entityIdByEntity2.Value)?.Entity);
					if (worldEntity2 != null && ((ObjectBase)worldEntity2).Valid && ((Entity)worldEntity2).Active)
					{
						CreatureDataComponent component3 = ((Entity)worldEntity2).GetComponent<CreatureDataComponent>();
						if (component3 != null)
						{
							BaseInfoComponent? baseInfo2 = component3.GetBaseInfo();
							Nullable val3;
							if (baseInfo2 == null)
							{
								val3 = null;
							}
							else
							{
								IEntityCategory category2 = baseInfo2.Category;
								val3 = ((category2 != null) ? category2.MechanismType : ((Nullable)null));
							}
							val2 = val3;
							if ((int)val2.GetValueOrDefault() == 13)
							{
								landingRange = ((Entity)worldEntity2).GetComponent<RangeComponent>();
							}
						}
					}
					if (landingRange == null)
					{
						Log instance4 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
						buffer4[0] = ("EntityId", ((ObjectBase)entity).Id);
						buffer4[1] = ("Key", LandEntityBlackboardKey);
						buffer4[2] = ("LandingEntityId", entityIdByEntity2);
						instance4.Warn((ELogModule)27, (ELogAuthor)116, "跳崖落地区域黑板实体无效或范围未就绪", (ReadOnlySpan<(string, object)>)buffer4);
						return false;
					}
					if (CharActorComp == null || !AiRangeHelper.TrySampleGround(landingRange, CharActorComp, landingPoint))
					{
						Log instance5 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
						buffer5[0] = ("EntityId", ((ObjectBase)entity).Id);
						buffer5[1] = ("TakeoffEntityId", entityIdByEntity.Value);
						instance5.Warn((ELogModule)27, (ELogAuthor)116, "跳崖落点采样失败", (ReadOnlySpan<(string, object)>)buffer5);
						return false;
					}
					return true;
				}
			}
		}
		Log instance6 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer6 = default;
		buffer6[0] = ("EntityId", ((ObjectBase)entity).Id);
		buffer6[1] = ("TakeoffEntityId", entityIdByEntity.Value);
		instance6.Warn((ELogModule)27, (ELogAuthor)116, "跳崖起跳区域实体无效", (ReadOnlySpan<(string, object)>)buffer6);
		return false;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskAnimalCliffJump.TsTaskAnimalCliffJump_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskAnimalCliffJump()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskAnimalCliffJump(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskAnimalCliffJump(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		((UBTTask_BlueprintBase)this).ReceiveExecuteAI(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		((UBTTask_BlueprintBase)this).ReceiveTickAI(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}
}
