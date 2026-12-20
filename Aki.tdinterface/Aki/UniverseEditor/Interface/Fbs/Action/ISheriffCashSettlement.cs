using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISheriffCashSettlement : IFlatbufferObject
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

	public string TidMainText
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

	public string TidSubText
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

	public TVarRef VarRefType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISheriffCashSettlement GetRootAsISheriffCashSettlement(ByteBuffer _bb)
	{
		return GetRootAsISheriffCashSettlement(_bb, default);
	}

	public static ISheriffCashSettlement GetRootAsISheriffCashSettlement(ByteBuffer _bb, ISheriffCashSettlement obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISheriffCashSettlement __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? VarRef<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarRefAsIConstVarRef()
	{
		return this.VarRef<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarRefAsIGlobalVarRef()
	{
		return this.VarRef<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarRefAsIOtherVarRef()
	{
		return this.VarRef<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarRefAsISelfVarRef()
	{
		return this.VarRef<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarRefAsISystemVarRef()
	{
		return this.VarRef<ISystemVarRef>().Value;
	}
}
