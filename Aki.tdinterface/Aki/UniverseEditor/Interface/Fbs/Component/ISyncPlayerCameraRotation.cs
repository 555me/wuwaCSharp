using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISyncPlayerCameraRotation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProceduralVisualType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProceduralVisualType.LookAt;
			}
			return (EProceduralVisualType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string RotateNode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int AxesLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ICameraSyncAlignThenSync? ActiveProcess
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraSyncAlignThenSync).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICameraSyncInvalidReset? InvalidProcess
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraSyncInvalidReset).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ISyncPlayerCameraRotation GetRootAsISyncPlayerCameraRotation(ByteBuffer _bb)
	{
		return GetRootAsISyncPlayerCameraRotation(_bb, default);
	}

	public static ISyncPlayerCameraRotation GetRootAsISyncPlayerCameraRotation(ByteBuffer _bb, ISyncPlayerCameraRotation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISyncPlayerCameraRotation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ERotateAxis Axes(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return ERotateAxis.Yaw;
		}
		return (ERotateAxis)__p.bb.Get(__p.__vector(num) + j);
	}
}
