using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableBattleSkillOptions : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsDisablePhantomSkill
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

	public bool IsDisableCharacterSkill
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

	public IDisableCharacterSectionalSkillOption? IsDisableCharacterSectionalSkill
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IDisableCharacterSectionalSkillOption).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IDisableBattleSkillOptions GetRootAsIDisableBattleSkillOptions(ByteBuffer _bb)
	{
		return GetRootAsIDisableBattleSkillOptions(_bb, default);
	}

	public static IDisableBattleSkillOptions GetRootAsIDisableBattleSkillOptions(ByteBuffer _bb, IDisableBattleSkillOptions obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableBattleSkillOptions __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDisableBattleSkillOptions> CreateIDisableBattleSkillOptions(FlatBufferBuilder builder, bool IsDisablePhantomSkill = false, bool IsDisableCharacterSkill = false, Offset<IDisableCharacterSectionalSkillOption> IsDisableCharacterSectionalSkillOffset = default(Offset<IDisableCharacterSectionalSkillOption>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddIsDisableCharacterSectionalSkill(builder, IsDisableCharacterSectionalSkillOffset);
		AddNullMask(builder, NullMask);
		AddIsDisableCharacterSkill(builder, IsDisableCharacterSkill);
		AddIsDisablePhantomSkill(builder, IsDisablePhantomSkill);
		return EndIDisableBattleSkillOptions(builder);
	}

	public static void StartIDisableBattleSkillOptions(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddIsDisablePhantomSkill(FlatBufferBuilder builder, bool isDisablePhantomSkill)
	{
		builder.AddBool(0, isDisablePhantomSkill, false);
	}

	public static void AddIsDisableCharacterSkill(FlatBufferBuilder builder, bool isDisableCharacterSkill)
	{
		builder.AddBool(1, isDisableCharacterSkill, false);
	}

	public static void AddIsDisableCharacterSectionalSkill(FlatBufferBuilder builder, Offset<IDisableCharacterSectionalSkillOption> isDisableCharacterSectionalSkillOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, isDisableCharacterSectionalSkillOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDisableBattleSkillOptions> EndIDisableBattleSkillOptions(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableBattleSkillOptions>(builder.EndTable());
	}

	public IDisableBattleSkillOptionsT UnPack()
	{
		IDisableBattleSkillOptionsT disableBattleSkillOptionsT = new IDisableBattleSkillOptionsT();
		UnPackTo(disableBattleSkillOptionsT);
		return disableBattleSkillOptionsT;
	}

	public void UnPackTo(IDisableBattleSkillOptionsT _o)
	{
		_o.IsDisablePhantomSkill = IsDisablePhantomSkill;
		_o.IsDisableCharacterSkill = IsDisableCharacterSkill;
		_o.IsDisableCharacterSectionalSkill = (IsDisableCharacterSectionalSkill.HasValue ? IsDisableCharacterSectionalSkill.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IDisableBattleSkillOptions> Pack(FlatBufferBuilder builder, IDisableBattleSkillOptionsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDisableCharacterSectionalSkillOption> isDisableCharacterSectionalSkillOffset = ((_o.IsDisableCharacterSectionalSkill == null) ? default(Offset<IDisableCharacterSectionalSkillOption>) : IDisableCharacterSectionalSkillOption.Pack(builder, _o.IsDisableCharacterSectionalSkill));
		return CreateIDisableBattleSkillOptions(builder, _o.IsDisablePhantomSkill, _o.IsDisableCharacterSkill, isDisableCharacterSectionalSkillOffset, _o.NullMask);
	}
}
