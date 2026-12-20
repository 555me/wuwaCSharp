using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollGrabMachineComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public EDollGrabShowcaseBelongType BelongType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDollGrabShowcaseBelongType.LandOfXuanfang;
			}
			return (EDollGrabShowcaseBelongType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float TimeLimit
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

	public float PlayCost
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int ItemsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IDollGrabInfiniteModeData? InfiniteModeData
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IDollGrabInfiniteModeData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string AkEvent
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public static IDollGrabMachineComponent GetRootAsIDollGrabMachineComponent(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabMachineComponent(_bb, default);
	}

	public static IDollGrabMachineComponent GetRootAsIDollGrabMachineComponent(ByteBuffer _bb, IDollGrabMachineComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabMachineComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDollGrabItem? Items(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IDollGrabItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
