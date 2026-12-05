using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableSectionalSkillOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESkillOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESkillOperationType.Enable;
			}
			return (ESkillOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDisplayModeInSkillOp DisplayMode
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDisplayModeInSkillOp.Ashen;
			}
			return (EDisplayModeInSkillOp)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IDisableExploreSkill? DisableExploreSkill
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IDisableExploreSkill).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool DisableSkillWheel
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IDisableBattleSkillOptions? DisableBattleSkill
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IDisableBattleSkillOptions).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool DisableSwitchRole
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ETeamDisplayModeInSkillOp TeamDisplayMode
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return ETeamDisplayModeInSkillOp.Normal;
			}
			return (ETeamDisplayModeInSkillOp)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IDisableSectionalSkillOperation GetRootAsIDisableSectionalSkillOperation(ByteBuffer _bb)
	{
		return GetRootAsIDisableSectionalSkillOperation(_bb, default);
	}

	public static IDisableSectionalSkillOperation GetRootAsIDisableSectionalSkillOperation(ByteBuffer _bb, IDisableSectionalSkillOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableSectionalSkillOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDisableSectionalSkillOperation> CreateIDisableSectionalSkillOperation(FlatBufferBuilder builder, ESkillOperationType Type = ESkillOperationType.Enable, EDisplayModeInSkillOp DisplayMode = EDisplayModeInSkillOp.Ashen, Offset<IDisableExploreSkill> DisableExploreSkillOffset = default(Offset<IDisableExploreSkill>), bool DisableSkillWheel = false, Offset<IDisableBattleSkillOptions> DisableBattleSkillOffset = default(Offset<IDisableBattleSkillOptions>), bool DisableSwitchRole = false, ETeamDisplayModeInSkillOp TeamDisplayMode = ETeamDisplayModeInSkillOp.Normal, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddDisableBattleSkill(builder, DisableBattleSkillOffset);
		AddDisableExploreSkill(builder, DisableExploreSkillOffset);
		AddNullMask(builder, NullMask);
		AddTeamDisplayMode(builder, TeamDisplayMode);
		AddDisableSwitchRole(builder, DisableSwitchRole);
		AddDisableSkillWheel(builder, DisableSkillWheel);
		AddDisplayMode(builder, DisplayMode);
		AddType(builder, Type);
		return EndIDisableSectionalSkillOperation(builder);
	}

	public static void StartIDisableSectionalSkillOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, ESkillOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDisplayMode(FlatBufferBuilder builder, EDisplayModeInSkillOp displayMode)
	{
		builder.AddByte(1, (byte)displayMode, (byte)0);
	}

	public static void AddDisableExploreSkill(FlatBufferBuilder builder, Offset<IDisableExploreSkill> disableExploreSkillOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, disableExploreSkillOffset.Value, 0);
	}

	public static void AddDisableSkillWheel(FlatBufferBuilder builder, bool disableSkillWheel)
	{
		builder.AddBool(3, disableSkillWheel, false);
	}

	public static void AddDisableBattleSkill(FlatBufferBuilder builder, Offset<IDisableBattleSkillOptions> disableBattleSkillOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, disableBattleSkillOffset.Value, 0);
	}

	public static void AddDisableSwitchRole(FlatBufferBuilder builder, bool disableSwitchRole)
	{
		builder.AddBool(5, disableSwitchRole, false);
	}

	public static void AddTeamDisplayMode(FlatBufferBuilder builder, ETeamDisplayModeInSkillOp teamDisplayMode)
	{
		builder.AddByte(6, (byte)teamDisplayMode, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IDisableSectionalSkillOperation> EndIDisableSectionalSkillOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableSectionalSkillOperation>(builder.EndTable());
	}

	public IDisableSectionalSkillOperationT UnPack()
	{
		IDisableSectionalSkillOperationT disableSectionalSkillOperationT = new IDisableSectionalSkillOperationT();
		UnPackTo(disableSectionalSkillOperationT);
		return disableSectionalSkillOperationT;
	}

	public void UnPackTo(IDisableSectionalSkillOperationT _o)
	{
		_o.Type = Type;
		_o.DisplayMode = DisplayMode;
		_o.DisableExploreSkill = (DisableExploreSkill.HasValue ? DisableExploreSkill.Value.UnPack() : null);
		_o.DisableSkillWheel = DisableSkillWheel;
		_o.DisableBattleSkill = (DisableBattleSkill.HasValue ? DisableBattleSkill.Value.UnPack() : null);
		_o.DisableSwitchRole = DisableSwitchRole;
		_o.TeamDisplayMode = TeamDisplayMode;
		_o.NullMask = NullMask;
	}

	public static Offset<IDisableSectionalSkillOperation> Pack(FlatBufferBuilder builder, IDisableSectionalSkillOperationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDisableExploreSkill> disableExploreSkillOffset = ((_o.DisableExploreSkill == null) ? default(Offset<IDisableExploreSkill>) : IDisableExploreSkill.Pack(builder, _o.DisableExploreSkill));
		Offset<IDisableBattleSkillOptions> disableBattleSkillOffset = ((_o.DisableBattleSkill == null) ? default(Offset<IDisableBattleSkillOptions>) : IDisableBattleSkillOptions.Pack(builder, _o.DisableBattleSkill));
		return CreateIDisableSectionalSkillOperation(builder, _o.Type, _o.DisplayMode, disableExploreSkillOffset, _o.DisableSkillWheel, disableBattleSkillOffset, _o.DisableSwitchRole, _o.TeamDisplayMode, _o.NullMask);
	}
}
