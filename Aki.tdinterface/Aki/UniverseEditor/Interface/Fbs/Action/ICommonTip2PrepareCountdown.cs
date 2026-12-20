using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonTip2PrepareCountdown : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTip2Type Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTip2Type.PrepareCountdown;
			}
			return (ECommonTip2Type)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CountDownNum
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

	public string TidCountDownTxt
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

	public ECountDownUiStyle UiStyle
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ECountDownUiStyle.Common;
			}
			return (ECountDownUiStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsBlockPlayer
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICommonTip2PrepareCountdown GetRootAsICommonTip2PrepareCountdown(ByteBuffer _bb)
	{
		return GetRootAsICommonTip2PrepareCountdown(_bb, default);
	}

	public static ICommonTip2PrepareCountdown GetRootAsICommonTip2PrepareCountdown(ByteBuffer _bb, ICommonTip2PrepareCountdown obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonTip2PrepareCountdown __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
