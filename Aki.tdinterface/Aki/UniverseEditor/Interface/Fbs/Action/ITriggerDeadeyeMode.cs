using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITriggerDeadeyeMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDeadeyeFollowShooterConfig? FollowShooterConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDeadeyeFollowShooterConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FocusOnTagsLength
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

	public float FocusRadius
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

	public float TimeScale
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

	public float TimeScaleTransitionTime
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IDeadeyeFadeOutConfig? FadeOutConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IDeadeyeFadeOutConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDeadeyeEnergyConfig? EnergyConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IDeadeyeEnergyConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDeadeyeCameraConfig? DefaultLookAt
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IDeadeyeCameraConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDeadEyeEffectConfig? EffectConfig
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IDeadEyeEffectConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string FinishSendSelfEvent
	{
		get
		{
			int num = __p.__offset(22);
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
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ITriggerDeadeyeMode GetRootAsITriggerDeadeyeMode(ByteBuffer _bb)
	{
		return GetRootAsITriggerDeadeyeMode(_bb, default);
	}

	public static ITriggerDeadeyeMode GetRootAsITriggerDeadeyeMode(ByteBuffer _bb, ITriggerDeadeyeMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerDeadeyeMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int FocusOnTags(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}
