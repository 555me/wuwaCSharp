using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITextStyle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TCenterTextShowAnim ShowAnimType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TCenterTextShowAnim.NONE;
			}
			return (TCenterTextShowAnim)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EFontSize FontSize
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EFontSize.Small;
			}
			return (EFontSize)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETextAlign TextAlign
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ETextAlign.Top;
			}
			return (ETextAlign)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETextHorizontal TextHorizontal
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return ETextHorizontal.Left;
			}
			return (ETextHorizontal)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static ITextStyle GetRootAsITextStyle(ByteBuffer _bb)
	{
		return GetRootAsITextStyle(_bb, default);
	}

	public static ITextStyle GetRootAsITextStyle(ByteBuffer _bb, ITextStyle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITextStyle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ShowAnim<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IICenterTextFadeOut ShowAnimAsIICenterTextFadeOut()
	{
		return this.ShowAnim<IICenterTextFadeOut>().Value;
	}

	public IICenterTextShowAll ShowAnimAsIICenterTextShowAll()
	{
		return this.ShowAnim<IICenterTextShowAll>().Value;
	}

	public IICenterTextTypeWriter ShowAnimAsIICenterTextTypeWriter()
	{
		return this.ShowAnim<IICenterTextTypeWriter>().Value;
	}

	public static Offset<ITextStyle> CreateITextStyle(FlatBufferBuilder builder, TCenterTextShowAnim ShowAnim_type = TCenterTextShowAnim.NONE, int ShowAnimOffset = 0, EFontSize FontSize = EFontSize.Small, ETextAlign TextAlign = ETextAlign.Top, ETextHorizontal TextHorizontal = ETextHorizontal.Left, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddShowAnim(builder, ShowAnimOffset);
		AddNullMask(builder, NullMask);
		AddTextHorizontal(builder, TextHorizontal);
		AddTextAlign(builder, TextAlign);
		AddFontSize(builder, FontSize);
		AddShowAnimType(builder, ShowAnim_type);
		return EndITextStyle(builder);
	}

	public static void StartITextStyle(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddShowAnimType(FlatBufferBuilder builder, TCenterTextShowAnim showAnimType)
	{
		builder.AddByte(0, (byte)showAnimType, (byte)0);
	}

	public static void AddShowAnim(FlatBufferBuilder builder, int showAnimOffset)
	{
		builder.AddOffset(1, showAnimOffset, 0);
	}

	public static void AddFontSize(FlatBufferBuilder builder, EFontSize fontSize)
	{
		builder.AddByte(2, (byte)fontSize, (byte)0);
	}

	public static void AddTextAlign(FlatBufferBuilder builder, ETextAlign textAlign)
	{
		builder.AddByte(3, (byte)textAlign, (byte)0);
	}

	public static void AddTextHorizontal(FlatBufferBuilder builder, ETextHorizontal textHorizontal)
	{
		builder.AddByte(4, (byte)textHorizontal, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ITextStyle> EndITextStyle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITextStyle>(builder.EndTable());
	}

	public ITextStyleT UnPack()
	{
		ITextStyleT textStyleT = new ITextStyleT();
		UnPackTo(textStyleT);
		return textStyleT;
	}

	public void UnPackTo(ITextStyleT _o)
	{
		_o.ShowAnim = new TCenterTextShowAnimUnion();
		_o.ShowAnim.Type = ShowAnimType;
		switch (ShowAnimType)
		{
		case TCenterTextShowAnim.IICenterTextFadeOut:
			_o.ShowAnim.Value = (this.ShowAnim<IICenterTextFadeOut>().HasValue ? this.ShowAnim<IICenterTextFadeOut>().Value.UnPack() : null);
			break;
		case TCenterTextShowAnim.IICenterTextShowAll:
			_o.ShowAnim.Value = (this.ShowAnim<IICenterTextShowAll>().HasValue ? this.ShowAnim<IICenterTextShowAll>().Value.UnPack() : null);
			break;
		case TCenterTextShowAnim.IICenterTextTypeWriter:
			_o.ShowAnim.Value = (this.ShowAnim<IICenterTextTypeWriter>().HasValue ? this.ShowAnim<IICenterTextTypeWriter>().Value.UnPack() : null);
			break;
		}
		_o.FontSize = FontSize;
		_o.TextAlign = TextAlign;
		_o.TextHorizontal = TextHorizontal;
		_o.NullMask = NullMask;
	}

	public static Offset<ITextStyle> Pack(FlatBufferBuilder builder, ITextStyleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCenterTextShowAnim showAnim_type = ((_o.ShowAnim != null) ? _o.ShowAnim.Type : TCenterTextShowAnim.NONE);
		int showAnimOffset = ((_o.ShowAnim != null) ? TCenterTextShowAnimUnion.Pack(builder, _o.ShowAnim) : 0);
		return CreateITextStyle(builder, showAnim_type, showAnimOffset, _o.FontSize, _o.TextAlign, _o.TextHorizontal, _o.NullMask);
	}
}
