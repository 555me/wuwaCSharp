using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleDragActorPlayDisable : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EToggleDragActorPlayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EToggleDragActorPlayType.Enable;
			}
			return (EToggleDragActorPlayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IToggleDragActorPlayDisable GetRootAsIToggleDragActorPlayDisable(ByteBuffer _bb)
	{
		return GetRootAsIToggleDragActorPlayDisable(_bb, default);
	}

	public static IToggleDragActorPlayDisable GetRootAsIToggleDragActorPlayDisable(ByteBuffer _bb, IToggleDragActorPlayDisable obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleDragActorPlayDisable __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IToggleDragActorPlayDisable> CreateIToggleDragActorPlayDisable(FlatBufferBuilder builder, EToggleDragActorPlayType Type = EToggleDragActorPlayType.Enable)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIToggleDragActorPlayDisable(builder);
	}

	public static void StartIToggleDragActorPlayDisable(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EToggleDragActorPlayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IToggleDragActorPlayDisable> EndIToggleDragActorPlayDisable(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IToggleDragActorPlayDisable>(builder.EndTable());
	}

	public IToggleDragActorPlayDisableT UnPack()
	{
		IToggleDragActorPlayDisableT toggleDragActorPlayDisableT = new IToggleDragActorPlayDisableT();
		UnPackTo(toggleDragActorPlayDisableT);
		return toggleDragActorPlayDisableT;
	}

	public void UnPackTo(IToggleDragActorPlayDisableT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IToggleDragActorPlayDisable> Pack(FlatBufferBuilder builder, IToggleDragActorPlayDisableT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIToggleDragActorPlayDisable(builder, _o.Type);
	}
}
