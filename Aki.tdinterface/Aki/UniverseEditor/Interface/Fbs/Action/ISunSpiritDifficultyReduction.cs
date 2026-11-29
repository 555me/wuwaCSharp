using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISunSpiritDifficultyReduction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LoseTimes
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

	public int SubstituteId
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

	public static ISunSpiritDifficultyReduction GetRootAsISunSpiritDifficultyReduction(ByteBuffer _bb)
	{
		return GetRootAsISunSpiritDifficultyReduction(_bb, default);
	}

	public static ISunSpiritDifficultyReduction GetRootAsISunSpiritDifficultyReduction(ByteBuffer _bb, ISunSpiritDifficultyReduction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISunSpiritDifficultyReduction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISunSpiritDifficultyReduction> CreateISunSpiritDifficultyReduction(FlatBufferBuilder builder, int LoseTimes = 0, int SubstituteId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSubstituteId(builder, SubstituteId);
		AddLoseTimes(builder, LoseTimes);
		return EndISunSpiritDifficultyReduction(builder);
	}

	public static void StartISunSpiritDifficultyReduction(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLoseTimes(FlatBufferBuilder builder, int loseTimes)
	{
		builder.AddInt(0, loseTimes, 0);
	}

	public static void AddSubstituteId(FlatBufferBuilder builder, int substituteId)
	{
		builder.AddInt(1, substituteId, 0);
	}

	public static Offset<ISunSpiritDifficultyReduction> EndISunSpiritDifficultyReduction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISunSpiritDifficultyReduction>(builder.EndTable());
	}

	public ISunSpiritDifficultyReductionT UnPack()
	{
		ISunSpiritDifficultyReductionT sunSpiritDifficultyReductionT = new ISunSpiritDifficultyReductionT();
		UnPackTo(sunSpiritDifficultyReductionT);
		return sunSpiritDifficultyReductionT;
	}

	public void UnPackTo(ISunSpiritDifficultyReductionT _o)
	{
		_o.LoseTimes = LoseTimes;
		_o.SubstituteId = SubstituteId;
	}

	public static Offset<ISunSpiritDifficultyReduction> Pack(FlatBufferBuilder builder, ISunSpiritDifficultyReductionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISunSpiritDifficultyReduction(builder, _o.LoseTimes, _o.SubstituteId);
	}
}
