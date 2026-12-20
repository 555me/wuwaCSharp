using System;

public class BulletPool : IStaticVariableResetter
{
	private const string KEY_BULLET_ENTITY = "bulletEntity";

	private const int PRE_ADD_COUNT = 10;

	private const int CAPACITY = 256;

	private static Lru<string, BulletEntity>? _bulletEntityPool;

	private static Pool<BulletHitActorData>? _bulletHitActorDataPool;

	private static Pool<BulletConditionResult>? _bulletConditionResultPool;

	private static SimplePool<Vector>? _vectorPool;

	private static int VectorCount;

	private static SimplePool<Rotator>? _rotatorPool;

	private static int RotatorCount;

	private static SimplePool<BulletHitTempResult>? _bulletHitTempResultPool;

	private static int BulletHitTempResultCount;

	public static Lru<string, BulletEntity> BulletEntityPool => _bulletEntityPool;

	public static Pool<BulletHitActorData> BulletHitActorDataPool => _bulletHitActorDataPool;

	public static Pool<BulletConditionResult> BulletConditionResultPool => _bulletConditionResultPool;

	public static SimplePool<Vector> VectorPool => _vectorPool;

	public static SimplePool<Rotator> RotatorPool => _rotatorPool;

	public static SimplePool<BulletHitTempResult> BulletHitTempResultPool => _bulletHitTempResultPool;

	static BulletPool()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void Init()
	{
		for (int i = 0; i < 10; i++)
		{
			BulletEntity bulletEntity = BulletEntityPool.Create("bulletEntity");
			EntitySystem.Instance.Init((Entity)(object)bulletEntity);
			EntitySystem.Instance.DeSpawn((Entity)(object)bulletEntity);
			BulletEntityPool.Put(bulletEntity);
		}
		for (int j = 0; j < 10; j++)
		{
			BulletHitActorData bulletHitActorData = BulletHitActorDataPool.Create();
			BulletHitActorDataPool.Put(bulletHitActorData);
		}
		for (int k = 0; k < 10; k++)
		{
			BulletConditionResult bulletConditionResult = BulletConditionResultPool.Create();
			BulletConditionResultPool.Put(bulletConditionResult);
		}
		for (int l = 0; l < 10; l++)
		{
			VectorPool.PreloadAdd(Vector.Create());
		}
		for (int m = 0; m < 10; m++)
		{
			RotatorPool.PreloadAdd(Rotator.Create());
		}
		for (int n = 0; n < 10; n++)
		{
			BulletHitTempResultPool.PreloadAdd(new BulletHitTempResult());
		}
	}

	public static void Clear()
	{
		BulletEntityPool.Clear();
		BulletHitActorDataPool.Clear();
		BulletConditionResultPool.Clear();
		VectorPool.Clear();
		RotatorPool.Clear();
	}

	public static BulletEntity CreateBulletEntity()
	{
		BulletEntity bulletEntity = BulletEntityPool.Get("bulletEntity");
		if (bulletEntity != null)
		{
			EntitySystem.Instance.Respawn((Entity)(object)bulletEntity, false, 0, (IEntityArgs)null);
		}
		else
		{
			bulletEntity = BulletEntityPool.Create("bulletEntity");
			EntitySystem.Instance.Init((Entity)(object)bulletEntity);
		}
		return bulletEntity;
	}

	public static void RecycleBulletEntity(BulletEntity obj)
	{
		EntitySystem.Instance.DeSpawn((Entity)(object)obj);
		BulletEntityPool.Put(obj);
	}

	public static BulletHitActorData CreateBulletHitActorData()
	{
		BulletHitActorData bulletHitActorData = BulletHitActorDataPool.Get();
		if (bulletHitActorData == null)
		{
			bulletHitActorData = BulletHitActorDataPool.Create();
		}
		return bulletHitActorData;
	}

	public static void RecycleBulletHitActorData(BulletHitActorData obj)
	{
		obj.Clear();
		BulletHitActorDataPool.Put(obj);
	}

	public static BulletConditionResult CreateBulletConditionResult()
	{
		BulletConditionResult bulletConditionResult = BulletConditionResultPool.Get();
		if (bulletConditionResult == null)
		{
			bulletConditionResult = BulletConditionResultPool.Create();
		}
		return bulletConditionResult;
	}

	public static void RecycleBulletConditionResult(BulletConditionResult obj)
	{
		obj.Clear();
		BulletConditionResultPool.Put(obj);
	}

	public static Vector CreateVector(bool needReset = false)
	{
		Vector val = VectorPool.Get();
		if (val == null)
		{
			val = Vector.Create();
		}
		else if (needReset)
		{
			val.Reset();
		}
		VectorCount++;
		return val;
	}

	public static void RecycleVector(Vector obj)
	{
		VectorCount--;
		VectorPool.Release(obj);
	}

	public static Rotator CreateRotator(bool needReset = false)
	{
		Rotator val = RotatorPool.Get();
		if (val == null)
		{
			val = Rotator.Create();
		}
		else if (needReset)
		{
			val.Reset();
		}
		RotatorCount++;
		return val;
	}

	public static void RecycleRotator(Rotator obj)
	{
		RotatorCount--;
		RotatorPool.Release(obj);
	}

	public static BulletHitTempResult CreateBulletHitTempResult()
	{
		BulletHitTempResult bulletHitTempResult = BulletHitTempResultPool.Get();
		if (bulletHitTempResult == null)
		{
			bulletHitTempResult = new BulletHitTempResult();
		}
		BulletHitTempResultCount++;
		return bulletHitTempResult;
	}

	public static void RecycleBulletHitTempResult(BulletHitTempResult obj)
	{
		BulletHitTempResultCount--;
		BulletHitTempResultPool.Release(obj);
	}

	public static void CheckAtFrameEnd()
	{
		if (VectorCount != 0)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "当前帧子弹申请的Vector没有回收", new ReadOnlySpan<(string, object)>(("VectorCount", (object)VectorCount)));
			VectorCount = 0;
		}
		if (RotatorCount != 0)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "当前帧子弹申请的Rotator没有回收", new ReadOnlySpan<(string, object)>(("RotatorCount", (object)RotatorCount)));
			RotatorCount = 0;
		}
		if (BulletHitTempResultCount != 0)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "当前帧子弹申请的BulletHitTempResultCount没有回收", new ReadOnlySpan<(string, object)>(("BulletHitTempResultCount", (object)BulletHitTempResultCount)));
			BulletHitTempResultCount = 0;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_bulletEntityPool = new Lru<string, BulletEntity>(10, (Func<string, BulletEntity>)((string key) => EntitySystem.Instance.Create<BulletEntity>(0, (IEntityArgs)null)), (Action<BulletEntity>)null);
		_bulletHitActorDataPool = new Pool<BulletHitActorData>(256, (Func<BulletHitActorData>)(() => new BulletHitActorData()), (Action<BulletHitActorData>)null);
		_bulletConditionResultPool = new Pool<BulletConditionResult>(256, (Func<BulletConditionResult>)(() => new BulletConditionResult()), (Action<BulletConditionResult>)null);
		_vectorPool = new SimplePool<Vector>();
		VectorCount = 0;
		_rotatorPool = new SimplePool<Rotator>();
		RotatorCount = 0;
		_bulletHitTempResultPool = new SimplePool<BulletHitTempResult>();
		BulletHitTempResultCount = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		_bulletEntityPool = null;
		_bulletHitActorDataPool = null;
		_bulletConditionResultPool = null;
		_vectorPool = null;
		VectorCount = 0;
		_rotatorPool = null;
		RotatorCount = 0;
		_bulletHitTempResultPool = null;
		BulletHitTempResultCount = 0;
	}
}
