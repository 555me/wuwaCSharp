using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartStrategyConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDartThrowStrategy? ThrowStrategy
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDartThrowStrategy).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDartHitJudge? HitJudge
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDartHitJudge).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDartStrategyConfig GetRootAsIDartStrategyConfig(ByteBuffer _bb)
	{
		return GetRootAsIDartStrategyConfig(_bb, default);
	}

	public static IDartStrategyConfig GetRootAsIDartStrategyConfig(ByteBuffer _bb, IDartStrategyConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartStrategyConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDartStrategyConfig> CreateIDartStrategyConfig(FlatBufferBuilder builder, Offset<IDartThrowStrategy> ThrowStrategyOffset = default(Offset<IDartThrowStrategy>), Offset<IDartHitJudge> HitJudgeOffset = default(Offset<IDartHitJudge>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddHitJudge(builder, HitJudgeOffset);
		AddThrowStrategy(builder, ThrowStrategyOffset);
		return EndIDartStrategyConfig(builder);
	}

	public static void StartIDartStrategyConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddThrowStrategy(FlatBufferBuilder builder, Offset<IDartThrowStrategy> throwStrategyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, throwStrategyOffset.Value, 0);
	}

	public static void AddHitJudge(FlatBufferBuilder builder, Offset<IDartHitJudge> hitJudgeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, hitJudgeOffset.Value, 0);
	}

	public static Offset<IDartStrategyConfig> EndIDartStrategyConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartStrategyConfig>(builder.EndTable());
	}

	public IDartStrategyConfigT UnPack()
	{
		IDartStrategyConfigT dartStrategyConfigT = new IDartStrategyConfigT();
		UnPackTo(dartStrategyConfigT);
		return dartStrategyConfigT;
	}

	public void UnPackTo(IDartStrategyConfigT _o)
	{
		_o.ThrowStrategy = (ThrowStrategy.HasValue ? ThrowStrategy.Value.UnPack() : null);
		_o.HitJudge = (HitJudge.HasValue ? HitJudge.Value.UnPack() : null);
	}

	public static Offset<IDartStrategyConfig> Pack(FlatBufferBuilder builder, IDartStrategyConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDartThrowStrategy> throwStrategyOffset = ((_o.ThrowStrategy == null) ? default(Offset<IDartThrowStrategy>) : IDartThrowStrategy.Pack(builder, _o.ThrowStrategy));
		Offset<IDartHitJudge> hitJudgeOffset = ((_o.HitJudge == null) ? default(Offset<IDartHitJudge>) : IDartHitJudge.Pack(builder, _o.HitJudge));
		return CreateIDartStrategyConfig(builder, throwStrategyOffset, hitJudgeOffset);
	}
}
