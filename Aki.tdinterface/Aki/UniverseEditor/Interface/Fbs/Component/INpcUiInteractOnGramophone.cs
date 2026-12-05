using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcUiInteractOnGramophone : IFlatbufferObject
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

	public string SwitchMusicMontage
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

	public string ExitMontage
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPlayFlow? FailedFlow
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPlayFlow? SuccessFlow
	{
		get
		{
			int num = __p.__offset(18);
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

	public static INpcUiInteractOnGramophone GetRootAsINpcUiInteractOnGramophone(ByteBuffer _bb)
	{
		return GetRootAsINpcUiInteractOnGramophone(_bb, default);
	}

	public static INpcUiInteractOnGramophone GetRootAsINpcUiInteractOnGramophone(ByteBuffer _bb, INpcUiInteractOnGramophone obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcUiInteractOnGramophone __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetSwitchMusicMontageBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSwitchMusicMontageArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetExitMontageBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetExitMontageArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<INpcUiInteractOnGramophone> CreateINpcUiInteractOnGramophone(FlatBufferBuilder builder, ENpcUiInteractType Type = ENpcUiInteractType.HandInItem, StringOffset EnterMontageOffset = default(StringOffset), StringOffset StandByMontageOffset = default(StringOffset), StringOffset SwitchMusicMontageOffset = default(StringOffset), StringOffset ExitMontageOffset = default(StringOffset), Offset<IPlayFlow> EnterFlowOffset = default(Offset<IPlayFlow>), Offset<IPlayFlow> FailedFlowOffset = default(Offset<IPlayFlow>), Offset<IPlayFlow> SuccessFlowOffset = default(Offset<IPlayFlow>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddSuccessFlow(builder, SuccessFlowOffset);
		AddFailedFlow(builder, FailedFlowOffset);
		AddEnterFlow(builder, EnterFlowOffset);
		AddExitMontage(builder, ExitMontageOffset);
		AddSwitchMusicMontage(builder, SwitchMusicMontageOffset);
		AddStandByMontage(builder, StandByMontageOffset);
		AddEnterMontage(builder, EnterMontageOffset);
		AddType(builder, Type);
		return EndINpcUiInteractOnGramophone(builder);
	}

	public static void StartINpcUiInteractOnGramophone(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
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

	public static void AddSwitchMusicMontage(FlatBufferBuilder builder, StringOffset switchMusicMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, switchMusicMontageOffset.Value, 0);
	}

	public static void AddExitMontage(FlatBufferBuilder builder, StringOffset exitMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, exitMontageOffset.Value, 0);
	}

	public static void AddEnterFlow(FlatBufferBuilder builder, Offset<IPlayFlow> enterFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, enterFlowOffset.Value, 0);
	}

	public static void AddFailedFlow(FlatBufferBuilder builder, Offset<IPlayFlow> failedFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, failedFlowOffset.Value, 0);
	}

	public static void AddSuccessFlow(FlatBufferBuilder builder, Offset<IPlayFlow> successFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, successFlowOffset.Value, 0);
	}

	public static Offset<INpcUiInteractOnGramophone> EndINpcUiInteractOnGramophone(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcUiInteractOnGramophone>(builder.EndTable());
	}

	public INpcUiInteractOnGramophoneT UnPack()
	{
		INpcUiInteractOnGramophoneT npcUiInteractOnGramophoneT = new INpcUiInteractOnGramophoneT();
		UnPackTo(npcUiInteractOnGramophoneT);
		return npcUiInteractOnGramophoneT;
	}

	public void UnPackTo(INpcUiInteractOnGramophoneT _o)
	{
		_o.Type = Type;
		_o.EnterMontage = EnterMontage;
		_o.StandByMontage = StandByMontage;
		_o.SwitchMusicMontage = SwitchMusicMontage;
		_o.ExitMontage = ExitMontage;
		_o.EnterFlow = (EnterFlow.HasValue ? EnterFlow.Value.UnPack() : null);
		_o.FailedFlow = (FailedFlow.HasValue ? FailedFlow.Value.UnPack() : null);
		_o.SuccessFlow = (SuccessFlow.HasValue ? SuccessFlow.Value.UnPack() : null);
	}

	public static Offset<INpcUiInteractOnGramophone> Pack(FlatBufferBuilder builder, INpcUiInteractOnGramophoneT _o)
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
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset enterMontageOffset = ((_o.EnterMontage == null) ? default(StringOffset) : builder.CreateString(_o.EnterMontage));
		StringOffset standByMontageOffset = ((_o.StandByMontage == null) ? default(StringOffset) : builder.CreateString(_o.StandByMontage));
		StringOffset switchMusicMontageOffset = ((_o.SwitchMusicMontage == null) ? default(StringOffset) : builder.CreateString(_o.SwitchMusicMontage));
		StringOffset exitMontageOffset = ((_o.ExitMontage == null) ? default(StringOffset) : builder.CreateString(_o.ExitMontage));
		Offset<IPlayFlow> enterFlowOffset = ((_o.EnterFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.EnterFlow));
		Offset<IPlayFlow> failedFlowOffset = ((_o.FailedFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.FailedFlow));
		Offset<IPlayFlow> successFlowOffset = ((_o.SuccessFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.SuccessFlow));
		return CreateINpcUiInteractOnGramophone(builder, _o.Type, enterMontageOffset, standByMontageOffset, switchMusicMontageOffset, exitMontageOffset, enterFlowOffset, failedFlowOffset, successFlowOffset);
	}
}
