using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoveToPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMoveSceneItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMoveSceneItemType.MoveToPoint;
			}
			return (EMoveSceneItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Point
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Time
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public TMoveToPointType MoveMotionType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TMoveToPointType.NONE;
			}
			return (TMoveToPointType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMoveToPoint GetRootAsIMoveToPoint(ByteBuffer _bb)
	{
		return GetRootAsIMoveToPoint(_bb, default);
	}

	public static IMoveToPoint GetRootAsIMoveToPoint(ByteBuffer _bb, IMoveToPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoveToPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveMotion<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUniformMotion MoveMotionAsIUniformMotion()
	{
		return this.MoveMotion<IUniformMotion>().Value;
	}

	public IVariableMotion MoveMotionAsIVariableMotion()
	{
		return this.MoveMotion<IVariableMotion>().Value;
	}
}
