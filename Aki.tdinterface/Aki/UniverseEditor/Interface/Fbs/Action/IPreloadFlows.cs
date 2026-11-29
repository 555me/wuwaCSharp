using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPreloadFlows : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPreloadObjectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPreloadObjectType.PreloadTrialCharacterForSkill;
			}
			return (EPreloadObjectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPlayFlow? FlowData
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

	public static IPreloadFlows GetRootAsIPreloadFlows(ByteBuffer _bb)
	{
		return GetRootAsIPreloadFlows(_bb, default);
	}

	public static IPreloadFlows GetRootAsIPreloadFlows(ByteBuffer _bb, IPreloadFlows obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreloadFlows __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPreloadFlows> CreateIPreloadFlows(FlatBufferBuilder builder, EPreloadObjectType Type = EPreloadObjectType.PreloadTrialCharacterForSkill, Offset<IPlayFlow> FlowDataOffset = default(Offset<IPlayFlow>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFlowData(builder, FlowDataOffset);
		AddType(builder, Type);
		return EndIPreloadFlows(builder);
	}

	public static void StartIPreloadFlows(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPreloadObjectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFlowData(FlatBufferBuilder builder, Offset<IPlayFlow> flowDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, flowDataOffset.Value, 0);
	}

	public static Offset<IPreloadFlows> EndIPreloadFlows(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPreloadFlows>(builder.EndTable());
	}

	public IPreloadFlowsT UnPack()
	{
		IPreloadFlowsT preloadFlowsT = new IPreloadFlowsT();
		UnPackTo(preloadFlowsT);
		return preloadFlowsT;
	}

	public void UnPackTo(IPreloadFlowsT _o)
	{
		_o.Type = Type;
		_o.FlowData = (FlowData.HasValue ? FlowData.Value.UnPack() : null);
	}

	public static Offset<IPreloadFlows> Pack(FlatBufferBuilder builder, IPreloadFlowsT _o)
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
		Offset<IPlayFlow> flowDataOffset = ((_o.FlowData == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.FlowData));
		return CreateIPreloadFlows(builder, _o.Type, flowDataOffset);
	}
}
