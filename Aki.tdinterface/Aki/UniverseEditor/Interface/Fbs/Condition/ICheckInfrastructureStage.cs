using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckInfrastructureStage : IFlatbufferObject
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

	public EInfrastructureStage InfrastructureStage
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EInfrastructureStage.None;
			}
			return (EInfrastructureStage)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckInfrastructureStage GetRootAsICheckInfrastructureStage(ByteBuffer _bb)
	{
		return GetRootAsICheckInfrastructureStage(_bb, default);
	}

	public static ICheckInfrastructureStage GetRootAsICheckInfrastructureStage(ByteBuffer _bb, ICheckInfrastructureStage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckInfrastructureStage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckInfrastructureStage> CreateICheckInfrastructureStage(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, EInfrastructureStage InfrastructureStage = EInfrastructureStage.None)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddInfrastructureStage(builder, InfrastructureStage);
		AddType(builder, Type);
		return EndICheckInfrastructureStage(builder);
	}

	public static void StartICheckInfrastructureStage(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddInfrastructureStage(FlatBufferBuilder builder, EInfrastructureStage infrastructureStage)
	{
		builder.AddByte(1, (byte)infrastructureStage, (byte)0);
	}

	public static Offset<ICheckInfrastructureStage> EndICheckInfrastructureStage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckInfrastructureStage>(builder.EndTable());
	}

	public ICheckInfrastructureStageT UnPack()
	{
		ICheckInfrastructureStageT checkInfrastructureStageT = new ICheckInfrastructureStageT();
		UnPackTo(checkInfrastructureStageT);
		return checkInfrastructureStageT;
	}

	public void UnPackTo(ICheckInfrastructureStageT _o)
	{
		_o.Type = Type;
		_o.InfrastructureStage = InfrastructureStage;
	}

	public static Offset<ICheckInfrastructureStage> Pack(FlatBufferBuilder builder, ICheckInfrastructureStageT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckInfrastructureStage(builder, _o.Type, _o.InfrastructureStage);
	}
}
