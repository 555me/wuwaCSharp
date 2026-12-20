using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchTrailChainEffectState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESwitchEffectStateEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESwitchEffectStateEffectType.ScreenEffect;
			}
			return (ESwitchEffectStateEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Count
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TPos2 PosType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TPos2.NONE;
			}
			return (TPos2)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISwitchTrailChainEffectState GetRootAsISwitchTrailChainEffectState(ByteBuffer _bb)
	{
		return GetRootAsISwitchTrailChainEffectState(_bb, default);
	}

	public static ISwitchTrailChainEffectState GetRootAsISwitchTrailChainEffectState(ByteBuffer _bb, ISwitchTrailChainEffectState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchTrailChainEffectState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Pos<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAbsolutePos2 PosAsIAbsolutePos2()
	{
		return this.Pos<IAbsolutePos2>().Value;
	}

	public IEntityPos2 PosAsIEntityPos2()
	{
		return this.Pos<IEntityPos2>().Value;
	}

	public IPlayerPos2 PosAsIPlayerPos2()
	{
		return this.Pos<IPlayerPos2>().Value;
	}

	public IEffectPlayerPos2 PosAsIEffectPlayerPos2()
	{
		return this.Pos<IEffectPlayerPos2>().Value;
	}

	public IEffectEntityPos2 PosAsIEffectEntityPos2()
	{
		return this.Pos<IEffectEntityPos2>().Value;
	}
}
