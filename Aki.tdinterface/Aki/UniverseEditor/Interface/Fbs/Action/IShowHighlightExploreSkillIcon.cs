using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowHighlightExploreSkillIcon : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHighlightExploreSkillIconType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHighlightExploreSkillIconType.Show;
			}
			return (EHighlightExploreSkillIconType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EHighlightType HighlightType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EHighlightType.CommonWhite;
			}
			return (EHighlightType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SkillType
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

	public float Duration
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool IsSwitchBack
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IShowHighlightExploreSkillIcon GetRootAsIShowHighlightExploreSkillIcon(ByteBuffer _bb)
	{
		return GetRootAsIShowHighlightExploreSkillIcon(_bb, default);
	}

	public static IShowHighlightExploreSkillIcon GetRootAsIShowHighlightExploreSkillIcon(ByteBuffer _bb, IShowHighlightExploreSkillIcon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowHighlightExploreSkillIcon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowHighlightExploreSkillIcon> CreateIShowHighlightExploreSkillIcon(FlatBufferBuilder builder, EHighlightExploreSkillIconType Type = EHighlightExploreSkillIconType.Show, EHighlightType HighlightType = EHighlightType.CommonWhite, int SkillType = 0, float Duration = 0f, bool IsSwitchBack = false, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDuration(builder, Duration);
		AddSkillType(builder, SkillType);
		AddNullMask(builder, NullMask);
		AddIsSwitchBack(builder, IsSwitchBack);
		AddHighlightType(builder, HighlightType);
		AddType(builder, Type);
		return EndIShowHighlightExploreSkillIcon(builder);
	}

	public static void StartIShowHighlightExploreSkillIcon(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EHighlightExploreSkillIconType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHighlightType(FlatBufferBuilder builder, EHighlightType highlightType)
	{
		builder.AddByte(1, (byte)highlightType, (byte)0);
	}

	public static void AddSkillType(FlatBufferBuilder builder, int skillType)
	{
		builder.AddInt(2, skillType, 0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(3, duration, 0.0);
	}

	public static void AddIsSwitchBack(FlatBufferBuilder builder, bool isSwitchBack)
	{
		builder.AddBool(4, isSwitchBack, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IShowHighlightExploreSkillIcon> EndIShowHighlightExploreSkillIcon(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowHighlightExploreSkillIcon>(builder.EndTable());
	}

	public IShowHighlightExploreSkillIconT UnPack()
	{
		IShowHighlightExploreSkillIconT showHighlightExploreSkillIconT = new IShowHighlightExploreSkillIconT();
		UnPackTo(showHighlightExploreSkillIconT);
		return showHighlightExploreSkillIconT;
	}

	public void UnPackTo(IShowHighlightExploreSkillIconT _o)
	{
		_o.Type = Type;
		_o.HighlightType = HighlightType;
		_o.SkillType = SkillType;
		_o.Duration = Duration;
		_o.IsSwitchBack = IsSwitchBack;
		_o.NullMask = NullMask;
	}

	public static Offset<IShowHighlightExploreSkillIcon> Pack(FlatBufferBuilder builder, IShowHighlightExploreSkillIconT _o)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIShowHighlightExploreSkillIcon(builder, _o.Type, _o.HighlightType, _o.SkillType, _o.Duration, _o.IsSwitchBack, _o.NullMask);
	}
}
