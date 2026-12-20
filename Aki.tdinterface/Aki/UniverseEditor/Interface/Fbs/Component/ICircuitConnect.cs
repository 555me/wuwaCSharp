using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICircuitConnect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETurntableConnectorGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETurntableConnectorGameplayType.CircuitConnect;
			}
			return (ETurntableConnectorGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCircuitConnectMode ModeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCircuitConnectMode.NONE;
			}
			return (TCircuitConnectMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCircuitConnectPowerOutputDirection PowerOutputDirectionType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TCircuitConnectPowerOutputDirection.NONE;
			}
			return (TCircuitConnectPowerOutputDirection)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float RotationSpeed
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ConnectTolerance
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float AngleTolerance
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int LinkageGroupsLength
	{
		get
		{
			int num = __p.__offset(20);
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
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICircuitConnect GetRootAsICircuitConnect(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnect(_bb, default);
	}

	public static ICircuitConnect GetRootAsICircuitConnect(ByteBuffer _bb, ICircuitConnect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Mode<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICircuitConnectThreeRings ModeAsICircuitConnectThreeRings()
	{
		return this.Mode<ICircuitConnectThreeRings>().Value;
	}

	public ICircuitConnectTwoRings ModeAsICircuitConnectTwoRings()
	{
		return this.Mode<ICircuitConnectTwoRings>().Value;
	}

	public TTable? PowerOutputDirection<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICircuitConnectPowerOutputInward PowerOutputDirectionAsICircuitConnectPowerOutputInward()
	{
		return this.PowerOutputDirection<ICircuitConnectPowerOutputInward>().Value;
	}

	public ICircuitConnectPowerOutputOutward PowerOutputDirectionAsICircuitConnectPowerOutputOutward()
	{
		return this.PowerOutputDirection<ICircuitConnectPowerOutputOutward>().Value;
	}

	public ICircuitConnectLinkageGroup? LinkageGroups(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(ICircuitConnectLinkageGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
