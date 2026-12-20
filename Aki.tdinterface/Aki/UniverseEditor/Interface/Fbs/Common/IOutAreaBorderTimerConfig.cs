using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IOutAreaBorderTimerConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOutAreaBorderType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOutAreaBorderType.TeleportTimer;
			}
			return (EOutAreaBorderType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float OutAreaBorderTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int TeleportTransitionConfigId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IOutAreaBorderDownTimeTextTip? OutAreaBorderTipOption
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IOutAreaBorderDownTimeTextTip).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IOutAreaBorderBuffEffect? OutAreaBorderEffectOption
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IOutAreaBorderBuffEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IOutAreaBorderTimerConfig GetRootAsIOutAreaBorderTimerConfig(ByteBuffer _bb)
	{
		return GetRootAsIOutAreaBorderTimerConfig(_bb, default);
	}

	public static IOutAreaBorderTimerConfig GetRootAsIOutAreaBorderTimerConfig(ByteBuffer _bb, IOutAreaBorderTimerConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOutAreaBorderTimerConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
