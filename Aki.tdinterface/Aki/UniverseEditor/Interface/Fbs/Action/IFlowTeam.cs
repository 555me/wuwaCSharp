using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowTeam : IFlatbufferObject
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

	public static IFlowTeam GetRootAsIFlowTeam(ByteBuffer _bb)
	{
		return GetRootAsIFlowTeam(_bb, default);
	}

	public static IFlowTeam GetRootAsIFlowTeam(ByteBuffer _bb, IFlowTeam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowTeam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFlowTeam> CreateIFlowTeam(FlatBufferBuilder builder, ETeamType Type = ETeamType.Current)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFlowTeam(builder);
	}

	public static void StartIFlowTeam(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETeamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFlowTeam> EndIFlowTeam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowTeam>(builder.EndTable());
	}

	public IFlowTeamT UnPack()
	{
		IFlowTeamT flowTeamT = new IFlowTeamT();
		UnPackTo(flowTeamT);
		return flowTeamT;
	}

	public void UnPackTo(IFlowTeamT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFlowTeam> Pack(FlatBufferBuilder builder, IFlowTeamT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFlowTeam(builder, _o.Type);
	}
}
