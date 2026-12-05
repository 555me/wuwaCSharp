using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorCatapult : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMotorCatapultParam? Param
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMotorCatapultParam).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EMotorCatapultSkillType SkillType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EMotorCatapultSkillType.None;
			}
			return (EMotorCatapultSkillType)__p.bb.GetInt(num + __p.bb_pos);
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

	public static IMotorCatapult GetRootAsIMotorCatapult(ByteBuffer _bb)
	{
		return GetRootAsIMotorCatapult(_bb, default);
	}

	public static IMotorCatapult GetRootAsIMotorCatapult(ByteBuffer _bb, IMotorCatapult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorCatapult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMotorCatapult> CreateIMotorCatapult(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, Offset<IMotorCatapultParam> ParamOffset = default(Offset<IMotorCatapultParam>), EMotorCatapultSkillType SkillType = EMotorCatapultSkillType.None, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSkillType(builder, SkillType);
		AddParam(builder, ParamOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIMotorCatapult(builder);
	}

	public static void StartIMotorCatapult(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddParam(FlatBufferBuilder builder, Offset<IMotorCatapultParam> paramOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, paramOffset.Value, 0);
	}

	public static void AddSkillType(FlatBufferBuilder builder, EMotorCatapultSkillType skillType)
	{
		builder.AddInt(2, (int)skillType, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IMotorCatapult> EndIMotorCatapult(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorCatapult>(builder.EndTable());
	}

	public IMotorCatapultT UnPack()
	{
		IMotorCatapultT motorCatapultT = new IMotorCatapultT();
		UnPackTo(motorCatapultT);
		return motorCatapultT;
	}

	public void UnPackTo(IMotorCatapultT _o)
	{
		_o.Type = Type;
		_o.Param = (Param.HasValue ? Param.Value.UnPack() : null);
		_o.SkillType = SkillType;
		_o.NullMask = NullMask;
	}

	public static Offset<IMotorCatapult> Pack(FlatBufferBuilder builder, IMotorCatapultT _o)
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
		Offset<IMotorCatapultParam> paramOffset = ((_o.Param == null) ? default(Offset<IMotorCatapultParam>) : IMotorCatapultParam.Pack(builder, _o.Param));
		return CreateIMotorCatapult(builder, _o.Type, paramOffset, _o.SkillType, _o.NullMask);
	}
}
