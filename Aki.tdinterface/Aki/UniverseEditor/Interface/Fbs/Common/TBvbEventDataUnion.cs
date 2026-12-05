using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TBvbEventDataUnion
{
	public TBvbEventData Type { get; set; }

	public object Value { get; set; }

	public TBvbEventDataUnion()
	{
		Type = TBvbEventData.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBvbAiBattleWinDataT AsIBvbAiBattleWinData()
	{
		return As<IBvbAiBattleWinDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiBattleWinData(IBvbAiBattleWinDataT _ibvbaibattlewindata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiBattleWinData,
			Value = _ibvbaibattlewindata
		};
	}

	public IBvbAiChangeDataT AsIBvbAiChangeData()
	{
		return As<IBvbAiChangeDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiChangeData(IBvbAiChangeDataT _ibvbaichangedata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiChangeData,
			Value = _ibvbaichangedata
		};
	}

	public IBvbAiDeployDataT AsIBvbAiDeployData()
	{
		return As<IBvbAiDeployDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiDeployData(IBvbAiDeployDataT _ibvbaideploydata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiDeployData,
			Value = _ibvbaideploydata
		};
	}

	public IBvbAiDiscardDataT AsIBvbAiDiscardData()
	{
		return As<IBvbAiDiscardDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiDiscardData(IBvbAiDiscardDataT _ibvbaidiscarddata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiDiscardData,
			Value = _ibvbaidiscarddata
		};
	}

	public IBvbAiDiscardForEnergyAndActDataT AsIBvbAiDiscardForEnergyAndActData()
	{
		return As<IBvbAiDiscardForEnergyAndActDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiDiscardForEnergyAndActData(IBvbAiDiscardForEnergyAndActDataT _ibvbaidiscardforenergyandactdata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiDiscardForEnergyAndActData,
			Value = _ibvbaidiscardforenergyandactdata
		};
	}

	public IBvbAiEvolutionDataT AsIBvbAiEvolutionData()
	{
		return As<IBvbAiEvolutionDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiEvolutionData(IBvbAiEvolutionDataT _ibvbaievolutiondata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiEvolutionData,
			Value = _ibvbaievolutiondata
		};
	}

	public IBvbAiGetBestDeployDataT AsIBvbAiGetBestDeployData()
	{
		return As<IBvbAiGetBestDeployDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiGetBestDeployData(IBvbAiGetBestDeployDataT _ibvbaigetbestdeploydata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiGetBestDeployData,
			Value = _ibvbaigetbestdeploydata
		};
	}

	public IBvbAiGetBestRearrangeDataT AsIBvbAiGetBestRearrangeData()
	{
		return As<IBvbAiGetBestRearrangeDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiGetBestRearrangeData(IBvbAiGetBestRearrangeDataT _ibvbaigetbestrearrangedata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiGetBestRearrangeData,
			Value = _ibvbaigetbestrearrangedata
		};
	}

	public IBvbAiGetBestReplaceDataT AsIBvbAiGetBestReplaceData()
	{
		return As<IBvbAiGetBestReplaceDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiGetBestReplaceData(IBvbAiGetBestReplaceDataT _ibvbaigetbestreplacedata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiGetBestReplaceData,
			Value = _ibvbaigetbestreplacedata
		};
	}

	public IBvbAiGetBestSwapDataT AsIBvbAiGetBestSwapData()
	{
		return As<IBvbAiGetBestSwapDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiGetBestSwapData(IBvbAiGetBestSwapDataT _ibvbaigetbestswapdata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiGetBestSwapData,
			Value = _ibvbaigetbestswapdata
		};
	}

	public IBvbAiRearrangeDataT AsIBvbAiRearrangeData()
	{
		return As<IBvbAiRearrangeDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiRearrangeData(IBvbAiRearrangeDataT _ibvbairearrangedata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiRearrangeData,
			Value = _ibvbairearrangedata
		};
	}

	public IBvbAiRecycleDataT AsIBvbAiRecycleData()
	{
		return As<IBvbAiRecycleDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiRecycleData(IBvbAiRecycleDataT _ibvbairecycledata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiRecycleData,
			Value = _ibvbairecycledata
		};
	}

	public IBvbAiSwapDataT AsIBvbAiSwapData()
	{
		return As<IBvbAiSwapDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiSwapData(IBvbAiSwapDataT _ibvbaiswapdata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiSwapData,
			Value = _ibvbaiswapdata
		};
	}

	public IBvbAiTurnEndDataT AsIBvbAiTurnEndData()
	{
		return As<IBvbAiTurnEndDataT>();
	}

	public static TBvbEventDataUnion FromIBvbAiTurnEndData(IBvbAiTurnEndDataT _ibvbaiturnenddata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbAiTurnEndData,
			Value = _ibvbaiturnenddata
		};
	}

	public IBvbBurnBuffTimeUpDataT AsIBvbBurnBuffTimeUpData()
	{
		return As<IBvbBurnBuffTimeUpDataT>();
	}

	public static TBvbEventDataUnion FromIBvbBurnBuffTimeUpData(IBvbBurnBuffTimeUpDataT _ibvbburnbufftimeupdata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbBurnBuffTimeUpData,
			Value = _ibvbburnbufftimeupdata
		};
	}

	public IBvbEnableHatredDataT AsIBvbEnableHatredData()
	{
		return As<IBvbEnableHatredDataT>();
	}

	public static TBvbEventDataUnion FromIBvbEnableHatredData(IBvbEnableHatredDataT _ibvbenablehatreddata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbEnableHatredData,
			Value = _ibvbenablehatreddata
		};
	}

	public IBvbPlayerBattleWinDataT AsIBvbPlayerBattleWinData()
	{
		return As<IBvbPlayerBattleWinDataT>();
	}

	public static TBvbEventDataUnion FromIBvbPlayerBattleWinData(IBvbPlayerBattleWinDataT _ibvbplayerbattlewindata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbPlayerBattleWinData,
			Value = _ibvbplayerbattlewindata
		};
	}

	public IBvbPlayerTurnEndDataT AsIBvbPlayerTurnEndData()
	{
		return As<IBvbPlayerTurnEndDataT>();
	}

	public static TBvbEventDataUnion FromIBvbPlayerTurnEndData(IBvbPlayerTurnEndDataT _ibvbplayerturnenddata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbPlayerTurnEndData,
			Value = _ibvbplayerturnenddata
		};
	}

	public IBvbPlayerTurnStartDataT AsIBvbPlayerTurnStartData()
	{
		return As<IBvbPlayerTurnStartDataT>();
	}

	public static TBvbEventDataUnion FromIBvbPlayerTurnStartData(IBvbPlayerTurnStartDataT _ibvbplayerturnstartdata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbPlayerTurnStartData,
			Value = _ibvbplayerturnstartdata
		};
	}

	public IBvbSelectCardsEndDataT AsIBvbSelectCardsEndData()
	{
		return As<IBvbSelectCardsEndDataT>();
	}

	public static TBvbEventDataUnion FromIBvbSelectCardsEndData(IBvbSelectCardsEndDataT _ibvbselectcardsenddata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbSelectCardsEndData,
			Value = _ibvbselectcardsenddata
		};
	}

	public IBvbStartAiDataT AsIBvbStartAiData()
	{
		return As<IBvbStartAiDataT>();
	}

	public static TBvbEventDataUnion FromIBvbStartAiData(IBvbStartAiDataT _ibvbstartaidata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbStartAiData,
			Value = _ibvbstartaidata
		};
	}

	public IBvbStartBattleDataT AsIBvbStartBattleData()
	{
		return As<IBvbStartBattleDataT>();
	}

	public static TBvbEventDataUnion FromIBvbStartBattleData(IBvbStartBattleDataT _ibvbstartbattledata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbStartBattleData,
			Value = _ibvbstartbattledata
		};
	}

	public IBvbStartRoundDataT AsIBvbStartRoundData()
	{
		return As<IBvbStartRoundDataT>();
	}

	public static TBvbEventDataUnion FromIBvbStartRoundData(IBvbStartRoundDataT _ibvbstartrounddata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbStartRoundData,
			Value = _ibvbstartrounddata
		};
	}

	public IBvbWaitForGameBeginDataT AsIBvbWaitForGameBeginData()
	{
		return As<IBvbWaitForGameBeginDataT>();
	}

	public static TBvbEventDataUnion FromIBvbWaitForGameBeginData(IBvbWaitForGameBeginDataT _ibvbwaitforgamebegindata)
	{
		return new TBvbEventDataUnion
		{
			Type = TBvbEventData.IBvbWaitForGameBeginData,
			Value = _ibvbwaitforgamebegindata
		};
	}

	public static int Pack(FlatBufferBuilder builder, TBvbEventDataUnion _o)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TBvbEventData.IBvbAiBattleWinData => IBvbAiBattleWinData.Pack(builder, _o.AsIBvbAiBattleWinData()).Value, 
			TBvbEventData.IBvbAiChangeData => IBvbAiChangeData.Pack(builder, _o.AsIBvbAiChangeData()).Value, 
			TBvbEventData.IBvbAiDeployData => IBvbAiDeployData.Pack(builder, _o.AsIBvbAiDeployData()).Value, 
			TBvbEventData.IBvbAiDiscardData => IBvbAiDiscardData.Pack(builder, _o.AsIBvbAiDiscardData()).Value, 
			TBvbEventData.IBvbAiDiscardForEnergyAndActData => IBvbAiDiscardForEnergyAndActData.Pack(builder, _o.AsIBvbAiDiscardForEnergyAndActData()).Value, 
			TBvbEventData.IBvbAiEvolutionData => IBvbAiEvolutionData.Pack(builder, _o.AsIBvbAiEvolutionData()).Value, 
			TBvbEventData.IBvbAiGetBestDeployData => IBvbAiGetBestDeployData.Pack(builder, _o.AsIBvbAiGetBestDeployData()).Value, 
			TBvbEventData.IBvbAiGetBestRearrangeData => IBvbAiGetBestRearrangeData.Pack(builder, _o.AsIBvbAiGetBestRearrangeData()).Value, 
			TBvbEventData.IBvbAiGetBestReplaceData => IBvbAiGetBestReplaceData.Pack(builder, _o.AsIBvbAiGetBestReplaceData()).Value, 
			TBvbEventData.IBvbAiGetBestSwapData => IBvbAiGetBestSwapData.Pack(builder, _o.AsIBvbAiGetBestSwapData()).Value, 
			TBvbEventData.IBvbAiRearrangeData => IBvbAiRearrangeData.Pack(builder, _o.AsIBvbAiRearrangeData()).Value, 
			TBvbEventData.IBvbAiRecycleData => IBvbAiRecycleData.Pack(builder, _o.AsIBvbAiRecycleData()).Value, 
			TBvbEventData.IBvbAiSwapData => IBvbAiSwapData.Pack(builder, _o.AsIBvbAiSwapData()).Value, 
			TBvbEventData.IBvbAiTurnEndData => IBvbAiTurnEndData.Pack(builder, _o.AsIBvbAiTurnEndData()).Value, 
			TBvbEventData.IBvbBurnBuffTimeUpData => IBvbBurnBuffTimeUpData.Pack(builder, _o.AsIBvbBurnBuffTimeUpData()).Value, 
			TBvbEventData.IBvbEnableHatredData => IBvbEnableHatredData.Pack(builder, _o.AsIBvbEnableHatredData()).Value, 
			TBvbEventData.IBvbPlayerBattleWinData => IBvbPlayerBattleWinData.Pack(builder, _o.AsIBvbPlayerBattleWinData()).Value, 
			TBvbEventData.IBvbPlayerTurnEndData => IBvbPlayerTurnEndData.Pack(builder, _o.AsIBvbPlayerTurnEndData()).Value, 
			TBvbEventData.IBvbPlayerTurnStartData => IBvbPlayerTurnStartData.Pack(builder, _o.AsIBvbPlayerTurnStartData()).Value, 
			TBvbEventData.IBvbSelectCardsEndData => IBvbSelectCardsEndData.Pack(builder, _o.AsIBvbSelectCardsEndData()).Value, 
			TBvbEventData.IBvbStartAiData => IBvbStartAiData.Pack(builder, _o.AsIBvbStartAiData()).Value, 
			TBvbEventData.IBvbStartBattleData => IBvbStartBattleData.Pack(builder, _o.AsIBvbStartBattleData()).Value, 
			TBvbEventData.IBvbStartRoundData => IBvbStartRoundData.Pack(builder, _o.AsIBvbStartRoundData()).Value, 
			TBvbEventData.IBvbWaitForGameBeginData => IBvbWaitForGameBeginData.Pack(builder, _o.AsIBvbWaitForGameBeginData()).Value, 
			_ => 0, 
		};
	}
}
