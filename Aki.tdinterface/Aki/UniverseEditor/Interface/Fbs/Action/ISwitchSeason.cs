using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchSeason : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientSetSeasonStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientSetSeasonStateType.SwitchSeason;
			}
			return (EClientSetSeasonStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ESeason Season
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ESeason.Spring;
			}
			return (ESeason)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float TransitionSpeed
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISwitchSeason GetRootAsISwitchSeason(ByteBuffer _bb)
	{
		return GetRootAsISwitchSeason(_bb, default);
	}

	public static ISwitchSeason GetRootAsISwitchSeason(ByteBuffer _bb, ISwitchSeason obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchSeason __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISwitchSeason> CreateISwitchSeason(FlatBufferBuilder builder, EClientSetSeasonStateType Type = EClientSetSeasonStateType.SwitchSeason, ESeason Season = ESeason.Spring, float TransitionSpeed = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTransitionSpeed(builder, TransitionSpeed);
		AddSeason(builder, Season);
		AddType(builder, Type);
		return EndISwitchSeason(builder);
	}

	public static void StartISwitchSeason(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EClientSetSeasonStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSeason(FlatBufferBuilder builder, ESeason season)
	{
		builder.AddByte(1, (byte)season, (byte)0);
	}

	public static void AddTransitionSpeed(FlatBufferBuilder builder, float transitionSpeed)
	{
		builder.AddFloat(2, transitionSpeed, 0.0);
	}

	public static Offset<ISwitchSeason> EndISwitchSeason(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISwitchSeason>(builder.EndTable());
	}

	public ISwitchSeasonT UnPack()
	{
		ISwitchSeasonT switchSeasonT = new ISwitchSeasonT();
		UnPackTo(switchSeasonT);
		return switchSeasonT;
	}

	public void UnPackTo(ISwitchSeasonT _o)
	{
		_o.Type = Type;
		_o.Season = Season;
		_o.TransitionSpeed = TransitionSpeed;
	}

	public static Offset<ISwitchSeason> Pack(FlatBufferBuilder builder, ISwitchSeasonT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISwitchSeason(builder, _o.Type, _o.Season, _o.TransitionSpeed);
	}
}
