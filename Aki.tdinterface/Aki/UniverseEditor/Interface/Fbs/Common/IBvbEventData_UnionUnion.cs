using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbEventData_UnionUnion
{
	public IBvbEventData_Union Type { get; set; }

	public object Value { get; set; }

	public IBvbEventData_UnionUnion()
	{
		Type = IBvbEventData_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBvbEventDataT AsIBvbEventData()
	{
		return As<IBvbEventDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbEventData(IBvbEventDataT _ibvbeventdata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbEventData,
			Value = _ibvbeventdata
		};
	}

	public IBvbAiEvolutionDataT AsIBvbAiEvolutionData()
	{
		return As<IBvbAiEvolutionDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiEvolutionData(IBvbAiEvolutionDataT _ibvbaievolutiondata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiEvolutionData,
			Value = _ibvbaievolutiondata
		};
	}

	public IBvbAiDeployDataT AsIBvbAiDeployData()
	{
		return As<IBvbAiDeployDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiDeployData(IBvbAiDeployDataT _ibvbaideploydata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiDeployData,
			Value = _ibvbaideploydata
		};
	}

	public IBvbAiChangeDataT AsIBvbAiChangeData()
	{
		return As<IBvbAiChangeDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiChangeData(IBvbAiChangeDataT _ibvbaichangedata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiChangeData,
			Value = _ibvbaichangedata
		};
	}

	public IBvbAiRecycleDataT AsIBvbAiRecycleData()
	{
		return As<IBvbAiRecycleDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiRecycleData(IBvbAiRecycleDataT _ibvbairecycledata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiRecycleData,
			Value = _ibvbairecycledata
		};
	}

	public IBvbAiRearrangeDataT AsIBvbAiRearrangeData()
	{
		return As<IBvbAiRearrangeDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiRearrangeData(IBvbAiRearrangeDataT _ibvbairearrangedata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiRearrangeData,
			Value = _ibvbairearrangedata
		};
	}

	public IBvbAiSwapDataT AsIBvbAiSwapData()
	{
		return As<IBvbAiSwapDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiSwapData(IBvbAiSwapDataT _ibvbaiswapdata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiSwapData,
			Value = _ibvbaiswapdata
		};
	}

	public IBvbAiDiscardDataT AsIBvbAiDiscardData()
	{
		return As<IBvbAiDiscardDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiDiscardData(IBvbAiDiscardDataT _ibvbaidiscarddata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiDiscardData,
			Value = _ibvbaidiscarddata
		};
	}

	public IBvbAiGetBestDeployDataT AsIBvbAiGetBestDeployData()
	{
		return As<IBvbAiGetBestDeployDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiGetBestDeployData(IBvbAiGetBestDeployDataT _ibvbaigetbestdeploydata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiGetBestDeployData,
			Value = _ibvbaigetbestdeploydata
		};
	}

	public IBvbAiGetBestRearrangeDataT AsIBvbAiGetBestRearrangeData()
	{
		return As<IBvbAiGetBestRearrangeDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiGetBestRearrangeData(IBvbAiGetBestRearrangeDataT _ibvbaigetbestrearrangedata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiGetBestRearrangeData,
			Value = _ibvbaigetbestrearrangedata
		};
	}

	public IBvbAiGetBestSwapDataT AsIBvbAiGetBestSwapData()
	{
		return As<IBvbAiGetBestSwapDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiGetBestSwapData(IBvbAiGetBestSwapDataT _ibvbaigetbestswapdata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiGetBestSwapData,
			Value = _ibvbaigetbestswapdata
		};
	}

	public IBvbAiGetBestReplaceDataT AsIBvbAiGetBestReplaceData()
	{
		return As<IBvbAiGetBestReplaceDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiGetBestReplaceData(IBvbAiGetBestReplaceDataT _ibvbaigetbestreplacedata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiGetBestReplaceData,
			Value = _ibvbaigetbestreplacedata
		};
	}

	public IBvbAiDiscardForEnergyAndActDataT AsIBvbAiDiscardForEnergyAndActData()
	{
		return As<IBvbAiDiscardForEnergyAndActDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiDiscardForEnergyAndActData(IBvbAiDiscardForEnergyAndActDataT _ibvbaidiscardforenergyandactdata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiDiscardForEnergyAndActData,
			Value = _ibvbaidiscardforenergyandactdata
		};
	}

	public IBvbAiTurnEndDataT AsIBvbAiTurnEndData()
	{
		return As<IBvbAiTurnEndDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiTurnEndData(IBvbAiTurnEndDataT _ibvbaiturnenddata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiTurnEndData,
			Value = _ibvbaiturnenddata
		};
	}

	public IBvbStartAiDataT AsIBvbStartAiData()
	{
		return As<IBvbStartAiDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbStartAiData(IBvbStartAiDataT _ibvbstartaidata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbStartAiData,
			Value = _ibvbstartaidata
		};
	}

	public IBvbStartBattleDataT AsIBvbStartBattleData()
	{
		return As<IBvbStartBattleDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbStartBattleData(IBvbStartBattleDataT _ibvbstartbattledata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbStartBattleData,
			Value = _ibvbstartbattledata
		};
	}

	public IBvbEnableHatredDataT AsIBvbEnableHatredData()
	{
		return As<IBvbEnableHatredDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbEnableHatredData(IBvbEnableHatredDataT _ibvbenablehatreddata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbEnableHatredData,
			Value = _ibvbenablehatreddata
		};
	}

	public IBvbStartRoundDataT AsIBvbStartRoundData()
	{
		return As<IBvbStartRoundDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbStartRoundData(IBvbStartRoundDataT _ibvbstartrounddata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbStartRoundData,
			Value = _ibvbstartrounddata
		};
	}

	public IBvbBurnBuffTimeUpDataT AsIBvbBurnBuffTimeUpData()
	{
		return As<IBvbBurnBuffTimeUpDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbBurnBuffTimeUpData(IBvbBurnBuffTimeUpDataT _ibvbburnbufftimeupdata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbBurnBuffTimeUpData,
			Value = _ibvbburnbufftimeupdata
		};
	}

	public IBvbWaitForGameBeginDataT AsIBvbWaitForGameBeginData()
	{
		return As<IBvbWaitForGameBeginDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbWaitForGameBeginData(IBvbWaitForGameBeginDataT _ibvbwaitforgamebegindata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbWaitForGameBeginData,
			Value = _ibvbwaitforgamebegindata
		};
	}

	public IBvbPlayerTurnStartDataT AsIBvbPlayerTurnStartData()
	{
		return As<IBvbPlayerTurnStartDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbPlayerTurnStartData(IBvbPlayerTurnStartDataT _ibvbplayerturnstartdata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbPlayerTurnStartData,
			Value = _ibvbplayerturnstartdata
		};
	}

	public IBvbPlayerTurnEndDataT AsIBvbPlayerTurnEndData()
	{
		return As<IBvbPlayerTurnEndDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbPlayerTurnEndData(IBvbPlayerTurnEndDataT _ibvbplayerturnenddata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbPlayerTurnEndData,
			Value = _ibvbplayerturnenddata
		};
	}

	public IBvbAiBattleWinDataT AsIBvbAiBattleWinData()
	{
		return As<IBvbAiBattleWinDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbAiBattleWinData(IBvbAiBattleWinDataT _ibvbaibattlewindata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbAiBattleWinData,
			Value = _ibvbaibattlewindata
		};
	}

	public IBvbPlayerBattleWinDataT AsIBvbPlayerBattleWinData()
	{
		return As<IBvbPlayerBattleWinDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbPlayerBattleWinData(IBvbPlayerBattleWinDataT _ibvbplayerbattlewindata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbPlayerBattleWinData,
			Value = _ibvbplayerbattlewindata
		};
	}

	public IBvbSelectCardsEndDataT AsIBvbSelectCardsEndData()
	{
		return As<IBvbSelectCardsEndDataT>();
	}

	public static IBvbEventData_UnionUnion FromIBvbSelectCardsEndData(IBvbSelectCardsEndDataT _ibvbselectcardsenddata)
	{
		return new IBvbEventData_UnionUnion
		{
			Type = IBvbEventData_Union.IBvbSelectCardsEndData,
			Value = _ibvbselectcardsenddata
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBvbEventData_UnionUnion _o)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBvbEventData_Union.IBvbEventData => IBvbEventData.Pack(builder, _o.AsIBvbEventData()).Value, 
			IBvbEventData_Union.IBvbAiEvolutionData => IBvbAiEvolutionData.Pack(builder, _o.AsIBvbAiEvolutionData()).Value, 
			IBvbEventData_Union.IBvbAiDeployData => IBvbAiDeployData.Pack(builder, _o.AsIBvbAiDeployData()).Value, 
			IBvbEventData_Union.IBvbAiChangeData => IBvbAiChangeData.Pack(builder, _o.AsIBvbAiChangeData()).Value, 
			IBvbEventData_Union.IBvbAiRecycleData => IBvbAiRecycleData.Pack(builder, _o.AsIBvbAiRecycleData()).Value, 
			IBvbEventData_Union.IBvbAiRearrangeData => IBvbAiRearrangeData.Pack(builder, _o.AsIBvbAiRearrangeData()).Value, 
			IBvbEventData_Union.IBvbAiSwapData => IBvbAiSwapData.Pack(builder, _o.AsIBvbAiSwapData()).Value, 
			IBvbEventData_Union.IBvbAiDiscardData => IBvbAiDiscardData.Pack(builder, _o.AsIBvbAiDiscardData()).Value, 
			IBvbEventData_Union.IBvbAiGetBestDeployData => IBvbAiGetBestDeployData.Pack(builder, _o.AsIBvbAiGetBestDeployData()).Value, 
			IBvbEventData_Union.IBvbAiGetBestRearrangeData => IBvbAiGetBestRearrangeData.Pack(builder, _o.AsIBvbAiGetBestRearrangeData()).Value, 
			IBvbEventData_Union.IBvbAiGetBestSwapData => IBvbAiGetBestSwapData.Pack(builder, _o.AsIBvbAiGetBestSwapData()).Value, 
			IBvbEventData_Union.IBvbAiGetBestReplaceData => IBvbAiGetBestReplaceData.Pack(builder, _o.AsIBvbAiGetBestReplaceData()).Value, 
			IBvbEventData_Union.IBvbAiDiscardForEnergyAndActData => IBvbAiDiscardForEnergyAndActData.Pack(builder, _o.AsIBvbAiDiscardForEnergyAndActData()).Value, 
			IBvbEventData_Union.IBvbAiTurnEndData => IBvbAiTurnEndData.Pack(builder, _o.AsIBvbAiTurnEndData()).Value, 
			IBvbEventData_Union.IBvbStartAiData => IBvbStartAiData.Pack(builder, _o.AsIBvbStartAiData()).Value, 
			IBvbEventData_Union.IBvbStartBattleData => IBvbStartBattleData.Pack(builder, _o.AsIBvbStartBattleData()).Value, 
			IBvbEventData_Union.IBvbEnableHatredData => IBvbEnableHatredData.Pack(builder, _o.AsIBvbEnableHatredData()).Value, 
			IBvbEventData_Union.IBvbStartRoundData => IBvbStartRoundData.Pack(builder, _o.AsIBvbStartRoundData()).Value, 
			IBvbEventData_Union.IBvbBurnBuffTimeUpData => IBvbBurnBuffTimeUpData.Pack(builder, _o.AsIBvbBurnBuffTimeUpData()).Value, 
			IBvbEventData_Union.IBvbWaitForGameBeginData => IBvbWaitForGameBeginData.Pack(builder, _o.AsIBvbWaitForGameBeginData()).Value, 
			IBvbEventData_Union.IBvbPlayerTurnStartData => IBvbPlayerTurnStartData.Pack(builder, _o.AsIBvbPlayerTurnStartData()).Value, 
			IBvbEventData_Union.IBvbPlayerTurnEndData => IBvbPlayerTurnEndData.Pack(builder, _o.AsIBvbPlayerTurnEndData()).Value, 
			IBvbEventData_Union.IBvbAiBattleWinData => IBvbAiBattleWinData.Pack(builder, _o.AsIBvbAiBattleWinData()).Value, 
			IBvbEventData_Union.IBvbPlayerBattleWinData => IBvbPlayerBattleWinData.Pack(builder, _o.AsIBvbPlayerBattleWinData()).Value, 
			IBvbEventData_Union.IBvbSelectCardsEndData => IBvbSelectCardsEndData.Pack(builder, _o.AsIBvbSelectCardsEndData()).Value, 
			_ => 0, 
		};
	}
}
