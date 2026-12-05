using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInteractPointInteraction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractPointInteractionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractPointInteractionType.Drag;
			}
			return (EInteractPointInteractionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractPointInteraction GetRootAsIInteractPointInteraction(ByteBuffer _bb)
	{
		return GetRootAsIInteractPointInteraction(_bb, default);
	}

	public static IInteractPointInteraction GetRootAsIInteractPointInteraction(ByteBuffer _bb, IInteractPointInteraction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractPointInteraction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractPointInteraction> CreateIInteractPointInteraction(FlatBufferBuilder builder, EInteractPointInteractionType Type = EInteractPointInteractionType.Drag)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInteractPointInteraction(builder);
	}

	public static void StartIInteractPointInteraction(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractPointInteractionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInteractPointInteraction> EndIInteractPointInteraction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractPointInteraction>(builder.EndTable());
	}

	public IInteractPointInteractionT UnPack()
	{
		IInteractPointInteractionT interactPointInteractionT = new IInteractPointInteractionT();
		UnPackTo(interactPointInteractionT);
		return interactPointInteractionT;
	}

	public void UnPackTo(IInteractPointInteractionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInteractPointInteraction> Pack(FlatBufferBuilder builder, IInteractPointInteractionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractPointInteraction(builder, _o.Type);
	}
}
