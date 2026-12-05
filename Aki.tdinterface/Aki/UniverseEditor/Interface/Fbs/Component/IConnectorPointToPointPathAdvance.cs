using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConnectorPointToPointPathAdvance : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConnectorLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConnectorLogicType.Range;
			}
			return (EConnectorLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConnectorEffectConfig? EffectConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConnectorEffectConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConnectorPathAdvanceInitiator? Initiator
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConnectorPathAdvanceInitiator).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConnectorPathAdvanceReceiver? Receiver
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IConnectorPathAdvanceReceiver).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConnectorPointToPointPathAdvance GetRootAsIConnectorPointToPointPathAdvance(ByteBuffer _bb)
	{
		return GetRootAsIConnectorPointToPointPathAdvance(_bb, default);
	}

	public static IConnectorPointToPointPathAdvance GetRootAsIConnectorPointToPointPathAdvance(ByteBuffer _bb, IConnectorPointToPointPathAdvance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConnectorPointToPointPathAdvance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IConnectorPointToPointPathAdvance> CreateIConnectorPointToPointPathAdvance(FlatBufferBuilder builder, EConnectorLogicType Type = EConnectorLogicType.Range, Offset<IConnectorEffectConfig> EffectConfigOffset = default(Offset<IConnectorEffectConfig>), Offset<IConnectorPathAdvanceInitiator> InitiatorOffset = default(Offset<IConnectorPathAdvanceInitiator>), Offset<IConnectorPathAdvanceReceiver> ReceiverOffset = default(Offset<IConnectorPathAdvanceReceiver>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddReceiver(builder, ReceiverOffset);
		AddInitiator(builder, InitiatorOffset);
		AddEffectConfig(builder, EffectConfigOffset);
		AddType(builder, Type);
		return EndIConnectorPointToPointPathAdvance(builder);
	}

	public static void StartIConnectorPointToPointPathAdvance(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EConnectorLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEffectConfig(FlatBufferBuilder builder, Offset<IConnectorEffectConfig> effectConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectConfigOffset.Value, 0);
	}

	public static void AddInitiator(FlatBufferBuilder builder, Offset<IConnectorPathAdvanceInitiator> initiatorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, initiatorOffset.Value, 0);
	}

	public static void AddReceiver(FlatBufferBuilder builder, Offset<IConnectorPathAdvanceReceiver> receiverOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, receiverOffset.Value, 0);
	}

	public static Offset<IConnectorPointToPointPathAdvance> EndIConnectorPointToPointPathAdvance(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConnectorPointToPointPathAdvance>(builder.EndTable());
	}

	public IConnectorPointToPointPathAdvanceT UnPack()
	{
		IConnectorPointToPointPathAdvanceT connectorPointToPointPathAdvanceT = new IConnectorPointToPointPathAdvanceT();
		UnPackTo(connectorPointToPointPathAdvanceT);
		return connectorPointToPointPathAdvanceT;
	}

	public void UnPackTo(IConnectorPointToPointPathAdvanceT _o)
	{
		_o.Type = Type;
		_o.EffectConfig = (EffectConfig.HasValue ? EffectConfig.Value.UnPack() : null);
		_o.Initiator = (Initiator.HasValue ? Initiator.Value.UnPack() : null);
		_o.Receiver = (Receiver.HasValue ? Receiver.Value.UnPack() : null);
	}

	public static Offset<IConnectorPointToPointPathAdvance> Pack(FlatBufferBuilder builder, IConnectorPointToPointPathAdvanceT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConnectorEffectConfig> effectConfigOffset = ((_o.EffectConfig == null) ? default(Offset<IConnectorEffectConfig>) : IConnectorEffectConfig.Pack(builder, _o.EffectConfig));
		Offset<IConnectorPathAdvanceInitiator> initiatorOffset = ((_o.Initiator == null) ? default(Offset<IConnectorPathAdvanceInitiator>) : IConnectorPathAdvanceInitiator.Pack(builder, _o.Initiator));
		Offset<IConnectorPathAdvanceReceiver> receiverOffset = ((_o.Receiver == null) ? default(Offset<IConnectorPathAdvanceReceiver>) : IConnectorPathAdvanceReceiver.Pack(builder, _o.Receiver));
		return CreateIConnectorPointToPointPathAdvance(builder, _o.Type, effectConfigOffset, initiatorOffset, receiverOffset);
	}
}
