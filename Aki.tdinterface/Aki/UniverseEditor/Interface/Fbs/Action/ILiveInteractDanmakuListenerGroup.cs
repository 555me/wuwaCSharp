using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveInteractDanmakuListenerGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TLiveInteractDanmakuTrigger TriggerType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TLiveInteractDanmakuTrigger.NONE;
			}
			return (TLiveInteractDanmakuTrigger)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DanmakuPoolId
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

	public int TriggerCount
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxTriggerCount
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

	public static ILiveInteractDanmakuListenerGroup GetRootAsILiveInteractDanmakuListenerGroup(ByteBuffer _bb)
	{
		return GetRootAsILiveInteractDanmakuListenerGroup(_bb, default);
	}

	public static ILiveInteractDanmakuListenerGroup GetRootAsILiveInteractDanmakuListenerGroup(ByteBuffer _bb, ILiveInteractDanmakuListenerGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveInteractDanmakuListenerGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Trigger<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILiveInteractDanmakuTriggerBattleEvent TriggerAsILiveInteractDanmakuTriggerBattleEvent()
	{
		return this.Trigger<ILiveInteractDanmakuTriggerBattleEvent>().Value;
	}

	public ILiveInteractDanmakuTriggerSkillGenre TriggerAsILiveInteractDanmakuTriggerSkillGenre()
	{
		return this.Trigger<ILiveInteractDanmakuTriggerSkillGenre>().Value;
	}

	public ILiveInteractDanmakuTriggerSkillId TriggerAsILiveInteractDanmakuTriggerSkillId()
	{
		return this.Trigger<ILiveInteractDanmakuTriggerSkillId>().Value;
	}
}
