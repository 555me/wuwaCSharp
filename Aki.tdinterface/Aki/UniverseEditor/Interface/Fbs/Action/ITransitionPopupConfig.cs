using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITransitionPopupConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Duration
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public TTransitionPopupStyle PopupStyleType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTransitionPopupStyle.NONE;
			}
			return (TTransitionPopupStyle)__p.bb.Get(num + __p.bb_pos);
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

	public static ITransitionPopupConfig GetRootAsITransitionPopupConfig(ByteBuffer _bb)
	{
		return GetRootAsITransitionPopupConfig(_bb, default);
	}

	public static ITransitionPopupConfig GetRootAsITransitionPopupConfig(ByteBuffer _bb, ITransitionPopupConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITransitionPopupConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? PopupStyle<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITransitionPopupArtText PopupStyleAsITransitionPopupArtText()
	{
		return this.PopupStyle<ITransitionPopupArtText>().Value;
	}

	public ITransitionPopupLeftBottomTransition PopupStyleAsITransitionPopupLeftBottomTransition()
	{
		return this.PopupStyle<ITransitionPopupLeftBottomTransition>().Value;
	}

	public ITransitionPopupLeftTopTip PopupStyleAsITransitionPopupLeftTopTip()
	{
		return this.PopupStyle<ITransitionPopupLeftTopTip>().Value;
	}
}
