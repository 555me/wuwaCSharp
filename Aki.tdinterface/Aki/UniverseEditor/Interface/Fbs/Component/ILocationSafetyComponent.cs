using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILocationSafetyComponent : IFlatbufferObject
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

	public EDetectionFrequency DetectionFrequency
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDetectionFrequency.Low;
			}
			return (EDetectionFrequency)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? SafeLocation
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ILocationSafetyComponent GetRootAsILocationSafetyComponent(ByteBuffer _bb)
	{
		return GetRootAsILocationSafetyComponent(_bb, default);
	}

	public static ILocationSafetyComponent GetRootAsILocationSafetyComponent(ByteBuffer _bb, ILocationSafetyComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILocationSafetyComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
