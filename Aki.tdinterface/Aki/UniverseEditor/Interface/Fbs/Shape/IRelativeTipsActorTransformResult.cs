using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IRelativeTipsActorTransformResult : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsSuccess
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Reason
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

	public ETipsActorTransformType Type
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ETipsActorTransformType.Absolute;
			}
			return (ETipsActorTransformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IShapeTransform? TransformWorld
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IShapeTransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IHollowTipsActorComponent? HollowTipsActorComponent
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IHollowTipsActorComponent).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IShapeTransform? TransformEntity
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IShapeTransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IRelativeTipsActorTransformResult GetRootAsIRelativeTipsActorTransformResult(ByteBuffer _bb)
	{
		return GetRootAsIRelativeTipsActorTransformResult(_bb, default);
	}

	public static IRelativeTipsActorTransformResult GetRootAsIRelativeTipsActorTransformResult(ByteBuffer _bb, IRelativeTipsActorTransformResult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRelativeTipsActorTransformResult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
