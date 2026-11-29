using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFinishKuroSimpleCombatKillMonster : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int KuroSimpleCombatSpawnMonsterConfigId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFinishKuroSimpleCombatKillMonster GetRootAsIFinishKuroSimpleCombatKillMonster(ByteBuffer _bb)
	{
		return GetRootAsIFinishKuroSimpleCombatKillMonster(_bb, default);
	}

	public static IFinishKuroSimpleCombatKillMonster GetRootAsIFinishKuroSimpleCombatKillMonster(ByteBuffer _bb, IFinishKuroSimpleCombatKillMonster obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishKuroSimpleCombatKillMonster __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFinishKuroSimpleCombatKillMonster> CreateIFinishKuroSimpleCombatKillMonster(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), int KuroSimpleCombatSpawnMonsterConfigId = 0, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddKuroSimpleCombatSpawnMonsterConfigId(builder, KuroSimpleCombatSpawnMonsterConfigId);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIFinishKuroSimpleCombatKillMonster(builder);
	}

	public static void StartIFinishKuroSimpleCombatKillMonster(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddKuroSimpleCombatSpawnMonsterConfigId(FlatBufferBuilder builder, int kuroSimpleCombatSpawnMonsterConfigId)
	{
		builder.AddInt(2, kuroSimpleCombatSpawnMonsterConfigId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IFinishKuroSimpleCombatKillMonster> EndIFinishKuroSimpleCombatKillMonster(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishKuroSimpleCombatKillMonster>(builder.EndTable());
	}

	public IFinishKuroSimpleCombatKillMonsterT UnPack()
	{
		IFinishKuroSimpleCombatKillMonsterT finishKuroSimpleCombatKillMonsterT = new IFinishKuroSimpleCombatKillMonsterT();
		UnPackTo(finishKuroSimpleCombatKillMonsterT);
		return finishKuroSimpleCombatKillMonsterT;
	}

	public void UnPackTo(IFinishKuroSimpleCombatKillMonsterT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.KuroSimpleCombatSpawnMonsterConfigId = KuroSimpleCombatSpawnMonsterConfigId;
		_o.NullMask = NullMask;
	}

	public static Offset<IFinishKuroSimpleCombatKillMonster> Pack(FlatBufferBuilder builder, IFinishKuroSimpleCombatKillMonsterT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		return CreateIFinishKuroSimpleCombatKillMonster(builder, _o.Type, preConditionsOffset, _o.KuroSimpleCombatSpawnMonsterConfigId, _o.NullMask);
	}
}
