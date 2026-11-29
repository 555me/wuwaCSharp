using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMonsterHpPointTypeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMonsterMatchType MonsterType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMonsterMatchType.Normal;
			}
			return (EMonsterMatchType)__p.bb.Get(num + __p.bb_pos);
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

	public static IMonsterHpPointTypeConfig GetRootAsIMonsterHpPointTypeConfig(ByteBuffer _bb)
	{
		return GetRootAsIMonsterHpPointTypeConfig(_bb, default);
	}

	public static IMonsterHpPointTypeConfig GetRootAsIMonsterHpPointTypeConfig(ByteBuffer _bb, IMonsterHpPointTypeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterHpPointTypeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterHpPointTypeConfig> CreateIMonsterHpPointTypeConfig(FlatBufferBuilder builder, EMonsterMatchType MonsterType = EMonsterMatchType.Normal, int PointOfEveryOnePercentHp = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPointOfEveryOnePercentHp(builder, PointOfEveryOnePercentHp);
		AddMonsterType(builder, MonsterType);
		return EndIMonsterHpPointTypeConfig(builder);
	}

	public static void StartIMonsterHpPointTypeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMonsterType(FlatBufferBuilder builder, EMonsterMatchType monsterType)
	{
		builder.AddByte(0, (byte)monsterType, (byte)0);
	}

	public static void AddPointOfEveryOnePercentHp(FlatBufferBuilder builder, int pointOfEveryOnePercentHp)
	{
		builder.AddInt(1, pointOfEveryOnePercentHp, 0);
	}

	public static Offset<IMonsterHpPointTypeConfig> EndIMonsterHpPointTypeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterHpPointTypeConfig>(builder.EndTable());
	}

	public IMonsterHpPointTypeConfigT UnPack()
	{
		IMonsterHpPointTypeConfigT monsterHpPointTypeConfigT = new IMonsterHpPointTypeConfigT();
		UnPackTo(monsterHpPointTypeConfigT);
		return monsterHpPointTypeConfigT;
	}

	public void UnPackTo(IMonsterHpPointTypeConfigT _o)
	{
		_o.MonsterType = MonsterType;
		_o.PointOfEveryOnePercentHp = PointOfEveryOnePercentHp;
	}

	public static Offset<IMonsterHpPointTypeConfig> Pack(FlatBufferBuilder builder, IMonsterHpPointTypeConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterHpPointTypeConfig(builder, _o.MonsterType, _o.PointOfEveryOnePercentHp);
	}
}
