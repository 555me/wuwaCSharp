using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMovementVehicleFeature : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleFeatureFlag Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleFeatureFlag.None;
			}
			return (EVehicleFeatureFlag)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MoveSpline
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

	public IMovementPerformConfig? MovePerformConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMovementPerformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IMovementVehicleFeature GetRootAsIMovementVehicleFeature(ByteBuffer _bb)
	{
		return GetRootAsIMovementVehicleFeature(_bb, default);
	}

	public static IMovementVehicleFeature GetRootAsIMovementVehicleFeature(ByteBuffer _bb, IMovementVehicleFeature obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMovementVehicleFeature __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMovementVehicleFeature> CreateIMovementVehicleFeature(FlatBufferBuilder builder, EVehicleFeatureFlag Type = EVehicleFeatureFlag.None, int MoveSpline = 0, Offset<IMovementPerformConfig> MovePerformConfigOffset = default(Offset<IMovementPerformConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMovePerformConfig(builder, MovePerformConfigOffset);
		AddMoveSpline(builder, MoveSpline);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIMovementVehicleFeature(builder);
	}

	public static void StartIMovementVehicleFeature(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleFeatureFlag type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMoveSpline(FlatBufferBuilder builder, int moveSpline)
	{
		builder.AddInt(1, moveSpline, 0);
	}

	public static void AddMovePerformConfig(FlatBufferBuilder builder, Offset<IMovementPerformConfig> movePerformConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, movePerformConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IMovementVehicleFeature> EndIMovementVehicleFeature(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMovementVehicleFeature>(builder.EndTable());
	}

	public IMovementVehicleFeatureT UnPack()
	{
		IMovementVehicleFeatureT movementVehicleFeatureT = new IMovementVehicleFeatureT();
		UnPackTo(movementVehicleFeatureT);
		return movementVehicleFeatureT;
	}

	public void UnPackTo(IMovementVehicleFeatureT _o)
	{
		_o.Type = Type;
		_o.MoveSpline = MoveSpline;
		_o.MovePerformConfig = (MovePerformConfig.HasValue ? MovePerformConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IMovementVehicleFeature> Pack(FlatBufferBuilder builder, IMovementVehicleFeatureT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMovementPerformConfig> movePerformConfigOffset = ((_o.MovePerformConfig == null) ? default(Offset<IMovementPerformConfig>) : IMovementPerformConfig.Pack(builder, _o.MovePerformConfig));
		return CreateIMovementVehicleFeature(builder, _o.Type, _o.MoveSpline, movePerformConfigOffset, _o.NullMask);
	}
}
