using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorSpeedUpConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorParamsChangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorParamsChangeType.SpeedUp;
			}
			return (EMotorParamsChangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EMotorSpeedUpConfigTag SpeedUpTagId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EMotorSpeedUpConfigTag.None;
			}
			return (EMotorSpeedUpConfigTag)__p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IMotorSpeedUpConfig GetRootAsIMotorSpeedUpConfig(ByteBuffer _bb)
	{
		return GetRootAsIMotorSpeedUpConfig(_bb, default);
	}

	public static IMotorSpeedUpConfig GetRootAsIMotorSpeedUpConfig(ByteBuffer _bb, IMotorSpeedUpConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorSpeedUpConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
