using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveInteractDanmakuTriggerSkillGenre : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveInteractDanmakuTriggerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveInteractDanmakuTriggerType.SkillGenre;
			}
			return (ELiveInteractDanmakuTriggerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SkillGenre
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

	public static ILiveInteractDanmakuTriggerSkillGenre GetRootAsILiveInteractDanmakuTriggerSkillGenre(ByteBuffer _bb)
	{
		return GetRootAsILiveInteractDanmakuTriggerSkillGenre(_bb, default);
	}

	public static ILiveInteractDanmakuTriggerSkillGenre GetRootAsILiveInteractDanmakuTriggerSkillGenre(ByteBuffer _bb, ILiveInteractDanmakuTriggerSkillGenre obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveInteractDanmakuTriggerSkillGenre __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveInteractDanmakuTriggerSkillGenre> CreateILiveInteractDanmakuTriggerSkillGenre(FlatBufferBuilder builder, ELiveInteractDanmakuTriggerType Type = ELiveInteractDanmakuTriggerType.SkillGenre, int SkillGenre = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSkillGenre(builder, SkillGenre);
		AddType(builder, Type);
		return EndILiveInteractDanmakuTriggerSkillGenre(builder);
	}

	public static void StartILiveInteractDanmakuTriggerSkillGenre(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveInteractDanmakuTriggerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSkillGenre(FlatBufferBuilder builder, int skillGenre)
	{
		builder.AddInt(1, skillGenre, 0);
	}

	public static Offset<ILiveInteractDanmakuTriggerSkillGenre> EndILiveInteractDanmakuTriggerSkillGenre(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveInteractDanmakuTriggerSkillGenre>(builder.EndTable());
	}

	public ILiveInteractDanmakuTriggerSkillGenreT UnPack()
	{
		ILiveInteractDanmakuTriggerSkillGenreT liveInteractDanmakuTriggerSkillGenreT = new ILiveInteractDanmakuTriggerSkillGenreT();
		UnPackTo(liveInteractDanmakuTriggerSkillGenreT);
		return liveInteractDanmakuTriggerSkillGenreT;
	}

	public void UnPackTo(ILiveInteractDanmakuTriggerSkillGenreT _o)
	{
		_o.Type = Type;
		_o.SkillGenre = SkillGenre;
	}

	public static Offset<ILiveInteractDanmakuTriggerSkillGenre> Pack(FlatBufferBuilder builder, ILiveInteractDanmakuTriggerSkillGenreT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveInteractDanmakuTriggerSkillGenre(builder, _o.Type, _o.SkillGenre);
	}
}
