using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelRoleIntroductionSolarSchool : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelSubType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelSubType.SolarSchool;
			}
			return (EVisualNovelSubType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int IntroductionId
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

	public float Duration
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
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

	public static IVisualNovelRoleIntroductionSolarSchool GetRootAsIVisualNovelRoleIntroductionSolarSchool(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelRoleIntroductionSolarSchool(_bb, default);
	}

	public static IVisualNovelRoleIntroductionSolarSchool GetRootAsIVisualNovelRoleIntroductionSolarSchool(ByteBuffer _bb, IVisualNovelRoleIntroductionSolarSchool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelRoleIntroductionSolarSchool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelRoleIntroductionSolarSchool> CreateIVisualNovelRoleIntroductionSolarSchool(FlatBufferBuilder builder, EVisualNovelSubType Type = EVisualNovelSubType.SolarSchool, int IntroductionId = 0, float Duration = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDuration(builder, Duration);
		AddIntroductionId(builder, IntroductionId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIVisualNovelRoleIntroductionSolarSchool(builder);
	}

	public static void StartIVisualNovelRoleIntroductionSolarSchool(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelSubType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIntroductionId(FlatBufferBuilder builder, int introductionId)
	{
		builder.AddInt(1, introductionId, 0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(2, duration, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelRoleIntroductionSolarSchool> EndIVisualNovelRoleIntroductionSolarSchool(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelRoleIntroductionSolarSchool>(builder.EndTable());
	}

	public IVisualNovelRoleIntroductionSolarSchoolT UnPack()
	{
		IVisualNovelRoleIntroductionSolarSchoolT visualNovelRoleIntroductionSolarSchoolT = new IVisualNovelRoleIntroductionSolarSchoolT();
		UnPackTo(visualNovelRoleIntroductionSolarSchoolT);
		return visualNovelRoleIntroductionSolarSchoolT;
	}

	public void UnPackTo(IVisualNovelRoleIntroductionSolarSchoolT _o)
	{
		_o.Type = Type;
		_o.IntroductionId = IntroductionId;
		_o.Duration = Duration;
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelRoleIntroductionSolarSchool> Pack(FlatBufferBuilder builder, IVisualNovelRoleIntroductionSolarSchoolT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelRoleIntroductionSolarSchool(builder, _o.Type, _o.IntroductionId, _o.Duration, _o.NullMask);
	}
}
