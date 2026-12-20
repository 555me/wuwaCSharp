using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IVarInterval : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVarRef VarMinType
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

	public TVarRef VarMaxType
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

	public static IVarInterval GetRootAsIVarInterval(ByteBuffer _bb)
	{
		return GetRootAsIVarInterval(_bb, default);
	}

	public static IVarInterval GetRootAsIVarInterval(ByteBuffer _bb, IVarInterval obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVarInterval __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? VarMin<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarMinAsIConstVarRef()
	{
		return this.VarMin<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarMinAsIGlobalVarRef()
	{
		return this.VarMin<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarMinAsIOtherVarRef()
	{
		return this.VarMin<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarMinAsISelfVarRef()
	{
		return this.VarMin<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarMinAsISystemVarRef()
	{
		return this.VarMin<ISystemVarRef>().Value;
	}

	public TTable? VarMax<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarMaxAsIConstVarRef()
	{
		return this.VarMax<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarMaxAsIGlobalVarRef()
	{
		return this.VarMax<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarMaxAsIOtherVarRef()
	{
		return this.VarMax<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarMaxAsISelfVarRef()
	{
		return this.VarMax<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarMaxAsISystemVarRef()
	{
		return this.VarMax<ISystemVarRef>().Value;
	}
}
