using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBatchBulletCaster : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BulletIndex
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public long BulletType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public int DelayTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FlyTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FlyDistance
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WarningTime
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WarningWidth
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBatchBulletCaster GetRootAsIBatchBulletCaster(ByteBuffer _bb)
	{
		return GetRootAsIBatchBulletCaster(_bb, default);
	}

	public static IBatchBulletCaster GetRootAsIBatchBulletCaster(ByteBuffer _bb, IBatchBulletCaster obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBatchBulletCaster __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBatchBulletCaster> CreateIBatchBulletCaster(FlatBufferBuilder builder, int BulletIndex = 0, long BulletType = 0L, int DelayTime = 0, int FlyTime = 0, int FlyDistance = 0, int WarningTime = 0, int WarningWidth = 0, byte NullMask = 0)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddBulletType(builder, BulletType);
		AddWarningWidth(builder, WarningWidth);
		AddWarningTime(builder, WarningTime);
		AddFlyDistance(builder, FlyDistance);
		AddFlyTime(builder, FlyTime);
		AddDelayTime(builder, DelayTime);
		AddBulletIndex(builder, BulletIndex);
		AddNullMask(builder, NullMask);
		return EndIBatchBulletCaster(builder);
	}

	public static void StartIBatchBulletCaster(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddBulletIndex(FlatBufferBuilder builder, int bulletIndex)
	{
		builder.AddInt(0, bulletIndex, 0);
	}

	public static void AddBulletType(FlatBufferBuilder builder, long bulletType)
	{
		builder.AddLong(1, bulletType, 0L);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, int delayTime)
	{
		builder.AddInt(2, delayTime, 0);
	}

	public static void AddFlyTime(FlatBufferBuilder builder, int flyTime)
	{
		builder.AddInt(3, flyTime, 0);
	}

	public static void AddFlyDistance(FlatBufferBuilder builder, int flyDistance)
	{
		builder.AddInt(4, flyDistance, 0);
	}

	public static void AddWarningTime(FlatBufferBuilder builder, int warningTime)
	{
		builder.AddInt(5, warningTime, 0);
	}

	public static void AddWarningWidth(FlatBufferBuilder builder, int warningWidth)
	{
		builder.AddInt(6, warningWidth, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IBatchBulletCaster> EndIBatchBulletCaster(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBatchBulletCaster>(builder.EndTable());
	}

	public IBatchBulletCasterT UnPack()
	{
		IBatchBulletCasterT batchBulletCasterT = new IBatchBulletCasterT();
		UnPackTo(batchBulletCasterT);
		return batchBulletCasterT;
	}

	public void UnPackTo(IBatchBulletCasterT _o)
	{
		_o.BulletIndex = BulletIndex;
		_o.BulletType = BulletType;
		_o.DelayTime = DelayTime;
		_o.FlyTime = FlyTime;
		_o.FlyDistance = FlyDistance;
		_o.WarningTime = WarningTime;
		_o.WarningWidth = WarningWidth;
		_o.NullMask = NullMask;
	}

	public static Offset<IBatchBulletCaster> Pack(FlatBufferBuilder builder, IBatchBulletCasterT _o)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBatchBulletCaster(builder, _o.BulletIndex, _o.BulletType, _o.DelayTime, _o.FlyTime, _o.FlyDistance, _o.WarningTime, _o.WarningWidth, _o.NullMask);
	}
}
