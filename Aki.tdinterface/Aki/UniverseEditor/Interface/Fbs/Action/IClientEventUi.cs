using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientEventUi : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientEventUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientEventUiType.PlayPiano;
			}
			return (EClientEventUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientEventUi GetRootAsIClientEventUi(ByteBuffer _bb)
	{
		return GetRootAsIClientEventUi(_bb, default);
	}

	public static IClientEventUi GetRootAsIClientEventUi(ByteBuffer _bb, IClientEventUi obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientEventUi __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientEventUi> CreateIClientEventUi(FlatBufferBuilder builder, EClientEventUiType Type = EClientEventUiType.PlayPiano)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClientEventUi(builder);
	}

	public static void StartIClientEventUi(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EClientEventUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClientEventUi> EndIClientEventUi(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientEventUi>(builder.EndTable());
	}

	public IClientEventUiT UnPack()
	{
		IClientEventUiT clientEventUiT = new IClientEventUiT();
		UnPackTo(clientEventUiT);
		return clientEventUiT;
	}

	public void UnPackTo(IClientEventUiT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClientEventUi> Pack(FlatBufferBuilder builder, IClientEventUiT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientEventUi(builder, _o.Type);
	}
}
