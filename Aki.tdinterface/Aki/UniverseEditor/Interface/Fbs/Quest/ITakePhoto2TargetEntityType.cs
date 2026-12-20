using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2TargetEntityType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETakePhoto2TargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETakePhoto2TargetType.Entity;
			}
			return (ETakePhoto2TargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsOptionalTarget
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ITakePhoto2TargetCameraDistanceCondition? TargetCameraDistanceCondition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2TargetCameraDistanceCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEntityCategory? EntityCategory
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityCategory).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITakePhoto2TargetPosByRangeCondition? TargetPosCondition
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2TargetPosByRangeCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITakePhoto2TargetPlayMontageCondition? TargetPlayMontageCondition
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2TargetPlayMontageCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITakePhoto2TargetAnsTagCondition? TargetAnsTagCondition
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2TargetAnsTagCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int TargetSatisfiedCount
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ITakePhoto2TargetEntityType GetRootAsITakePhoto2TargetEntityType(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2TargetEntityType(_bb, default);
	}

	public static ITakePhoto2TargetEntityType GetRootAsITakePhoto2TargetEntityType(ByteBuffer _bb, ITakePhoto2TargetEntityType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2TargetEntityType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
