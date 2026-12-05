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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IBvbSendSystemEvent> CreateIBvbSendSystemEvent(FlatBufferBuilder builder, TBvbEventData EventData_type = TBvbEventData.NONE, int EventDataOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEventData(builder, EventDataOffset);
		AddEventDataType(builder, EventData_type);
		return EndIBvbSendSystemEvent(builder);
	}

	public static void StartIBvbSendSystemEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEventDataType(FlatBufferBuilder builder, TBvbEventData eventDataType)
	{
		builder.AddByte(0, (byte)eventDataType, (byte)0);
	}

	public static void AddEventData(FlatBufferBuilder builder, int eventDataOffset)
	{
		builder.AddOffset(1, eventDataOffset, 0);
	}

	public static Offset<IBvbSendSystemEvent> EndIBvbSendSystemEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbSendSystemEvent>(builder.EndTable());
	}

	public IBvbSendSystemEventT UnPack()
	{
		IBvbSendSystemEventT bvbSendSystemEventT = new IBvbSendSystemEventT();
		UnPackTo(bvbSendSystemEventT);
		return bvbSendSystemEventT;
	}

	public void UnPackTo(IBvbSendSystemEventT _o)
	{
		_o.EventData = new TBvbEventDataUnion();
		_o.EventData.Type = EventDataType;
		switch (EventDataType)
		{
		case TBvbEventData.IBvbAiBattleWinData:
			_o.EventData.Value = (this.EventData<IBvbAiBattleWinData>().HasValue ? this.EventData<IBvbAiBattleWinData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbAiChangeData:
			_o.EventData.Value = (this.EventData<IBvbAiChangeData>().HasValue ? this.EventData<IBvbAiChangeData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbAiDeployData:
			_o.EventData.Value = (this.EventData<IBvbAiDeployData>().HasValue ? this.EventData<IBvbAiDeployData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbAiDiscardData:
			_o.EventData.Value = (this.EventData<IBvbAiDiscardData>().HasValue ? this.EventData<IBvbAiDiscardData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbAiDiscardForEnergyAndActData:
			_o.EventData.Value = (this.EventData<IBvbAiDiscardForEnergyAndActData>().HasValue ? this.EventData<IBvbAiDiscardForEnergyAndActData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbAiEvolutionData:
			_o.EventData.Value = (this.EventData<IBvbAiEvolutionData>().HasValue ? this.EventData<IBvbAiEvolutionData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbAiGetBestDeployData:
			_o.EventData.Value = (this.EventData<IBvbAiGetBestDeployData>().HasValue ? this.EventData<IBvbAiGetBestDeployData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbAiGetBestRearrangeData:
			_o.EventData.Value = (this.EventData<IBvbAiGetBestRearrangeData>().HasValue ? this.EventData<IBvbAiGetBestRearrangeData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbAiGetBestReplaceData:
			_o.EventData.Value = (this.EventData<IBvbAiGetBestReplaceData>().HasValue ? this.EventData<IBvbAiGetBestReplaceData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbAiGetBestSwapData:
			_o.EventData.Value = (this.EventData<IBvbAiGetBestSwapData>().HasValue ? this.EventData<IBvbAiGetBestSwapData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbAiRearrangeData:
			_o.EventData.Value = (this.EventData<IBvbAiRearrangeData>().HasValue ? this.EventData<IBvbAiRearrangeData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbAiRecycleData:
			_o.EventData.Value = (this.EventData<IBvbAiRecycleData>().HasValue ? this.EventData<IBvbAiRecycleData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbAiSwapData:
			_o.EventData.Value = (this.EventData<IBvbAiSwapData>().HasValue ? this.EventData<IBvbAiSwapData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbAiTurnEndData:
			_o.EventData.Value = (this.EventData<IBvbAiTurnEndData>().HasValue ? this.EventData<IBvbAiTurnEndData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbBurnBuffTimeUpData:
			_o.EventData.Value = (this.EventData<IBvbBurnBuffTimeUpData>().HasValue ? this.EventData<IBvbBurnBuffTimeUpData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbEnableHatredData:
			_o.EventData.Value = (this.EventData<IBvbEnableHatredData>().HasValue ? this.EventData<IBvbEnableHatredData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbPlayerBattleWinData:
			_o.EventData.Value = (this.EventData<IBvbPlayerBattleWinData>().HasValue ? this.EventData<IBvbPlayerBattleWinData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbPlayerTurnEndData:
			_o.EventData.Value = (this.EventData<IBvbPlayerTurnEndData>().HasValue ? this.EventData<IBvbPlayerTurnEndData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbPlayerTurnStartData:
			_o.EventData.Value = (this.EventData<IBvbPlayerTurnStartData>().HasValue ? this.EventData<IBvbPlayerTurnStartData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbSelectCardsEndData:
			_o.EventData.Value = (this.EventData<IBvbSelectCardsEndData>().HasValue ? this.EventData<IBvbSelectCardsEndData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbStartAiData:
			_o.EventData.Value = (this.EventData<IBvbStartAiData>().HasValue ? this.EventData<IBvbStartAiData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbStartBattleData:
			_o.EventData.Value = (this.EventData<IBvbStartBattleData>().HasValue ? this.EventData<IBvbStartBattleData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbStartRoundData:
			_o.EventData.Value = (this.EventData<IBvbStartRoundData>().HasValue ? this.EventData<IBvbStartRoundData>().Value.UnPack() : null);
			break;
		case TBvbEventData.IBvbWaitForGameBeginData:
			_o.EventData.Value = (this.EventData<IBvbWaitForGameBeginData>().HasValue ? this.EventData<IBvbWaitForGameBeginData>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IBvbSendSystemEvent> Pack(FlatBufferBuilder builder, IBvbSendSystemEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TBvbEventData eventData_type = ((_o.EventData != null) ? _o.EventData.Type : TBvbEventData.NONE);
		int eventDataOffset = ((_o.EventData != null) ? TBvbEventDataUnion.Pack(builder, _o.EventData) : 0);
		return CreateIBvbSendSystemEvent(builder, eventData_type, eventDataOffset);
	}
}
