using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IOnOpenGravityCollisionCondition : IFlatbufferObject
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

	public static IOnOpenGravityCollisionCondition GetRootAsIOnOpenGravityCollisionCondition(ByteBuffer _bb)
	{
		return GetRootAsIOnOpenGravityCollisionCondition(_bb, default);
	}

	public static IOnOpenGravityCollisionCondition GetRootAsIOnOpenGravityCollisionCondition(ByteBuffer _bb, IOnOpenGravityCollisionCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOnOpenGravityCollisionCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOnOpenGravityCollisionCondition> CreateIOnOpenGravityCollisionCondition(FlatBufferBuilder builder, EBulletCreateCondition Type = EBulletCreateCondition.OnHit, long BulletId = 0L)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBulletId(builder, BulletId);
		AddType(builder, Type);
		return EndIOnOpenGravityCollisionCondition(builder);
	}

	public static void StartIOnOpenGravityCollisionCondition(FlatBufferBuilder builder)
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

	public static Offset<IOnOpenGravityCollisionCondition> EndIOnOpenGravityCollisionCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOnOpenGravityCollisionCondition>(builder.EndTable());
	}

	public IOnOpenGravityCollisionConditionT UnPack()
	{
		IOnOpenGravityCollisionConditionT onOpenGravityCollisionConditionT = new IOnOpenGravityCollisionConditionT();
		UnPackTo(onOpenGravityCollisionConditionT);
		return onOpenGravityCollisionConditionT;
	}

	public void UnPackTo(IOnOpenGravityCollisionConditionT _o)
	{
		_o.Type = Type;
		_o.BulletId = BulletId;
	}

	public static Offset<IOnOpenGravityCollisionCondition> Pack(FlatBufferBuilder builder, IOnOpenGravityCollisionConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOnOpenGravityCollisionCondition(builder, _o.Type, _o.BulletId);
	}
}
