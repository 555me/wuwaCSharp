using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimeScheduleGenerateDynamicEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ITimeScheduleFixedIntervalRefresh? GenerateParams
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeScheduleFixedIntervalRefresh).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITimeScheduleEntityTemplateNpcSource? NpcSource
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeScheduleEntityTemplateNpcSource).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConditionGroup? Conditions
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

	public static ITimeScheduleGenerateDynamicEntity GetRootAsITimeScheduleGenerateDynamicEntity(ByteBuffer _bb)
	{
		return GetRootAsITimeScheduleGenerateDynamicEntity(_bb, default);
	}

	public static ITimeScheduleGenerateDynamicEntity GetRootAsITimeScheduleGenerateDynamicEntity(ByteBuffer _bb, ITimeScheduleGenerateDynamicEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeScheduleGenerateDynamicEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeScheduleGenerateDynamicEntity> CreateITimeScheduleGenerateDynamicEntity(FlatBufferBuilder builder, Offset<ITimeScheduleFixedIntervalRefresh> GenerateParamsOffset = default(Offset<ITimeScheduleFixedIntervalRefresh>), Offset<ITimeScheduleEntityTemplateNpcSource> NpcSourceOffset = default(Offset<ITimeScheduleEntityTemplateNpcSource>), Offset<IConditionGroup> ConditionsOffset = default(Offset<IConditionGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConditions(builder, ConditionsOffset);
		AddNpcSource(builder, NpcSourceOffset);
		AddGenerateParams(builder, GenerateParamsOffset);
		return EndITimeScheduleGenerateDynamicEntity(builder);
	}

	public static void StartITimeScheduleGenerateDynamicEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddGenerateParams(FlatBufferBuilder builder, Offset<ITimeScheduleFixedIntervalRefresh> generateParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, generateParamsOffset.Value, 0);
	}

	public static void AddNpcSource(FlatBufferBuilder builder, Offset<ITimeScheduleEntityTemplateNpcSource> npcSourceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, npcSourceOffset.Value, 0);
	}

	public static void AddConditions(FlatBufferBuilder builder, Offset<IConditionGroup> conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, conditionsOffset.Value, 0);
	}

	public static Offset<ITimeScheduleGenerateDynamicEntity> EndITimeScheduleGenerateDynamicEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeScheduleGenerateDynamicEntity>(builder.EndTable());
	}

	public ITimeScheduleGenerateDynamicEntityT UnPack()
	{
		ITimeScheduleGenerateDynamicEntityT timeScheduleGenerateDynamicEntityT = new ITimeScheduleGenerateDynamicEntityT();
		UnPackTo(timeScheduleGenerateDynamicEntityT);
		return timeScheduleGenerateDynamicEntityT;
	}

	public void UnPackTo(ITimeScheduleGenerateDynamicEntityT _o)
	{
		_o.GenerateParams = (GenerateParams.HasValue ? GenerateParams.Value.UnPack() : null);
		_o.NpcSource = (NpcSource.HasValue ? NpcSource.Value.UnPack() : null);
		_o.Conditions = (Conditions.HasValue ? Conditions.Value.UnPack() : null);
	}

	public static Offset<ITimeScheduleGenerateDynamicEntity> Pack(FlatBufferBuilder builder, ITimeScheduleGenerateDynamicEntityT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITimeScheduleFixedIntervalRefresh> generateParamsOffset = ((_o.GenerateParams == null) ? default(Offset<ITimeScheduleFixedIntervalRefresh>) : ITimeScheduleFixedIntervalRefresh.Pack(builder, _o.GenerateParams));
		Offset<ITimeScheduleEntityTemplateNpcSource> npcSourceOffset = ((_o.NpcSource == null) ? default(Offset<ITimeScheduleEntityTemplateNpcSource>) : ITimeScheduleEntityTemplateNpcSource.Pack(builder, _o.NpcSource));
		Offset<IConditionGroup> conditionsOffset = ((_o.Conditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Conditions));
		return CreateITimeScheduleGenerateDynamicEntity(builder, generateParamsOffset, npcSourceOffset, conditionsOffset);
	}
}
