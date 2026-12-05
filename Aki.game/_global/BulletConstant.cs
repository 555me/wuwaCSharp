using System;
using UnrealEngine;

public class BulletConstant : Singleton
{
	public readonly FName ProfileNameWater = new FName("水体");

	public readonly FName ProfileNameOnlyBullet = new FName("Bullet_OnlyBullet");

	public readonly Rotator RotateToRight = Rotator.Create(0f, -90f, 0f);

	public bool OpenCollisionLog;

	public bool OpenMoveLog;

	public bool OpenCreateLog;

	public bool OpenHitActorLog;

	public bool OpenDestroyLog;

	public bool OpenActionStat;

	public readonly bool OpenAllActionStat;

	public const bool OpenPoolCheck = false;

	public const bool OpenClearCheck = false;

	public readonly bool OpenActorRecycleCheck;

	public readonly bool CollisionCompVisibleInEditor = true;

	public readonly float SuperHighSpeed = 12000f;

	public readonly float HighSpeed = 5000f;

	public readonly int FactorBoxSix = 6;

	public readonly int FactorBoxTwelve = 12;

	public readonly FName HitCase = new FName("HitCase");

	public readonly string MoveCylinder = "CollisionCylinder";

	public readonly string RegionKey = "Region";

	private static BulletConstant? _instance;

	public static BulletConstant Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new BulletConstant();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		BulletConstant? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static BulletConstant()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public BulletConstant()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
	}
}
