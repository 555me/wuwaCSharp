using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorRadioUiFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableFunctionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableFunctionType.TeleportDungeon;
			}
			return (EEnableFunctionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TMotorRadioOperationRestriction DisplayModeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TMotorRadioOperationRestriction.NONE;
			}
			return (TMotorRadioOperationRestriction)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMotorRadioUiFunction GetRootAsIMotorRadioUiFunction(ByteBuffer _bb)
	{
		return GetRootAsIMotorRadioUiFunction(_bb, default);
	}

	public static IMotorRadioUiFunction GetRootAsIMotorRadioUiFunction(ByteBuffer _bb, IMotorRadioUiFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorRadioUiFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DisplayMode<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDisableAllMotorRadioOperation DisplayModeAsIDisableAllMotorRadioOperation()
	{
		return this.DisplayMode<IDisableAllMotorRadioOperation>().Value;
	}

	public IDisableInRangeMotorRadioOperation DisplayModeAsIDisableInRangeMotorRadioOperation()
	{
		return this.DisplayMode<IDisableInRangeMotorRadioOperation>().Value;
	}

	public IEnableAllMotorRadioOperation DisplayModeAsIEnableAllMotorRadioOperation()
	{
		return this.DisplayMode<IEnableAllMotorRadioOperation>().Value;
	}

	public IEnableInRangeMotorRadioOperation DisplayModeAsIEnableInRangeMotorRadioOperation()
	{
		return this.DisplayMode<IEnableInRangeMotorRadioOperation>().Value;
	}
}
