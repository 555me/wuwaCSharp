using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Match;

public struct IMatchPlayerRole : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMatchRoleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMatchRoleType.Player;
			}
			return (EMatchRoleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool MatchPhantomSkill
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IMatchPlayerRole GetRootAsIMatchPlayerRole(ByteBuffer _bb)
	{
		return GetRootAsIMatchPlayerRole(_bb, default);
	}

	public static IMatchPlayerRole GetRootAsIMatchPlayerRole(ByteBuffer _bb, IMatchPlayerRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMatchPlayerRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMatchPlayerRole> CreateIMatchPlayerRole(FlatBufferBuilder builder, EMatchRoleType Type = EMatchRoleType.Player, bool MatchPhantomSkill = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddMatchPhantomSkill(builder, MatchPhantomSkill);
		AddType(builder, Type);
		return EndIMatchPlayerRole(builder);
	}

	public static void StartIMatchPlayerRole(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EMatchRoleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMatchPhantomSkill(FlatBufferBuilder builder, bool matchPhantomSkill)
	{
		builder.AddBool(1, matchPhantomSkill, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IMatchPlayerRole> EndIMatchPlayerRole(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMatchPlayerRole>(builder.EndTable());
	}

	public IMatchPlayerRoleT UnPack()
	{
		IMatchPlayerRoleT matchPlayerRoleT = new IMatchPlayerRoleT();
		UnPackTo(matchPlayerRoleT);
		return matchPlayerRoleT;
	}

	public void UnPackTo(IMatchPlayerRoleT _o)
	{
		_o.Type = Type;
		_o.MatchPhantomSkill = MatchPhantomSkill;
		_o.NullMask = NullMask;
	}

	public static Offset<IMatchPlayerRole> Pack(FlatBufferBuilder builder, IMatchPlayerRoleT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMatchPlayerRole(builder, _o.Type, _o.MatchPhantomSkill, _o.NullMask);
	}
}
