using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IConditionSelectorBtNodeSlot : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TBtNode NodeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TBtNode.NONE;
			}
			return (TBtNode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPerformanceSetting? PerformanceSetting
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IPerformanceSetting).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConditionSelectorBtNodeSlot GetRootAsIConditionSelectorBtNodeSlot(ByteBuffer _bb)
	{
		return GetRootAsIConditionSelectorBtNodeSlot(_bb, default);
	}

	public static IConditionSelectorBtNodeSlot GetRootAsIConditionSelectorBtNodeSlot(ByteBuffer _bb, IConditionSelectorBtNodeSlot obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionSelectorBtNodeSlot __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Node<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActionBtNode NodeAsIActionBtNode()
	{
		return this.Node<IActionBtNode>().Value;
	}

	public IActionWithResultBtNode NodeAsIActionWithResultBtNode()
	{
		return this.Node<IActionWithResultBtNode>().Value;
	}

	public IAlwaysFalseBtNode NodeAsIAlwaysFalseBtNode()
	{
		return this.Node<IAlwaysFalseBtNode>().Value;
	}

	public IAlwaysTrueBtNode NodeAsIAlwaysTrueBtNode()
	{
		return this.Node<IAlwaysTrueBtNode>().Value;
	}

	public IChildQuestBtNode NodeAsIChildQuestBtNode()
	{
		return this.Node<IChildQuestBtNode>().Value;
	}

	public IConditionBtNode NodeAsIConditionBtNode()
	{
		return this.Node<IConditionBtNode>().Value;
	}

	public IConditionSelectorBtNode NodeAsIConditionSelectorBtNode()
	{
		return this.Node<IConditionSelectorBtNode>().Value;
	}

	public IParallelSelectBtNode NodeAsIParallelSelectBtNode()
	{
		return this.Node<IParallelSelectBtNode>().Value;
	}

	public IQuestFailedBtNode NodeAsIQuestFailedBtNode()
	{
		return this.Node<IQuestFailedBtNode>().Value;
	}

	public IQuestSucceedBtNode NodeAsIQuestSucceedBtNode()
	{
		return this.Node<IQuestSucceedBtNode>().Value;
	}

	public IRepeaterBtNode NodeAsIRepeaterBtNode()
	{
		return this.Node<IRepeaterBtNode>().Value;
	}

	public ISelectBtNode NodeAsISelectBtNode()
	{
		return this.Node<ISelectBtNode>().Value;
	}

	public ISequenceBtNode NodeAsISequenceBtNode()
	{
		return this.Node<ISequenceBtNode>().Value;
	}

	public IStartBtNode NodeAsIStartBtNode()
	{
		return this.Node<IStartBtNode>().Value;
	}

	public static Offset<IConditionSelectorBtNodeSlot> CreateIConditionSelectorBtNodeSlot(FlatBufferBuilder builder, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), TBtNode Node_type = TBtNode.NONE, int NodeOffset = 0, Offset<IPerformanceSetting> PerformanceSettingOffset = default(Offset<IPerformanceSetting>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPerformanceSetting(builder, PerformanceSettingOffset);
		AddNode(builder, NodeOffset);
		AddCondition(builder, ConditionOffset);
		AddNodeType(builder, Node_type);
		return EndIConditionSelectorBtNodeSlot(builder);
	}

	public static void StartIConditionSelectorBtNodeSlot(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionOffset.Value, 0);
	}

	public static void AddNodeType(FlatBufferBuilder builder, TBtNode nodeType)
	{
		builder.AddByte(1, (byte)nodeType, (byte)0);
	}

	public static void AddNode(FlatBufferBuilder builder, int nodeOffset)
	{
		builder.AddOffset(2, nodeOffset, 0);
	}

	public static void AddPerformanceSetting(FlatBufferBuilder builder, Offset<IPerformanceSetting> performanceSettingOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, performanceSettingOffset.Value, 0);
	}

	public static Offset<IConditionSelectorBtNodeSlot> EndIConditionSelectorBtNodeSlot(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConditionSelectorBtNodeSlot>(builder.EndTable());
	}

	public IConditionSelectorBtNodeSlotT UnPack()
	{
		IConditionSelectorBtNodeSlotT conditionSelectorBtNodeSlotT = new IConditionSelectorBtNodeSlotT();
		UnPackTo(conditionSelectorBtNodeSlotT);
		return conditionSelectorBtNodeSlotT;
	}

	public void UnPackTo(IConditionSelectorBtNodeSlotT _o)
	{
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.Node = new TBtNodeUnion();
		_o.Node.Type = NodeType;
		switch (NodeType)
		{
		case TBtNode.IActionBtNode:
			_o.Node.Value = (this.Node<IActionBtNode>().HasValue ? this.Node<IActionBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IActionWithResultBtNode:
			_o.Node.Value = (this.Node<IActionWithResultBtNode>().HasValue ? this.Node<IActionWithResultBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IAlwaysFalseBtNode:
			_o.Node.Value = (this.Node<IAlwaysFalseBtNode>().HasValue ? this.Node<IAlwaysFalseBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IAlwaysTrueBtNode:
			_o.Node.Value = (this.Node<IAlwaysTrueBtNode>().HasValue ? this.Node<IAlwaysTrueBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IChildQuestBtNode:
			_o.Node.Value = (this.Node<IChildQuestBtNode>().HasValue ? this.Node<IChildQuestBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IConditionBtNode:
			_o.Node.Value = (this.Node<IConditionBtNode>().HasValue ? this.Node<IConditionBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IConditionSelectorBtNode:
			_o.Node.Value = (this.Node<IConditionSelectorBtNode>().HasValue ? this.Node<IConditionSelectorBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IParallelSelectBtNode:
			_o.Node.Value = (this.Node<IParallelSelectBtNode>().HasValue ? this.Node<IParallelSelectBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IQuestFailedBtNode:
			_o.Node.Value = (this.Node<IQuestFailedBtNode>().HasValue ? this.Node<IQuestFailedBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IQuestSucceedBtNode:
			_o.Node.Value = (this.Node<IQuestSucceedBtNode>().HasValue ? this.Node<IQuestSucceedBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IRepeaterBtNode:
			_o.Node.Value = (this.Node<IRepeaterBtNode>().HasValue ? this.Node<IRepeaterBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.ISelectBtNode:
			_o.Node.Value = (this.Node<ISelectBtNode>().HasValue ? this.Node<ISelectBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.ISequenceBtNode:
			_o.Node.Value = (this.Node<ISequenceBtNode>().HasValue ? this.Node<ISequenceBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IStartBtNode:
			_o.Node.Value = (this.Node<IStartBtNode>().HasValue ? this.Node<IStartBtNode>().Value.UnPack() : null);
			break;
		}
		_o.PerformanceSetting = (PerformanceSetting.HasValue ? PerformanceSetting.Value.UnPack() : null);
	}

	public static Offset<IConditionSelectorBtNodeSlot> Pack(FlatBufferBuilder builder, IConditionSelectorBtNodeSlotT _o)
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
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		TBtNode node_type = ((_o.Node != null) ? _o.Node.Type : TBtNode.NONE);
		int nodeOffset = ((_o.Node != null) ? TBtNodeUnion.Pack(builder, _o.Node) : 0);
		Offset<IPerformanceSetting> performanceSettingOffset = ((_o.PerformanceSetting == null) ? default(Offset<IPerformanceSetting>) : IPerformanceSetting.Pack(builder, _o.PerformanceSetting));
		return CreateIConditionSelectorBtNodeSlot(builder, conditionOffset, node_type, nodeOffset, performanceSettingOffset);
	}
}
