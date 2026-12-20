using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISystemModuleDataSyncMotorRacing : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESyncDataSystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESyncDataSystemType.MotorRacing;
			}
			return (ESyncDataSystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MotorParkourId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int VarsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static ISystemModuleDataSyncMotorRacing GetRootAsISystemModuleDataSyncMotorRacing(ByteBuffer _bb)
	{
		return GetRootAsISystemModuleDataSyncMotorRacing(_bb, default);
	}

	public static ISystemModuleDataSyncMotorRacing GetRootAsISystemModuleDataSyncMotorRacing(ByteBuffer _bb, ISystemModuleDataSyncMotorRacing obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISystemModuleDataSyncMotorRacing __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IMotorParkourSystemVar? Vars(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IMotorParkourSystemVar).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
