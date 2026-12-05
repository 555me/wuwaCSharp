using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleSetSpeedImmediately : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVehicleSetSpeedImmediately SetSpeedConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TVehicleSetSpeedImmediately.NONE;
			}
			return (TVehicleSetSpeedImmediately)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVehicleSetSpeedImmediately GetRootAsIVehicleSetSpeedImmediately(ByteBuffer _bb)
	{
		return GetRootAsIVehicleSetSpeedImmediately(_bb, default);
	}

	public static IVehicleSetSpeedImmediately GetRootAsIVehicleSetSpeedImmediately(ByteBuffer _bb, IVehicleSetSpeedImmediately obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleSetSpeedImmediately __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SetSpeedConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISetHorizontalVerticalSpeedImmediately SetSpeedConfigAsISetHorizontalVerticalSpeedImmediately()
	{
		return this.SetSpeedConfig<ISetHorizontalVerticalSpeedImmediately>().Value;
	}

	public ISetTotalVehicleSpeedImmediately SetSpeedConfigAsISetTotalVehicleSpeedImmediately()
	{
		return this.SetSpeedConfig<ISetTotalVehicleSpeedImmediately>().Value;
	}

	public static Offset<IVehicleSetSpeedImmediately> CreateIVehicleSetSpeedImmediately(FlatBufferBuilder builder, TVehicleSetSpeedImmediately SetSpeedConfig_type = TVehicleSetSpeedImmediately.NONE, int SetSpeedConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSetSpeedConfig(builder, SetSpeedConfigOffset);
		AddSetSpeedConfigType(builder, SetSpeedConfig_type);
		return EndIVehicleSetSpeedImmediately(builder);
	}

	public static void StartIVehicleSetSpeedImmediately(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSetSpeedConfigType(FlatBufferBuilder builder, TVehicleSetSpeedImmediately setSpeedConfigType)
	{
		builder.AddByte(0, (byte)setSpeedConfigType, (byte)0);
	}

	public static void AddSetSpeedConfig(FlatBufferBuilder builder, int setSpeedConfigOffset)
	{
		builder.AddOffset(1, setSpeedConfigOffset, 0);
	}

	public static Offset<IVehicleSetSpeedImmediately> EndIVehicleSetSpeedImmediately(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleSetSpeedImmediately>(builder.EndTable());
	}

	public IVehicleSetSpeedImmediatelyT UnPack()
	{
		IVehicleSetSpeedImmediatelyT vehicleSetSpeedImmediatelyT = new IVehicleSetSpeedImmediatelyT();
		UnPackTo(vehicleSetSpeedImmediatelyT);
		return vehicleSetSpeedImmediatelyT;
	}

	public void UnPackTo(IVehicleSetSpeedImmediatelyT _o)
	{
		_o.SetSpeedConfig = new TVehicleSetSpeedImmediatelyUnion();
		_o.SetSpeedConfig.Type = SetSpeedConfigType;
		switch (SetSpeedConfigType)
		{
		case TVehicleSetSpeedImmediately.ISetHorizontalVerticalSpeedImmediately:
			_o.SetSpeedConfig.Value = (this.SetSpeedConfig<ISetHorizontalVerticalSpeedImmediately>().HasValue ? this.SetSpeedConfig<ISetHorizontalVerticalSpeedImmediately>().Value.UnPack() : null);
			break;
		case TVehicleSetSpeedImmediately.ISetTotalVehicleSpeedImmediately:
			_o.SetSpeedConfig.Value = (this.SetSpeedConfig<ISetTotalVehicleSpeedImmediately>().HasValue ? this.SetSpeedConfig<ISetTotalVehicleSpeedImmediately>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IVehicleSetSpeedImmediately> Pack(FlatBufferBuilder builder, IVehicleSetSpeedImmediatelyT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVehicleSetSpeedImmediately setSpeedConfig_type = ((_o.SetSpeedConfig != null) ? _o.SetSpeedConfig.Type : TVehicleSetSpeedImmediately.NONE);
		int setSpeedConfigOffset = ((_o.SetSpeedConfig != null) ? TVehicleSetSpeedImmediatelyUnion.Pack(builder, _o.SetSpeedConfig) : 0);
		return CreateIVehicleSetSpeedImmediately(builder, setSpeedConfig_type, setSpeedConfigOffset);
	}
}
