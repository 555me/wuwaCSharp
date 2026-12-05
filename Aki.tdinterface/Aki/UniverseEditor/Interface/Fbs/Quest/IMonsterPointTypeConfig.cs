using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMonsterPointTypeConfig : IFlatbufferObject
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

	public static IMonsterPointTypeConfig GetRootAsIMonsterPointTypeConfig(ByteBuffer _bb)
	{
		return GetRootAsIMonsterPointTypeConfig(_bb, default);
	}

	public static IMonsterPointTypeConfig GetRootAsIMonsterPointTypeConfig(ByteBuffer _bb, IMonsterPointTypeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterPointTypeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterPointTypeConfig> CreateIMonsterPointTypeConfig(FlatBufferBuilder builder, EMonsterMatchType MonsterType = EMonsterMatchType.Normal, int Point = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPoint(builder, Point);
		AddMonsterType(builder, MonsterType);
		return EndIMonsterPointTypeConfig(builder);
	}

	public static void StartIMonsterPointTypeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMonsterType(FlatBufferBuilder builder, EMonsterMatchType monsterType)
	{
		builder.AddByte(0, (byte)monsterType, (byte)0);
	}

	public static void AddPoint(FlatBufferBuilder builder, int point)
	{
		builder.AddInt(1, point, 0);
	}

	public static Offset<IMonsterPointTypeConfig> EndIMonsterPointTypeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterPointTypeConfig>(builder.EndTable());
	}

	public IMonsterPointTypeConfigT UnPack()
	{
		IMonsterPointTypeConfigT monsterPointTypeConfigT = new IMonsterPointTypeConfigT();
		UnPackTo(monsterPointTypeConfigT);
		return monsterPointTypeConfigT;
	}

	public void UnPackTo(IMonsterPointTypeConfigT _o)
	{
		_o.MonsterType = MonsterType;
		_o.Point = Point;
	}

	public static Offset<IMonsterPointTypeConfig> Pack(FlatBufferBuilder builder, IMonsterPointTypeConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterPointTypeConfig(builder, _o.MonsterType, _o.Point);
	}
}
