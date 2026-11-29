using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IEnergyFishParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EParamsPreset Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EParamsPreset.Decal;
			}
			return (EParamsPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TEnergyFishState StateType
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

	public static IEnergyFishParams GetRootAsIEnergyFishParams(ByteBuffer _bb)
	{
		return GetRootAsIEnergyFishParams(_bb, default);
	}

	public static IEnergyFishParams GetRootAsIEnergyFishParams(ByteBuffer _bb, IEnergyFishParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnergyFishParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? State<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEnergyFishFollowState StateAsIEnergyFishFollowState()
	{
		return this.State<IEnergyFishFollowState>().Value;
	}

	public IEnergyFishSplineState StateAsIEnergyFishSplineState()
	{
		return this.State<IEnergyFishSplineState>().Value;
	}

	public static Offset<IEnergyFishParams> CreateIEnergyFishParams(FlatBufferBuilder builder, EParamsPreset Type = EParamsPreset.Decal, TEnergyFishState State_type = TEnergyFishState.NONE, int StateOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddState(builder, StateOffset);
		AddStateType(builder, State_type);
		AddType(builder, Type);
		return EndIEnergyFishParams(builder);
	}

	public static void StartIEnergyFishParams(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EParamsPreset type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStateType(FlatBufferBuilder builder, TEnergyFishState stateType)
	{
		builder.AddByte(1, (byte)stateType, (byte)0);
	}

	public static void AddState(FlatBufferBuilder builder, int stateOffset)
	{
		builder.AddOffset(2, stateOffset, 0);
	}

	public static Offset<IEnergyFishParams> EndIEnergyFishParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnergyFishParams>(builder.EndTable());
	}

	public IEnergyFishParamsT UnPack()
	{
		IEnergyFishParamsT energyFishParamsT = new IEnergyFishParamsT();
		UnPackTo(energyFishParamsT);
		return energyFishParamsT;
	}

	public void UnPackTo(IEnergyFishParamsT _o)
	{
		_o.Type = Type;
		_o.State = new TEnergyFishStateUnion();
		_o.State.Type = StateType;
		switch (StateType)
		{
		case TEnergyFishState.IEnergyFishFollowState:
			_o.State.Value = (this.State<IEnergyFishFollowState>().HasValue ? this.State<IEnergyFishFollowState>().Value.UnPack() : null);
			break;
		case TEnergyFishState.IEnergyFishSplineState:
			_o.State.Value = (this.State<IEnergyFishSplineState>().HasValue ? this.State<IEnergyFishSplineState>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IEnergyFishParams> Pack(FlatBufferBuilder builder, IEnergyFishParamsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TEnergyFishState state_type = ((_o.State != null) ? _o.State.Type : TEnergyFishState.NONE);
		int stateOffset = ((_o.State != null) ? TEnergyFishStateUnion.Pack(builder, _o.State) : 0);
		return CreateIEnergyFishParams(builder, _o.Type, state_type, stateOffset);
	}
}
