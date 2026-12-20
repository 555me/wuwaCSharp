using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IDiscardForEnergyToDeployType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGoalActType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGoalActType.Deploy;
			}
			return (EGoalActType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef ReserveHandCardType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef BoardPosType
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

	public static IDiscardForEnergyToDeployType GetRootAsIDiscardForEnergyToDeployType(ByteBuffer _bb)
	{
		return GetRootAsIDiscardForEnergyToDeployType(_bb, default);
	}

	public static IDiscardForEnergyToDeployType GetRootAsIDiscardForEnergyToDeployType(ByteBuffer _bb, IDiscardForEnergyToDeployType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDiscardForEnergyToDeployType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ReserveHandCard<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ReserveHandCardAsIConstVarRef()
	{
		return this.ReserveHandCard<IConstVarRef>().Value;
	}

	public IGlobalVarRef ReserveHandCardAsIGlobalVarRef()
	{
		return this.ReserveHandCard<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ReserveHandCardAsIOtherVarRef()
	{
		return this.ReserveHandCard<IOtherVarRef>().Value;
	}

	public ISelfVarRef ReserveHandCardAsISelfVarRef()
	{
		return this.ReserveHandCard<ISelfVarRef>().Value;
	}

	public ISystemVarRef ReserveHandCardAsISystemVarRef()
	{
		return this.ReserveHandCard<ISystemVarRef>().Value;
	}

	public TTable? BoardPos<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardPosAsIConstVarRef()
	{
		return this.BoardPos<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardPosAsIGlobalVarRef()
	{
		return this.BoardPos<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardPosAsIOtherVarRef()
	{
		return this.BoardPos<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardPosAsISelfVarRef()
	{
		return this.BoardPos<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardPosAsISystemVarRef()
	{
		return this.BoardPos<ISystemVarRef>().Value;
	}
}
