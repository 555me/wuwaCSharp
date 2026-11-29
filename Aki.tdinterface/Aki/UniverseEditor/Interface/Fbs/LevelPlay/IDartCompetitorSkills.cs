using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartCompetitorSkills : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Mode301Skill
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Mode501Skill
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

	public int Mode701Skill
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IDartCompetitorSkills GetRootAsIDartCompetitorSkills(ByteBuffer _bb)
	{
		return GetRootAsIDartCompetitorSkills(_bb, default);
	}

	public static IDartCompetitorSkills GetRootAsIDartCompetitorSkills(ByteBuffer _bb, IDartCompetitorSkills obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartCompetitorSkills __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDartCompetitorSkills> CreateIDartCompetitorSkills(FlatBufferBuilder builder, int Mode301Skill = 0, int Mode501Skill = 0, int Mode701Skill = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMode701Skill(builder, Mode701Skill);
		AddMode501Skill(builder, Mode501Skill);
		AddMode301Skill(builder, Mode301Skill);
		return EndIDartCompetitorSkills(builder);
	}

	public static void StartIDartCompetitorSkills(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddMode301Skill(FlatBufferBuilder builder, int mode301Skill)
	{
		builder.AddInt(0, mode301Skill, 0);
	}

	public static void AddMode501Skill(FlatBufferBuilder builder, int mode501Skill)
	{
		builder.AddInt(1, mode501Skill, 0);
	}

	public static void AddMode701Skill(FlatBufferBuilder builder, int mode701Skill)
	{
		builder.AddInt(2, mode701Skill, 0);
	}

	public static Offset<IDartCompetitorSkills> EndIDartCompetitorSkills(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartCompetitorSkills>(builder.EndTable());
	}

	public IDartCompetitorSkillsT UnPack()
	{
		IDartCompetitorSkillsT dartCompetitorSkillsT = new IDartCompetitorSkillsT();
		UnPackTo(dartCompetitorSkillsT);
		return dartCompetitorSkillsT;
	}

	public void UnPackTo(IDartCompetitorSkillsT _o)
	{
		_o.Mode301Skill = Mode301Skill;
		_o.Mode501Skill = Mode501Skill;
		_o.Mode701Skill = Mode701Skill;
	}

	public static Offset<IDartCompetitorSkills> Pack(FlatBufferBuilder builder, IDartCompetitorSkillsT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDartCompetitorSkills(builder, _o.Mode301Skill, _o.Mode501Skill, _o.Mode701Skill);
	}
}
