using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMonsterPointEntityConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public int Point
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

	public static IMonsterPointEntityConfig GetRootAsIMonsterPointEntityConfig(ByteBuffer _bb)
	{
		return GetRootAsIMonsterPointEntityConfig(_bb, default);
	}

	public static IMonsterPointEntityConfig GetRootAsIMonsterPointEntityConfig(ByteBuffer _bb, IMonsterPointEntityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterPointEntityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterPointEntityConfig> CreateIMonsterPointEntityConfig(FlatBufferBuilder builder, int EntityId = 0, int Point = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPoint(builder, Point);
		AddEntityId(builder, EntityId);
		return EndIMonsterPointEntityConfig(builder);
	}

	public static void StartIMonsterPointEntityConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddPoint(FlatBufferBuilder builder, int point)
	{
		builder.AddInt(1, point, 0);
	}

	public static Offset<IMonsterPointEntityConfig> EndIMonsterPointEntityConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterPointEntityConfig>(builder.EndTable());
	}

	public IMonsterPointEntityConfigT UnPack()
	{
		IMonsterPointEntityConfigT monsterPointEntityConfigT = new IMonsterPointEntityConfigT();
		UnPackTo(monsterPointEntityConfigT);
		return monsterPointEntityConfigT;
	}

	public void UnPackTo(IMonsterPointEntityConfigT _o)
	{
		_o.EntityId = EntityId;
		_o.Point = Point;
	}

	public static Offset<IMonsterPointEntityConfig> Pack(FlatBufferBuilder builder, IMonsterPointEntityConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterPointEntityConfig(builder, _o.EntityId, _o.Point);
	}
}
