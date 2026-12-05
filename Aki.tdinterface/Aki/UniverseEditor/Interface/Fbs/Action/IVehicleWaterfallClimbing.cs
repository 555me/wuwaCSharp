using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleWaterfallClimbing : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SplineEntityId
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

	public IVehicleWaterfallClimbGravityConfig? ChangeGravity
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVehicleWaterfallClimbGravityConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVehicleWaterfallClimbing GetRootAsIVehicleWaterfallClimbing(ByteBuffer _bb)
	{
		return GetRootAsIVehicleWaterfallClimbing(_bb, default);
	}

	public static IVehicleWaterfallClimbing GetRootAsIVehicleWaterfallClimbing(ByteBuffer _bb, IVehicleWaterfallClimbing obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleWaterfallClimbing __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVehicleWaterfallClimbing> CreateIVehicleWaterfallClimbing(FlatBufferBuilder builder, int SplineEntityId = 0, Offset<IVehicleWaterfallClimbGravityConfig> ChangeGravityOffset = default(Offset<IVehicleWaterfallClimbGravityConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddChangeGravity(builder, ChangeGravityOffset);
		AddSplineEntityId(builder, SplineEntityId);
		return EndIVehicleWaterfallClimbing(builder);
	}

	public static void StartIVehicleWaterfallClimbing(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(0, splineEntityId, 0);
	}

	public static void AddChangeGravity(FlatBufferBuilder builder, Offset<IVehicleWaterfallClimbGravityConfig> changeGravityOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, changeGravityOffset.Value, 0);
	}

	public static Offset<IVehicleWaterfallClimbing> EndIVehicleWaterfallClimbing(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleWaterfallClimbing>(builder.EndTable());
	}

	public IVehicleWaterfallClimbingT UnPack()
	{
		IVehicleWaterfallClimbingT vehicleWaterfallClimbingT = new IVehicleWaterfallClimbingT();
		UnPackTo(vehicleWaterfallClimbingT);
		return vehicleWaterfallClimbingT;
	}

	public void UnPackTo(IVehicleWaterfallClimbingT _o)
	{
		_o.SplineEntityId = SplineEntityId;
		_o.ChangeGravity = (ChangeGravity.HasValue ? ChangeGravity.Value.UnPack() : null);
	}

	public static Offset<IVehicleWaterfallClimbing> Pack(FlatBufferBuilder builder, IVehicleWaterfallClimbingT _o)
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
		Offset<IVehicleWaterfallClimbGravityConfig> changeGravityOffset = ((_o.ChangeGravity == null) ? default(Offset<IVehicleWaterfallClimbGravityConfig>) : IVehicleWaterfallClimbGravityConfig.Pack(builder, _o.ChangeGravity));
		return CreateIVehicleWaterfallClimbing(builder, _o.SplineEntityId, changeGravityOffset);
	}
}
