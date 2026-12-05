using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFinishStateTrigger : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsSilenceEntities
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IEntityGroupCondition? GroupCondition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityGroupCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFinishStateTrigger GetRootAsIFinishStateTrigger(ByteBuffer _bb)
	{
		return GetRootAsIFinishStateTrigger(_bb, default);
	}

	public static IFinishStateTrigger GetRootAsIFinishStateTrigger(ByteBuffer _bb, IFinishStateTrigger obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishStateTrigger __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFinishStateTrigger> CreateIFinishStateTrigger(FlatBufferBuilder builder, bool IsSilenceEntities = false, Offset<IEntityGroupCondition> GroupConditionOffset = default(Offset<IEntityGroupCondition>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGroupCondition(builder, GroupConditionOffset);
		AddIsSilenceEntities(builder, IsSilenceEntities);
		return EndIFinishStateTrigger(builder);
	}

	public static void StartIFinishStateTrigger(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIsSilenceEntities(FlatBufferBuilder builder, bool isSilenceEntities)
	{
		builder.AddBool(0, isSilenceEntities, false);
	}

	public static void AddGroupCondition(FlatBufferBuilder builder, Offset<IEntityGroupCondition> groupConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, groupConditionOffset.Value, 0);
	}

	public static Offset<IFinishStateTrigger> EndIFinishStateTrigger(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishStateTrigger>(builder.EndTable());
	}

	public IFinishStateTriggerT UnPack()
	{
		IFinishStateTriggerT finishStateTriggerT = new IFinishStateTriggerT();
		UnPackTo(finishStateTriggerT);
		return finishStateTriggerT;
	}

	public void UnPackTo(IFinishStateTriggerT _o)
	{
		_o.IsSilenceEntities = IsSilenceEntities;
		_o.GroupCondition = (GroupCondition.HasValue ? GroupCondition.Value.UnPack() : null);
	}

	public static Offset<IFinishStateTrigger> Pack(FlatBufferBuilder builder, IFinishStateTriggerT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEntityGroupCondition> groupConditionOffset = ((_o.GroupCondition == null) ? default(Offset<IEntityGroupCondition>) : IEntityGroupCondition.Pack(builder, _o.GroupCondition));
		return CreateIFinishStateTrigger(builder, _o.IsSilenceEntities, groupConditionOffset);
	}
}
