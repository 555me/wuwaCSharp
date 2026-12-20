using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehiclePlayPassengerVoice : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGondolaVoiceTriggeredType TriggerType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGondolaVoiceTriggeredType.FindTreasure;
			}
			return (EGondolaVoiceTriggeredType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPlayVoicePassengersConfig? TriggerPassengers
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayVoicePassengersConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int TriggerParamsLength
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

	public static IVehiclePlayPassengerVoice GetRootAsIVehiclePlayPassengerVoice(ByteBuffer _bb)
	{
		return GetRootAsIVehiclePlayPassengerVoice(_bb, default);
	}

	public static IVehiclePlayPassengerVoice GetRootAsIVehiclePlayPassengerVoice(ByteBuffer _bb, IVehiclePlayPassengerVoice obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehiclePlayPassengerVoice __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float TriggerParams(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}
}
