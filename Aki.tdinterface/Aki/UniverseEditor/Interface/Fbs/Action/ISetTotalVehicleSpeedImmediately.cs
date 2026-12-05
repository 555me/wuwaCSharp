using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetTotalVehicleSpeedImmediately : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetVehicleSpeedImmediatelyType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetVehicleSpeedImmediatelyType.TotalSpeed;
			}
			return (ESetVehicleSpeedImmediatelyType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TProcessedValue SpeedType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TProcessedValue.NONE;
			}
			return (TProcessedValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetTotalVehicleSpeedImmediately GetRootAsISetTotalVehicleSpeedImmediately(ByteBuffer _bb)
	{
		return GetRootAsISetTotalVehicleSpeedImmediately(_bb, default);
	}

	public static ISetTotalVehicleSpeedImmediately GetRootAsISetTotalVehicleSpeedImmediately(ByteBuffer _bb, ISetTotalVehicleSpeedImmediately obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetTotalVehicleSpeedImmediately __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Speed<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IProcessedValueConstant SpeedAsIProcessedValueConstant()
	{
		return this.Speed<IProcessedValueConstant>().Value;
	}

	public IProcessedValueConstraint SpeedAsIProcessedValueConstraint()
	{
		return this.Speed<IProcessedValueConstraint>().Value;
	}

	public static Offset<ISetTotalVehicleSpeedImmediately> CreateISetTotalVehicleSpeedImmediately(FlatBufferBuilder builder, ESetVehicleSpeedImmediatelyType Type = ESetVehicleSpeedImmediatelyType.TotalSpeed, TProcessedValue Speed_type = TProcessedValue.NONE, int SpeedOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSpeed(builder, SpeedOffset);
		AddSpeedType(builder, Speed_type);
		AddType(builder, Type);
		return EndISetTotalVehicleSpeedImmediately(builder);
	}

	public static void StartISetTotalVehicleSpeedImmediately(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESetVehicleSpeedImmediatelyType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpeedType(FlatBufferBuilder builder, TProcessedValue speedType)
	{
		builder.AddByte(1, (byte)speedType, (byte)0);
	}

	public static void AddSpeed(FlatBufferBuilder builder, int speedOffset)
	{
		builder.AddOffset(2, speedOffset, 0);
	}

	public static Offset<ISetTotalVehicleSpeedImmediately> EndISetTotalVehicleSpeedImmediately(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetTotalVehicleSpeedImmediately>(builder.EndTable());
	}

	public ISetTotalVehicleSpeedImmediatelyT UnPack()
	{
		ISetTotalVehicleSpeedImmediatelyT setTotalVehicleSpeedImmediatelyT = new ISetTotalVehicleSpeedImmediatelyT();
		UnPackTo(setTotalVehicleSpeedImmediatelyT);
		return setTotalVehicleSpeedImmediatelyT;
	}

	public void UnPackTo(ISetTotalVehicleSpeedImmediatelyT _o)
	{
		_o.Type = Type;
		_o.Speed = new TProcessedValueUnion();
		_o.Speed.Type = SpeedType;
		switch (SpeedType)
		{
		case TProcessedValue.IProcessedValueConstant:
			_o.Speed.Value = (this.Speed<IProcessedValueConstant>().HasValue ? this.Speed<IProcessedValueConstant>().Value.UnPack() : null);
			break;
		case TProcessedValue.IProcessedValueConstraint:
			_o.Speed.Value = (this.Speed<IProcessedValueConstraint>().HasValue ? this.Speed<IProcessedValueConstraint>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISetTotalVehicleSpeedImmediately> Pack(FlatBufferBuilder builder, ISetTotalVehicleSpeedImmediatelyT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TProcessedValue speed_type = ((_o.Speed != null) ? _o.Speed.Type : TProcessedValue.NONE);
		int speedOffset = ((_o.Speed != null) ? TProcessedValueUnion.Pack(builder, _o.Speed) : 0);
		return CreateISetTotalVehicleSpeedImmediately(builder, _o.Type, speed_type, speedOffset);
	}
}
