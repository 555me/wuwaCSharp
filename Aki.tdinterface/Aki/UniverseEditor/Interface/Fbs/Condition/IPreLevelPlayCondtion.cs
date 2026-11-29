using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPreLevelPlayCondtion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAccessQuestCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAccessQuestCondition.ExploreLevel;
			}
			return (EAccessQuestCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PreLevelPlay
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

	public static IPreLevelPlayCondtion GetRootAsIPreLevelPlayCondtion(ByteBuffer _bb)
	{
		return GetRootAsIPreLevelPlayCondtion(_bb, default);
	}

	public static IPreLevelPlayCondtion GetRootAsIPreLevelPlayCondtion(ByteBuffer _bb, IPreLevelPlayCondtion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreLevelPlayCondtion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPreLevelPlayCondtion> CreateIPreLevelPlayCondtion(FlatBufferBuilder builder, EAccessQuestCondition Type = EAccessQuestCondition.ExploreLevel, int PreLevelPlay = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPreLevelPlay(builder, PreLevelPlay);
		AddType(builder, Type);
		return EndIPreLevelPlayCondtion(builder);
	}

	public static void StartIPreLevelPlayCondtion(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAccessQuestCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreLevelPlay(FlatBufferBuilder builder, int preLevelPlay)
	{
		builder.AddInt(1, preLevelPlay, 0);
	}

	public static Offset<IPreLevelPlayCondtion> EndIPreLevelPlayCondtion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPreLevelPlayCondtion>(builder.EndTable());
	}

	public IPreLevelPlayCondtionT UnPack()
	{
		IPreLevelPlayCondtionT preLevelPlayCondtionT = new IPreLevelPlayCondtionT();
		UnPackTo(preLevelPlayCondtionT);
		return preLevelPlayCondtionT;
	}

	public void UnPackTo(IPreLevelPlayCondtionT _o)
	{
		_o.Type = Type;
		_o.PreLevelPlay = PreLevelPlay;
	}

	public static Offset<IPreLevelPlayCondtion> Pack(FlatBufferBuilder builder, IPreLevelPlayCondtionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPreLevelPlayCondtion(builder, _o.Type, _o.PreLevelPlay);
	}
}
