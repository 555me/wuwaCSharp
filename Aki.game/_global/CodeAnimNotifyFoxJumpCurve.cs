using System;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class CodeAnimNotifyFoxJumpCurve : CodeAnimNotifyBase
{
	public const string EventName = "Fox.JumpCurve";

	private const float FIX_LOCATION_TOLERANCE = 2f;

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

	private bool Landed;

	private UCurveFloat? JumpCurve;

	private CharacterMoveComponent? MoveComp;

	private CharacterActorComponent? ActorComp;

	private readonly IAnimalJumpSkill SpecialSkill;

	public CodeAnimNotifyFoxJumpCurve(IAnimalJumpSkill specialSkill)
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
		if (MoveComp == null)
		{
			return;
		}
		UObject val = default;
		if (payload.ObjectValues.TryGetValue("JumpCurve", ref val))
		{
			UCurveFloat val2 = (UCurveFloat)(object)((val is UCurveFloat) ? val : null);
			if (val2 != null)
			{
				ActorComp = component;
				JumpCurve = val2;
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
				SpecialSkill.PrepareJumpMovement();
				return;
			}
		}
		Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[FoxJump.Curve] payload 缺少 JumpCurve，跳过移动", default(ReadOnlySpan<(string, object)>));
	}

	public override void OnNotifyTick(float delta, FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		if (MoveComp != null && ActorComp != null && JumpCurve != null && !Landed)
		{
			Elapsed += delta;
			float num = Math.Min(Elapsed / TotalDuration, 1f);
			float num2 = StartX + DirX * HorizontalDist * num;
			float num3 = StartY + DirY * HorizontalDist * num;
			float floatValue = JumpCurve.GetFloatValue(num);
			float num4 = StartZ + VerticalDist * floatValue;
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
		JumpCurve = null;
	}
}
