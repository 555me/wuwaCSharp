using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFocusOnCustomMapMark : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMapMarkType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMapMarkType.Custom;
			}
			return (EMapMarkType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MarkId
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

	public static IFocusOnCustomMapMark GetRootAsIFocusOnCustomMapMark(ByteBuffer _bb)
	{
		return GetRootAsIFocusOnCustomMapMark(_bb, default);
	}

	public static IFocusOnCustomMapMark GetRootAsIFocusOnCustomMapMark(ByteBuffer _bb, IFocusOnCustomMapMark obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFocusOnCustomMapMark __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFocusOnCustomMapMark> CreateIFocusOnCustomMapMark(FlatBufferBuilder builder, EMapMarkType Type = EMapMarkType.Custom, int MarkId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMarkId(builder, MarkId);
		AddType(builder, Type);
		return EndIFocusOnCustomMapMark(builder);
	}

	public static void StartIFocusOnCustomMapMark(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMapMarkType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMarkId(FlatBufferBuilder builder, int markId)
	{
		builder.AddInt(1, markId, 0);
	}

	public static Offset<IFocusOnCustomMapMark> EndIFocusOnCustomMapMark(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFocusOnCustomMapMark>(builder.EndTable());
	}

	public IFocusOnCustomMapMarkT UnPack()
	{
		IFocusOnCustomMapMarkT focusOnCustomMapMarkT = new IFocusOnCustomMapMarkT();
		UnPackTo(focusOnCustomMapMarkT);
		return focusOnCustomMapMarkT;
	}

	public void UnPackTo(IFocusOnCustomMapMarkT _o)
	{
		_o.Type = Type;
		_o.MarkId = MarkId;
	}

	public static Offset<IFocusOnCustomMapMark> Pack(FlatBufferBuilder builder, IFocusOnCustomMapMarkT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFocusOnCustomMapMark(builder, _o.Type, _o.MarkId);
	}
}
