using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IOnMatchingCondition : IFlatbufferObject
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

	public static IOnMatchingCondition GetRootAsIOnMatchingCondition(ByteBuffer _bb)
	{
		return GetRootAsIOnMatchingCondition(_bb, default);
	}

	public static IOnMatchingCondition GetRootAsIOnMatchingCondition(ByteBuffer _bb, IOnMatchingCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOnMatchingCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOnMatchingCondition> CreateIOnMatchingCondition(FlatBufferBuilder builder, EBulletCreateCondition Type = EBulletCreateCondition.OnHit, long BulletId = 0L)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBulletId(builder, BulletId);
		AddType(builder, Type);
		return EndIOnMatchingCondition(builder);
	}

	public static void StartIOnMatchingCondition(FlatBufferBuilder builder)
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

	public static Offset<IOnMatchingCondition> EndIOnMatchingCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOnMatchingCondition>(builder.EndTable());
	}

	public IOnMatchingConditionT UnPack()
	{
		IOnMatchingConditionT onMatchingConditionT = new IOnMatchingConditionT();
		UnPackTo(onMatchingConditionT);
		return onMatchingConditionT;
	}

	public void UnPackTo(IOnMatchingConditionT _o)
	{
		_o.Type = Type;
		_o.BulletId = BulletId;
	}

	public static Offset<IOnMatchingCondition> Pack(FlatBufferBuilder builder, IOnMatchingConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOnMatchingCondition(builder, _o.Type, _o.BulletId);
	}
}
