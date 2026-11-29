using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IUseSkillCheckBySkillId : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUseSkillCheckType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUseSkillCheckType.CheckSkillGenre;
			}
			return (EUseSkillCheckType)__p.bb.Get(num + __p.bb_pos);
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

	public static IUseSkillCheckBySkillId GetRootAsIUseSkillCheckBySkillId(ByteBuffer _bb)
	{
		return GetRootAsIUseSkillCheckBySkillId(_bb, default);
	}

	public static IUseSkillCheckBySkillId GetRootAsIUseSkillCheckBySkillId(ByteBuffer _bb, IUseSkillCheckBySkillId obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUseSkillCheckBySkillId __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUseSkillCheckBySkillId> CreateIUseSkillCheckBySkillId(FlatBufferBuilder builder, EUseSkillCheckType Type = EUseSkillCheckType.CheckSkillGenre, int SkillId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSkillId(builder, SkillId);
		AddType(builder, Type);
		return EndIUseSkillCheckBySkillId(builder);
	}

	public static void StartIUseSkillCheckBySkillId(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EUseSkillCheckType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSkillId(FlatBufferBuilder builder, int skillId)
	{
		builder.AddInt(1, skillId, 0);
	}

	public static Offset<IUseSkillCheckBySkillId> EndIUseSkillCheckBySkillId(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUseSkillCheckBySkillId>(builder.EndTable());
	}

	public IUseSkillCheckBySkillIdT UnPack()
	{
		IUseSkillCheckBySkillIdT useSkillCheckBySkillIdT = new IUseSkillCheckBySkillIdT();
		UnPackTo(useSkillCheckBySkillIdT);
		return useSkillCheckBySkillIdT;
	}

	public void UnPackTo(IUseSkillCheckBySkillIdT _o)
	{
		_o.Type = Type;
		_o.SkillId = SkillId;
	}

	public static Offset<IUseSkillCheckBySkillId> Pack(FlatBufferBuilder builder, IUseSkillCheckBySkillIdT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUseSkillCheckBySkillId(builder, _o.Type, _o.SkillId);
	}
}
