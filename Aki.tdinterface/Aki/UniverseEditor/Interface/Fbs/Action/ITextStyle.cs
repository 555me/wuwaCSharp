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
}
