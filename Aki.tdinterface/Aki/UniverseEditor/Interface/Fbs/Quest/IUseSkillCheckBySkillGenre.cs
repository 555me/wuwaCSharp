using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IUseSkillCheckBySkillGenre : IFlatbufferObject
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

	public ESkillCategory SkillGenre
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ESkillCategory.Normal;
			}
			return (ESkillCategory)__p.bb.GetSbyte(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUseSkillCheckBySkillGenre GetRootAsIUseSkillCheckBySkillGenre(ByteBuffer _bb)
	{
		return GetRootAsIUseSkillCheckBySkillGenre(_bb, default);
	}

	public static IUseSkillCheckBySkillGenre GetRootAsIUseSkillCheckBySkillGenre(ByteBuffer _bb, IUseSkillCheckBySkillGenre obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUseSkillCheckBySkillGenre __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUseSkillCheckBySkillGenre> CreateIUseSkillCheckBySkillGenre(FlatBufferBuilder builder, EUseSkillCheckType Type = EUseSkillCheckType.CheckSkillGenre, ESkillCategory SkillGenre = ESkillCategory.Normal)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSkillGenre(builder, SkillGenre);
		AddType(builder, Type);
		return EndIUseSkillCheckBySkillGenre(builder);
	}

	public static void StartIUseSkillCheckBySkillGenre(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EUseSkillCheckType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSkillGenre(FlatBufferBuilder builder, ESkillCategory skillGenre)
	{
		builder.AddSbyte(1, (sbyte)skillGenre, (sbyte)0);
	}

	public static Offset<IUseSkillCheckBySkillGenre> EndIUseSkillCheckBySkillGenre(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUseSkillCheckBySkillGenre>(builder.EndTable());
	}

	public IUseSkillCheckBySkillGenreT UnPack()
	{
		IUseSkillCheckBySkillGenreT useSkillCheckBySkillGenreT = new IUseSkillCheckBySkillGenreT();
		UnPackTo(useSkillCheckBySkillGenreT);
		return useSkillCheckBySkillGenreT;
	}

	public void UnPackTo(IUseSkillCheckBySkillGenreT _o)
	{
		_o.Type = Type;
		_o.SkillGenre = SkillGenre;
	}

	public static Offset<IUseSkillCheckBySkillGenre> Pack(FlatBufferBuilder builder, IUseSkillCheckBySkillGenreT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUseSkillCheckBySkillGenre(builder, _o.Type, _o.SkillGenre);
	}
}
