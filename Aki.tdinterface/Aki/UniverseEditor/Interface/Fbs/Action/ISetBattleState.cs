using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetBattleState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TStateOption StateOptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TStateOption.NONE;
			}
			return (TStateOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetBattleState GetRootAsISetBattleState(ByteBuffer _bb)
	{
		return GetRootAsISetBattleState(_bb, default);
	}

	public static ISetBattleState GetRootAsISetBattleState(ByteBuffer _bb, ISetBattleState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetBattleState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StateOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public INotifyMonsterPerception StateOptionAsINotifyMonsterPerception()
	{
		return this.StateOption<INotifyMonsterPerception>().Value;
	}

	public INotifyMonsterPlayStandbyTags StateOptionAsINotifyMonsterPlayStandbyTags()
	{
		return this.StateOption<INotifyMonsterPlayStandbyTags>().Value;
	}

	public ISetBattleTag StateOptionAsISetBattleTag()
	{
		return this.StateOption<ISetBattleTag>().Value;
	}

	public static Offset<ISetBattleState> CreateISetBattleState(FlatBufferBuilder builder, TStateOption StateOption_type = TStateOption.NONE, int StateOptionOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStateOption(builder, StateOptionOffset);
		AddStateOptionType(builder, StateOption_type);
		return EndISetBattleState(builder);
	}

	public static void StartISetBattleState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddStateOptionType(FlatBufferBuilder builder, TStateOption stateOptionType)
	{
		builder.AddByte(0, (byte)stateOptionType, (byte)0);
	}

	public static void AddStateOption(FlatBufferBuilder builder, int stateOptionOffset)
	{
		builder.AddOffset(1, stateOptionOffset, 0);
	}

	public static Offset<ISetBattleState> EndISetBattleState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetBattleState>(builder.EndTable());
	}

	public ISetBattleStateT UnPack()
	{
		ISetBattleStateT setBattleStateT = new ISetBattleStateT();
		UnPackTo(setBattleStateT);
		return setBattleStateT;
	}

	public void UnPackTo(ISetBattleStateT _o)
	{
		_o.StateOption = new TStateOptionUnion();
		_o.StateOption.Type = StateOptionType;
		switch (StateOptionType)
		{
		case TStateOption.INotifyMonsterPerception:
			_o.StateOption.Value = (this.StateOption<INotifyMonsterPerception>().HasValue ? this.StateOption<INotifyMonsterPerception>().Value.UnPack() : null);
			break;
		case TStateOption.INotifyMonsterPlayStandbyTags:
			_o.StateOption.Value = (this.StateOption<INotifyMonsterPlayStandbyTags>().HasValue ? this.StateOption<INotifyMonsterPlayStandbyTags>().Value.UnPack() : null);
			break;
		case TStateOption.ISetBattleTag:
			_o.StateOption.Value = (this.StateOption<ISetBattleTag>().HasValue ? this.StateOption<ISetBattleTag>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISetBattleState> Pack(FlatBufferBuilder builder, ISetBattleStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TStateOption stateOption_type = ((_o.StateOption != null) ? _o.StateOption.Type : TStateOption.NONE);
		int stateOptionOffset = ((_o.StateOption != null) ? TStateOptionUnion.Pack(builder, _o.StateOption) : 0);
		return CreateISetBattleState(builder, stateOption_type, stateOptionOffset);
	}
}
