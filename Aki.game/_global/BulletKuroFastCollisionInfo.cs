using System;
using UnrealEngine;

public class BulletKuroFastCollisionInfo
{
	private UShapeComponent? RegisteredShape;

	public UWorldBulletComponent? WorldBulletComponent;

	private bool WorldBulletComponentEnable;

	public void RegisterCollision(BulletInfo bulletInfo, UKuroFastCollisionAlgorithm algorithm)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		UnregisterCollision();
		if (bulletInfo.CollisionInfo.CollisionComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BulletEntityId", bulletInfo.BulletEntityId);
			buffer[1] = ("BulletRowName", bulletInfo.BulletRowName);
			instance.Error((ELogModule)72, (ELogAuthor)17, "BulletKuroFastCollisionInfo只支持CollisionComponent", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		UPrimitiveComponent? collisionComponent = bulletInfo.CollisionInfo.CollisionComponent;
		UShapeComponent val = (UShapeComponent)(object)((collisionComponent is UShapeComponent) ? collisionComponent : null);
		if (val != null)
		{
			algorithm.Add((UObject)(object)val);
			algorithm.SetAgentChannelAndMask((UObject)(object)val, KuroCollisionChannel.BulletSpecial, (1 << (int)KuroCollisionChannel.Bullet) | (1 << (int)KuroCollisionChannel.BulletSpecial));
			RegisteredShape = val;
			AActor actor = bulletInfo.Actor;
			UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldBulletComponent.StaticClass()));
			UWorldBulletComponent val2 = (UWorldBulletComponent)(object)((componentByClass is UWorldBulletComponent) ? componentByClass : null);
			if (val2 == null)
			{
				UActorComponent val3 = actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldBulletComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
				val2 = (UWorldBulletComponent)(object)((val3 is UWorldBulletComponent) ? val3 : null);
			}
			if (val2 == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("BulletEntityId", bulletInfo.BulletEntityId);
				buffer2[1] = ("BulletRowName", bulletInfo.BulletRowName);
				instance2.Error((ELogModule)72, (ELogAuthor)17, "BulletKuroFastCollisionInfo创建WorldBulletComponent失败", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				WorldBulletComponentEnable = false;
				val2.bEnable = false;
				val2.WorldBulletType = (EWorldBulletType)(byte)bulletInfo.BulletDataMain.Logic.Type;
				WorldBulletComponent = val2;
			}
		}
	}

	public void UnregisterCollision()
	{
		if (RegisteredShape != null)
		{
			UKuroFastCollisionAlgorithm kuroFastCollisionAlgorithm = BulletPatternComponent.GetKuroFastCollisionAlgorithm();
			if (kuroFastCollisionAlgorithm != null)
			{
				kuroFastCollisionAlgorithm.Remove((UObject)(object)RegisteredShape);
			}
			RegisteredShape = null;
			if (WorldBulletComponent != null)
			{
				WorldBulletComponent.bEnable = false;
				WorldBulletComponent = null;
			}
		}
	}

	public void SetWorldBulletComponentEnable(bool value)
	{
		if (WorldBulletComponent != null && WorldBulletComponentEnable != value)
		{
			WorldBulletComponentEnable = value;
			WorldBulletComponent.bEnable = value;
		}
	}

	public void Clear()
	{
		UnregisterCollision();
	}
}
