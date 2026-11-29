using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveInteractDanmakuTriggerBattleEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveInteractDanmakuTriggerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveInteractDanmakuTriggerType.SkillGenre;
			}
			return (ELiveInteractDanmakuTriggerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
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

	public int BattleEventId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiveInteractDanmakuTriggerBattleEvent GetRootAsILiveInteractDanmakuTriggerBattleEvent(ByteBuffer _bb)
	{
		return GetRootAsILiveInteractDanmakuTriggerBattleEvent(_bb, default);
	}

	public static ILiveInteractDanmakuTriggerBattleEvent GetRootAsILiveInteractDanmakuTriggerBattleEvent(ByteBuffer _bb, ILiveInteractDanmakuTriggerBattleEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveInteractDanmakuTriggerBattleEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveInteractDanmakuTriggerBattleEvent> CreateILiveInteractDanmakuTriggerBattleEvent(FlatBufferBuilder builder, ELiveInteractDanmakuTriggerType Type = ELiveInteractDanmakuTriggerType.SkillGenre, int EntityId = 0, int BattleEventId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBattleEventId(builder, BattleEventId);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndILiveInteractDanmakuTriggerBattleEvent(builder);
	}

	public static void StartILiveInteractDanmakuTriggerBattleEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveInteractDanmakuTriggerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddBattleEventId(FlatBufferBuilder builder, int battleEventId)
	{
		builder.AddInt(2, battleEventId, 0);
	}

	public static Offset<ILiveInteractDanmakuTriggerBattleEvent> EndILiveInteractDanmakuTriggerBattleEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveInteractDanmakuTriggerBattleEvent>(builder.EndTable());
	}

	public ILiveInteractDanmakuTriggerBattleEventT UnPack()
	{
		ILiveInteractDanmakuTriggerBattleEventT liveInteractDanmakuTriggerBattleEventT = new ILiveInteractDanmakuTriggerBattleEventT();
		UnPackTo(liveInteractDanmakuTriggerBattleEventT);
		return liveInteractDanmakuTriggerBattleEventT;
	}

	public void UnPackTo(ILiveInteractDanmakuTriggerBattleEventT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.BattleEventId = BattleEventId;
	}

	public static Offset<ILiveInteractDanmakuTriggerBattleEvent> Pack(FlatBufferBuilder builder, ILiveInteractDanmakuTriggerBattleEventT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveInteractDanmakuTriggerBattleEvent(builder, _o.Type, _o.EntityId, _o.BattleEventId);
	}
}
