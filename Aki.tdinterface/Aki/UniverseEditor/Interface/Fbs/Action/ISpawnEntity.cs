using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISpawnEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityDataId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ITransform? Transform
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TVarRef SaveType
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

	public static ISpawnEntity GetRootAsISpawnEntity(ByteBuffer _bb)
	{
		return GetRootAsISpawnEntity(_bb, default);
	}

	public static ISpawnEntity GetRootAsISpawnEntity(ByteBuffer _bb, ISpawnEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Save<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef SaveAsIConstVarRef()
	{
		return this.Save<IConstVarRef>().Value;
	}

	public IGlobalVarRef SaveAsIGlobalVarRef()
	{
		return this.Save<IGlobalVarRef>().Value;
	}

	public IOtherVarRef SaveAsIOtherVarRef()
	{
		return this.Save<IOtherVarRef>().Value;
	}

	public ISelfVarRef SaveAsISelfVarRef()
	{
		return this.Save<ISelfVarRef>().Value;
	}

	public ISystemVarRef SaveAsISystemVarRef()
	{
		return this.Save<ISystemVarRef>().Value;
	}
}
