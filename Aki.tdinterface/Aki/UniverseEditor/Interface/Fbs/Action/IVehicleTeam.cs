using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleTeam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetVehicle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetVehicle.Current;
			}
			return (ETargetVehicle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TeamId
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

	public static IVehicleTeam GetRootAsIVehicleTeam(ByteBuffer _bb)
	{
		return GetRootAsIVehicleTeam(_bb, default);
	}

	public static IVehicleTeam GetRootAsIVehicleTeam(ByteBuffer _bb, IVehicleTeam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleTeam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVehicleTeam> CreateIVehicleTeam(FlatBufferBuilder builder, ETargetVehicle Type = ETargetVehicle.Current, int TeamId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTeamId(builder, TeamId);
		AddType(builder, Type);
		return EndIVehicleTeam(builder);
	}

	public static void StartIVehicleTeam(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetVehicle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTeamId(FlatBufferBuilder builder, int teamId)
	{
		builder.AddInt(1, teamId, 0);
	}

	public static Offset<IVehicleTeam> EndIVehicleTeam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleTeam>(builder.EndTable());
	}

	public IVehicleTeamT UnPack()
	{
		IVehicleTeamT vehicleTeamT = new IVehicleTeamT();
		UnPackTo(vehicleTeamT);
		return vehicleTeamT;
	}

	public void UnPackTo(IVehicleTeamT _o)
	{
		_o.Type = Type;
		_o.TeamId = TeamId;
	}

	public static Offset<IVehicleTeam> Pack(FlatBufferBuilder builder, IVehicleTeamT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVehicleTeam(builder, _o.Type, _o.TeamId);
	}
}
