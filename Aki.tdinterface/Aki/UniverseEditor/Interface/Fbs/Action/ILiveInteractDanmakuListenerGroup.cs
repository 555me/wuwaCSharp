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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<ILiveInteractDanmakuListenerGroup> CreateILiveInteractDanmakuListenerGroup(FlatBufferBuilder builder, TLiveInteractDanmakuTrigger Trigger_type = TLiveInteractDanmakuTrigger.NONE, int TriggerOffset = 0, int DanmakuPoolId = 0, int TriggerCount = 0, int MaxTriggerCount = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMaxTriggerCount(builder, MaxTriggerCount);
		AddTriggerCount(builder, TriggerCount);
		AddDanmakuPoolId(builder, DanmakuPoolId);
		AddTrigger(builder, TriggerOffset);
		AddTriggerType(builder, Trigger_type);
		return EndILiveInteractDanmakuListenerGroup(builder);
	}

	public static void StartILiveInteractDanmakuListenerGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddTriggerType(FlatBufferBuilder builder, TLiveInteractDanmakuTrigger triggerType)
	{
		builder.AddByte(0, (byte)triggerType, (byte)0);
	}

	public static void AddTrigger(FlatBufferBuilder builder, int triggerOffset)
	{
		builder.AddOffset(1, triggerOffset, 0);
	}

	public static void AddDanmakuPoolId(FlatBufferBuilder builder, int danmakuPoolId)
	{
		builder.AddInt(2, danmakuPoolId, 0);
	}

	public static void AddTriggerCount(FlatBufferBuilder builder, int triggerCount)
	{
		builder.AddInt(3, triggerCount, 0);
	}

	public static void AddMaxTriggerCount(FlatBufferBuilder builder, int maxTriggerCount)
	{
		builder.AddInt(4, maxTriggerCount, 0);
	}

	public static Offset<ILiveInteractDanmakuListenerGroup> EndILiveInteractDanmakuListenerGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveInteractDanmakuListenerGroup>(builder.EndTable());
	}

	public ILiveInteractDanmakuListenerGroupT UnPack()
	{
		ILiveInteractDanmakuListenerGroupT liveInteractDanmakuListenerGroupT = new ILiveInteractDanmakuListenerGroupT();
		UnPackTo(liveInteractDanmakuListenerGroupT);
		return liveInteractDanmakuListenerGroupT;
	}

	public void UnPackTo(ILiveInteractDanmakuListenerGroupT _o)
	{
		_o.Trigger = new TLiveInteractDanmakuTriggerUnion();
		_o.Trigger.Type = TriggerType;
		switch (TriggerType)
		{
		case TLiveInteractDanmakuTrigger.ILiveInteractDanmakuTriggerBattleEvent:
			_o.Trigger.Value = (this.Trigger<ILiveInteractDanmakuTriggerBattleEvent>().HasValue ? this.Trigger<ILiveInteractDanmakuTriggerBattleEvent>().Value.UnPack() : null);
			break;
		case TLiveInteractDanmakuTrigger.ILiveInteractDanmakuTriggerSkillGenre:
			_o.Trigger.Value = (this.Trigger<ILiveInteractDanmakuTriggerSkillGenre>().HasValue ? this.Trigger<ILiveInteractDanmakuTriggerSkillGenre>().Value.UnPack() : null);
			break;
		case TLiveInteractDanmakuTrigger.ILiveInteractDanmakuTriggerSkillId:
			_o.Trigger.Value = (this.Trigger<ILiveInteractDanmakuTriggerSkillId>().HasValue ? this.Trigger<ILiveInteractDanmakuTriggerSkillId>().Value.UnPack() : null);
			break;
		}
		_o.DanmakuPoolId = DanmakuPoolId;
		_o.TriggerCount = TriggerCount;
		_o.MaxTriggerCount = MaxTriggerCount;
	}

	public static Offset<ILiveInteractDanmakuListenerGroup> Pack(FlatBufferBuilder builder, ILiveInteractDanmakuListenerGroupT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TLiveInteractDanmakuTrigger trigger_type = ((_o.Trigger != null) ? _o.Trigger.Type : TLiveInteractDanmakuTrigger.NONE);
		int triggerOffset = ((_o.Trigger != null) ? TLiveInteractDanmakuTriggerUnion.Pack(builder, _o.Trigger) : 0);
		return CreateILiveInteractDanmakuListenerGroup(builder, trigger_type, triggerOffset, _o.DanmakuPoolId, _o.TriggerCount, _o.MaxTriggerCount);
	}
}
