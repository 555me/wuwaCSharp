using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeFightTeam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TeamIndex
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IChangeFightTeam GetRootAsIChangeFightTeam(ByteBuffer _bb)
	{
		return GetRootAsIChangeFightTeam(_bb, default);
	}

	public static IChangeFightTeam GetRootAsIChangeFightTeam(ByteBuffer _bb, IChangeFightTeam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeFightTeam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChangeFightTeam> CreateIChangeFightTeam(FlatBufferBuilder builder, int TeamIndex = 0, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTeamIndex(builder, TeamIndex);
		AddNullMask(builder, NullMask);
		return EndIChangeFightTeam(builder);
	}

	public static void StartIChangeFightTeam(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTeamIndex(FlatBufferBuilder builder, int teamIndex)
	{
		builder.AddInt(0, teamIndex, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IChangeFightTeam> EndIChangeFightTeam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeFightTeam>(builder.EndTable());
	}

	public IChangeFightTeamT UnPack()
	{
		IChangeFightTeamT changeFightTeamT = new IChangeFightTeamT();
		UnPackTo(changeFightTeamT);
		return changeFightTeamT;
	}

	public void UnPackTo(IChangeFightTeamT _o)
	{
		_o.TeamIndex = TeamIndex;
		_o.NullMask = NullMask;
	}

	public static Offset<IChangeFightTeam> Pack(FlatBufferBuilder builder, IChangeFightTeamT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIChangeFightTeam(builder, _o.TeamIndex, _o.NullMask);
	}
}
