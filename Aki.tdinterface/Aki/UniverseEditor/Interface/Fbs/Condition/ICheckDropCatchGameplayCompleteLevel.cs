using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDropCatchGameplayCompleteLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LevelId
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

	public static ICheckDropCatchGameplayCompleteLevel GetRootAsICheckDropCatchGameplayCompleteLevel(ByteBuffer _bb)
	{
		return GetRootAsICheckDropCatchGameplayCompleteLevel(_bb, default);
	}

	public static ICheckDropCatchGameplayCompleteLevel GetRootAsICheckDropCatchGameplayCompleteLevel(ByteBuffer _bb, ICheckDropCatchGameplayCompleteLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDropCatchGameplayCompleteLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDropCatchGameplayCompleteLevel> CreateICheckDropCatchGameplayCompleteLevel(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, int LevelId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLevelId(builder, LevelId);
		AddType(builder, Type);
		return EndICheckDropCatchGameplayCompleteLevel(builder);
	}

	public static void StartICheckDropCatchGameplayCompleteLevel(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(1, levelId, 0);
	}

	public static Offset<ICheckDropCatchGameplayCompleteLevel> EndICheckDropCatchGameplayCompleteLevel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDropCatchGameplayCompleteLevel>(builder.EndTable());
	}

	public ICheckDropCatchGameplayCompleteLevelT UnPack()
	{
		ICheckDropCatchGameplayCompleteLevelT checkDropCatchGameplayCompleteLevelT = new ICheckDropCatchGameplayCompleteLevelT();
		UnPackTo(checkDropCatchGameplayCompleteLevelT);
		return checkDropCatchGameplayCompleteLevelT;
	}

	public void UnPackTo(ICheckDropCatchGameplayCompleteLevelT _o)
	{
		_o.Type = Type;
		_o.LevelId = LevelId;
	}

	public static Offset<ICheckDropCatchGameplayCompleteLevel> Pack(FlatBufferBuilder builder, ICheckDropCatchGameplayCompleteLevelT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckDropCatchGameplayCompleteLevel(builder, _o.Type, _o.LevelId);
	}
}
