using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IFishParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EParamsPreset Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EParamsPreset.Decal;
			}
			return (EParamsPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TFishState StateType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TFishState.NONE;
			}
			return (TFishState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFishParams GetRootAsIFishParams(ByteBuffer _bb)
	{
		return GetRootAsIFishParams(_bb, default);
	}

	public static IFishParams GetRootAsIFishParams(ByteBuffer _bb, IFishParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFishParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? State<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFishDestroyState StateAsIFishDestroyState()
	{
		return this.State<IFishDestroyState>().Value;
	}

	public IFishFollowState StateAsIFishFollowState()
	{
		return this.State<IFishFollowState>().Value;
	}

	public IFishIdleState StateAsIFishIdleState()
	{
		return this.State<IFishIdleState>().Value;
	}

	public IFishSplinePatrolState StateAsIFishSplinePatrolState()
	{
		return this.State<IFishSplinePatrolState>().Value;
	}
}
