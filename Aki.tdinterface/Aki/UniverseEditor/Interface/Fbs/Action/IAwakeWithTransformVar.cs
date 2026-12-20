using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAwakeWithTransformVar : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAwakePosType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAwakePosType.TransformVar;
			}
			return (EAwakePosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef TransformVarType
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

	public static IAwakeWithTransformVar GetRootAsIAwakeWithTransformVar(ByteBuffer _bb)
	{
		return GetRootAsIAwakeWithTransformVar(_bb, default);
	}

	public static IAwakeWithTransformVar GetRootAsIAwakeWithTransformVar(ByteBuffer _bb, IAwakeWithTransformVar obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAwakeWithTransformVar __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TransformVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef TransformVarAsIConstVarRef()
	{
		return this.TransformVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef TransformVarAsIGlobalVarRef()
	{
		return this.TransformVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef TransformVarAsIOtherVarRef()
	{
		return this.TransformVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef TransformVarAsISelfVarRef()
	{
		return this.TransformVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef TransformVarAsISystemVarRef()
	{
		return this.TransformVar<ISystemVarRef>().Value;
	}
}
