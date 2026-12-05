using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleWaterfallClimbGravityConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SafePositionEntityId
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

	public EWorldAxisType GravityDirection
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EWorldAxisType.PositiveX;
			}
			return (EWorldAxisType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVehicleWaterfallClimbGravityConfig GetRootAsIVehicleWaterfallClimbGravityConfig(ByteBuffer _bb)
	{
		return GetRootAsIVehicleWaterfallClimbGravityConfig(_bb, default);
	}

	public static IVehicleWaterfallClimbGravityConfig GetRootAsIVehicleWaterfallClimbGravityConfig(ByteBuffer _bb, IVehicleWaterfallClimbGravityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleWaterfallClimbGravityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVehicleWaterfallClimbGravityConfig> CreateIVehicleWaterfallClimbGravityConfig(FlatBufferBuilder builder, int SafePositionEntityId = 0, EWorldAxisType GravityDirection = EWorldAxisType.PositiveX)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSafePositionEntityId(builder, SafePositionEntityId);
		AddGravityDirection(builder, GravityDirection);
		return EndIVehicleWaterfallClimbGravityConfig(builder);
	}

	public static void StartIVehicleWaterfallClimbGravityConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSafePositionEntityId(FlatBufferBuilder builder, int safePositionEntityId)
	{
		builder.AddInt(0, safePositionEntityId, 0);
	}

	public static void AddGravityDirection(FlatBufferBuilder builder, EWorldAxisType gravityDirection)
	{
		builder.AddByte(1, (byte)gravityDirection, (byte)0);
	}

	public static Offset<IVehicleWaterfallClimbGravityConfig> EndIVehicleWaterfallClimbGravityConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleWaterfallClimbGravityConfig>(builder.EndTable());
	}

	public IVehicleWaterfallClimbGravityConfigT UnPack()
	{
		IVehicleWaterfallClimbGravityConfigT vehicleWaterfallClimbGravityConfigT = new IVehicleWaterfallClimbGravityConfigT();
		UnPackTo(vehicleWaterfallClimbGravityConfigT);
		return vehicleWaterfallClimbGravityConfigT;
	}

	public void UnPackTo(IVehicleWaterfallClimbGravityConfigT _o)
	{
		_o.SafePositionEntityId = SafePositionEntityId;
		_o.GravityDirection = GravityDirection;
	}

	public static Offset<IVehicleWaterfallClimbGravityConfig> Pack(FlatBufferBuilder builder, IVehicleWaterfallClimbGravityConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVehicleWaterfallClimbGravityConfig(builder, _o.SafePositionEntityId, _o.GravityDirection);
	}
}
