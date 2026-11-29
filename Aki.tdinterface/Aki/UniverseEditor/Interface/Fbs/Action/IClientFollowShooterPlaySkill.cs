using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientFollowShooterPlaySkill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientFollowShooterLeisureInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientFollowShooterLeisureInteractType.PlayAnimation;
			}
			return (EClientFollowShooterLeisureInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SkillId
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

	public static IClientFollowShooterPlaySkill GetRootAsIClientFollowShooterPlaySkill(ByteBuffer _bb)
	{
		return GetRootAsIClientFollowShooterPlaySkill(_bb, default);
	}

	public static IClientFollowShooterPlaySkill GetRootAsIClientFollowShooterPlaySkill(ByteBuffer _bb, IClientFollowShooterPlaySkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientFollowShooterPlaySkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientFollowShooterPlaySkill> CreateIClientFollowShooterPlaySkill(FlatBufferBuilder builder, EClientFollowShooterLeisureInteractType Type = EClientFollowShooterLeisureInteractType.PlayAnimation, int SkillId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSkillId(builder, SkillId);
		AddType(builder, Type);
		return EndIClientFollowShooterPlaySkill(builder);
	}

	public static void StartIClientFollowShooterPlaySkill(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EClientFollowShooterLeisureInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSkillId(FlatBufferBuilder builder, int skillId)
	{
		builder.AddInt(1, skillId, 0);
	}

	public static Offset<IClientFollowShooterPlaySkill> EndIClientFollowShooterPlaySkill(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientFollowShooterPlaySkill>(builder.EndTable());
	}

	public IClientFollowShooterPlaySkillT UnPack()
	{
		IClientFollowShooterPlaySkillT clientFollowShooterPlaySkillT = new IClientFollowShooterPlaySkillT();
		UnPackTo(clientFollowShooterPlaySkillT);
		return clientFollowShooterPlaySkillT;
	}

	public void UnPackTo(IClientFollowShooterPlaySkillT _o)
	{
		_o.Type = Type;
		_o.SkillId = SkillId;
	}

	public static Offset<IClientFollowShooterPlaySkill> Pack(FlatBufferBuilder builder, IClientFollowShooterPlaySkillT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientFollowShooterPlaySkill(builder, _o.Type, _o.SkillId);
	}
}
