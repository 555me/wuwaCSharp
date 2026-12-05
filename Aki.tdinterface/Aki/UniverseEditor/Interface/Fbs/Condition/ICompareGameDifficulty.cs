using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareGameDifficulty : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVarCompare CompareType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EVarCompare.Eq;
			}
			return (EVarCompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGameDifficultyType Difficulty
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EGameDifficultyType.None;
			}
			return (EGameDifficultyType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICompareGameDifficulty GetRootAsICompareGameDifficulty(ByteBuffer _bb)
	{
		return GetRootAsICompareGameDifficulty(_bb, default);
	}

	public static ICompareGameDifficulty GetRootAsICompareGameDifficulty(ByteBuffer _bb, ICompareGameDifficulty obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareGameDifficulty __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareGameDifficulty> CreateICompareGameDifficulty(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, EVarCompare CompareType = EVarCompare.Eq, EGameDifficultyType Difficulty = EGameDifficultyType.None)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDifficulty(builder, Difficulty);
		AddCompareType(builder, CompareType);
		AddType(builder, Type);
		return EndICompareGameDifficulty(builder);
	}

	public static void StartICompareGameDifficulty(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompareType(FlatBufferBuilder builder, EVarCompare compareType)
	{
		builder.AddByte(1, (byte)compareType, (byte)0);
	}

	public static void AddDifficulty(FlatBufferBuilder builder, EGameDifficultyType difficulty)
	{
		builder.AddByte(2, (byte)difficulty, (byte)0);
	}

	public static Offset<ICompareGameDifficulty> EndICompareGameDifficulty(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareGameDifficulty>(builder.EndTable());
	}

	public ICompareGameDifficultyT UnPack()
	{
		ICompareGameDifficultyT compareGameDifficultyT = new ICompareGameDifficultyT();
		UnPackTo(compareGameDifficultyT);
		return compareGameDifficultyT;
	}

	public void UnPackTo(ICompareGameDifficultyT _o)
	{
		_o.Type = Type;
		_o.CompareType = CompareType;
		_o.Difficulty = Difficulty;
	}

	public static Offset<ICompareGameDifficulty> Pack(FlatBufferBuilder builder, ICompareGameDifficultyT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareGameDifficulty(builder, _o.Type, _o.CompareType, _o.Difficulty);
	}
}
