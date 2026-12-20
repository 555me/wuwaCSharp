using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchEffectState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectType.Effect;
			}
			return (EEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Path
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TSwitchEffectStateEffectType EffectTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TSwitchEffectStateEffectType.NONE;
			}
			return (TSwitchEffectStateEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetStateIndex
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static ISwitchEffectState GetRootAsISwitchEffectState(ByteBuffer _bb)
	{
		return GetRootAsISwitchEffectState(_bb, default);
	}

	public static ISwitchEffectState GetRootAsISwitchEffectState(ByteBuffer _bb, ISwitchEffectState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchEffectState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EffectType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISwitchScreenEffectState EffectTypeAsISwitchScreenEffectState()
	{
		return this.EffectType<ISwitchScreenEffectState>().Value;
	}

	public ISwitchTrailChainEffectState EffectTypeAsISwitchTrailChainEffectState()
	{
		return this.EffectType<ISwitchTrailChainEffectState>().Value;
	}
}
