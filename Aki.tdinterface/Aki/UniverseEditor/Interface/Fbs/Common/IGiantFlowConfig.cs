using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantFlowConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string FlowListName
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int FlowId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StateId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGiantFlowConfig GetRootAsIGiantFlowConfig(ByteBuffer _bb)
	{
		return GetRootAsIGiantFlowConfig(_bb, default);
	}

	public static IGiantFlowConfig GetRootAsIGiantFlowConfig(ByteBuffer _bb, IGiantFlowConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantFlowConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetFlowListNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetFlowListNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IGiantFlowConfig> CreateIGiantFlowConfig(FlatBufferBuilder builder, StringOffset FlowListNameOffset = default(StringOffset), int FlowId = 0, int StateId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStateId(builder, StateId);
		AddFlowId(builder, FlowId);
		AddFlowListName(builder, FlowListNameOffset);
		return EndIGiantFlowConfig(builder);
	}

	public static void StartIGiantFlowConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddFlowListName(FlatBufferBuilder builder, StringOffset flowListNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, flowListNameOffset.Value, 0);
	}

	public static void AddFlowId(FlatBufferBuilder builder, int flowId)
	{
		builder.AddInt(1, flowId, 0);
	}

	public static void AddStateId(FlatBufferBuilder builder, int stateId)
	{
		builder.AddInt(2, stateId, 0);
	}

	public static Offset<IGiantFlowConfig> EndIGiantFlowConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantFlowConfig>(builder.EndTable());
	}

	public IGiantFlowConfigT UnPack()
	{
		IGiantFlowConfigT giantFlowConfigT = new IGiantFlowConfigT();
		UnPackTo(giantFlowConfigT);
		return giantFlowConfigT;
	}

	public void UnPackTo(IGiantFlowConfigT _o)
	{
		_o.FlowListName = FlowListName;
		_o.FlowId = FlowId;
		_o.StateId = StateId;
	}

	public static Offset<IGiantFlowConfig> Pack(FlatBufferBuilder builder, IGiantFlowConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset flowListNameOffset = ((_o.FlowListName == null) ? default(StringOffset) : builder.CreateString(_o.FlowListName));
		return CreateIGiantFlowConfig(builder, flowListNameOffset, _o.FlowId, _o.StateId);
	}
}
