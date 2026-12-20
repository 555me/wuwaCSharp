using Aki.UniverseEditor.Interface.Fbs.Shape;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFoxJumpPositionOnPathDrivenSpawnedActor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFoxJumpInteractPointRelationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFoxJumpInteractPointRelationType.ThisEntity;
			}
			return (EFoxJumpInteractPointRelationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Offset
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

	public IVectorInfo? RaycastDestOffset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IFoxJumpShapeAndPointsParams? BottomParams
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFoxJumpShapeAndPointsParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int BottomRangeSplineEntityId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IFoxJumpShapeAndPointsParams? TopParams
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IFoxJumpShapeAndPointsParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IBoxTriggerShape? HollowShape
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IBoxTriggerShape).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFoxJumpPositionOnPathDrivenSpawnedActor GetRootAsIFoxJumpPositionOnPathDrivenSpawnedActor(ByteBuffer _bb)
	{
		return GetRootAsIFoxJumpPositionOnPathDrivenSpawnedActor(_bb, default);
	}

	public static IFoxJumpPositionOnPathDrivenSpawnedActor GetRootAsIFoxJumpPositionOnPathDrivenSpawnedActor(ByteBuffer _bb, IFoxJumpPositionOnPathDrivenSpawnedActor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFoxJumpPositionOnPathDrivenSpawnedActor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
