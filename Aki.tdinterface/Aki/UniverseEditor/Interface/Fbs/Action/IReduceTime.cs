using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IReduceTime : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChangeTimerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChangeTimerType.Add;
			}
			return (EChangeTimerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Time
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

	public TVarRef VarForTimeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IChangeTimerUiConfig? UiConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IChangeTimerUiConfig).__assign(num + __p.bb_pos, __p.bb);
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

	public static IReduceTime GetRootAsIReduceTime(ByteBuffer _bb)
	{
		return GetRootAsIReduceTime(_bb, default);
	}

	public static IReduceTime GetRootAsIReduceTime(ByteBuffer _bb, IReduceTime obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReduceTime __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? VarForTime<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarForTimeAsIConstVarRef()
	{
		return this.VarForTime<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarForTimeAsIGlobalVarRef()
	{
		return this.VarForTime<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarForTimeAsIOtherVarRef()
	{
		return this.VarForTime<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarForTimeAsISelfVarRef()
	{
		return this.VarForTime<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarForTimeAsISystemVarRef()
	{
		return this.VarForTime<ISystemVarRef>().Value;
	}
}
