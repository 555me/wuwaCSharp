using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDynamicSettlementConfig_UnionUnion
{
	public IDynamicSettlementConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IDynamicSettlementConfig_UnionUnion()
	{
		Type = IDynamicSettlementConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDynamicSettlementConfigT AsIDynamicSettlementConfig()
	{
		return As<IDynamicSettlementConfigT>();
	}

	public static IDynamicSettlementConfig_UnionUnion FromIDynamicSettlementConfig(IDynamicSettlementConfigT _idynamicsettlementconfig)
	{
		return new IDynamicSettlementConfig_UnionUnion
		{
			Type = IDynamicSettlementConfig_Union.IDynamicSettlementConfig,
			Value = _idynamicsettlementconfig
		};
	}

	public IBattleSettlementT AsIBattleSettlement()
	{
		return As<IBattleSettlementT>();
	}

	public static IDynamicSettlementConfig_UnionUnion FromIBattleSettlement(IBattleSettlementT _ibattlesettlement)
	{
		return new IDynamicSettlementConfig_UnionUnion
		{
			Type = IDynamicSettlementConfig_Union.IBattleSettlement,
			Value = _ibattlesettlement
		};
	}

	public ISoaringChallengeSettlementT AsISoaringChallengeSettlement()
	{
		return As<ISoaringChallengeSettlementT>();
	}

	public static IDynamicSettlementConfig_UnionUnion FromISoaringChallengeSettlement(ISoaringChallengeSettlementT _isoaringchallengesettlement)
	{
		return new IDynamicSettlementConfig_UnionUnion
		{
			Type = IDynamicSettlementConfig_Union.ISoaringChallengeSettlement,
			Value = _isoaringchallengesettlement
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDynamicSettlementConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDynamicSettlementConfig_Union.IDynamicSettlementConfig => IDynamicSettlementConfig.Pack(builder, _o.AsIDynamicSettlementConfig()).Value, 
			IDynamicSettlementConfig_Union.IBattleSettlement => IBattleSettlement.Pack(builder, _o.AsIBattleSettlement()).Value, 
			IDynamicSettlementConfig_Union.ISoaringChallengeSettlement => ISoaringChallengeSettlement.Pack(builder, _o.AsISoaringChallengeSettlement()).Value, 
			_ => 0, 
		};
	}
}
