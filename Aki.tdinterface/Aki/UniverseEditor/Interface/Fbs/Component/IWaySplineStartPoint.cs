using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWaySplineStartPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWaySplinePointType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWaySplinePointType.Common;
			}
			return (EWaySplinePointType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVehicleGenerationConfig? GenerationConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVehicleGenerationConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWaySplineStartPoint GetRootAsIWaySplineStartPoint(ByteBuffer _bb)
	{
		return GetRootAsIWaySplineStartPoint(_bb, default);
	}

	public static IWaySplineStartPoint GetRootAsIWaySplineStartPoint(ByteBuffer _bb, IWaySplineStartPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWaySplineStartPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWaySplineStartPoint> CreateIWaySplineStartPoint(FlatBufferBuilder builder, EWaySplinePointType Type = EWaySplinePointType.Common, Offset<IVehicleGenerationConfig> GenerationConfigOffset = default(Offset<IVehicleGenerationConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGenerationConfig(builder, GenerationConfigOffset);
		AddType(builder, Type);
		return EndIWaySplineStartPoint(builder);
	}

	public static void StartIWaySplineStartPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EWaySplinePointType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGenerationConfig(FlatBufferBuilder builder, Offset<IVehicleGenerationConfig> generationConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, generationConfigOffset.Value, 0);
	}

	public static Offset<IWaySplineStartPoint> EndIWaySplineStartPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWaySplineStartPoint>(builder.EndTable());
	}

	public IWaySplineStartPointT UnPack()
	{
		IWaySplineStartPointT waySplineStartPointT = new IWaySplineStartPointT();
		UnPackTo(waySplineStartPointT);
		return waySplineStartPointT;
	}

	public void UnPackTo(IWaySplineStartPointT _o)
	{
		_o.Type = Type;
		_o.GenerationConfig = (GenerationConfig.HasValue ? GenerationConfig.Value.UnPack() : null);
	}

	public static Offset<IWaySplineStartPoint> Pack(FlatBufferBuilder builder, IWaySplineStartPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVehicleGenerationConfig> generationConfigOffset = ((_o.GenerationConfig == null) ? default(Offset<IVehicleGenerationConfig>) : IVehicleGenerationConfig.Pack(builder, _o.GenerationConfig));
		return CreateIWaySplineStartPoint(builder, _o.Type, generationConfigOffset);
	}
}
