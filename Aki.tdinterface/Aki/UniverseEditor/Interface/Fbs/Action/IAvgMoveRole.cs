using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAvgMoveRole : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RoleId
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

	public EAvgRoleAnimationType AnimationType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EAvgRoleAnimationType.Idle;
			}
			return (EAvgRoleAnimationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsAnimationLoop
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EAvgRolePosition TargetPosition
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EAvgRolePosition.Center;
			}
			return (EAvgRolePosition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IEaseData? EaseCurve
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IEaseData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IAvgMoveRole GetRootAsIAvgMoveRole(ByteBuffer _bb)
	{
		return GetRootAsIAvgMoveRole(_bb, default);
	}

	public static IAvgMoveRole GetRootAsIAvgMoveRole(ByteBuffer _bb, IAvgMoveRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAvgMoveRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
