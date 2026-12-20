using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetNpcGroupPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Key
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TSetNpcGroupPerformType PerformTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSetNpcGroupPerformType.NONE;
			}
			return (TSetNpcGroupPerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsWaitActionFinish
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetNpcGroupPerform GetRootAsISetNpcGroupPerform(ByteBuffer _bb)
	{
		return GetRootAsISetNpcGroupPerform(_bb, default);
	}

	public static ISetNpcGroupPerform GetRootAsISetNpcGroupPerform(ByteBuffer _bb, ISetNpcGroupPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetNpcGroupPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? PerformType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISetNpcHandInHandPerform PerformTypeAsISetNpcHandInHandPerform()
	{
		return this.PerformType<ISetNpcHandInHandPerform>().Value;
	}

	public ISetNpcHighFivePerform PerformTypeAsISetNpcHighFivePerform()
	{
		return this.PerformType<ISetNpcHighFivePerform>().Value;
	}

	public ISetNpcHuggingBearPerform PerformTypeAsISetNpcHuggingBearPerform()
	{
		return this.PerformType<ISetNpcHuggingBearPerform>().Value;
	}

	public ISetNpcSequencePerform PerformTypeAsISetNpcSequencePerform()
	{
		return this.PerformType<ISetNpcSequencePerform>().Value;
	}

	public ISetNpcSupportedWalkingPerform PerformTypeAsISetNpcSupportedWalkingPerform()
	{
		return this.PerformType<ISetNpcSupportedWalkingPerform>().Value;
	}

	public ISetNpcTwoPersonPerform PerformTypeAsISetNpcTwoPersonPerform()
	{
		return this.PerformType<ISetNpcTwoPersonPerform>().Value;
	}
}
