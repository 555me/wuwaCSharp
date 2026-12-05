using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICurrentTeam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeamType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeamType.Current;
			}
			return (ETeamType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICurrentTeam GetRootAsICurrentTeam(ByteBuffer _bb)
	{
		return GetRootAsICurrentTeam(_bb, default);
	}

	public static ICurrentTeam GetRootAsICurrentTeam(ByteBuffer _bb, ICurrentTeam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICurrentTeam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICurrentTeam> CreateICurrentTeam(FlatBufferBuilder builder, ETeamType Type = ETeamType.Current)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICurrentTeam(builder);
	}

	public static void StartICurrentTeam(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETeamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICurrentTeam> EndICurrentTeam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICurrentTeam>(builder.EndTable());
	}

	public ICurrentTeamT UnPack()
	{
		ICurrentTeamT currentTeamT = new ICurrentTeamT();
		UnPackTo(currentTeamT);
		return currentTeamT;
	}

	public void UnPackTo(ICurrentTeamT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICurrentTeam> Pack(FlatBufferBuilder builder, ICurrentTeamT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICurrentTeam(builder, _o.Type);
	}
}
