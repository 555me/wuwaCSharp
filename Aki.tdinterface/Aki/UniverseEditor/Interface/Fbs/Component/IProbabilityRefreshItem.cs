using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IProbabilityRefreshItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Probability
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

	public int RefreshEntityId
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

	public IConditionGroup? AdditionalCondition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IProbabilityRefreshItem GetRootAsIProbabilityRefreshItem(ByteBuffer _bb)
	{
		return GetRootAsIProbabilityRefreshItem(_bb, default);
	}

	public static IProbabilityRefreshItem GetRootAsIProbabilityRefreshItem(ByteBuffer _bb, IProbabilityRefreshItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProbabilityRefreshItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IProbabilityRefreshItem> CreateIProbabilityRefreshItem(FlatBufferBuilder builder, int Probability = 0, int RefreshEntityId = 0, Offset<IConditionGroup> AdditionalConditionOffset = default(Offset<IConditionGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAdditionalCondition(builder, AdditionalConditionOffset);
		AddRefreshEntityId(builder, RefreshEntityId);
		AddProbability(builder, Probability);
		return EndIProbabilityRefreshItem(builder);
	}

	public static void StartIProbabilityRefreshItem(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddProbability(FlatBufferBuilder builder, int probability)
	{
		builder.AddInt(0, probability, 0);
	}

	public static void AddRefreshEntityId(FlatBufferBuilder builder, int refreshEntityId)
	{
		builder.AddInt(1, refreshEntityId, 0);
	}

	public static void AddAdditionalCondition(FlatBufferBuilder builder, Offset<IConditionGroup> additionalConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, additionalConditionOffset.Value, 0);
	}

	public static Offset<IProbabilityRefreshItem> EndIProbabilityRefreshItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProbabilityRefreshItem>(builder.EndTable());
	}

	public IProbabilityRefreshItemT UnPack()
	{
		IProbabilityRefreshItemT probabilityRefreshItemT = new IProbabilityRefreshItemT();
		UnPackTo(probabilityRefreshItemT);
		return probabilityRefreshItemT;
	}

	public void UnPackTo(IProbabilityRefreshItemT _o)
	{
		_o.Probability = Probability;
		_o.RefreshEntityId = RefreshEntityId;
		_o.AdditionalCondition = (AdditionalCondition.HasValue ? AdditionalCondition.Value.UnPack() : null);
	}

	public static Offset<IProbabilityRefreshItem> Pack(FlatBufferBuilder builder, IProbabilityRefreshItemT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> additionalConditionOffset = ((_o.AdditionalCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.AdditionalCondition));
		return CreateIProbabilityRefreshItem(builder, _o.Probability, _o.RefreshEntityId, additionalConditionOffset);
	}
}
