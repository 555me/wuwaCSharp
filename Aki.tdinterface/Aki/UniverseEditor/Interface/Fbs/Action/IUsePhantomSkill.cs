using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUsePhantomSkill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhantomSkillType SkillType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhantomSkillType.ChallengeSuccess;
			}
			return (EPhantomSkillType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ISkillBlackboardVector? BlackboardPos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISkillBlackboardVector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISkillBlackboardVector? BlackboardRot
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISkillBlackboardVector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUsePhantomSkill GetRootAsIUsePhantomSkill(ByteBuffer _bb)
	{
		return GetRootAsIUsePhantomSkill(_bb, default);
	}

	public static IUsePhantomSkill GetRootAsIUsePhantomSkill(ByteBuffer _bb, IUsePhantomSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUsePhantomSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUsePhantomSkill> CreateIUsePhantomSkill(FlatBufferBuilder builder, EPhantomSkillType SkillType = EPhantomSkillType.ChallengeSuccess, Offset<ISkillBlackboardVector> BlackboardPosOffset = default(Offset<ISkillBlackboardVector>), Offset<ISkillBlackboardVector> BlackboardRotOffset = default(Offset<ISkillBlackboardVector>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBlackboardRot(builder, BlackboardRotOffset);
		AddBlackboardPos(builder, BlackboardPosOffset);
		AddSkillType(builder, SkillType);
		return EndIUsePhantomSkill(builder);
	}

	public static void StartIUsePhantomSkill(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddSkillType(FlatBufferBuilder builder, EPhantomSkillType skillType)
	{
		builder.AddByte(0, (byte)skillType, (byte)0);
	}

	public static void AddBlackboardPos(FlatBufferBuilder builder, Offset<ISkillBlackboardVector> blackboardPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, blackboardPosOffset.Value, 0);
	}

	public static void AddBlackboardRot(FlatBufferBuilder builder, Offset<ISkillBlackboardVector> blackboardRotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, blackboardRotOffset.Value, 0);
	}

	public static Offset<IUsePhantomSkill> EndIUsePhantomSkill(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUsePhantomSkill>(builder.EndTable());
	}

	public IUsePhantomSkillT UnPack()
	{
		IUsePhantomSkillT usePhantomSkillT = new IUsePhantomSkillT();
		UnPackTo(usePhantomSkillT);
		return usePhantomSkillT;
	}

	public void UnPackTo(IUsePhantomSkillT _o)
	{
		_o.SkillType = SkillType;
		_o.BlackboardPos = (BlackboardPos.HasValue ? BlackboardPos.Value.UnPack() : null);
		_o.BlackboardRot = (BlackboardRot.HasValue ? BlackboardRot.Value.UnPack() : null);
	}

	public static Offset<IUsePhantomSkill> Pack(FlatBufferBuilder builder, IUsePhantomSkillT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISkillBlackboardVector> blackboardPosOffset = ((_o.BlackboardPos == null) ? default(Offset<ISkillBlackboardVector>) : ISkillBlackboardVector.Pack(builder, _o.BlackboardPos));
		Offset<ISkillBlackboardVector> blackboardRotOffset = ((_o.BlackboardRot == null) ? default(Offset<ISkillBlackboardVector>) : ISkillBlackboardVector.Pack(builder, _o.BlackboardRot));
		return CreateIUsePhantomSkill(builder, _o.SkillType, blackboardPosOffset, blackboardRotOffset);
	}
}
