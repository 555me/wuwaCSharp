using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMp4GamepadShake : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGamepadShakeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGamepadShakeType.Onetime;
			}
			return (EGamepadShakeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMp4GamepadShakeFadeInConfig? FadeInConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMp4GamepadShakeFadeInConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IMp4GamepadShakeFadeOutConfig? FadeOutConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMp4GamepadShakeFadeOutConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float ShakeScale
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMp4GamepadShake GetRootAsIMp4GamepadShake(ByteBuffer _bb)
	{
		return GetRootAsIMp4GamepadShake(_bb, default);
	}

	public static IMp4GamepadShake GetRootAsIMp4GamepadShake(ByteBuffer _bb, IMp4GamepadShake obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMp4GamepadShake __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
