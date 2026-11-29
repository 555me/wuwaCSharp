using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeTeamPosition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PositionId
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

	public TTeamType TeamTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTeamType.NONE;
			}
			return (TTeamType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeTeamPosition GetRootAsIChangeTeamPosition(ByteBuffer _bb)
	{
		return GetRootAsIChangeTeamPosition(_bb, default);
	}

	public static IChangeTeamPosition GetRootAsIChangeTeamPosition(ByteBuffer _bb, IChangeTeamPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeTeamPosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TeamType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBattleTeam TeamTypeAsIBattleTeam()
	{
		return this.TeamType<IBattleTeam>().Value;
	}

	public ICurrentTeam TeamTypeAsICurrentTeam()
	{
		return this.TeamType<ICurrentTeam>().Value;
	}

	public IFlowTeam TeamTypeAsIFlowTeam()
	{
		return this.TeamType<IFlowTeam>().Value;
	}

	public static Offset<IChangeTeamPosition> CreateIChangeTeamPosition(FlatBufferBuilder builder, int PositionId = 0, TTeamType TeamType_type = TTeamType.NONE, int TeamTypeOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTeamType(builder, TeamTypeOffset);
		AddPositionId(builder, PositionId);
		AddTeamTypeType(builder, TeamType_type);
		return EndIChangeTeamPosition(builder);
	}

	public static void StartIChangeTeamPosition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddPositionId(FlatBufferBuilder builder, int positionId)
	{
		builder.AddInt(0, positionId, 0);
	}

	public static void AddTeamTypeType(FlatBufferBuilder builder, TTeamType teamTypeType)
	{
		builder.AddByte(1, (byte)teamTypeType, (byte)0);
	}

	public static void AddTeamType(FlatBufferBuilder builder, int teamTypeOffset)
	{
		builder.AddOffset(2, teamTypeOffset, 0);
	}

	public static Offset<IChangeTeamPosition> EndIChangeTeamPosition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeTeamPosition>(builder.EndTable());
	}

	public IChangeTeamPositionT UnPack()
	{
		IChangeTeamPositionT changeTeamPositionT = new IChangeTeamPositionT();
		UnPackTo(changeTeamPositionT);
		return changeTeamPositionT;
	}

	public void UnPackTo(IChangeTeamPositionT _o)
	{
		_o.PositionId = PositionId;
		_o.TeamType = new TTeamTypeUnion();
		_o.TeamType.Type = TeamTypeType;
		switch (TeamTypeType)
		{
		case TTeamType.IBattleTeam:
			_o.TeamType.Value = (this.TeamType<IBattleTeam>().HasValue ? this.TeamType<IBattleTeam>().Value.UnPack() : null);
			break;
		case TTeamType.ICurrentTeam:
			_o.TeamType.Value = (this.TeamType<ICurrentTeam>().HasValue ? this.TeamType<ICurrentTeam>().Value.UnPack() : null);
			break;
		case TTeamType.IFlowTeam:
			_o.TeamType.Value = (this.TeamType<IFlowTeam>().HasValue ? this.TeamType<IFlowTeam>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IChangeTeamPosition> Pack(FlatBufferBuilder builder, IChangeTeamPositionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTeamType teamType_type = ((_o.TeamType != null) ? _o.TeamType.Type : TTeamType.NONE);
		int teamTypeOffset = ((_o.TeamType != null) ? TTeamTypeUnion.Pack(builder, _o.TeamType) : 0);
		return CreateIChangeTeamPosition(builder, _o.PositionId, teamType_type, teamTypeOffset);
	}
}
