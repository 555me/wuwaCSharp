using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRandomEventStartTip : IFlatbufferObject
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

	public ERandomEventType EventType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ERandomEventType.Urgent;
			}
			return (ERandomEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidTitleText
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

	public static IRandomEventStartTip GetRootAsIRandomEventStartTip(ByteBuffer _bb)
	{
		return GetRootAsIRandomEventStartTip(_bb, default);
	}

	public static IRandomEventStartTip GetRootAsIRandomEventStartTip(ByteBuffer _bb, IRandomEventStartTip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRandomEventStartTip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
