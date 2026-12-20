using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRandomVar : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVarRef LeftVarType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef RightVarType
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

	public TVarRef ResultType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IRandomVar GetRootAsIRandomVar(ByteBuffer _bb)
	{
		return GetRootAsIRandomVar(_bb, default);
	}

	public static IRandomVar GetRootAsIRandomVar(ByteBuffer _bb, IRandomVar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRandomVar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? LeftVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef LeftVarAsIConstVarRef()
	{
		return this.LeftVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef LeftVarAsIGlobalVarRef()
	{
		return this.LeftVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef LeftVarAsIOtherVarRef()
	{
		return this.LeftVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef LeftVarAsISelfVarRef()
	{
		return this.LeftVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef LeftVarAsISystemVarRef()
	{
		return this.LeftVar<ISystemVarRef>().Value;
	}

	public TTable? RightVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef RightVarAsIConstVarRef()
	{
		return this.RightVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef RightVarAsIGlobalVarRef()
	{
		return this.RightVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef RightVarAsIOtherVarRef()
	{
		return this.RightVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef RightVarAsISelfVarRef()
	{
		return this.RightVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef RightVarAsISystemVarRef()
	{
		return this.RightVar<ISystemVarRef>().Value;
	}

	public TTable? Result<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ResultAsIConstVarRef()
	{
		return this.Result<IConstVarRef>().Value;
	}

	public IGlobalVarRef ResultAsIGlobalVarRef()
	{
		return this.Result<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ResultAsIOtherVarRef()
	{
		return this.Result<IOtherVarRef>().Value;
	}

	public ISelfVarRef ResultAsISelfVarRef()
	{
		return this.Result<ISelfVarRef>().Value;
	}

	public ISystemVarRef ResultAsISystemVarRef()
	{
		return this.Result<ISystemVarRef>().Value;
	}
}
