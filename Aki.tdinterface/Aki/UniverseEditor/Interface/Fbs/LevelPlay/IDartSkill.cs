using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartSkill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDartSkillConditionGroup? ConditionGroup
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDartSkillConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TDartSkillResult ResultType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TDartSkillResult.NONE;
			}
			return (TDartSkillResult)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IBubbleIndex? Bubble
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDartSkill GetRootAsIDartSkill(ByteBuffer _bb)
	{
		return GetRootAsIDartSkill(_bb, default);
	}

	public static IDartSkill GetRootAsIDartSkill(ByteBuffer _bb, IDartSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Result<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBlockFinishRouteResult ResultAsIBlockFinishRouteResult()
	{
		return this.Result<IBlockFinishRouteResult>().Value;
	}

	public IHitNoScoreResult ResultAsIHitNoScoreResult()
	{
		return this.Result<IHitNoScoreResult>().Value;
	}

	public IHitPlayerLastZoneResult ResultAsIHitPlayerLastZoneResult()
	{
		return this.Result<IHitPlayerLastZoneResult>().Value;
	}

	public IHitRemainScoreZoneResult ResultAsIHitRemainScoreZoneResult()
	{
		return this.Result<IHitRemainScoreZoneResult>().Value;
	}

	public IHitZoneTimesResult ResultAsIHitZoneTimesResult()
	{
		return this.Result<IHitZoneTimesResult>().Value;
	}

	public IHoldBreathResult ResultAsIHoldBreathResult()
	{
		return this.Result<IHoldBreathResult>().Value;
	}

	public INoBustResult ResultAsINoBustResult()
	{
		return this.Result<INoBustResult>().Value;
	}

	public ITripleZoneHitResult ResultAsITripleZoneHitResult()
	{
		return this.Result<ITripleZoneHitResult>().Value;
	}

	public static Offset<IDartSkill> CreateIDartSkill(FlatBufferBuilder builder, Offset<IDartSkillConditionGroup> ConditionGroupOffset = default(Offset<IDartSkillConditionGroup>), TDartSkillResult Result_type = TDartSkillResult.NONE, int ResultOffset = 0, Offset<IBubbleIndex> BubbleOffset = default(Offset<IBubbleIndex>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddBubble(builder, BubbleOffset);
		AddResult(builder, ResultOffset);
		AddConditionGroup(builder, ConditionGroupOffset);
		AddResultType(builder, Result_type);
		return EndIDartSkill(builder);
	}

	public static void StartIDartSkill(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddConditionGroup(FlatBufferBuilder builder, Offset<IDartSkillConditionGroup> conditionGroupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionGroupOffset.Value, 0);
	}

	public static void AddResultType(FlatBufferBuilder builder, TDartSkillResult resultType)
	{
		builder.AddByte(1, (byte)resultType, (byte)0);
	}

	public static void AddResult(FlatBufferBuilder builder, int resultOffset)
	{
		builder.AddOffset(2, resultOffset, 0);
	}

	public static void AddBubble(FlatBufferBuilder builder, Offset<IBubbleIndex> bubbleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, bubbleOffset.Value, 0);
	}

	public static Offset<IDartSkill> EndIDartSkill(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartSkill>(builder.EndTable());
	}

	public IDartSkillT UnPack()
	{
		IDartSkillT dartSkillT = new IDartSkillT();
		UnPackTo(dartSkillT);
		return dartSkillT;
	}

	public void UnPackTo(IDartSkillT _o)
	{
		_o.ConditionGroup = (ConditionGroup.HasValue ? ConditionGroup.Value.UnPack() : null);
		_o.Result = new TDartSkillResultUnion();
		_o.Result.Type = ResultType;
		switch (ResultType)
		{
		case TDartSkillResult.IBlockFinishRouteResult:
			_o.Result.Value = (this.Result<IBlockFinishRouteResult>().HasValue ? this.Result<IBlockFinishRouteResult>().Value.UnPack() : null);
			break;
		case TDartSkillResult.IHitNoScoreResult:
			_o.Result.Value = (this.Result<IHitNoScoreResult>().HasValue ? this.Result<IHitNoScoreResult>().Value.UnPack() : null);
			break;
		case TDartSkillResult.IHitPlayerLastZoneResult:
			_o.Result.Value = (this.Result<IHitPlayerLastZoneResult>().HasValue ? this.Result<IHitPlayerLastZoneResult>().Value.UnPack() : null);
			break;
		case TDartSkillResult.IHitRemainScoreZoneResult:
			_o.Result.Value = (this.Result<IHitRemainScoreZoneResult>().HasValue ? this.Result<IHitRemainScoreZoneResult>().Value.UnPack() : null);
			break;
		case TDartSkillResult.IHitZoneTimesResult:
			_o.Result.Value = (this.Result<IHitZoneTimesResult>().HasValue ? this.Result<IHitZoneTimesResult>().Value.UnPack() : null);
			break;
		case TDartSkillResult.IHoldBreathResult:
			_o.Result.Value = (this.Result<IHoldBreathResult>().HasValue ? this.Result<IHoldBreathResult>().Value.UnPack() : null);
			break;
		case TDartSkillResult.INoBustResult:
			_o.Result.Value = (this.Result<INoBustResult>().HasValue ? this.Result<INoBustResult>().Value.UnPack() : null);
			break;
		case TDartSkillResult.ITripleZoneHitResult:
			_o.Result.Value = (this.Result<ITripleZoneHitResult>().HasValue ? this.Result<ITripleZoneHitResult>().Value.UnPack() : null);
			break;
		}
		_o.Bubble = (Bubble.HasValue ? Bubble.Value.UnPack() : null);
	}

	public static Offset<IDartSkill> Pack(FlatBufferBuilder builder, IDartSkillT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDartSkillConditionGroup> conditionGroupOffset = ((_o.ConditionGroup == null) ? default(Offset<IDartSkillConditionGroup>) : IDartSkillConditionGroup.Pack(builder, _o.ConditionGroup));
		TDartSkillResult result_type = ((_o.Result != null) ? _o.Result.Type : TDartSkillResult.NONE);
		int resultOffset = ((_o.Result != null) ? TDartSkillResultUnion.Pack(builder, _o.Result) : 0);
		Offset<IBubbleIndex> bubbleOffset = ((_o.Bubble == null) ? default(Offset<IBubbleIndex>) : IBubbleIndex.Pack(builder, _o.Bubble));
		return CreateIDartSkill(builder, conditionGroupOffset, result_type, resultOffset, bubbleOffset);
	}
}
