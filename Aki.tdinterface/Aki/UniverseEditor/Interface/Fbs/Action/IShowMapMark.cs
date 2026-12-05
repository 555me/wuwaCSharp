using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowMapMark : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMapMarkState Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMapMarkState.Show;
			}
			return (EMapMarkState)__p.bb.Get(num + __p.bb_pos);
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

	public bool IsFocusOnFirstShow
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowMapMark GetRootAsIShowMapMark(ByteBuffer _bb)
	{
		return GetRootAsIShowMapMark(_bb, default);
	}

	public static IShowMapMark GetRootAsIShowMapMark(ByteBuffer _bb, IShowMapMark obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowMapMark __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowMapMark> CreateIShowMapMark(FlatBufferBuilder builder, EMapMarkState Type = EMapMarkState.Show, int MarkId = 0, bool IsFocusOnFirstShow = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMarkId(builder, MarkId);
		AddNullMask(builder, NullMask);
		AddIsFocusOnFirstShow(builder, IsFocusOnFirstShow);
		AddType(builder, Type);
		return EndIShowMapMark(builder);
	}

	public static void StartIShowMapMark(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EMapMarkState type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMarkId(FlatBufferBuilder builder, int markId)
	{
		builder.AddInt(1, markId, 0);
	}

	public static void AddIsFocusOnFirstShow(FlatBufferBuilder builder, bool isFocusOnFirstShow)
	{
		builder.AddBool(2, isFocusOnFirstShow, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IShowMapMark> EndIShowMapMark(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowMapMark>(builder.EndTable());
	}

	public IShowMapMarkT UnPack()
	{
		IShowMapMarkT showMapMarkT = new IShowMapMarkT();
		UnPackTo(showMapMarkT);
		return showMapMarkT;
	}

	public void UnPackTo(IShowMapMarkT _o)
	{
		_o.Type = Type;
		_o.MarkId = MarkId;
		_o.IsFocusOnFirstShow = IsFocusOnFirstShow;
		_o.NullMask = NullMask;
	}

	public static Offset<IShowMapMark> Pack(FlatBufferBuilder builder, IShowMapMarkT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIShowMapMark(builder, _o.Type, _o.MarkId, _o.IsFocusOnFirstShow, _o.NullMask);
	}
}
