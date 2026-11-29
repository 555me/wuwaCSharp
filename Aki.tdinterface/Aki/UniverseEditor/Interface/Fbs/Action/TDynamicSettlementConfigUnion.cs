using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TDynamicSettlementConfigUnion
{
	public TDynamicSettlementConfig Type { get; set; }

	public object Value { get; set; }

	public TDynamicSettlementConfigUnion()
	{
		Type = TDynamicSettlementConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBattleSettlementT AsIBattleSettlement()
	{
		return As<IBattleSettlementT>();
	}

	public static TDynamicSettlementConfigUnion FromIBattleSettlement(IBattleSettlementT _ibattlesettlement)
	{
		return new TDynamicSettlementConfigUnion
		{
			Type = TDynamicSettlementConfig.IBattleSettlement,
			Value = _ibattlesettlement
		};
	}

	public ISoaringChallengeSettlementT AsISoaringChallengeSettlement()
	{
		return As<ISoaringChallengeSettlementT>();
	}

	public static TDynamicSettlementConfigUnion FromISoaringChallengeSettlement(ISoaringChallengeSettlementT _isoaringchallengesettlement)
	{
		return new TDynamicSettlementConfigUnion
		{
			Type = TDynamicSettlementConfig.ISoaringChallengeSettlement,
			Value = _isoaringchallengesettlement
		};
	}

	public static int Pack(FlatBufferBuilder builder, TDynamicSettlementConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TDynamicSettlementConfig.IBattleSettlement => IBattleSettlement.Pack(builder, _o.AsIBattleSettlement()).Value, 
			TDynamicSettlementConfig.ISoaringChallengeSettlement => ISoaringChallengeSettlement.Pack(builder, _o.AsISoaringChallengeSettlement()).Value, 
			_ => 0, 
		};
	}
}
