using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGamepadShakeOptions : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string KuroForceFeedbackEffect
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TGamepadShakeConfig GamepadShakeConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TGamepadShakeConfig.NONE;
			}
			return (TGamepadShakeConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IGamepadShakeOptions GetRootAsIGamepadShakeOptions(ByteBuffer _bb)
	{
		return GetRootAsIGamepadShakeOptions(_bb, default);
	}

	public static IGamepadShakeOptions GetRootAsIGamepadShakeOptions(ByteBuffer _bb, IGamepadShakeOptions obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGamepadShakeOptions __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? GamepadShakeConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAttenuatedGamepadShake GamepadShakeConfigAsIAttenuatedGamepadShake()
	{
		return this.GamepadShakeConfig<IAttenuatedGamepadShake>().Value;
	}

	public IContinualGamepadShake GamepadShakeConfigAsIContinualGamepadShake()
	{
		return this.GamepadShakeConfig<IContinualGamepadShake>().Value;
	}

	public IMp4GamepadShake GamepadShakeConfigAsIMp4GamepadShake()
	{
		return this.GamepadShakeConfig<IMp4GamepadShake>().Value;
	}

	public IOnetimeGamepadShake GamepadShakeConfigAsIOnetimeGamepadShake()
	{
		return this.GamepadShakeConfig<IOnetimeGamepadShake>().Value;
	}
}
