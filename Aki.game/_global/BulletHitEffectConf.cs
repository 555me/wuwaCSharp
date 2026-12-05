using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletHitEffectConf
{
	public readonly Vector2D HighLimit;

	public readonly Vector Scale;

	public readonly bool EnableHighLimit;

	public BulletHitEffectConf(SBulletEffectOnHitConf data)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		EnableHighLimit = data.启用约束;
		HighLimit = Vector2D.Create();
		Scale = Vector.Create();
		HighLimit.FromUeVector2D((IVector2D)(object)data.高度约束);
		Vector scale = Scale;
		FVector 大小缩放 = data.大小缩放;
		scale.FromUeVector(ref 大小缩放);
	}
}
