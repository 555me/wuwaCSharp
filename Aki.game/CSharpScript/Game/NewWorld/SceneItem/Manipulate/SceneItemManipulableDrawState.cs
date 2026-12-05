using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.TeleControl;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Portal;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Jigsaw;
using CSharpScript.Game.NewWorld.SceneItem.Model;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulableDrawState : SceneItemManipulableBaseState
{
	private readonly Nullable CameraShake;

	private readonly UKuroForceFeedbackEffect? GamepadShake;

	private Nullable StartLoc;

	private Nullable StartRot;

	private readonly Nullable SubCameraTag;

	private bool PassedThroughPortal;

	private readonly FName MechascoutManipulateAttachSocket = FNameUtil.GetDynamicFName("WeaponProp05").Value;

	public SceneItemManipulableDrawState(SceneItemManipulatableComponent sceneItem, TSubclassOf<UCameraShakeBase> cameraShake, UKuroForceFeedbackEffect? gamepadShake, FGameplayTag subCameraTag)
		: base(sceneItem)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		CameraShake = cameraShake;
		GamepadShake = gamepadShake;
		SubCameraTag = subCameraTag;
	}

	public void SetEnterCallback(Action callback)
	{
		EnterCallback = callback;
	}

	protected override void OnEnter()
	{
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		SceneItem.NeedRemoveControllerId = true;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("PbDataId", SceneItem?.ActorComp?.CreatureData.GetPbDataId());
		ref(string, object) reference = ref buffer[1];
		SceneItemOutletComponent? activatedOutlet = SceneItem.ActivatedOutlet;
		reference = ("ActivatedOutlet", (activatedOutlet != null) ? new bool?(((EntityComponent)activatedOutlet).Valid) : ((bool?)null));
		instance.Info((ELogModule)29, (ELogAuthor)32, "[CharacterManipulateComp] DrawState OnEnter", (ReadOnlySpan<(string, object)>)buffer);
		SceneItemOutletComponent? activatedOutlet2 = SceneItem.ActivatedOutlet;
		if (activatedOutlet2 != null && ((EntityComponent)activatedOutlet2).Valid && SceneItem.MatchSequence != null)
		{
			SceneItem.PlayingMatchSequence = true;
			SceneItem.PlayMatchSequence(() =>
			{
				EnterInternal();
				SceneItem.PlayingMatchSequence = false;
				SceneItem.MatchSequence = null;
			}, reverse: true);
		}
		if (SceneItem.MatchSequence == null)
		{
			EnterInternal();
		}
		if (!FNameUtil.IsNothing(SceneItem.ManipulateBaseConfig.吸取状态碰撞预设))
		{
			SceneItem.ActorComp.GetPrimitiveComponent().SetCollisionProfileName(SceneItem.ManipulateBaseConfig.吸取状态碰撞预设, true);
		}
	}

	private void EnterInternal()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		SceneItemOutletComponent? activatedOutlet = SceneItem.ActivatedOutlet;
		if (activatedOutlet != null && ((EntityComponent)activatedOutlet).Valid)
		{
			SceneItem.ClearAttachOutletInfo();
		}
		StartCameraShake(CameraShake);
		StartGamepadShake(GamepadShake);
		EventSystem.Instance.Emit<FGameplayTag>(EEventName.AddSubCameraTag, SubCameraTag.Value);
		SceneItem.ActorComp.PhysicsMode = SceneItemActorComponent.EPhysicsMode.Kinematic;
		Timer = 0f;
		Vector drawStartLocation = SceneItem.GetDrawStartLocation();
		StartLoc = new FVectorDouble(drawStartLocation.X, drawStartLocation.Y, drawStartLocation.Z);
		StartRot = SceneItem.ActorComp.ActorRotation;
		PassedThroughPortal = false;
		if (EnterCallback != null)
		{
			EnterCallback();
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!SceneItem.PlayingMatchSequence)
		{
			Timer += delta;
			(FVectorDouble, FRotator) targetLocationAndRotation = GetTargetLocationAndRotation();
			SceneItem.ActorComp.SetActorLocationAndRotation(targetLocationAndRotation.Item1, targetLocationAndRotation.Item2, "[ManipulableDrawState.Tick]", sweep: true);
		}
	}

	protected override void OnExit()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		StopCameraShake();
		StopGamepadShake(GamepadShake);
		EventSystem.Instance.Emit<FGameplayTag>(EEventName.RemoveSubCameraTag, SubCameraTag.Value);
	}

	private (FVectorDouble Loc, FRotator Rot) GetTargetLocationAndRotation()
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		BP_TeleControlConfig_C manipulateBaseConfig = SceneItem.ManipulateBaseConfig;
		float num = 1f;
		float num2 = 1f;
		if (Timer < manipulateBaseConfig.对齐时间)
		{
			num = MathUtils.Instance.Clamp(Timer / manipulateBaseConfig.对齐时间, 0f, 1f);
			num = UKismetMathLibrary.Ease(0f, 1f, num, (EEasingFunc)5, 2f, 2);
		}
		if (Timer < manipulateBaseConfig.吸取时间)
		{
			num2 = MathUtils.Instance.Clamp((Timer - manipulateBaseConfig.吸取延迟) / (manipulateBaseConfig.吸取时间 - manipulateBaseConfig.吸取延迟), 0f, 1f);
			num2 = UKismetMathLibrary.Ease(0f, 1f, num2, (EEasingFunc)7, 2f, 2);
		}
		Vector val = Vector.Create(0.0, 0.0, (double)(manipulateBaseConfig.牵引高度 * num));
		GravityUtils.Instance.RotatedVectorByActorInitGravity(SceneItem.ActorComp, val);
		FVectorDouble val2 = new FVectorDouble(StartLoc.Value.X + val.X, StartLoc.Value.Y + val.Y, StartLoc.Value.Z + val.Z);
		Nullable startRot = StartRot;
		(FVectorDouble Loc, FRotator Rot) drawEndLocationAndRotation = GetDrawEndLocationAndRotation();
		FVectorDouble item = drawEndLocationAndRotation.Loc;
		FRotator item2 = drawEndLocationAndRotation.Rot;
		FVectorDouble val3 = item;
		FRotator item3 = item2;
		bool flag = SceneItem.GetPassThroughPortalType() != CharacterManipulateComponent.EPassThroughPortalType.None;
		double num3 = 0.0;
		double num4 = 0.0;
		List<Vector> list = null;
		if (flag)
		{
			list = GetMoveTrackWithPortal(StartLoc.Value, item);
			if (list.Count != 4)
			{
				return (Loc: val3, Rot: item3);
			}
			num3 = Vector.Dist(list[0], list[1]);
			num3 += Vector.Dist(list[2], list[3]);
			num4 = Vector.Dist(list[0], list[1]) / num3;
		}
		if (num2 < 1f)
		{
			if (flag)
			{
				if ((double)num2 < num4)
				{
					val3 = UKismetMathLibrary.D_VLerp(list[0].ToUeVector(false), list[1].ToUeVector(false), (double)num2 / num4);
				}
				else
				{
					val3 = UKismetMathLibrary.D_VLerp(list[2].ToUeVector(false), list[3].ToUeVector(false), ((double)num2 - num4) / (1.0 - num4));
					if (!PassedThroughPortal)
					{
						PassedThroughPortal = true;
						SceneItem.ActorComp.SetActorLocation(val3, "[ManipulableDrawState.PassThroughPortal]", sweep: false);
					}
				}
			}
			else
			{
				val3 = UKismetMathLibrary.D_VLerp(val2, item, (double)num2);
			}
			item3 = UKismetMathLibrary.RLerp(startRot.Value, item2, num2, true);
		}
		return (Loc: val3, Rot: item3);
	}

	private (FVectorDouble Loc, FRotator Rot) GetDrawEndLocationAndRotation()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		(FVectorDouble, FRotator)? tuple = TryGetMechascoutWeaponProp05EndLocationAndRotation();
		if (tuple.HasValue)
		{
			return tuple.Value;
		}
		FVectorDouble val = (SceneItem.UsingAssistantHoldOffset ? SceneItem.ConfigAssistantHoldOffset.Value : SceneItem.ConfigHoldOffset.Value);
		FTransformDouble actorTransform = Global.BaseCharacter.CharacterActorComponent.ActorTransform;
		FVectorDouble item = actorTransform.TransformPositionNoScale(ref val);
		FRotator rot = UKismetMathLibrary.ComposeRotators(SceneItem.ConfigHoldRotator.Value, actorTransform.Rotator());
		return (Loc: item, Rot: ApplyJigsawRotation(rot));
	}

	private (FVectorDouble Loc, FRotator Rot)? TryGetMechascoutWeaponProp05EndLocationAndRotation()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
		{
			TsBaseCharacter actor = characterActorComponent.Actor;
			if (((actor != null) ? ((ACharacter)actor).Mesh : null) != null)
			{
				if (!ManipulateSkillConfig.IsMechascoutRole(((EntityComponent)characterActorComponent).Entity.GetComponent<CreatureDataComponent>()?.GetRoleId() ?? 0))
				{
					return null;
				}
				FTransformDouble val = ((USceneComponent)((ACharacter)characterActorComponent.Actor).Mesh).D_GetSocketTransform(MechascoutManipulateAttachSocket, (ERelativeTransformSpace)0);
				FVectorDouble translation = val.GetTranslation();
				FTransformDouble actorTransform = characterActorComponent.ActorTransform;
				FRotator rot = UKismetMathLibrary.ComposeRotators(SceneItem.ConfigHoldRotator.Value, actorTransform.Rotator());
				return (translation, ApplyJigsawRotation(rot));
			}
		}
		return null;
	}

	private FRotator ApplyJigsawRotation(FRotator rot)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		SceneItemJigsawItemComponent component = ((EntityComponent)SceneItem).Entity.GetComponent<SceneItemJigsawItemComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			return UKismetMathLibrary.ComposeRotators(new FRotator(0f, (float)(-Number.op_Implicit(component.Rotation)), 0f), rot);
		}
		return rot;
	}

	private List<Vector> GetMoveTrackWithPortal(FVectorDouble startLoc, FVectorDouble endLoc)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		List<Vector> list = new List<Vector>();
		bool flag = SceneItem.GetPassThroughPortalType() == CharacterManipulateComponent.EPassThroughPortalType.AToB;
		Vector val = Vector.Create(endLoc.X, endLoc.Y, endLoc.Z);
		Vector val2 = Vector.Create();
		PortalUtils.Instance.GetMappingPosToOtherPortal(val, SceneItem.GetPassThroughPortalId(), flag, val2);
		BP_Portal_C portal = PortalModel.Instance.GetPortal(SceneItem.GetPassThroughPortalId());
		Vector val3 = Vector.Create();
		Vector val4 = Vector.Create();
		if (portal != null)
		{
			FTransformDouble val5 = ((!flag) ? portal.PortalWorldTransform1 : portal.PortalWorldTransform2);
			FVectorDouble location = val5.GetLocation();
			val4.Set(location.X, location.Y, location.Z);
		}
		Vector val6 = Vector.Create();
		FQuat rotation;
		if (portal != null)
		{
			FTransformDouble val7 = ((!flag) ? portal.PortalWorldTransform1 : portal.PortalWorldTransform2);
			rotation = val7.GetRotation();
			FVector forwardVector = rotation.GetForwardVector();
			val6.Set((double)forwardVector.X, (double)forwardVector.Y, (double)forwardVector.Z);
		}
		MathUtils.Instance.LinePlaneIntersectionOriginNormal(val2, Vector.Create(startLoc.X, startLoc.Y, startLoc.Z), val4, val6, val3);
		if (!val3.IsZero())
		{
			list.Add(Vector.Create(startLoc.X, startLoc.Y, startLoc.Z));
			list.Add(Vector.Create(val3.X, val3.Y, val3.Z));
		}
		val.Set(startLoc.X, startLoc.Y, startLoc.Z);
		PortalUtils.Instance.GetMappingPosToOtherPortal(val, SceneItem.GetPassThroughPortalId(), !flag, val2);
		if (portal != null)
		{
			FTransformDouble val8 = (flag ? portal.PortalWorldTransform1 : portal.PortalWorldTransform2);
			FVectorDouble location2 = val8.GetLocation();
			val4.Set(location2.X, location2.Y, location2.Z);
		}
		if (portal != null)
		{
			FTransformDouble val9 = (flag ? portal.PortalWorldTransform1 : portal.PortalWorldTransform2);
			rotation = val9.GetRotation();
			FVector forwardVector2 = rotation.GetForwardVector();
			val6.Set((double)forwardVector2.X, (double)forwardVector2.Y, (double)forwardVector2.Z);
		}
		MathUtils.Instance.LinePlaneIntersectionOriginNormal(val2, Vector.Create(endLoc.X, endLoc.Y, endLoc.Z), val4, val6, val3);
		if (!val3.IsZero())
		{
			list.Add(Vector.Create(val3.X, val3.Y, val3.Z));
			list.Add(Vector.Create(endLoc.X, endLoc.Y, endLoc.Z));
		}
		return list;
	}
}
