using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeTimer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimerType TimerType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimerType.CountDownChallenge;
			}
			return (ETimerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TChangeTimer ChangeTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TChangeTimer.NONE;
			}
			return (TChangeTimer)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IChangeTimer GetRootAsIChangeTimer(ByteBuffer _bb)
	{
		return GetRootAsIChangeTimer(_bb, default);
	}

	public static IChangeTimer GetRootAsIChangeTimer(ByteBuffer _bb, IChangeTimer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeTimer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ChangeType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAddTime ChangeTypeAsIAddTime()
	{
		return this.ChangeType<IAddTime>().Value;
	}

	public IReduceTime ChangeTypeAsIReduceTime()
	{
		return this.ChangeType<IReduceTime>().Value;
	}

	public ISetTime ChangeTypeAsISetTime()
	{
		return this.ChangeType<ISetTime>().Value;
	}
}
