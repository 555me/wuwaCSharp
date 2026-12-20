using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IEnergyFishStateConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string State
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

	public TEnergyFishState ParamsType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TEnergyFishState.NONE;
			}
			return (TEnergyFishState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IEnergyFishStateConfig GetRootAsIEnergyFishStateConfig(ByteBuffer _bb)
	{
		return GetRootAsIEnergyFishStateConfig(_bb, default);
	}

	public static IEnergyFishStateConfig GetRootAsIEnergyFishStateConfig(ByteBuffer _bb, IEnergyFishStateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnergyFishStateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Params<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEnergyFishFollowState ParamsAsIEnergyFishFollowState()
	{
		return this.Params<IEnergyFishFollowState>().Value;
	}

	public IEnergyFishSplineState ParamsAsIEnergyFishSplineState()
	{
		return this.Params<IEnergyFishSplineState>().Value;
	}
}
