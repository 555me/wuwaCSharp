using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableCharacterSectionalSkillOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool DisableJump
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableShowClimb
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableAttack
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableDodge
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

	public bool DisableSkill1
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableUltimateSkill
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

	public bool DisableExploreInput
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableSwitchRole1
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableSwitchRole2
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableSwitchRole3
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableLock
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableAim
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDisableCharacterSectionalSkillOption GetRootAsIDisableCharacterSectionalSkillOption(ByteBuffer _bb)
	{
		return GetRootAsIDisableCharacterSectionalSkillOption(_bb, default);
	}

	public static IDisableCharacterSectionalSkillOption GetRootAsIDisableCharacterSectionalSkillOption(ByteBuffer _bb, IDisableCharacterSectionalSkillOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableCharacterSectionalSkillOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDisableCharacterSectionalSkillOption> CreateIDisableCharacterSectionalSkillOption(FlatBufferBuilder builder, bool DisableJump = false, bool DisableShowClimb = false, bool DisableAttack = false, bool DisableDodge = false, bool DisableSkill1 = false, bool DisableUltimateSkill = false, bool DisableExploreInput = false, bool DisableSwitchRole1 = false, bool DisableSwitchRole2 = false, bool DisableSwitchRole3 = false, bool DisableLock = false, bool DisableAim = false, ushort NullMask = 0)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddNullMask(builder, NullMask);
		AddDisableAim(builder, DisableAim);
		AddDisableLock(builder, DisableLock);
		AddDisableSwitchRole3(builder, DisableSwitchRole3);
		AddDisableSwitchRole2(builder, DisableSwitchRole2);
		AddDisableSwitchRole1(builder, DisableSwitchRole1);
		AddDisableExploreInput(builder, DisableExploreInput);
		AddDisableUltimateSkill(builder, DisableUltimateSkill);
		AddDisableSkill1(builder, DisableSkill1);
		AddDisableDodge(builder, DisableDodge);
		AddDisableAttack(builder, DisableAttack);
		AddDisableShowClimb(builder, DisableShowClimb);
		AddDisableJump(builder, DisableJump);
		return EndIDisableCharacterSectionalSkillOption(builder);
	}

	public static void StartIDisableCharacterSectionalSkillOption(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddDisableJump(FlatBufferBuilder builder, bool disableJump)
	{
		builder.AddBool(0, disableJump, false);
	}

	public static void AddDisableShowClimb(FlatBufferBuilder builder, bool disableShowClimb)
	{
		builder.AddBool(1, disableShowClimb, false);
	}

	public static void AddDisableAttack(FlatBufferBuilder builder, bool disableAttack)
	{
		builder.AddBool(2, disableAttack, false);
	}

	public static void AddDisableDodge(FlatBufferBuilder builder, bool disableDodge)
	{
		builder.AddBool(3, disableDodge, false);
	}

	public static void AddDisableSkill1(FlatBufferBuilder builder, bool disableSkill1)
	{
		builder.AddBool(4, disableSkill1, false);
	}

	public static void AddDisableUltimateSkill(FlatBufferBuilder builder, bool disableUltimateSkill)
	{
		builder.AddBool(5, disableUltimateSkill, false);
	}

	public static void AddDisableExploreInput(FlatBufferBuilder builder, bool disableExploreInput)
	{
		builder.AddBool(6, disableExploreInput, false);
	}

	public static void AddDisableSwitchRole1(FlatBufferBuilder builder, bool disableSwitchRole1)
	{
		builder.AddBool(7, disableSwitchRole1, false);
	}

	public static void AddDisableSwitchRole2(FlatBufferBuilder builder, bool disableSwitchRole2)
	{
		builder.AddBool(8, disableSwitchRole2, false);
	}

	public static void AddDisableSwitchRole3(FlatBufferBuilder builder, bool disableSwitchRole3)
	{
		builder.AddBool(9, disableSwitchRole3, false);
	}

	public static void AddDisableLock(FlatBufferBuilder builder, bool disableLock)
	{
		builder.AddBool(10, disableLock, false);
	}

	public static void AddDisableAim(FlatBufferBuilder builder, bool disableAim)
	{
		builder.AddBool(11, disableAim, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(12, nullMask, (ushort)0);
	}

	public static Offset<IDisableCharacterSectionalSkillOption> EndIDisableCharacterSectionalSkillOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableCharacterSectionalSkillOption>(builder.EndTable());
	}

	public IDisableCharacterSectionalSkillOptionT UnPack()
	{
		IDisableCharacterSectionalSkillOptionT disableCharacterSectionalSkillOptionT = new IDisableCharacterSectionalSkillOptionT();
		UnPackTo(disableCharacterSectionalSkillOptionT);
		return disableCharacterSectionalSkillOptionT;
	}

	public void UnPackTo(IDisableCharacterSectionalSkillOptionT _o)
	{
		_o.DisableJump = DisableJump;
		_o.DisableShowClimb = DisableShowClimb;
		_o.DisableAttack = DisableAttack;
		_o.DisableDodge = DisableDodge;
		_o.DisableSkill1 = DisableSkill1;
		_o.DisableUltimateSkill = DisableUltimateSkill;
		_o.DisableExploreInput = DisableExploreInput;
		_o.DisableSwitchRole1 = DisableSwitchRole1;
		_o.DisableSwitchRole2 = DisableSwitchRole2;
		_o.DisableSwitchRole3 = DisableSwitchRole3;
		_o.DisableLock = DisableLock;
		_o.DisableAim = DisableAim;
		_o.NullMask = NullMask;
	}

	public static Offset<IDisableCharacterSectionalSkillOption> Pack(FlatBufferBuilder builder, IDisableCharacterSectionalSkillOptionT _o)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDisableCharacterSectionalSkillOption(builder, _o.DisableJump, _o.DisableShowClimb, _o.DisableAttack, _o.DisableDodge, _o.DisableSkill1, _o.DisableUltimateSkill, _o.DisableExploreInput, _o.DisableSwitchRole1, _o.DisableSwitchRole2, _o.DisableSwitchRole3, _o.DisableLock, _o.DisableAim, _o.NullMask);
	}
}
