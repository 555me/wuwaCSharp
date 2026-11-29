using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IVehicleGenerateByVehicleTeamTemplate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleGenerationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleGenerationType.VehicleEntityTemplate;
			}
			return (EVehicleGenerationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public int Weight
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IVehicleGenerateByVehicleTeamTemplate GetRootAsIVehicleGenerateByVehicleTeamTemplate(ByteBuffer _bb)
	{
		return GetRootAsIVehicleGenerateByVehicleTeamTemplate(_bb, default);
	}

	public static IVehicleGenerateByVehicleTeamTemplate GetRootAsIVehicleGenerateByVehicleTeamTemplate(ByteBuffer _bb, IVehicleGenerateByVehicleTeamTemplate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleGenerateByVehicleTeamTemplate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVehicleGenerateByVehicleTeamTemplate> CreateIVehicleGenerateByVehicleTeamTemplate(FlatBufferBuilder builder, EVehicleGenerationType Type = EVehicleGenerationType.VehicleEntityTemplate, int Id = 0, int Weight = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddWeight(builder, Weight);
		AddId(builder, Id);
		AddType(builder, Type);
		return EndIVehicleGenerateByVehicleTeamTemplate(builder);
	}

	public static void StartIVehicleGenerateByVehicleTeamTemplate(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleGenerationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddWeight(FlatBufferBuilder builder, int weight)
	{
		builder.AddInt(2, weight, 0);
	}

	public static Offset<IVehicleGenerateByVehicleTeamTemplate> EndIVehicleGenerateByVehicleTeamTemplate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleGenerateByVehicleTeamTemplate>(builder.EndTable());
	}

	public IVehicleGenerateByVehicleTeamTemplateT UnPack()
	{
		IVehicleGenerateByVehicleTeamTemplateT vehicleGenerateByVehicleTeamTemplateT = new IVehicleGenerateByVehicleTeamTemplateT();
		UnPackTo(vehicleGenerateByVehicleTeamTemplateT);
		return vehicleGenerateByVehicleTeamTemplateT;
	}

	public void UnPackTo(IVehicleGenerateByVehicleTeamTemplateT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.Weight = Weight;
	}

	public static Offset<IVehicleGenerateByVehicleTeamTemplate> Pack(FlatBufferBuilder builder, IVehicleGenerateByVehicleTeamTemplateT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVehicleGenerateByVehicleTeamTemplate(builder, _o.Type, _o.Id, _o.Weight);
	}
}
