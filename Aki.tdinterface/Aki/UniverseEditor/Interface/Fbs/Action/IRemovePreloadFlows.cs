using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemovePreloadFlows : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERemovePreloadResourceObjectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
			}
			return (ERemovePreloadResourceObjectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPlayFlow? FlowId
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IRemovePreloadFlows GetRootAsIRemovePreloadFlows(ByteBuffer _bb)
	{
		return GetRootAsIRemovePreloadFlows(_bb, default);
	}

	public static IRemovePreloadFlows GetRootAsIRemovePreloadFlows(ByteBuffer _bb, IRemovePreloadFlows obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemovePreloadFlows __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRemovePreloadFlows> CreateIRemovePreloadFlows(FlatBufferBuilder builder, ERemovePreloadResourceObjectType Type = ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter, Offset<IPlayFlow> FlowIdOffset = default(Offset<IPlayFlow>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFlowId(builder, FlowIdOffset);
		AddType(builder, Type);
		return EndIRemovePreloadFlows(builder);
	}

	public static void StartIRemovePreloadFlows(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ERemovePreloadResourceObjectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFlowId(FlatBufferBuilder builder, Offset<IPlayFlow> flowIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, flowIdOffset.Value, 0);
	}

	public static Offset<IRemovePreloadFlows> EndIRemovePreloadFlows(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemovePreloadFlows>(builder.EndTable());
	}

	public IRemovePreloadFlowsT UnPack()
	{
		IRemovePreloadFlowsT removePreloadFlowsT = new IRemovePreloadFlowsT();
		UnPackTo(removePreloadFlowsT);
		return removePreloadFlowsT;
	}

	public void UnPackTo(IRemovePreloadFlowsT _o)
	{
		_o.Type = Type;
		_o.FlowId = (FlowId.HasValue ? FlowId.Value.UnPack() : null);
	}

	public static Offset<IRemovePreloadFlows> Pack(FlatBufferBuilder builder, IRemovePreloadFlowsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayFlow> flowIdOffset = ((_o.FlowId == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.FlowId));
		return CreateIRemovePreloadFlows(builder, _o.Type, flowIdOffset);
	}
}
