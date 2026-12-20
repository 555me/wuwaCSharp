using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAirWallChannelSpawnMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAirWallSpawnMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAirWallSpawnMode.Whole;
			}
			return (EAirWallSpawnMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IAirWallCirclePipeStyle? SpawnStyle
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IAirWallCirclePipeStyle).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IAirWallChannelSpawnMode GetRootAsIAirWallChannelSpawnMode(ByteBuffer _bb)
	{
		return GetRootAsIAirWallChannelSpawnMode(_bb, default);
	}

	public static IAirWallChannelSpawnMode GetRootAsIAirWallChannelSpawnMode(ByteBuffer _bb, IAirWallChannelSpawnMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAirWallChannelSpawnMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
