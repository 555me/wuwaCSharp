using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBulletCreateCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBulletCreateCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBulletCreateCondition.OnHit;
			}
			return (EBulletCreateCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public long BulletId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBulletCreateCondition GetRootAsIBulletCreateCondition(ByteBuffer _bb)
	{
		return GetRootAsIBulletCreateCondition(_bb, default);
	}

	public static IBulletCreateCondition GetRootAsIBulletCreateCondition(ByteBuffer _bb, IBulletCreateCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBulletCreateCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBulletCreateCondition> CreateIBulletCreateCondition(FlatBufferBuilder builder, EBulletCreateCondition Type = EBulletCreateCondition.OnHit, long BulletId = 0L)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBulletId(builder, BulletId);
		AddType(builder, Type);
		return EndIBulletCreateCondition(builder);
	}

	public static void StartIBulletCreateCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EBulletCreateCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBulletId(FlatBufferBuilder builder, long bulletId)
	{
		builder.AddLong(1, bulletId, 0L);
	}

	public static Offset<IBulletCreateCondition> EndIBulletCreateCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBulletCreateCondition>(builder.EndTable());
	}

	public IBulletCreateConditionT UnPack()
	{
		IBulletCreateConditionT bulletCreateConditionT = new IBulletCreateConditionT();
		UnPackTo(bulletCreateConditionT);
		return bulletCreateConditionT;
	}

	public void UnPackTo(IBulletCreateConditionT _o)
	{
		_o.Type = Type;
		_o.BulletId = BulletId;
	}

	public static Offset<IBulletCreateCondition> Pack(FlatBufferBuilder builder, IBulletCreateConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBulletCreateCondition(builder, _o.Type, _o.BulletId);
	}
}
