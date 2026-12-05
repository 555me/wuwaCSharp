using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneUiSubtitleTextFlow : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneUiSubtitleTextType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneUiSubtitleTextType.Flow;
			}
			return (ESceneUiSubtitleTextType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPlayFlow? Flow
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

	public static ISceneUiSubtitleTextFlow GetRootAsISceneUiSubtitleTextFlow(ByteBuffer _bb)
	{
		return GetRootAsISceneUiSubtitleTextFlow(_bb, default);
	}

	public static ISceneUiSubtitleTextFlow GetRootAsISceneUiSubtitleTextFlow(ByteBuffer _bb, ISceneUiSubtitleTextFlow obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneUiSubtitleTextFlow __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneUiSubtitleTextFlow> CreateISceneUiSubtitleTextFlow(FlatBufferBuilder builder, ESceneUiSubtitleTextType Type = ESceneUiSubtitleTextType.Flow, Offset<IPlayFlow> FlowOffset = default(Offset<IPlayFlow>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFlow(builder, FlowOffset);
		AddType(builder, Type);
		return EndISceneUiSubtitleTextFlow(builder);
	}

	public static void StartISceneUiSubtitleTextFlow(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneUiSubtitleTextType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFlow(FlatBufferBuilder builder, Offset<IPlayFlow> flowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, flowOffset.Value, 0);
	}

	public static Offset<ISceneUiSubtitleTextFlow> EndISceneUiSubtitleTextFlow(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneUiSubtitleTextFlow>(builder.EndTable());
	}

	public ISceneUiSubtitleTextFlowT UnPack()
	{
		ISceneUiSubtitleTextFlowT sceneUiSubtitleTextFlowT = new ISceneUiSubtitleTextFlowT();
		UnPackTo(sceneUiSubtitleTextFlowT);
		return sceneUiSubtitleTextFlowT;
	}

	public void UnPackTo(ISceneUiSubtitleTextFlowT _o)
	{
		_o.Type = Type;
		_o.Flow = (Flow.HasValue ? Flow.Value.UnPack() : null);
	}

	public static Offset<ISceneUiSubtitleTextFlow> Pack(FlatBufferBuilder builder, ISceneUiSubtitleTextFlowT _o)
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
		Offset<IPlayFlow> flowOffset = ((_o.Flow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.Flow));
		return CreateISceneUiSubtitleTextFlow(builder, _o.Type, flowOffset);
	}
}
