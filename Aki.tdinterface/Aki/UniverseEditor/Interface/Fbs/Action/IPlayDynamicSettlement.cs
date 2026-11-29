using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayDynamicSettlement : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TDynamicSettlementConfig DynamicSettlementConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TDynamicSettlementConfig.NONE;
			}
			return (TDynamicSettlementConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayDynamicSettlement GetRootAsIPlayDynamicSettlement(ByteBuffer _bb)
	{
		return GetRootAsIPlayDynamicSettlement(_bb, default);
	}

	public static IPlayDynamicSettlement GetRootAsIPlayDynamicSettlement(ByteBuffer _bb, IPlayDynamicSettlement obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayDynamicSettlement __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DynamicSettlementConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBattleSettlement DynamicSettlementConfigAsIBattleSettlement()
	{
		return this.DynamicSettlementConfig<IBattleSettlement>().Value;
	}

	public ISoaringChallengeSettlement DynamicSettlementConfigAsISoaringChallengeSettlement()
	{
		return this.DynamicSettlementConfig<ISoaringChallengeSettlement>().Value;
	}

	public static Offset<IPlayDynamicSettlement> CreateIPlayDynamicSettlement(FlatBufferBuilder builder, TDynamicSettlementConfig DynamicSettlementConfig_type = TDynamicSettlementConfig.NONE, int DynamicSettlementConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDynamicSettlementConfig(builder, DynamicSettlementConfigOffset);
		AddDynamicSettlementConfigType(builder, DynamicSettlementConfig_type);
		return EndIPlayDynamicSettlement(builder);
	}

	public static void StartIPlayDynamicSettlement(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddDynamicSettlementConfigType(FlatBufferBuilder builder, TDynamicSettlementConfig dynamicSettlementConfigType)
	{
		builder.AddByte(0, (byte)dynamicSettlementConfigType, (byte)0);
	}

	public static void AddDynamicSettlementConfig(FlatBufferBuilder builder, int dynamicSettlementConfigOffset)
	{
		builder.AddOffset(1, dynamicSettlementConfigOffset, 0);
	}

	public static Offset<IPlayDynamicSettlement> EndIPlayDynamicSettlement(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayDynamicSettlement>(builder.EndTable());
	}

	public IPlayDynamicSettlementT UnPack()
	{
		IPlayDynamicSettlementT playDynamicSettlementT = new IPlayDynamicSettlementT();
		UnPackTo(playDynamicSettlementT);
		return playDynamicSettlementT;
	}

	public void UnPackTo(IPlayDynamicSettlementT _o)
	{
		_o.DynamicSettlementConfig = new TDynamicSettlementConfigUnion();
		_o.DynamicSettlementConfig.Type = DynamicSettlementConfigType;
		switch (DynamicSettlementConfigType)
		{
		case TDynamicSettlementConfig.IBattleSettlement:
			_o.DynamicSettlementConfig.Value = (this.DynamicSettlementConfig<IBattleSettlement>().HasValue ? this.DynamicSettlementConfig<IBattleSettlement>().Value.UnPack() : null);
			break;
		case TDynamicSettlementConfig.ISoaringChallengeSettlement:
			_o.DynamicSettlementConfig.Value = (this.DynamicSettlementConfig<ISoaringChallengeSettlement>().HasValue ? this.DynamicSettlementConfig<ISoaringChallengeSettlement>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IPlayDynamicSettlement> Pack(FlatBufferBuilder builder, IPlayDynamicSettlementT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TDynamicSettlementConfig dynamicSettlementConfig_type = ((_o.DynamicSettlementConfig != null) ? _o.DynamicSettlementConfig.Type : TDynamicSettlementConfig.NONE);
		int dynamicSettlementConfigOffset = ((_o.DynamicSettlementConfig != null) ? TDynamicSettlementConfigUnion.Pack(builder, _o.DynamicSettlementConfig) : 0);
		return CreateIPlayDynamicSettlement(builder, dynamicSettlementConfig_type, dynamicSettlementConfigOffset);
	}
}
