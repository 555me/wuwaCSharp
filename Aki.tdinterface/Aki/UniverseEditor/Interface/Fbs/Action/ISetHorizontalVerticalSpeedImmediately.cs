using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetHorizontalVerticalSpeedImmediately : IFlatbufferObject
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

	public TProcessedValue HorizontalSpeedType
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

	public TProcessedValue VerticalSpeedType
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ISetHorizontalVerticalSpeedImmediately GetRootAsISetHorizontalVerticalSpeedImmediately(ByteBuffer _bb)
	{
		return GetRootAsISetHorizontalVerticalSpeedImmediately(_bb, default);
	}

	public static ISetHorizontalVerticalSpeedImmediately GetRootAsISetHorizontalVerticalSpeedImmediately(ByteBuffer _bb, ISetHorizontalVerticalSpeedImmediately obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetHorizontalVerticalSpeedImmediately __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? HorizontalSpeed<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IProcessedValueConstant HorizontalSpeedAsIProcessedValueConstant()
	{
		return this.HorizontalSpeed<IProcessedValueConstant>().Value;
	}

	public IProcessedValueConstraint HorizontalSpeedAsIProcessedValueConstraint()
	{
		return this.HorizontalSpeed<IProcessedValueConstraint>().Value;
	}

	public TTable? VerticalSpeed<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IProcessedValueConstant VerticalSpeedAsIProcessedValueConstant()
	{
		return this.VerticalSpeed<IProcessedValueConstant>().Value;
	}

	public IProcessedValueConstraint VerticalSpeedAsIProcessedValueConstraint()
	{
		return this.VerticalSpeed<IProcessedValueConstraint>().Value;
	}

	public static Offset<ISetHorizontalVerticalSpeedImmediately> CreateISetHorizontalVerticalSpeedImmediately(FlatBufferBuilder builder, ESetVehicleSpeedImmediatelyType Type = ESetVehicleSpeedImmediatelyType.TotalSpeed, TProcessedValue HorizontalSpeed_type = TProcessedValue.NONE, int HorizontalSpeedOffset = 0, TProcessedValue VerticalSpeed_type = TProcessedValue.NONE, int VerticalSpeedOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddVerticalSpeed(builder, VerticalSpeedOffset);
		AddHorizontalSpeed(builder, HorizontalSpeedOffset);
		AddVerticalSpeedType(builder, VerticalSpeed_type);
		AddHorizontalSpeedType(builder, HorizontalSpeed_type);
		AddType(builder, Type);
		return EndISetHorizontalVerticalSpeedImmediately(builder);
	}

	public static void StartISetHorizontalVerticalSpeedImmediately(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ESetVehicleSpeedImmediatelyType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHorizontalSpeedType(FlatBufferBuilder builder, TProcessedValue horizontalSpeedType)
	{
		builder.AddByte(1, (byte)horizontalSpeedType, (byte)0);
	}

	public static void AddHorizontalSpeed(FlatBufferBuilder builder, int horizontalSpeedOffset)
	{
		builder.AddOffset(2, horizontalSpeedOffset, 0);
	}

	public static void AddVerticalSpeedType(FlatBufferBuilder builder, TProcessedValue verticalSpeedType)
	{
		builder.AddByte(3, (byte)verticalSpeedType, (byte)0);
	}

	public static void AddVerticalSpeed(FlatBufferBuilder builder, int verticalSpeedOffset)
	{
		builder.AddOffset(4, verticalSpeedOffset, 0);
	}

	public static Offset<ISetHorizontalVerticalSpeedImmediately> EndISetHorizontalVerticalSpeedImmediately(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetHorizontalVerticalSpeedImmediately>(builder.EndTable());
	}

	public ISetHorizontalVerticalSpeedImmediatelyT UnPack()
	{
		ISetHorizontalVerticalSpeedImmediatelyT setHorizontalVerticalSpeedImmediatelyT = new ISetHorizontalVerticalSpeedImmediatelyT();
		UnPackTo(setHorizontalVerticalSpeedImmediatelyT);
		return setHorizontalVerticalSpeedImmediatelyT;
	}

	public void UnPackTo(ISetHorizontalVerticalSpeedImmediatelyT _o)
	{
		_o.Type = Type;
		_o.HorizontalSpeed = new TProcessedValueUnion();
		_o.HorizontalSpeed.Type = HorizontalSpeedType;
		switch (HorizontalSpeedType)
		{
		case TProcessedValue.IProcessedValueConstant:
			_o.HorizontalSpeed.Value = (this.HorizontalSpeed<IProcessedValueConstant>().HasValue ? this.HorizontalSpeed<IProcessedValueConstant>().Value.UnPack() : null);
			break;
		case TProcessedValue.IProcessedValueConstraint:
			_o.HorizontalSpeed.Value = (this.HorizontalSpeed<IProcessedValueConstraint>().HasValue ? this.HorizontalSpeed<IProcessedValueConstraint>().Value.UnPack() : null);
			break;
		}
		_o.VerticalSpeed = new TProcessedValueUnion();
		_o.VerticalSpeed.Type = VerticalSpeedType;
		switch (VerticalSpeedType)
		{
		case TProcessedValue.IProcessedValueConstant:
			_o.VerticalSpeed.Value = (this.VerticalSpeed<IProcessedValueConstant>().HasValue ? this.VerticalSpeed<IProcessedValueConstant>().Value.UnPack() : null);
			break;
		case TProcessedValue.IProcessedValueConstraint:
			_o.VerticalSpeed.Value = (this.VerticalSpeed<IProcessedValueConstraint>().HasValue ? this.VerticalSpeed<IProcessedValueConstraint>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISetHorizontalVerticalSpeedImmediately> Pack(FlatBufferBuilder builder, ISetHorizontalVerticalSpeedImmediatelyT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TProcessedValue horizontalSpeed_type = ((_o.HorizontalSpeed != null) ? _o.HorizontalSpeed.Type : TProcessedValue.NONE);
		int horizontalSpeedOffset = ((_o.HorizontalSpeed != null) ? TProcessedValueUnion.Pack(builder, _o.HorizontalSpeed) : 0);
		TProcessedValue verticalSpeed_type = ((_o.VerticalSpeed != null) ? _o.VerticalSpeed.Type : TProcessedValue.NONE);
		int verticalSpeedOffset = ((_o.VerticalSpeed != null) ? TProcessedValueUnion.Pack(builder, _o.VerticalSpeed) : 0);
		return CreateISetHorizontalVerticalSpeedImmediately(builder, _o.Type, horizontalSpeed_type, horizontalSpeedOffset, verticalSpeed_type, verticalSpeedOffset);
	}
}
