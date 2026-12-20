using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAudioVehicleFeature : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleFeatureFlag Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleFeatureFlag.None;
			}
			return (EVehicleFeatureFlag)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVehicleAudioConfig? AudioConfigs
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVehicleAudioConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IAudioVehicleFeature GetRootAsIAudioVehicleFeature(ByteBuffer _bb)
	{
		return GetRootAsIAudioVehicleFeature(_bb, default);
	}

	public static IAudioVehicleFeature GetRootAsIAudioVehicleFeature(ByteBuffer _bb, IAudioVehicleFeature obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAudioVehicleFeature __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
