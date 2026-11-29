using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneUiSubtitleOperationBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneUiSubtitleOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneUiSubtitleOperationType.Spawn;
			}
			return (ESceneUiSubtitleOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneUiSubtitleOperationBase GetRootAsISceneUiSubtitleOperationBase(ByteBuffer _bb)
	{
		return GetRootAsISceneUiSubtitleOperationBase(_bb, default);
	}

	public static ISceneUiSubtitleOperationBase GetRootAsISceneUiSubtitleOperationBase(ByteBuffer _bb, ISceneUiSubtitleOperationBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneUiSubtitleOperationBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneUiSubtitleOperationBase> CreateISceneUiSubtitleOperationBase(FlatBufferBuilder builder, ESceneUiSubtitleOperationType Type = ESceneUiSubtitleOperationType.Spawn)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISceneUiSubtitleOperationBase(builder);
	}

	public static void StartISceneUiSubtitleOperationBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneUiSubtitleOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISceneUiSubtitleOperationBase> EndISceneUiSubtitleOperationBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneUiSubtitleOperationBase>(builder.EndTable());
	}

	public ISceneUiSubtitleOperationBaseT UnPack()
	{
		ISceneUiSubtitleOperationBaseT sceneUiSubtitleOperationBaseT = new ISceneUiSubtitleOperationBaseT();
		UnPackTo(sceneUiSubtitleOperationBaseT);
		return sceneUiSubtitleOperationBaseT;
	}

	public void UnPackTo(ISceneUiSubtitleOperationBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISceneUiSubtitleOperationBase> Pack(FlatBufferBuilder builder, ISceneUiSubtitleOperationBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISceneUiSubtitleOperationBase(builder, _o.Type);
	}
}
