using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAirPassageMoveLimit : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float DirectionAngleLimit
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float EdgeLimitCurveFactor
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAirPassageMoveLimit GetRootAsIAirPassageMoveLimit(ByteBuffer _bb)
	{
		return GetRootAsIAirPassageMoveLimit(_bb, default);
	}

	public static IAirPassageMoveLimit GetRootAsIAirPassageMoveLimit(ByteBuffer _bb, IAirPassageMoveLimit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirPassageMoveLimit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAirPassageMoveLimit> CreateIAirPassageMoveLimit(FlatBufferBuilder builder, float DirectionAngleLimit = 0f, float EdgeLimitCurveFactor = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEdgeLimitCurveFactor(builder, EdgeLimitCurveFactor);
		AddDirectionAngleLimit(builder, DirectionAngleLimit);
		return EndIAirPassageMoveLimit(builder);
	}

	public static void StartIAirPassageMoveLimit(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddDirectionAngleLimit(FlatBufferBuilder builder, float directionAngleLimit)
	{
		builder.AddFloat(0, directionAngleLimit, 0.0);
	}

	public static void AddEdgeLimitCurveFactor(FlatBufferBuilder builder, float edgeLimitCurveFactor)
	{
		builder.AddFloat(1, edgeLimitCurveFactor, 0.0);
	}

	public static Offset<IAirPassageMoveLimit> EndIAirPassageMoveLimit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAirPassageMoveLimit>(builder.EndTable());
	}

	public IAirPassageMoveLimitT UnPack()
	{
		IAirPassageMoveLimitT airPassageMoveLimitT = new IAirPassageMoveLimitT();
		UnPackTo(airPassageMoveLimitT);
		return airPassageMoveLimitT;
	}

	public void UnPackTo(IAirPassageMoveLimitT _o)
	{
		_o.DirectionAngleLimit = DirectionAngleLimit;
		_o.EdgeLimitCurveFactor = EdgeLimitCurveFactor;
	}

	public static Offset<IAirPassageMoveLimit> Pack(FlatBufferBuilder builder, IAirPassageMoveLimitT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAirPassageMoveLimit(builder, _o.DirectionAngleLimit, _o.EdgeLimitCurveFactor);
	}
}
