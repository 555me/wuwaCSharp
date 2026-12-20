using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDriveMotorInSpecConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TMotorParamsChangeConfig MotorParamsChangeConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TMotorParamsChangeConfig.NONE;
			}
			return (TMotorParamsChangeConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsEnableNitrogen
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DisableInputLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float Duration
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

	public bool IsAffectedByTimeStop
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool CanBeInterrupted
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IDriveMotorInSpecConfig GetRootAsIDriveMotorInSpecConfig(ByteBuffer _bb)
	{
		return GetRootAsIDriveMotorInSpecConfig(_bb, default);
	}

	public static IDriveMotorInSpecConfig GetRootAsIDriveMotorInSpecConfig(ByteBuffer _bb, IDriveMotorInSpecConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDriveMotorInSpecConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MotorParamsChangeConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMotorSpeedDownConfig MotorParamsChangeConfigAsIMotorSpeedDownConfig()
	{
		return this.MotorParamsChangeConfig<IMotorSpeedDownConfig>().Value;
	}

	public IMotorSpeedUpConfig MotorParamsChangeConfigAsIMotorSpeedUpConfig()
	{
		return this.MotorParamsChangeConfig<IMotorSpeedUpConfig>().Value;
	}

	public EPlayerInputConstraintType DisableInput(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return EPlayerInputConstraintType.Left;
		}
		return (EPlayerInputConstraintType)__p.bb.Get(__p.__vector(num) + j);
	}
}
