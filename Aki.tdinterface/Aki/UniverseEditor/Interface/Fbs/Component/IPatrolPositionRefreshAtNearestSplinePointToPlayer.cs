using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPatrolPositionRefreshAtNearestSplinePointToPlayer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPatrolPositionRefreshType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPatrolPositionRefreshType.NearestSplinePointToPlayer;
			}
			return (EPatrolPositionRefreshType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPatrolPositionRefreshAtNearestSplinePointToPlayer GetRootAsIPatrolPositionRefreshAtNearestSplinePointToPlayer(ByteBuffer _bb)
	{
		return GetRootAsIPatrolPositionRefreshAtNearestSplinePointToPlayer(_bb, default);
	}

	public static IPatrolPositionRefreshAtNearestSplinePointToPlayer GetRootAsIPatrolPositionRefreshAtNearestSplinePointToPlayer(ByteBuffer _bb, IPatrolPositionRefreshAtNearestSplinePointToPlayer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPatrolPositionRefreshAtNearestSplinePointToPlayer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPatrolPositionRefreshAtNearestSplinePointToPlayer> CreateIPatrolPositionRefreshAtNearestSplinePointToPlayer(FlatBufferBuilder builder, EPatrolPositionRefreshType Type = EPatrolPositionRefreshType.NearestSplinePointToPlayer)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPatrolPositionRefreshAtNearestSplinePointToPlayer(builder);
	}

	public static void StartIPatrolPositionRefreshAtNearestSplinePointToPlayer(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPatrolPositionRefreshType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPatrolPositionRefreshAtNearestSplinePointToPlayer> EndIPatrolPositionRefreshAtNearestSplinePointToPlayer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPatrolPositionRefreshAtNearestSplinePointToPlayer>(builder.EndTable());
	}

	public IPatrolPositionRefreshAtNearestSplinePointToPlayerT UnPack()
	{
		IPatrolPositionRefreshAtNearestSplinePointToPlayerT patrolPositionRefreshAtNearestSplinePointToPlayerT = new IPatrolPositionRefreshAtNearestSplinePointToPlayerT();
		UnPackTo(patrolPositionRefreshAtNearestSplinePointToPlayerT);
		return patrolPositionRefreshAtNearestSplinePointToPlayerT;
	}

	public void UnPackTo(IPatrolPositionRefreshAtNearestSplinePointToPlayerT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPatrolPositionRefreshAtNearestSplinePointToPlayer> Pack(FlatBufferBuilder builder, IPatrolPositionRefreshAtNearestSplinePointToPlayerT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPatrolPositionRefreshAtNearestSplinePointToPlayer(builder, _o.Type);
	}
}
