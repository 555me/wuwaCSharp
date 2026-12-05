using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMonsterHpPointEntityConfig : IFlatbufferObject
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

	public int PointOfEveryOnePercentHp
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

	public static IMonsterHpPointEntityConfig GetRootAsIMonsterHpPointEntityConfig(ByteBuffer _bb)
	{
		return GetRootAsIMonsterHpPointEntityConfig(_bb, default);
	}

	public static IMonsterHpPointEntityConfig GetRootAsIMonsterHpPointEntityConfig(ByteBuffer _bb, IMonsterHpPointEntityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterHpPointEntityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterHpPointEntityConfig> CreateIMonsterHpPointEntityConfig(FlatBufferBuilder builder, int EntityId = 0, int PointOfEveryOnePercentHp = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPointOfEveryOnePercentHp(builder, PointOfEveryOnePercentHp);
		AddEntityId(builder, EntityId);
		return EndIMonsterHpPointEntityConfig(builder);
	}

	public static void StartIMonsterHpPointEntityConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddPointOfEveryOnePercentHp(FlatBufferBuilder builder, int pointOfEveryOnePercentHp)
	{
		builder.AddInt(1, pointOfEveryOnePercentHp, 0);
	}

	public static Offset<IMonsterHpPointEntityConfig> EndIMonsterHpPointEntityConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterHpPointEntityConfig>(builder.EndTable());
	}

	public IMonsterHpPointEntityConfigT UnPack()
	{
		IMonsterHpPointEntityConfigT monsterHpPointEntityConfigT = new IMonsterHpPointEntityConfigT();
		UnPackTo(monsterHpPointEntityConfigT);
		return monsterHpPointEntityConfigT;
	}

	public void UnPackTo(IMonsterHpPointEntityConfigT _o)
	{
		_o.EntityId = EntityId;
		_o.PointOfEveryOnePercentHp = PointOfEveryOnePercentHp;
	}

	public static Offset<IMonsterHpPointEntityConfig> Pack(FlatBufferBuilder builder, IMonsterHpPointEntityConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterHpPointEntityConfig(builder, _o.EntityId, _o.PointOfEveryOnePercentHp);
	}
}
