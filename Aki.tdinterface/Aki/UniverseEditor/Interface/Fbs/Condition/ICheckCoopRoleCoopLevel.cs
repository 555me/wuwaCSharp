using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckCoopRoleCoopLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CoopRoleId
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Level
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckCoopRoleCoopLevel GetRootAsICheckCoopRoleCoopLevel(ByteBuffer _bb)
	{
		return GetRootAsICheckCoopRoleCoopLevel(_bb, default);
	}

	public static ICheckCoopRoleCoopLevel GetRootAsICheckCoopRoleCoopLevel(ByteBuffer _bb, ICheckCoopRoleCoopLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckCoopRoleCoopLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckCoopRoleCoopLevel> CreateICheckCoopRoleCoopLevel(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, int CoopRoleId = 0, ECompare Compare = ECompare.Eq, int Level = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddLevel(builder, Level);
		AddCoopRoleId(builder, CoopRoleId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckCoopRoleCoopLevel(builder);
	}

	public static void StartICheckCoopRoleCoopLevel(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCoopRoleId(FlatBufferBuilder builder, int coopRoleId)
	{
		builder.AddInt(1, coopRoleId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddLevel(FlatBufferBuilder builder, int level)
	{
		builder.AddInt(3, level, 0);
	}

	public static Offset<ICheckCoopRoleCoopLevel> EndICheckCoopRoleCoopLevel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckCoopRoleCoopLevel>(builder.EndTable());
	}

	public ICheckCoopRoleCoopLevelT UnPack()
	{
		ICheckCoopRoleCoopLevelT checkCoopRoleCoopLevelT = new ICheckCoopRoleCoopLevelT();
		UnPackTo(checkCoopRoleCoopLevelT);
		return checkCoopRoleCoopLevelT;
	}

	public void UnPackTo(ICheckCoopRoleCoopLevelT _o)
	{
		_o.Type = Type;
		_o.CoopRoleId = CoopRoleId;
		_o.Compare = Compare;
		_o.Level = Level;
	}

	public static Offset<ICheckCoopRoleCoopLevel> Pack(FlatBufferBuilder builder, ICheckCoopRoleCoopLevelT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckCoopRoleCoopLevel(builder, _o.Type, _o.CoopRoleId, _o.Compare, _o.Level);
	}
}
