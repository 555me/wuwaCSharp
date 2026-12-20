using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMovementPerformConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int VehicleMontagePlayConfigsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PlayerSpeedEffectConfigsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMovementPerformConfig GetRootAsIMovementPerformConfig(ByteBuffer _bb)
	{
		return GetRootAsIMovementPerformConfig(_bb, default);
	}

	public static IMovementPerformConfig GetRootAsIMovementPerformConfig(ByteBuffer _bb, IMovementPerformConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMovementPerformConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IVehicleMontagePlayConfig? VehicleMontagePlayConfigs(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IVehicleMontagePlayConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ISpeedEffectConfig? PlayerSpeedEffectConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISpeedEffectConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
