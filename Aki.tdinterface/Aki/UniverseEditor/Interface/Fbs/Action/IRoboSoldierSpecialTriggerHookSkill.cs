using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRoboSoldierSpecialTriggerHookSkill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExecClientBattleActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return (EExecClientBattleActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int HookEntityId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoboSoldierSpecialTriggerHookSkill GetRootAsIRoboSoldierSpecialTriggerHookSkill(ByteBuffer _bb)
	{
		return GetRootAsIRoboSoldierSpecialTriggerHookSkill(_bb, default);
	}

	public static IRoboSoldierSpecialTriggerHookSkill GetRootAsIRoboSoldierSpecialTriggerHookSkill(ByteBuffer _bb, IRoboSoldierSpecialTriggerHookSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoboSoldierSpecialTriggerHookSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoboSoldierSpecialTriggerHookSkill> CreateIRoboSoldierSpecialTriggerHookSkill(FlatBufferBuilder builder, EExecClientBattleActionType Type = EExecClientBattleActionType.SendTagEventToControlCharacter, int HookEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddHookEntityId(builder, HookEntityId);
		AddType(builder, Type);
		return EndIRoboSoldierSpecialTriggerHookSkill(builder);
	}

	public static void StartIRoboSoldierSpecialTriggerHookSkill(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EExecClientBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHookEntityId(FlatBufferBuilder builder, int hookEntityId)
	{
		builder.AddInt(1, hookEntityId, 0);
	}

	public static Offset<IRoboSoldierSpecialTriggerHookSkill> EndIRoboSoldierSpecialTriggerHookSkill(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoboSoldierSpecialTriggerHookSkill>(builder.EndTable());
	}

	public IRoboSoldierSpecialTriggerHookSkillT UnPack()
	{
		IRoboSoldierSpecialTriggerHookSkillT roboSoldierSpecialTriggerHookSkillT = new IRoboSoldierSpecialTriggerHookSkillT();
		UnPackTo(roboSoldierSpecialTriggerHookSkillT);
		return roboSoldierSpecialTriggerHookSkillT;
	}

	public void UnPackTo(IRoboSoldierSpecialTriggerHookSkillT _o)
	{
		_o.Type = Type;
		_o.HookEntityId = HookEntityId;
	}

	public static Offset<IRoboSoldierSpecialTriggerHookSkill> Pack(FlatBufferBuilder builder, IRoboSoldierSpecialTriggerHookSkillT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoboSoldierSpecialTriggerHookSkill(builder, _o.Type, _o.HookEntityId);
	}
}
