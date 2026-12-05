using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResetPosByPosEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EResetPosType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EResetPosType.PosEntity;
			}
			return (EResetPosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Entity
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IResetPosByPosEntity GetRootAsIResetPosByPosEntity(ByteBuffer _bb)
	{
		return GetRootAsIResetPosByPosEntity(_bb, default);
	}

	public static IResetPosByPosEntity GetRootAsIResetPosByPosEntity(ByteBuffer _bb, IResetPosByPosEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetPosByPosEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IResetPosByPosEntity> CreateIResetPosByPosEntity(FlatBufferBuilder builder, EResetPosType Type = EResetPosType.PosEntity, int Entity = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntity(builder, Entity);
		AddType(builder, Type);
		return EndIResetPosByPosEntity(builder);
	}

	public static void StartIResetPosByPosEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EResetPosType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntity(FlatBufferBuilder builder, int entity)
	{
		builder.AddInt(1, entity, 0);
	}

	public static Offset<IResetPosByPosEntity> EndIResetPosByPosEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResetPosByPosEntity>(builder.EndTable());
	}

	public IResetPosByPosEntityT UnPack()
	{
		IResetPosByPosEntityT resetPosByPosEntityT = new IResetPosByPosEntityT();
		UnPackTo(resetPosByPosEntityT);
		return resetPosByPosEntityT;
	}

	public void UnPackTo(IResetPosByPosEntityT _o)
	{
		_o.Type = Type;
		_o.Entity = Entity;
	}

	public static Offset<IResetPosByPosEntity> Pack(FlatBufferBuilder builder, IResetPosByPosEntityT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIResetPosByPosEntity(builder, _o.Type, _o.Entity);
	}
}
