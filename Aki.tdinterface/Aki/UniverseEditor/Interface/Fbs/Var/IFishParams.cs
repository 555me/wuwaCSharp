using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IFishParams : IFlatbufferObject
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

	public TFishState StateType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TFishState.NONE;
			}
			return (TFishState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFishParams GetRootAsIFishParams(ByteBuffer _bb)
	{
		return GetRootAsIFishParams(_bb, default);
	}

	public static IFishParams GetRootAsIFishParams(ByteBuffer _bb, IFishParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFishParams __assign(int _i, ByteBuffer _bb)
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

	public IFishDestroyState StateAsIFishDestroyState()
	{
		return this.State<IFishDestroyState>().Value;
	}

	public IFishFollowState StateAsIFishFollowState()
	{
		return this.State<IFishFollowState>().Value;
	}

	public IFishIdleState StateAsIFishIdleState()
	{
		return this.State<IFishIdleState>().Value;
	}

	public IFishSplinePatrolState StateAsIFishSplinePatrolState()
	{
		return this.State<IFishSplinePatrolState>().Value;
	}

	public static Offset<IFishParams> CreateIFishParams(FlatBufferBuilder builder, EParamsPreset Type = EParamsPreset.Decal, TFishState State_type = TFishState.NONE, int StateOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddState(builder, StateOffset);
		AddStateType(builder, State_type);
		AddType(builder, Type);
		return EndIFishParams(builder);
	}

	public static void StartIFishParams(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EParamsPreset type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStateType(FlatBufferBuilder builder, TFishState stateType)
	{
		builder.AddByte(1, (byte)stateType, (byte)0);
	}

	public static void AddState(FlatBufferBuilder builder, int stateOffset)
	{
		builder.AddOffset(2, stateOffset, 0);
	}

	public static Offset<IFishParams> EndIFishParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFishParams>(builder.EndTable());
	}

	public IFishParamsT UnPack()
	{
		IFishParamsT fishParamsT = new IFishParamsT();
		UnPackTo(fishParamsT);
		return fishParamsT;
	}

	public void UnPackTo(IFishParamsT _o)
	{
		_o.Type = Type;
		_o.State = new TFishStateUnion();
		_o.State.Type = StateType;
		switch (StateType)
		{
		case TFishState.IFishDestroyState:
			_o.State.Value = (this.State<IFishDestroyState>().HasValue ? this.State<IFishDestroyState>().Value.UnPack() : null);
			break;
		case TFishState.IFishFollowState:
			_o.State.Value = (this.State<IFishFollowState>().HasValue ? this.State<IFishFollowState>().Value.UnPack() : null);
			break;
		case TFishState.IFishIdleState:
			_o.State.Value = (this.State<IFishIdleState>().HasValue ? this.State<IFishIdleState>().Value.UnPack() : null);
			break;
		case TFishState.IFishSplinePatrolState:
			_o.State.Value = (this.State<IFishSplinePatrolState>().HasValue ? this.State<IFishSplinePatrolState>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFishParams> Pack(FlatBufferBuilder builder, IFishParamsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TFishState state_type = ((_o.State != null) ? _o.State.Type : TFishState.NONE);
		int stateOffset = ((_o.State != null) ? TFishStateUnion.Pack(builder, _o.State) : 0);
		return CreateIFishParams(builder, _o.Type, state_type, stateOffset);
	}
}
