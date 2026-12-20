using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDestroyPrefab : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVarRef VarNameType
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

	public static IDestroyPrefab GetRootAsIDestroyPrefab(ByteBuffer _bb)
	{
		return GetRootAsIDestroyPrefab(_bb, default);
	}

	public static IDestroyPrefab GetRootAsIDestroyPrefab(ByteBuffer _bb, IDestroyPrefab obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDestroyPrefab __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? VarName<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarNameAsIConstVarRef()
	{
		return this.VarName<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarNameAsIGlobalVarRef()
	{
		return this.VarName<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarNameAsIOtherVarRef()
	{
		return this.VarName<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarNameAsISelfVarRef()
	{
		return this.VarName<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarNameAsISystemVarRef()
	{
		return this.VarName<ISystemVarRef>().Value;
	}
}
