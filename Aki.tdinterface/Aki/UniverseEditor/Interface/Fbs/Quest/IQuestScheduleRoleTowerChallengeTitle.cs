using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleRoleTowerChallengeTitle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestScheduleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestScheduleType.None;
			}
			return (EQuestScheduleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRoleTowerChallengeTitleType TitleTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TRoleTowerChallengeTitleType.NONE;
			}
			return (TRoleTowerChallengeTitleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestScheduleRoleTowerChallengeTitle GetRootAsIQuestScheduleRoleTowerChallengeTitle(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleRoleTowerChallengeTitle(_bb, default);
	}

	public static IQuestScheduleRoleTowerChallengeTitle GetRootAsIQuestScheduleRoleTowerChallengeTitle(ByteBuffer _bb, IQuestScheduleRoleTowerChallengeTitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleRoleTowerChallengeTitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TitleType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRoleTowerChallengeTitleCurrentFloor TitleTypeAsIRoleTowerChallengeTitleCurrentFloor()
	{
		return this.TitleType<IRoleTowerChallengeTitleCurrentFloor>().Value;
	}

	public IRoleTowerChallengeTitleKillProgress TitleTypeAsIRoleTowerChallengeTitleKillProgress()
	{
		return this.TitleType<IRoleTowerChallengeTitleKillProgress>().Value;
	}

	public IRoleTowerChallengeTitlePhantomExp TitleTypeAsIRoleTowerChallengeTitlePhantomExp()
	{
		return this.TitleType<IRoleTowerChallengeTitlePhantomExp>().Value;
	}

	public static Offset<IQuestScheduleRoleTowerChallengeTitle> CreateIQuestScheduleRoleTowerChallengeTitle(FlatBufferBuilder builder, EQuestScheduleType Type = EQuestScheduleType.None, TRoleTowerChallengeTitleType TitleType_type = TRoleTowerChallengeTitleType.NONE, int TitleTypeOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTitleType(builder, TitleTypeOffset);
		AddTitleTypeType(builder, TitleType_type);
		AddType(builder, Type);
		return EndIQuestScheduleRoleTowerChallengeTitle(builder);
	}

	public static void StartIQuestScheduleRoleTowerChallengeTitle(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EQuestScheduleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTitleTypeType(FlatBufferBuilder builder, TRoleTowerChallengeTitleType titleTypeType)
	{
		builder.AddByte(1, (byte)titleTypeType, (byte)0);
	}

	public static void AddTitleType(FlatBufferBuilder builder, int titleTypeOffset)
	{
		builder.AddOffset(2, titleTypeOffset, 0);
	}

	public static Offset<IQuestScheduleRoleTowerChallengeTitle> EndIQuestScheduleRoleTowerChallengeTitle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestScheduleRoleTowerChallengeTitle>(builder.EndTable());
	}

	public IQuestScheduleRoleTowerChallengeTitleT UnPack()
	{
		IQuestScheduleRoleTowerChallengeTitleT questScheduleRoleTowerChallengeTitleT = new IQuestScheduleRoleTowerChallengeTitleT();
		UnPackTo(questScheduleRoleTowerChallengeTitleT);
		return questScheduleRoleTowerChallengeTitleT;
	}

	public void UnPackTo(IQuestScheduleRoleTowerChallengeTitleT _o)
	{
		_o.Type = Type;
		_o.TitleType = new TRoleTowerChallengeTitleTypeUnion();
		_o.TitleType.Type = TitleTypeType;
		switch (TitleTypeType)
		{
		case TRoleTowerChallengeTitleType.IRoleTowerChallengeTitleCurrentFloor:
			_o.TitleType.Value = (this.TitleType<IRoleTowerChallengeTitleCurrentFloor>().HasValue ? this.TitleType<IRoleTowerChallengeTitleCurrentFloor>().Value.UnPack() : null);
			break;
		case TRoleTowerChallengeTitleType.IRoleTowerChallengeTitleKillProgress:
			_o.TitleType.Value = (this.TitleType<IRoleTowerChallengeTitleKillProgress>().HasValue ? this.TitleType<IRoleTowerChallengeTitleKillProgress>().Value.UnPack() : null);
			break;
		case TRoleTowerChallengeTitleType.IRoleTowerChallengeTitlePhantomExp:
			_o.TitleType.Value = (this.TitleType<IRoleTowerChallengeTitlePhantomExp>().HasValue ? this.TitleType<IRoleTowerChallengeTitlePhantomExp>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IQuestScheduleRoleTowerChallengeTitle> Pack(FlatBufferBuilder builder, IQuestScheduleRoleTowerChallengeTitleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TRoleTowerChallengeTitleType titleType_type = ((_o.TitleType != null) ? _o.TitleType.Type : TRoleTowerChallengeTitleType.NONE);
		int titleTypeOffset = ((_o.TitleType != null) ? TRoleTowerChallengeTitleTypeUnion.Pack(builder, _o.TitleType) : 0);
		return CreateIQuestScheduleRoleTowerChallengeTitle(builder, _o.Type, titleType_type, titleTypeOffset);
	}
}
