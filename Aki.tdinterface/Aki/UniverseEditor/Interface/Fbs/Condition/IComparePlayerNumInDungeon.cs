using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IComparePlayerNumInDungeon : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare CompareType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef CompareValueType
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

	public static IComparePlayerNumInDungeon GetRootAsIComparePlayerNumInDungeon(ByteBuffer _bb)
	{
		return GetRootAsIComparePlayerNumInDungeon(_bb, default);
	}

	public static IComparePlayerNumInDungeon GetRootAsIComparePlayerNumInDungeon(ByteBuffer _bb, IComparePlayerNumInDungeon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IComparePlayerNumInDungeon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CompareValue<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef CompareValueAsIConstVarRef()
	{
		return this.CompareValue<IConstVarRef>().Value;
	}

	public IGlobalVarRef CompareValueAsIGlobalVarRef()
	{
		return this.CompareValue<IGlobalVarRef>().Value;
	}

	public IOtherVarRef CompareValueAsIOtherVarRef()
	{
		return this.CompareValue<IOtherVarRef>().Value;
	}

	public ISelfVarRef CompareValueAsISelfVarRef()
	{
		return this.CompareValue<ISelfVarRef>().Value;
	}

	public ISystemVarRef CompareValueAsISystemVarRef()
	{
		return this.CompareValue<ISystemVarRef>().Value;
	}
}
