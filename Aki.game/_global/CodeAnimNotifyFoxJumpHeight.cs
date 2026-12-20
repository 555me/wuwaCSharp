using System;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class CodeAnimNotifyFoxJumpHeight : CodeAnimNotifyBase
{
	public const string EventName = "Fox.JumpHeight";

	private const float FIX_LOCATION_TOLERANCE = 2f;

	private const float DEFAULT_ARC_HEIGHT = 50f;

	private const float MS_PER_SECOND = 1000f;

	private const float DEBUG_SPHERE_RADIUS = 5f;

	private readonly Vector TmpOffset = Vector.Create();

	private float StartX;

	private float StartY;

	private float StartZ;

	private float DirX;

	private float DirY;

	private float TargetX;

	private float TargetY;

	private float TargetZ;

	private float HorizontalDist;

	private float VerticalDist;

	private float TotalDuration;

	private float Elapsed;

	private int JumpMode;

	private float ArcAdd;

	private bool Landed;

	private CharacterMoveComponent? MoveComp;

	private CharacterActorComponent? ActorComp;

	private readonly IAnimalJumpSkill SpecialSkill;

	public CodeAnimNotifyFoxJumpHeight(IAnimalJumpSkill specialSkill)
	{
		SpecialSkill = specialSkill;
	}

	private void DoLand()
	{
		Landed = true;
		SpecialSkill.DoJumpLand();
	}

	public override void OnNotifyBegin(float totalDuration, FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
		if (!SpecialSkill.HasJumpTarget || SpecialSkill.JumpTarget.IsNearlyZero(9.999999747378752E-05))
		{
			return;
		}
		Entity ownerEntity = SpecialSkill.GetOwnerEntity();
		CharacterActorComponent component = ownerEntity.GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return;
		}
		MoveComp = ownerEntity.GetComponent<CharacterMoveComponent>();
		if (MoveComp != null)
		{
			ActorComp = component;
			Vector actorLocationProxy = component.ActorLocationProxy;
			Vector jumpTarget = SpecialSkill.JumpTarget;
			float num = SpecialSkill.TraceJumpGroundZ(jumpTarget);
			StartX = (float)actorLocationProxy.X;
			StartY = (float)actorLocationProxy.Y;
			StartZ = (float)actorLocationProxy.Z;
			float num2 = (float)(jumpTarget.X - actorLocationProxy.X);
			float num3 = (float)(jumpTarget.Y - actorLocationProxy.Y);
			float num4 = (float)Math.Sqrt(num2 * num2 + num3 * num3);
			if (num4 > 0f)
			{
				DirX = num2 / num4;
				DirY = num3 / num4;
			}
			else
			{
				DirX = 0f;
				DirY = 0f;
			}
			float num5 = num - (float)actorLocationProxy.Z + component.ScaledHalfHeight + 2f;
			TargetX = (float)jumpTarget.X;
			TargetY = (float)jumpTarget.Y;
			TargetZ = StartZ + num5;
			HorizontalDist = num4;
			VerticalDist = num5;
			TotalDuration = totalDuration;
			Elapsed = 0f;
			Landed = false;
			float num7 = default;
			float num6 = (payload.FloatValues.TryGetValue("Height", ref num7) ? num7 : 50f);
			bool flag2 = default;
			bool flag = payload.BoolValues.TryGetValue("CompareHigher", ref flag2) & flag2;
			if (flag || Math.Abs(num5) <= num6)
			{
				JumpMode = 0;
				float num8 = (flag ? (Math.Max(0f, num5) + num6) : (Math.Min(0f, num5) + num6));
				ArcAdd = 2f * num8 - num5 + 2f * (float)Math.Sqrt(num8 * (num8 - num5));
			}
			else if (num5 > 0f)
			{
				JumpMode = 1;
			}
			else
			{
				JumpMode = 2;
			}
			SpecialSkill.PrepareJumpMovement();
		}
	}

	public override void OnNotifyTick(float delta, FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		if (MoveComp != null && ActorComp != null && !Landed)
		{
			Elapsed += delta;
			float num = Math.Min(Elapsed / TotalDuration, 1f);
			float num2 = StartX + DirX * HorizontalDist * num;
			float num3 = StartY + DirY * HorizontalDist * num;
			float num4;
			if (JumpMode == 1)
			{
				num4 = StartZ + VerticalDist * (2f * num - num * num);
			}
			else
			{
				num4 = ((JumpMode != 2) ? (StartZ + VerticalDist * num + ArcAdd * num * (1f - num)) : (StartZ + VerticalDist * num * num));
			}
			Vector actorLocationProxy = ActorComp.ActorLocationProxy;
			TmpOffset.Set((double)num2 - actorLocationProxy.X, (double)num3 - actorLocationProxy.Y, (double)num4 - actorLocationProxy.Z);
			MoveComp.MoveCharacter(TmpOffset, delta);
			bool flag = default;
			if (num >= 1f)
			{
				DoLand();
			}
			else if (payload.BoolValues.TryGetValue("Debug", ref flag) & flag)
			{
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, ActorComp.ActorLocation, 5f, 5, (Nullable)ColorUtils.LinearCyan, 10f, 0f);
			}
		}
	}

	public override void OnNotifyEnd(FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
		if (MoveComp != null && ActorComp != null && !Landed)
		{
			Vector actorLocationProxy = ActorComp.ActorLocationProxy;
			TmpOffset.Set((double)TargetX - actorLocationProxy.X, (double)TargetY - actorLocationProxy.Y, (double)TargetZ - actorLocationProxy.Z);
			MoveComp.MoveCharacter(TmpOffset, 0f);
			DoLand();
		}
		MoveComp = null;
		ActorComp = null;
	}
}
