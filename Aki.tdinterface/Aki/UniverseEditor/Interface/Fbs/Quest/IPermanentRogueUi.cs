using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPermanentRogueUi : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowUiType.All;
			}
			return (EShowUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ERogueUiType UiType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ERogueUiType.None;
			}
			return (ERogueUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BindId
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IPermanentRogueUi GetRootAsIPermanentRogueUi(ByteBuffer _bb)
	{
		return GetRootAsIPermanentRogueUi(_bb, default);
	}

	public static IPermanentRogueUi GetRootAsIPermanentRogueUi(ByteBuffer _bb, IPermanentRogueUi obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPermanentRogueUi __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPermanentRogueUi> CreateIPermanentRogueUi(FlatBufferBuilder builder, EShowUiType Type = EShowUiType.All, ERogueUiType UiType = ERogueUiType.None, int BindId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBindId(builder, BindId);
		AddUiType(builder, UiType);
		AddType(builder, Type);
		return EndIPermanentRogueUi(builder);
	}

	public static void StartIPermanentRogueUi(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EShowUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddUiType(FlatBufferBuilder builder, ERogueUiType uiType)
	{
		builder.AddByte(1, (byte)uiType, (byte)0);
	}

	public static void AddBindId(FlatBufferBuilder builder, int bindId)
	{
		builder.AddInt(2, bindId, 0);
	}

	public static Offset<IPermanentRogueUi> EndIPermanentRogueUi(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPermanentRogueUi>(builder.EndTable());
	}

	public IPermanentRogueUiT UnPack()
	{
		IPermanentRogueUiT permanentRogueUiT = new IPermanentRogueUiT();
		UnPackTo(permanentRogueUiT);
		return permanentRogueUiT;
	}

	public void UnPackTo(IPermanentRogueUiT _o)
	{
		_o.Type = Type;
		_o.UiType = UiType;
		_o.BindId = BindId;
	}

	public static Offset<IPermanentRogueUi> Pack(FlatBufferBuilder builder, IPermanentRogueUiT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPermanentRogueUi(builder, _o.Type, _o.UiType, _o.BindId);
	}
}
