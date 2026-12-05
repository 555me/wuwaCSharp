using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHonamiStoryCorruptedChestConfirmBox : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractionConfirmBoxType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractionConfirmBoxType.Common;
			}
			return (EInteractionConfirmBoxType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHonamiStoryCorruptedChestConfirmBox GetRootAsIHonamiStoryCorruptedChestConfirmBox(ByteBuffer _bb)
	{
		return GetRootAsIHonamiStoryCorruptedChestConfirmBox(_bb, default);
	}

	public static IHonamiStoryCorruptedChestConfirmBox GetRootAsIHonamiStoryCorruptedChestConfirmBox(ByteBuffer _bb, IHonamiStoryCorruptedChestConfirmBox obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHonamiStoryCorruptedChestConfirmBox __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHonamiStoryCorruptedChestConfirmBox> CreateIHonamiStoryCorruptedChestConfirmBox(FlatBufferBuilder builder, EInteractionConfirmBoxType Type = EInteractionConfirmBoxType.Common, int Id = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddId(builder, Id);
		AddType(builder, Type);
		return EndIHonamiStoryCorruptedChestConfirmBox(builder);
	}

	public static void StartIHonamiStoryCorruptedChestConfirmBox(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractionConfirmBoxType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static Offset<IHonamiStoryCorruptedChestConfirmBox> EndIHonamiStoryCorruptedChestConfirmBox(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHonamiStoryCorruptedChestConfirmBox>(builder.EndTable());
	}

	public IHonamiStoryCorruptedChestConfirmBoxT UnPack()
	{
		IHonamiStoryCorruptedChestConfirmBoxT honamiStoryCorruptedChestConfirmBoxT = new IHonamiStoryCorruptedChestConfirmBoxT();
		UnPackTo(honamiStoryCorruptedChestConfirmBoxT);
		return honamiStoryCorruptedChestConfirmBoxT;
	}

	public void UnPackTo(IHonamiStoryCorruptedChestConfirmBoxT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
	}

	public static Offset<IHonamiStoryCorruptedChestConfirmBox> Pack(FlatBufferBuilder builder, IHonamiStoryCorruptedChestConfirmBoxT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHonamiStoryCorruptedChestConfirmBox(builder, _o.Type, _o.Id);
	}
}
