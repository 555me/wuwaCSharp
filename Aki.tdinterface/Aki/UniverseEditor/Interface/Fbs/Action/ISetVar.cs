using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetVar : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVarRef VarLeftType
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

	public TVarRef VarRightType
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

	public static ISetVar GetRootAsISetVar(ByteBuffer _bb)
	{
		return GetRootAsISetVar(_bb, default);
	}

	public static ISetVar GetRootAsISetVar(ByteBuffer _bb, ISetVar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetVar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? VarLeft<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarLeftAsIConstVarRef()
	{
		return this.VarLeft<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarLeftAsIGlobalVarRef()
	{
		return this.VarLeft<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarLeftAsIOtherVarRef()
	{
		return this.VarLeft<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarLeftAsISelfVarRef()
	{
		return this.VarLeft<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarLeftAsISystemVarRef()
	{
		return this.VarLeft<ISystemVarRef>().Value;
	}

	public TTable? VarRight<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarRightAsIConstVarRef()
	{
		return this.VarRight<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarRightAsIGlobalVarRef()
	{
		return this.VarRight<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarRightAsIOtherVarRef()
	{
		return this.VarRight<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarRightAsISelfVarRef()
	{
		return this.VarRight<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarRightAsISystemVarRef()
	{
		return this.VarRight<ISystemVarRef>().Value;
	}
}
