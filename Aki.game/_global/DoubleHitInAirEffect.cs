using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class DoubleHitInAirEffect
{
	public float GravityScaleUp;

	public float GravityScaleDown;

	public float GravityScaleTop;

	public readonly Vector LandingBounce = Vector.Create();

	public float VelocityTop;

	public bool Valid;

	public float Duration;

	public void FromUeHitEffect(SHitEffect hitEffect)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		GravityScaleUp = hitEffect.落地反弹上升重力标量;
		GravityScaleDown = hitEffect.落地反弹下落重力标量;
		GravityScaleTop = hitEffect.落地反弹弧顶重力标量;
		Vector landingBounce = LandingBounce;
		FVector 落地反弹 = hitEffect.落地反弹;
		landingBounce.FromUeVector(ref 落地反弹);
		VelocityTop = hitEffect.落地反弹速度阈值;
		Valid = true;
		Duration = hitEffect.落地反弹时长;
	}

	public void Finish()
	{
		Valid = false;
	}
}
