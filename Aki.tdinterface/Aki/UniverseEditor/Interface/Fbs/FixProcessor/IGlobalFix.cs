using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public struct IGlobalFix : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public int DungeonId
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

	public int ExecuteCount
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

	public int ExecuteCycle
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Conditions
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IGlobalFixActions? Actions
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IGlobalFixActions).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGlobalFix GetRootAsIGlobalFix(ByteBuffer _bb)
	{
		return GetRootAsIGlobalFix(_bb, default);
	}

	public static IGlobalFix GetRootAsIGlobalFix(ByteBuffer _bb, IGlobalFix obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGlobalFix __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGlobalFix> CreateIGlobalFix(FlatBufferBuilder builder, int Id = 0, int DungeonId = 0, int ExecuteCount = 0, int ExecuteCycle = 0, Offset<IConditionGroup> ConditionsOffset = default(Offset<IConditionGroup>), Offset<IGlobalFixActions> ActionsOffset = default(Offset<IGlobalFixActions>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddActions(builder, ActionsOffset);
		AddConditions(builder, ConditionsOffset);
		AddExecuteCycle(builder, ExecuteCycle);
		AddExecuteCount(builder, ExecuteCount);
		AddDungeonId(builder, DungeonId);
		AddId(builder, Id);
		return EndIGlobalFix(builder);
	}

	public static void StartIGlobalFix(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(1, dungeonId, 0);
	}

	public static void AddExecuteCount(FlatBufferBuilder builder, int executeCount)
	{
		builder.AddInt(2, executeCount, 0);
	}

	public static void AddExecuteCycle(FlatBufferBuilder builder, int executeCycle)
	{
		builder.AddInt(3, executeCycle, 0);
	}

	public static void AddConditions(FlatBufferBuilder builder, Offset<IConditionGroup> conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, conditionsOffset.Value, 0);
	}

	public static void AddActions(FlatBufferBuilder builder, Offset<IGlobalFixActions> actionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, actionsOffset.Value, 0);
	}

	public static Offset<IGlobalFix> EndIGlobalFix(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGlobalFix>(builder.EndTable());
	}

	public IGlobalFixT UnPack()
	{
		IGlobalFixT globalFixT = new IGlobalFixT();
		UnPackTo(globalFixT);
		return globalFixT;
	}

	public void UnPackTo(IGlobalFixT _o)
	{
		_o.Id = Id;
		_o.DungeonId = DungeonId;
		_o.ExecuteCount = ExecuteCount;
		_o.ExecuteCycle = ExecuteCycle;
		_o.Conditions = (Conditions.HasValue ? Conditions.Value.UnPack() : null);
		_o.Actions = (Actions.HasValue ? Actions.Value.UnPack() : null);
	}

	public static Offset<IGlobalFix> Pack(FlatBufferBuilder builder, IGlobalFixT _o)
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
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionsOffset = ((_o.Conditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Conditions));
		Offset<IGlobalFixActions> actionsOffset = ((_o.Actions == null) ? default(Offset<IGlobalFixActions>) : IGlobalFixActions.Pack(builder, _o.Actions));
		return CreateIGlobalFix(builder, _o.Id, _o.DungeonId, _o.ExecuteCount, _o.ExecuteCycle, conditionsOffset, actionsOffset);
	}
}
