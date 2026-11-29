using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillPullStatue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return (EExploreSkillInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICategoryMatchingCondition? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int StatueInteractPointId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExploreSkillPullStatue GetRootAsIExploreSkillPullStatue(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillPullStatue(_bb, default);
	}

	public static IExploreSkillPullStatue GetRootAsIExploreSkillPullStatue(ByteBuffer _bb, IExploreSkillPullStatue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillPullStatue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExploreSkillPullStatue> CreateIExploreSkillPullStatue(FlatBufferBuilder builder, EExploreSkillInteractType Type = EExploreSkillInteractType.PullGiant, Offset<ICategoryMatchingCondition> ConditionOffset = default(Offset<ICategoryMatchingCondition>), int StatueInteractPointId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStatueInteractPointId(builder, StatueInteractPointId);
		AddCondition(builder, ConditionOffset);
		AddType(builder, Type);
		return EndIExploreSkillPullStatue(builder);
	}

	public static void StartIExploreSkillPullStatue(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<ICategoryMatchingCondition> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionOffset.Value, 0);
	}

	public static void AddStatueInteractPointId(FlatBufferBuilder builder, int statueInteractPointId)
	{
		builder.AddInt(2, statueInteractPointId, 0);
	}

	public static Offset<IExploreSkillPullStatue> EndIExploreSkillPullStatue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExploreSkillPullStatue>(builder.EndTable());
	}

	public IExploreSkillPullStatueT UnPack()
	{
		IExploreSkillPullStatueT exploreSkillPullStatueT = new IExploreSkillPullStatueT();
		UnPackTo(exploreSkillPullStatueT);
		return exploreSkillPullStatueT;
	}

	public void UnPackTo(IExploreSkillPullStatueT _o)
	{
		_o.Type = Type;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.StatueInteractPointId = StatueInteractPointId;
	}

	public static Offset<IExploreSkillPullStatue> Pack(FlatBufferBuilder builder, IExploreSkillPullStatueT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICategoryMatchingCondition> conditionOffset = ((_o.Condition == null) ? default(Offset<ICategoryMatchingCondition>) : ICategoryMatchingCondition.Pack(builder, _o.Condition));
		return CreateIExploreSkillPullStatue(builder, _o.Type, conditionOffset, _o.StatueInteractPointId);
	}
}
