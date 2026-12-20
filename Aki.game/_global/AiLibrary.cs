using System;
using Aki.Config;
using UnrealEngine;

public class AiLibrary
{
	private const int DETECT_HEIGHT = 2;

	private static readonly FLinearColor TRACE_COLOR_FLOOR = new FLinearColor(0f, 1f, 1f, 0f);

	private static readonly FLinearColor TRACE_COLOR_HEIGHT = new FLinearColor(1f, 0f, 1f, 0f);

	private static readonly FLinearColor TRACE_COLOR_STAND = new FLinearColor(1f, 0.5f, 0f, 0f);

	private static readonly FLinearColor TRACE_COLOR_HIT = new FLinearColor(1f, 0.33f, 0.5f, 1f);

	public static bool IsSkillAvailable(AiController aiController, int skillInfoId, CharacterSkillComponent skillComp, BaseTagComponent tagComp, int ignoreSkillType, double targetAngle, double height, double distance, double angle, bool checkDistanceAndAngle, bool debugLog = false, bool checkHeight = true)
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		if (!aiController.AiSkill.SkillInfos.TryGetValue(skillInfoId, out var value))
		{
			return false;
		}
		if (!aiController.AiSkill.SkillPreconditionMap.TryGetValue(value.SkillPreconditionId, out var value2))
		{
			return false;
		}
		if (!value2.NeedTarget)
		{
			return false;
		}
		bool flag = !debugLog && false;
		if (flag)
		{
			Log.Instance.Info((ELogModule)97, (ELogAuthor)6, "Detect Skill", new ReadOnlySpan<(string, object)>(("SkillInfoId", (object)skillInfoId)));
		}
		if (ignoreSkillType >= 0 && value.SkillType != ignoreSkillType)
		{
			if (flag)
			{
				Log.Instance.Info((ELogModule)97, (ELogAuthor)6, "FailType", new ReadOnlySpan<(string, object)>(("Type", (object)ignoreSkillType)));
			}
			return false;
		}
		int skillId = (int.TryParse(value.SkillId, out var result) ? result : 0);
		if (!aiController.AiSkill.CanActivate(skillInfoId) || !skillComp.IsCanUseSkill(skillId) || !aiController.AiSkill.CanActivate(skillInfoId))
		{
			if (flag)
			{
				Log.Instance.Info((ELogModule)97, (ELogAuthor)6, "FailCD", default(ReadOnlySpan<(string, object)>));
			}
			return false;
		}
		aiController.AiSkill.PreconditionTagMap.TryGetValue(value.SkillPreconditionId, out var _);
		if (value2.NeedTag.Length > 0 && (!((EntityComponent)tagComp).Valid || (aiController.AiSkill.PreconditionTagMap.TryGetValue(value.SkillPreconditionId, out var value4) && !tagComp.HasTag(GameplayTagExtensions.TagId(value4)))))
		{
			if (flag)
			{
				Log.Instance.Info((ELogModule)97, (ELogAuthor)6, "FailTag", default(ReadOnlySpan<(string, object)>));
			}
			return false;
		}
		if (!value2.TargetAngleRange.HasValue || !value2.HeightRange.HasValue || !value2.DistanceRange.HasValue || !value2.AngleRange.HasValue || !MathUtils.Instance.InRangeAngle(targetAngle, value2.TargetAngleRange.Value) || (checkHeight && !MathUtils.Instance.InRange(height, value2.HeightRange.Value)) || (checkDistanceAndAngle && (!MathUtils.Instance.InRange(distance, value2.DistanceRange.Value) || !MathUtils.Instance.InRangeAngle(angle, value2.AngleRange.Value))))
		{
			if (flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("TargetAngle", targetAngle);
				buffer[1] = ("Distance", distance);
				buffer[2] = ("Angle", angle);
				buffer[3] = ("Height", height);
				instance.Info((ELogModule)97, (ELogAuthor)6, "FailLocation", (ReadOnlySpan<(string, object)>)buffer);
			}
			return false;
		}
		return true;
	}

	public static bool SelectSkillWithTarget(AiController aiController, CharacterSkillComponent skillComponent, CharacterActorComponent targetActorComp, int skillType, bool debug = false)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		BaseTagComponent component = ((EntityComponent)charActorComp).Entity.GetComponent<BaseTagComponent>();
		Vector val = Vector.Create();
		MathUtils.Instance.InverseTransformPositionNoScale(targetActorComp.FloorLocation, targetActorComp.ActorRotationProxy, charActorComp.FloorLocation, val);
		double angleByVector2D = Vector.GetAngleByVector2D(val);
		MathUtils.Instance.InverseTransformPositionNoScale(charActorComp.FloorLocation, charActorComp.ActorRotationProxy, targetActorComp.FloorLocation, val);
		double z = val.Z;
		double distance = Math.Max(val.Size2D() - (double)charActorComp.ScaledRadius - (double)targetActorComp.ScaledRadius, 1E-08);
		double angleByVector2D2 = Vector.GetAngleByVector2D(val);
		int num = 0;
		int value = 0;
		int num2 = 0;
		if (debug)
		{
			Log.Instance.Info((ELogModule)97, (ELogAuthor)6, "SelectSkillWithTarget", new ReadOnlySpan<(string, object)>(("Owner", (object)((UnrealUObject)aiController.CharActorComp.Actor).GetName())));
		}
		foreach (int item in aiController.AiSkill.ActiveSkillGroup)
		{
			AiBaseSkill value2 = aiController.AiSkill.BaseSkill.Value;
			Span<int> arrayIntBytes = value2.RandomSkills()[item].GetArrayIntBytes();
			for (int i = 0; i < arrayIntBytes.Length; i++)
			{
				int num3 = arrayIntBytes[i];
				if (!aiController.AiSkill.SkillInfos.TryGetValue(num3, out var value3))
				{
					Log.Instance.Error((ELogModule)27, (ELogAuthor)6, "没有配置技能库", new ReadOnlySpan<(string, object)>(("Id", (object)num3)));
				}
				else if (value3.SkillWeight > 0 && IsSkillAvailable(aiController, num3, skillComponent, component, skillType, angleByVector2D, z, distance, angleByVector2D2, checkDistanceAndAngle: true, debug))
				{
					int skillWeight = value3.SkillWeight;
					num += skillWeight;
					if (MathUtils.Instance.GetRandomRange(0.0, (double)num) < (double)skillWeight)
					{
						value = num3;
						num2 = (int.TryParse(value3.SkillId, out var result) ? result : 0);
					}
				}
			}
		}
		if (debug)
		{
			Log.Instance.Info((ELogModule)97, (ELogAuthor)6, "SelectSkillWithTarget Success", new ReadOnlySpan<(string, object)>(("SkillId", (object)num2)));
		}
		if (num2 != 0)
		{
			BlackboardController.Instance.SetStringValueByEntity(((ObjectBase)((EntityComponent)charActorComp).Entity).Id, "SkillId", num2.ToString());
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)((EntityComponent)charActorComp).Entity).Id, "SkillInfoId", value);
			return true;
		}
		return false;
	}

	public static bool SelectSkillWithoutTarget(AiController aiController, CharacterSkillComponent skillComponent, int skillType)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		BaseTagComponent component = ((EntityComponent)charActorComp).Entity.GetComponent<BaseTagComponent>();
		int num = 0;
		int value = 0;
		int num2 = 0;
		foreach (int item in aiController.AiSkill.ActiveSkillGroup)
		{
			AiBaseSkill value2 = aiController.AiSkill.BaseSkill.Value;
			int[] array = value2.RandomSkills()[item].ArrayInt();
			foreach (int num3 in array)
			{
				AiSkillPrecondition value4;
				if (!aiController.AiSkill.SkillInfos.TryGetValue(num3, out var value3))
				{
					Log.Instance.Error((ELogModule)27, (ELogAuthor)6, "没有配置技能库", new ReadOnlySpan<(string, object)>(("Id", (object)num3)));
				}
				else if (!aiController.AiSkill.SkillPreconditionMap.TryGetValue(value3.SkillPreconditionId, out value4))
				{
					Log.Instance.Error((ELogModule)27, (ELogAuthor)6, "没有配置技能前置条件", new ReadOnlySpan<(string, object)>(("Id", (object)value3.SkillPreconditionId)));
				}
				else
				{
					if (value4.NeedTarget || (skillType >= 0 && value3.SkillType != skillType))
					{
						continue;
					}
					int num4 = (int.TryParse(value3.SkillId, out var result) ? result : 0);
					if (skillComponent.IsCanUseSkill(num4) && aiController.AiSkill.CanActivate(num3) && (value4.NeedTag.Length <= 0 || !aiController.AiSkill.PreconditionTagMap.TryGetValue(value3.SkillPreconditionId, out var value5) || GameplayTagExtensions.TagId(value5) == 0 || (((EntityComponent)component).Valid && component.HasTag(GameplayTagExtensions.TagId(value5)))))
					{
						int skillWeight = value3.SkillWeight;
						num += skillWeight;
						if (MathUtils.Instance.GetRandomRange(0.0, (double)num) < (double)skillWeight)
						{
							value = num3;
							num2 = num4;
						}
					}
				}
			}
		}
		if (num2 != 0)
		{
			BlackboardController.Instance.SetStringValueByEntity(((ObjectBase)((EntityComponent)charActorComp).Entity).Id, "SkillId", num2.ToString());
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)((EntityComponent)charActorComp).Entity).Id, "SkillInfoId", value);
			return true;
		}
		return false;
	}

	public static bool IsFlightPathClear(CharacterActorComponent character, in FVectorDouble target)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		UTraceSphereElement traceTypeElement = TraceElementModel.Instance.GetTraceTypeElement<UTraceSphereElement>(KuroTraceTypeQuery.IkGround, (UObject)(object)character.Actor, true, true);
		SetupStandPointTraceElement(traceTypeElement, character, character.ScaledRadius, TraceElementModel.Instance.ShowDebugTrace);
		FVectorDouble actorLocation = character.ActorLocation;
		((UTraceBaseElement)traceTypeElement).SetStartLocation(actorLocation.X, actorLocation.Y, actorLocation.Z);
		((UTraceBaseElement)traceTypeElement).SetEndLocation(target.X, target.Y, target.Z);
		TraceElementCommon.Instance.SphereTrace(traceTypeElement, "AiFlightPath");
		if (!((UTraceBaseElement)traceTypeElement).HitResult.bBlockingHit)
		{
			return !((UTraceBaseElement)traceTypeElement).HitResult.bStartPenetrating;
		}
		return false;
	}

	public static void SetupStandPointTraceElement(UTraceSphereElement element, CharacterActorComponent character, float radius, bool debugDraw)
	{
		((UTraceBaseElement)element).WorldContextObject = (UObject)(object)character.Actor;
		element.Radius = radius;
		((UTraceBaseElement)element).bIsSingle = true;
		((UTraceBaseElement)element).bIgnoreSelf = true;
		((UTraceBaseElement)element).ActorsToIgnore.Empty(true);
		foreach (AActor item in WorldModel.Instance.ActorsToIgnoreSet)
		{
			((UTraceBaseElement)element).ActorsToIgnore.Add(item);
		}
		((UTraceBaseElement)element).SetDrawDebugTrace((EDrawDebugTrace)(debugDraw ? 2 : 0));
	}

	public static bool TryValidateStandPoint(CharacterActorComponent character, UTraceSphereElement element, Vector candidate, Vector outCenter, float floorDetectRange, float obstacleHeight, bool debugDraw, string profileKey, Vector tmpStart, Vector tmpEnd)
	{
		return TryValidateStandPointInternal(character, element, candidate, outCenter, floorDetectRange, obstacleHeight, debugDraw, profileKey, tmpStart, tmpEnd, null, null, 0f);
	}

	public static bool TryValidateStandPointWithHeightDiff(CharacterActorComponent character, UTraceSphereElement element, Vector candidate, Vector outCenter, double referenceFloorZ, float maxHeightDiff, float floorDetectRange, float obstacleHeight, bool debugDraw, string profileKey, Vector tmpStart, Vector tmpEnd)
	{
		return TryValidateStandPointInternal(character, element, candidate, outCenter, floorDetectRange, obstacleHeight, debugDraw, profileKey, tmpStart, tmpEnd, null, referenceFloorZ, maxHeightDiff);
	}

	public static bool TryValidateWalkableStandPoint(CharacterActorComponent character, UTraceSphereElement element, Vector candidate, Vector outCenter, float floorDetectRange, float obstacleHeight, bool debugDraw, string profileKey, Vector tmpStart, Vector tmpEnd)
	{
		UCharacterMovementComponent characterMovement = ((ACharacter)character.Actor).CharacterMovement;
		float value = ((characterMovement != null) ? characterMovement.K2_GetWalkableFloorZ() : 0.7f);
		return TryValidateStandPointInternal(character, element, candidate, outCenter, floorDetectRange, obstacleHeight, debugDraw, profileKey, tmpStart, tmpEnd, value, null, 0f);
	}

	private static bool TryValidateStandPointInternal(CharacterActorComponent character, UTraceSphereElement element, Vector candidate, Vector outCenter, float floorDetectRange, float obstacleHeight, bool debugDraw, string profileKey, Vector tmpStart, Vector tmpEnd, float? walkableFloorZ, double? referenceFloorZ, float maxHeightDiff)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		tmpStart.DeepCopy(candidate);
		GravityUtils.Instance.AddZnInGravityForActor(character, tmpStart, floorDetectRange + element.Radius - 2f);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)element, (IVector)(object)tmpStart);
		tmpEnd.DeepCopy(candidate);
		GravityUtils.Instance.AddZnInGravityForActor(character, tmpEnd, 0f - floorDetectRange + element.Radius - 2f);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)element, (IVector)(object)tmpEnd);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)element, TRACE_COLOR_FLOOR);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)element, TRACE_COLOR_HIT);
		bool flag = TraceElementCommon.Instance.SphereTrace(element, profileKey);
		UKuroHitResult hitResult = ((UTraceBaseElement)element).HitResult;
		bool? flag2 = ((hitResult != null) ? new bool?(hitResult.bStartPenetrating) : ((bool?)null));
		if (!flag || flag2 == true)
		{
			return false;
		}
		if (walkableFloorZ.HasValue && ((UTraceBaseElement)element).HitResult.ImpactNormalZ_Array.Get(0) < walkableFloorZ.Value)
		{
			return false;
		}
		TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)element).HitResult, 0, (IVector)(object)tmpEnd);
		double x = tmpEnd.X;
		double y = tmpEnd.Y;
		double z = tmpEnd.Z;
		if (referenceFloorZ.HasValue)
		{
			double num = Math.Abs(z - referenceFloorZ.Value);
			if (debugDraw)
			{
				tmpStart.DeepCopy(tmpEnd);
				GravityUtils.Instance.SetZnInGravityForActor(character, tmpEnd, referenceFloorZ.Value);
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, tmpStart.ToUeVector(false), tmpEnd.ToUeVector(false), TRACE_COLOR_HEIGHT, 12f, 3f);
			}
			if (num > (double)maxHeightDiff)
			{
				return false;
			}
		}
		tmpStart.Set(x, y, z);
		GravityUtils.Instance.AddZnInGravityForActor(character, tmpStart, obstacleHeight + 2f);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)element, (IVector)(object)tmpStart);
		tmpEnd.Set(x, y, z);
		GravityUtils.Instance.AddZnInGravityForActor(character, tmpEnd, 2.0);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)element, (IVector)(object)tmpEnd);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)element, TRACE_COLOR_STAND);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)element, TRACE_COLOR_HIT);
		if (TraceElementCommon.Instance.SphereTrace(element, profileKey))
		{
			return false;
		}
		outCenter.Set(candidate.X, candidate.Y, z);
		GravityUtils.Instance.AddZnInGravityForActor(character, outCenter, 0f - element.Radius + character.ScaledHalfHeight);
		return true;
	}

	static AiLibrary()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
	}
}
