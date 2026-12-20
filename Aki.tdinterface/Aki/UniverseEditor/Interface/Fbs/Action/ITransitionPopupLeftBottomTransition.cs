using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITransitionPopupLeftBottomTransition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETransitionPopupStyleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETransitionPopupStyleType.LeftTopTip;
			}
			return (ETransitionPopupStyleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TitleText
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ContentText
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static ITransitionPopupLeftBottomTransition GetRootAsITransitionPopupLeftBottomTransition(ByteBuffer _bb)
	{
		return GetRootAsITransitionPopupLeftBottomTransition(_bb, default);
	}

	public static ITransitionPopupLeftBottomTransition GetRootAsITransitionPopupLeftBottomTransition(ByteBuffer _bb, ITransitionPopupLeftBottomTransition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITransitionPopupLeftBottomTransition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
