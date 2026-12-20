using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoraleAreaTip : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return (ECommonTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidAreaNameText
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

	public string TidRecommendText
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

	public EMoraleAreaType AreaType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EMoraleAreaType.MoraleArea1;
			}
			return (EMoraleAreaType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EMoraleUiType UiType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EMoraleUiType.MoraleUi24;
			}
			return (EMoraleUiType)__p.bb.Get(num + __p.bb_pos);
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

	public static IMoraleAreaTip GetRootAsIMoraleAreaTip(ByteBuffer _bb)
	{
		return GetRootAsIMoraleAreaTip(_bb, default);
	}

	public static IMoraleAreaTip GetRootAsIMoraleAreaTip(ByteBuffer _bb, IMoraleAreaTip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoraleAreaTip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
