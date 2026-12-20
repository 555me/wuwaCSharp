using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBvbSendSystemEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TBvbEventData EventDataType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TBvbEventData.NONE;
			}
			return (TBvbEventData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IBvbSendSystemEvent GetRootAsIBvbSendSystemEvent(ByteBuffer _bb)
	{
		return GetRootAsIBvbSendSystemEvent(_bb, default);
	}

	public static IBvbSendSystemEvent GetRootAsIBvbSendSystemEvent(ByteBuffer _bb, IBvbSendSystemEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbSendSystemEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EventData<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBvbAiBattleWinData EventDataAsIBvbAiBattleWinData()
	{
		return this.EventData<IBvbAiBattleWinData>().Value;
	}

	public IBvbAiChangeData EventDataAsIBvbAiChangeData()
	{
		return this.EventData<IBvbAiChangeData>().Value;
	}

	public IBvbAiDeployData EventDataAsIBvbAiDeployData()
	{
		return this.EventData<IBvbAiDeployData>().Value;
	}

	public IBvbAiDiscardData EventDataAsIBvbAiDiscardData()
	{
		return this.EventData<IBvbAiDiscardData>().Value;
	}

	public IBvbAiDiscardForEnergyAndActData EventDataAsIBvbAiDiscardForEnergyAndActData()
	{
		return this.EventData<IBvbAiDiscardForEnergyAndActData>().Value;
	}

	public IBvbAiEvolutionData EventDataAsIBvbAiEvolutionData()
	{
		return this.EventData<IBvbAiEvolutionData>().Value;
	}

	public IBvbAiGetBestDeployData EventDataAsIBvbAiGetBestDeployData()
	{
		return this.EventData<IBvbAiGetBestDeployData>().Value;
	}

	public IBvbAiGetBestRearrangeData EventDataAsIBvbAiGetBestRearrangeData()
	{
		return this.EventData<IBvbAiGetBestRearrangeData>().Value;
	}

	public IBvbAiGetBestReplaceData EventDataAsIBvbAiGetBestReplaceData()
	{
		return this.EventData<IBvbAiGetBestReplaceData>().Value;
	}

	public IBvbAiGetBestSwapData EventDataAsIBvbAiGetBestSwapData()
	{
		return this.EventData<IBvbAiGetBestSwapData>().Value;
	}

	public IBvbAiRearrangeData EventDataAsIBvbAiRearrangeData()
	{
		return this.EventData<IBvbAiRearrangeData>().Value;
	}

	public IBvbAiRecycleData EventDataAsIBvbAiRecycleData()
	{
		return this.EventData<IBvbAiRecycleData>().Value;
	}

	public IBvbAiSwapData EventDataAsIBvbAiSwapData()
	{
		return this.EventData<IBvbAiSwapData>().Value;
	}

	public IBvbAiTurnEndData EventDataAsIBvbAiTurnEndData()
	{
		return this.EventData<IBvbAiTurnEndData>().Value;
	}

	public IBvbBurnBuffTimeUpData EventDataAsIBvbBurnBuffTimeUpData()
	{
		return this.EventData<IBvbBurnBuffTimeUpData>().Value;
	}

	public IBvbEnableHatredData EventDataAsIBvbEnableHatredData()
	{
		return this.EventData<IBvbEnableHatredData>().Value;
	}

	public IBvbPlayerBattleWinData EventDataAsIBvbPlayerBattleWinData()
	{
		return this.EventData<IBvbPlayerBattleWinData>().Value;
	}

	public IBvbPlayerTurnEndData EventDataAsIBvbPlayerTurnEndData()
	{
		return this.EventData<IBvbPlayerTurnEndData>().Value;
	}

	public IBvbPlayerTurnStartData EventDataAsIBvbPlayerTurnStartData()
	{
		return this.EventData<IBvbPlayerTurnStartData>().Value;
	}

	public IBvbSelectCardsEndData EventDataAsIBvbSelectCardsEndData()
	{
		return this.EventData<IBvbSelectCardsEndData>().Value;
	}

	public IBvbStartAiData EventDataAsIBvbStartAiData()
	{
		return this.EventData<IBvbStartAiData>().Value;
	}

	public IBvbStartBattleData EventDataAsIBvbStartBattleData()
	{
		return this.EventData<IBvbStartBattleData>().Value;
	}

	public IBvbStartRoundData EventDataAsIBvbStartRoundData()
	{
		return this.EventData<IBvbStartRoundData>().Value;
	}

	public IBvbWaitForGameBeginData EventDataAsIBvbWaitForGameBeginData()
	{
		return this.EventData<IBvbWaitForGameBeginData>().Value;
	}
}
