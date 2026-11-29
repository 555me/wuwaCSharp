using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ISkillUseType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESkillUseType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESkillUseType.RoleSkill;
			}
			return (ESkillUseType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISkillUseType GetRootAsISkillUseType(ByteBuffer _bb)
	{
		return GetRootAsISkillUseType(_bb, default);
	}

	public static ISkillUseType GetRootAsISkillUseType(ByteBuffer _bb, ISkillUseType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISkillUseType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISkillUseType> CreateISkillUseType(FlatBufferBuilder builder, ESkillUseType Type = ESkillUseType.RoleSkill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISkillUseType(builder);
	}

	public static void StartISkillUseType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESkillUseType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISkillUseType> EndISkillUseType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISkillUseType>(builder.EndTable());
	}

	public ISkillUseTypeT UnPack()
	{
		ISkillUseTypeT skillUseTypeT = new ISkillUseTypeT();
		UnPackTo(skillUseTypeT);
		return skillUseTypeT;
	}

	public void UnPackTo(ISkillUseTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISkillUseType> Pack(FlatBufferBuilder builder, ISkillUseTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISkillUseType(builder, _o.Type);
	}
}
