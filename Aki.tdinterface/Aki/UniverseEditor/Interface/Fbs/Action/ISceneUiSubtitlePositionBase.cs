using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneUiSubtitlePositionBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneUiSubtitlePositionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneUiSubtitlePositionType.Position;
			}
			return (ESceneUiSubtitlePositionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneUiSubtitlePositionBase GetRootAsISceneUiSubtitlePositionBase(ByteBuffer _bb)
	{
		return GetRootAsISceneUiSubtitlePositionBase(_bb, default);
	}

	public static ISceneUiSubtitlePositionBase GetRootAsISceneUiSubtitlePositionBase(ByteBuffer _bb, ISceneUiSubtitlePositionBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneUiSubtitlePositionBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneUiSubtitlePositionBase> CreateISceneUiSubtitlePositionBase(FlatBufferBuilder builder, ESceneUiSubtitlePositionType Type = ESceneUiSubtitlePositionType.Position)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISceneUiSubtitlePositionBase(builder);
	}

	public static void StartISceneUiSubtitlePositionBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneUiSubtitlePositionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISceneUiSubtitlePositionBase> EndISceneUiSubtitlePositionBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneUiSubtitlePositionBase>(builder.EndTable());
	}

	public ISceneUiSubtitlePositionBaseT UnPack()
	{
		ISceneUiSubtitlePositionBaseT sceneUiSubtitlePositionBaseT = new ISceneUiSubtitlePositionBaseT();
		UnPackTo(sceneUiSubtitlePositionBaseT);
		return sceneUiSubtitlePositionBaseT;
	}

	public void UnPackTo(ISceneUiSubtitlePositionBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISceneUiSubtitlePositionBase> Pack(FlatBufferBuilder builder, ISceneUiSubtitlePositionBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISceneUiSubtitlePositionBase(builder, _o.Type);
	}
}
