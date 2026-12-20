using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWoodenOxenAndFlowingHorsesPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleType.Gongduola;
			}
			return (EVehicleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Montage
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

	public IWoodenOxenAndFlowingHorsesPerformConfig? MountPerformLeft
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IWoodenOxenAndFlowingHorsesPerformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IWoodenOxenAndFlowingHorsesPerformConfig? MountPerformRight
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IWoodenOxenAndFlowingHorsesPerformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IWoodenOxenAndFlowingHorsesPerformConfig? DismountPerformLeft
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IWoodenOxenAndFlowingHorsesPerformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IWoodenOxenAndFlowingHorsesPerformConfig? DismountPerformRight
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IWoodenOxenAndFlowingHorsesPerformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IWoodenOxenAndFlowingHorsesPerform GetRootAsIWoodenOxenAndFlowingHorsesPerform(ByteBuffer _bb)
	{
		return GetRootAsIWoodenOxenAndFlowingHorsesPerform(_bb, default);
	}

	public static IWoodenOxenAndFlowingHorsesPerform GetRootAsIWoodenOxenAndFlowingHorsesPerform(ByteBuffer _bb, IWoodenOxenAndFlowingHorsesPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWoodenOxenAndFlowingHorsesPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
