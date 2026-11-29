using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcUiInteractOnHandInItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcUiInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcUiInteractType.HandInItem;
			}
			return (ENpcUiInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string EnterMontage
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string StandByMontage
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string HandInFailedMontage
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IPlayFlow? EnterFlow
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPlayFlow? HandInFailedFlow
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcUiInteractOnHandInItem GetRootAsINpcUiInteractOnHandInItem(ByteBuffer _bb)
	{
		return GetRootAsINpcUiInteractOnHandInItem(_bb, default);
	}

	public static INpcUiInteractOnHandInItem GetRootAsINpcUiInteractOnHandInItem(ByteBuffer _bb, INpcUiInteractOnHandInItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcUiInteractOnHandInItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEnterMontageBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEnterMontageArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetStandByMontageBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetStandByMontageArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetHandInFailedMontageBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetHandInFailedMontageArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<INpcUiInteractOnHandInItem> CreateINpcUiInteractOnHandInItem(FlatBufferBuilder builder, ENpcUiInteractType Type = ENpcUiInteractType.HandInItem, StringOffset EnterMontageOffset = default(StringOffset), StringOffset StandByMontageOffset = default(StringOffset), StringOffset HandInFailedMontageOffset = default(StringOffset), Offset<IPlayFlow> EnterFlowOffset = default(Offset<IPlayFlow>), Offset<IPlayFlow> HandInFailedFlowOffset = default(Offset<IPlayFlow>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddHandInFailedFlow(builder, HandInFailedFlowOffset);
		AddEnterFlow(builder, EnterFlowOffset);
		AddHandInFailedMontage(builder, HandInFailedMontageOffset);
		AddStandByMontage(builder, StandByMontageOffset);
		AddEnterMontage(builder, EnterMontageOffset);
		AddType(builder, Type);
		return EndINpcUiInteractOnHandInItem(builder);
	}

	public static void StartINpcUiInteractOnHandInItem(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcUiInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEnterMontage(FlatBufferBuilder builder, StringOffset enterMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, enterMontageOffset.Value, 0);
	}

	public static void AddStandByMontage(FlatBufferBuilder builder, StringOffset standByMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, standByMontageOffset.Value, 0);
	}

	public static void AddHandInFailedMontage(FlatBufferBuilder builder, StringOffset handInFailedMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, handInFailedMontageOffset.Value, 0);
	}

	public static void AddEnterFlow(FlatBufferBuilder builder, Offset<IPlayFlow> enterFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, enterFlowOffset.Value, 0);
	}

	public static void AddHandInFailedFlow(FlatBufferBuilder builder, Offset<IPlayFlow> handInFailedFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, handInFailedFlowOffset.Value, 0);
	}

	public static Offset<INpcUiInteractOnHandInItem> EndINpcUiInteractOnHandInItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcUiInteractOnHandInItem>(builder.EndTable());
	}

	public INpcUiInteractOnHandInItemT UnPack()
	{
		INpcUiInteractOnHandInItemT npcUiInteractOnHandInItemT = new INpcUiInteractOnHandInItemT();
		UnPackTo(npcUiInteractOnHandInItemT);
		return npcUiInteractOnHandInItemT;
	}

	public void UnPackTo(INpcUiInteractOnHandInItemT _o)
	{
		_o.Type = Type;
		_o.EnterMontage = EnterMontage;
		_o.StandByMontage = StandByMontage;
		_o.HandInFailedMontage = HandInFailedMontage;
		_o.EnterFlow = (EnterFlow.HasValue ? EnterFlow.Value.UnPack() : null);
		_o.HandInFailedFlow = (HandInFailedFlow.HasValue ? HandInFailedFlow.Value.UnPack() : null);
	}

	public static Offset<INpcUiInteractOnHandInItem> Pack(FlatBufferBuilder builder, INpcUiInteractOnHandInItemT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset enterMontageOffset = ((_o.EnterMontage == null) ? default(StringOffset) : builder.CreateString(_o.EnterMontage));
		StringOffset standByMontageOffset = ((_o.StandByMontage == null) ? default(StringOffset) : builder.CreateString(_o.StandByMontage));
		StringOffset handInFailedMontageOffset = ((_o.HandInFailedMontage == null) ? default(StringOffset) : builder.CreateString(_o.HandInFailedMontage));
		Offset<IPlayFlow> enterFlowOffset = ((_o.EnterFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.EnterFlow));
		Offset<IPlayFlow> handInFailedFlowOffset = ((_o.HandInFailedFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.HandInFailedFlow));
		return CreateINpcUiInteractOnHandInItem(builder, _o.Type, enterMontageOffset, standByMontageOffset, handInFailedMontageOffset, enterFlowOffset, handInFailedFlowOffset);
	}
}
