using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IEnergyFishStateConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string State
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TEnergyFishState ParamsType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TEnergyFishState.NONE;
			}
			return (TEnergyFishState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnergyFishStateConfig GetRootAsIEnergyFishStateConfig(ByteBuffer _bb)
	{
		return GetRootAsIEnergyFishStateConfig(_bb, default);
	}

	public static IEnergyFishStateConfig GetRootAsIEnergyFishStateConfig(ByteBuffer _bb, IEnergyFishStateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnergyFishStateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? Params<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEnergyFishFollowState ParamsAsIEnergyFishFollowState()
	{
		return this.Params<IEnergyFishFollowState>().Value;
	}

	public IEnergyFishSplineState ParamsAsIEnergyFishSplineState()
	{
		return this.Params<IEnergyFishSplineState>().Value;
	}

	public static Offset<IEnergyFishStateConfig> CreateIEnergyFishStateConfig(FlatBufferBuilder builder, StringOffset StateOffset = default(StringOffset), TEnergyFishState Params_type = TEnergyFishState.NONE, int ParamsOffset = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddParams(builder, ParamsOffset);
		AddState(builder, StateOffset);
		AddParamsType(builder, Params_type);
		return EndIEnergyFishStateConfig(builder);
	}

	public static void StartIEnergyFishStateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateOffset.Value, 0);
	}

	public static void AddParamsType(FlatBufferBuilder builder, TEnergyFishState paramsType)
	{
		builder.AddByte(1, (byte)paramsType, (byte)0);
	}

	public static void AddParams(FlatBufferBuilder builder, int paramsOffset)
	{
		builder.AddOffset(2, paramsOffset, 0);
	}

	public static Offset<IEnergyFishStateConfig> EndIEnergyFishStateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnergyFishStateConfig>(builder.EndTable());
	}

	public IEnergyFishStateConfigT UnPack()
	{
		IEnergyFishStateConfigT energyFishStateConfigT = new IEnergyFishStateConfigT();
		UnPackTo(energyFishStateConfigT);
		return energyFishStateConfigT;
	}

	public void UnPackTo(IEnergyFishStateConfigT _o)
	{
		_o.State = State;
		_o.Params = new TEnergyFishStateUnion();
		_o.Params.Type = ParamsType;
		switch (ParamsType)
		{
		case TEnergyFishState.IEnergyFishFollowState:
			_o.Params.Value = (this.Params<IEnergyFishFollowState>().HasValue ? this.Params<IEnergyFishFollowState>().Value.UnPack() : null);
			break;
		case TEnergyFishState.IEnergyFishSplineState:
			_o.Params.Value = (this.Params<IEnergyFishSplineState>().HasValue ? this.Params<IEnergyFishSplineState>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IEnergyFishStateConfig> Pack(FlatBufferBuilder builder, IEnergyFishStateConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		TEnergyFishState params_type = ((_o.Params != null) ? _o.Params.Type : TEnergyFishState.NONE);
		int paramsOffset = ((_o.Params != null) ? TEnergyFishStateUnion.Pack(builder, _o.Params) : 0);
		return CreateIEnergyFishStateConfig(builder, stateOffset, params_type, paramsOffset);
	}
}
