using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneUiSubtitlePosition : IFlatbufferObject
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

	public IPosAndRot? Pos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneUiSubtitlePosition GetRootAsISceneUiSubtitlePosition(ByteBuffer _bb)
	{
		return GetRootAsISceneUiSubtitlePosition(_bb, default);
	}

	public static ISceneUiSubtitlePosition GetRootAsISceneUiSubtitlePosition(ByteBuffer _bb, ISceneUiSubtitlePosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneUiSubtitlePosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneUiSubtitlePosition> CreateISceneUiSubtitlePosition(FlatBufferBuilder builder, ESceneUiSubtitlePositionType Type = ESceneUiSubtitlePositionType.Position, Offset<IPosAndRot> PosOffset = default(Offset<IPosAndRot>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPos(builder, PosOffset);
		AddType(builder, Type);
		return EndISceneUiSubtitlePosition(builder);
	}

	public static void StartISceneUiSubtitlePosition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneUiSubtitlePositionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IPosAndRot> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, posOffset.Value, 0);
	}

	public static Offset<ISceneUiSubtitlePosition> EndISceneUiSubtitlePosition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneUiSubtitlePosition>(builder.EndTable());
	}

	public ISceneUiSubtitlePositionT UnPack()
	{
		ISceneUiSubtitlePositionT sceneUiSubtitlePositionT = new ISceneUiSubtitlePositionT();
		UnPackTo(sceneUiSubtitlePositionT);
		return sceneUiSubtitlePositionT;
	}

	public void UnPackTo(ISceneUiSubtitlePositionT _o)
	{
		_o.Type = Type;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
	}

	public static Offset<ISceneUiSubtitlePosition> Pack(FlatBufferBuilder builder, ISceneUiSubtitlePositionT _o)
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
		Offset<IPosAndRot> posOffset = ((_o.Pos == null) ? default(Offset<IPosAndRot>) : IPosAndRot.Pack(builder, _o.Pos));
		return CreateISceneUiSubtitlePosition(builder, _o.Type, posOffset);
	}
}
