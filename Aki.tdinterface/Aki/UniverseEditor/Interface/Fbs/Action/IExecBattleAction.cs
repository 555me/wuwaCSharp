using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExecBattleAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TExecBattleOption BattleOptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TExecBattleOption.NONE;
			}
			return (TExecBattleOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExecBattleAction GetRootAsIExecBattleAction(ByteBuffer _bb)
	{
		return GetRootAsIExecBattleAction(_bb, default);
	}

	public static IExecBattleAction GetRootAsIExecBattleAction(ByteBuffer _bb, IExecBattleAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExecBattleAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? BattleOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAiAssistCharacterMoveToPoint BattleOptionAsIAiAssistCharacterMoveToPoint()
	{
		return this.BattleOption<IAiAssistCharacterMoveToPoint>().Value;
	}

	public IAiAssistCharacterStopMoveToPoint BattleOptionAsIAiAssistCharacterStopMoveToPoint()
	{
		return this.BattleOption<IAiAssistCharacterStopMoveToPoint>().Value;
	}

	public IExitMonsterMoveTarget BattleOptionAsIExitMonsterMoveTarget()
	{
		return this.BattleOption<IExitMonsterMoveTarget>().Value;
	}

	public IExitMonsterMoveWithSpline BattleOptionAsIExitMonsterMoveWithSpline()
	{
		return this.BattleOption<IExitMonsterMoveWithSpline>().Value;
	}

	public ISendBattleEvents BattleOptionAsISendBattleEvents()
	{
		return this.BattleOption<ISendBattleEvents>().Value;
	}

	public ISendBattleEventsForMonsterSummon BattleOptionAsISendBattleEventsForMonsterSummon()
	{
		return this.BattleOption<ISendBattleEventsForMonsterSummon>().Value;
	}

	public ISetBattleTags BattleOptionAsISetBattleTags()
	{
		return this.BattleOption<ISetBattleTags>().Value;
	}

	public ISetMonsterMoveTarget BattleOptionAsISetMonsterMoveTarget()
	{
		return this.BattleOption<ISetMonsterMoveTarget>().Value;
	}

	public ISetMonsterMoveWithSpline BattleOptionAsISetMonsterMoveWithSpline()
	{
		return this.BattleOption<ISetMonsterMoveWithSpline>().Value;
	}

	public static Offset<IExecBattleAction> CreateIExecBattleAction(FlatBufferBuilder builder, TExecBattleOption BattleOption_type = TExecBattleOption.NONE, int BattleOptionOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBattleOption(builder, BattleOptionOffset);
		AddBattleOptionType(builder, BattleOption_type);
		return EndIExecBattleAction(builder);
	}

	public static void StartIExecBattleAction(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddBattleOptionType(FlatBufferBuilder builder, TExecBattleOption battleOptionType)
	{
		builder.AddByte(0, (byte)battleOptionType, (byte)0);
	}

	public static void AddBattleOption(FlatBufferBuilder builder, int battleOptionOffset)
	{
		builder.AddOffset(1, battleOptionOffset, 0);
	}

	public static Offset<IExecBattleAction> EndIExecBattleAction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExecBattleAction>(builder.EndTable());
	}

	public IExecBattleActionT UnPack()
	{
		IExecBattleActionT execBattleActionT = new IExecBattleActionT();
		UnPackTo(execBattleActionT);
		return execBattleActionT;
	}

	public void UnPackTo(IExecBattleActionT _o)
	{
		_o.BattleOption = new TExecBattleOptionUnion();
		_o.BattleOption.Type = BattleOptionType;
		switch (BattleOptionType)
		{
		case TExecBattleOption.IAiAssistCharacterMoveToPoint:
			_o.BattleOption.Value = (this.BattleOption<IAiAssistCharacterMoveToPoint>().HasValue ? this.BattleOption<IAiAssistCharacterMoveToPoint>().Value.UnPack() : null);
			break;
		case TExecBattleOption.IAiAssistCharacterStopMoveToPoint:
			_o.BattleOption.Value = (this.BattleOption<IAiAssistCharacterStopMoveToPoint>().HasValue ? this.BattleOption<IAiAssistCharacterStopMoveToPoint>().Value.UnPack() : null);
			break;
		case TExecBattleOption.IExitMonsterMoveTarget:
			_o.BattleOption.Value = (this.BattleOption<IExitMonsterMoveTarget>().HasValue ? this.BattleOption<IExitMonsterMoveTarget>().Value.UnPack() : null);
			break;
		case TExecBattleOption.IExitMonsterMoveWithSpline:
			_o.BattleOption.Value = (this.BattleOption<IExitMonsterMoveWithSpline>().HasValue ? this.BattleOption<IExitMonsterMoveWithSpline>().Value.UnPack() : null);
			break;
		case TExecBattleOption.ISendBattleEvents:
			_o.BattleOption.Value = (this.BattleOption<ISendBattleEvents>().HasValue ? this.BattleOption<ISendBattleEvents>().Value.UnPack() : null);
			break;
		case TExecBattleOption.ISendBattleEventsForMonsterSummon:
			_o.BattleOption.Value = (this.BattleOption<ISendBattleEventsForMonsterSummon>().HasValue ? this.BattleOption<ISendBattleEventsForMonsterSummon>().Value.UnPack() : null);
			break;
		case TExecBattleOption.ISetBattleTags:
			_o.BattleOption.Value = (this.BattleOption<ISetBattleTags>().HasValue ? this.BattleOption<ISetBattleTags>().Value.UnPack() : null);
			break;
		case TExecBattleOption.ISetMonsterMoveTarget:
			_o.BattleOption.Value = (this.BattleOption<ISetMonsterMoveTarget>().HasValue ? this.BattleOption<ISetMonsterMoveTarget>().Value.UnPack() : null);
			break;
		case TExecBattleOption.ISetMonsterMoveWithSpline:
			_o.BattleOption.Value = (this.BattleOption<ISetMonsterMoveWithSpline>().HasValue ? this.BattleOption<ISetMonsterMoveWithSpline>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IExecBattleAction> Pack(FlatBufferBuilder builder, IExecBattleActionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TExecBattleOption battleOption_type = ((_o.BattleOption != null) ? _o.BattleOption.Type : TExecBattleOption.NONE);
		int battleOptionOffset = ((_o.BattleOption != null) ? TExecBattleOptionUnion.Pack(builder, _o.BattleOption) : 0);
		return CreateIExecBattleAction(builder, battleOption_type, battleOptionOffset);
	}
}
