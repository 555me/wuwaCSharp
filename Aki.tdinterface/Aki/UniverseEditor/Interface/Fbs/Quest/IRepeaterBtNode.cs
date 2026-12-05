using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRepeaterBtNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBtNode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBtNode.Start;
			}
			return (EBtNode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public string Desc
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IFixProcessor? FixProcessor
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFixProcessor).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool _FoldedForTree
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TBtNode ChildType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return TBtNode.NONE;
			}
			return (TBtNode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MaxRepeatTimes
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IConditionGroup? ExitCondition
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRepeaterBtNode GetRootAsIRepeaterBtNode(ByteBuffer _bb)
	{
		return GetRootAsIRepeaterBtNode(_bb, default);
	}

	public static IRepeaterBtNode GetRootAsIRepeaterBtNode(ByteBuffer _bb, IRepeaterBtNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRepeaterBtNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public TTable? Child<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActionBtNode ChildAsIActionBtNode()
	{
		return this.Child<IActionBtNode>().Value;
	}

	public IActionWithResultBtNode ChildAsIActionWithResultBtNode()
	{
		return this.Child<IActionWithResultBtNode>().Value;
	}

	public IAlwaysFalseBtNode ChildAsIAlwaysFalseBtNode()
	{
		return this.Child<IAlwaysFalseBtNode>().Value;
	}

	public IAlwaysTrueBtNode ChildAsIAlwaysTrueBtNode()
	{
		return this.Child<IAlwaysTrueBtNode>().Value;
	}

	public IChildQuestBtNode ChildAsIChildQuestBtNode()
	{
		return this.Child<IChildQuestBtNode>().Value;
	}

	public IConditionBtNode ChildAsIConditionBtNode()
	{
		return this.Child<IConditionBtNode>().Value;
	}

	public IConditionSelectorBtNode ChildAsIConditionSelectorBtNode()
	{
		return this.Child<IConditionSelectorBtNode>().Value;
	}

	public IParallelSelectBtNode ChildAsIParallelSelectBtNode()
	{
		return this.Child<IParallelSelectBtNode>().Value;
	}

	public IQuestFailedBtNode ChildAsIQuestFailedBtNode()
	{
		return this.Child<IQuestFailedBtNode>().Value;
	}

	public IQuestSucceedBtNode ChildAsIQuestSucceedBtNode()
	{
		return this.Child<IQuestSucceedBtNode>().Value;
	}

	public IRepeaterBtNode ChildAsIRepeaterBtNode()
	{
		return this.Child<IRepeaterBtNode>().Value;
	}

	public ISelectBtNode ChildAsISelectBtNode()
	{
		return this.Child<ISelectBtNode>().Value;
	}

	public ISequenceBtNode ChildAsISequenceBtNode()
	{
		return this.Child<ISequenceBtNode>().Value;
	}

	public IStartBtNode ChildAsIStartBtNode()
	{
		return this.Child<IStartBtNode>().Value;
	}

	public static Offset<IRepeaterBtNode> CreateIRepeaterBtNode(FlatBufferBuilder builder, EBtNode Type = EBtNode.Start, int Id = 0, StringOffset DescOffset = default(StringOffset), Offset<IFixProcessor> FixProcessorOffset = default(Offset<IFixProcessor>), bool _foldedForTree = false, bool Disabled = false, TBtNode Child_type = TBtNode.NONE, int ChildOffset = 0, int MaxRepeatTimes = 0, Offset<IConditionGroup> ExitConditionOffset = default(Offset<IConditionGroup>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddExitCondition(builder, ExitConditionOffset);
		AddMaxRepeatTimes(builder, MaxRepeatTimes);
		AddChild(builder, ChildOffset);
		AddFixProcessor(builder, FixProcessorOffset);
		AddDesc(builder, DescOffset);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddChildType(builder, Child_type);
		AddDisabled(builder, Disabled);
		Add_FoldedForTree(builder, _foldedForTree);
		AddType(builder, Type);
		return EndIRepeaterBtNode(builder);
	}

	public static void StartIRepeaterBtNode(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddType(FlatBufferBuilder builder, EBtNode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddDesc(FlatBufferBuilder builder, StringOffset descOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, descOffset.Value, 0);
	}

	public static void AddFixProcessor(FlatBufferBuilder builder, Offset<IFixProcessor> fixProcessorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, fixProcessorOffset.Value, 0);
	}

	public static void Add_FoldedForTree(FlatBufferBuilder builder, bool _FoldedForTree)
	{
		builder.AddBool(4, _FoldedForTree, false);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(5, disabled, false);
	}

	public static void AddChildType(FlatBufferBuilder builder, TBtNode childType)
	{
		builder.AddByte(6, (byte)childType, (byte)0);
	}

	public static void AddChild(FlatBufferBuilder builder, int childOffset)
	{
		builder.AddOffset(7, childOffset, 0);
	}

	public static void AddMaxRepeatTimes(FlatBufferBuilder builder, int maxRepeatTimes)
	{
		builder.AddInt(8, maxRepeatTimes, 0);
	}

	public static void AddExitCondition(FlatBufferBuilder builder, Offset<IConditionGroup> exitConditionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, exitConditionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<IRepeaterBtNode> EndIRepeaterBtNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRepeaterBtNode>(builder.EndTable());
	}

	public IRepeaterBtNodeT UnPack()
	{
		IRepeaterBtNodeT repeaterBtNodeT = new IRepeaterBtNodeT();
		UnPackTo(repeaterBtNodeT);
		return repeaterBtNodeT;
	}

	public void UnPackTo(IRepeaterBtNodeT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.Desc = Desc;
		_o.FixProcessor = (FixProcessor.HasValue ? FixProcessor.Value.UnPack() : null);
		_o._FoldedForTree = _FoldedForTree;
		_o.Disabled = Disabled;
		_o.Child = new TBtNodeUnion();
		_o.Child.Type = ChildType;
		switch (ChildType)
		{
		case TBtNode.IActionBtNode:
			_o.Child.Value = (this.Child<IActionBtNode>().HasValue ? this.Child<IActionBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IActionWithResultBtNode:
			_o.Child.Value = (this.Child<IActionWithResultBtNode>().HasValue ? this.Child<IActionWithResultBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IAlwaysFalseBtNode:
			_o.Child.Value = (this.Child<IAlwaysFalseBtNode>().HasValue ? this.Child<IAlwaysFalseBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IAlwaysTrueBtNode:
			_o.Child.Value = (this.Child<IAlwaysTrueBtNode>().HasValue ? this.Child<IAlwaysTrueBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IChildQuestBtNode:
			_o.Child.Value = (this.Child<IChildQuestBtNode>().HasValue ? this.Child<IChildQuestBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IConditionBtNode:
			_o.Child.Value = (this.Child<IConditionBtNode>().HasValue ? this.Child<IConditionBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IConditionSelectorBtNode:
			_o.Child.Value = (this.Child<IConditionSelectorBtNode>().HasValue ? this.Child<IConditionSelectorBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IParallelSelectBtNode:
			_o.Child.Value = (this.Child<IParallelSelectBtNode>().HasValue ? this.Child<IParallelSelectBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IQuestFailedBtNode:
			_o.Child.Value = (this.Child<IQuestFailedBtNode>().HasValue ? this.Child<IQuestFailedBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IQuestSucceedBtNode:
			_o.Child.Value = (this.Child<IQuestSucceedBtNode>().HasValue ? this.Child<IQuestSucceedBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IRepeaterBtNode:
			_o.Child.Value = (this.Child<IRepeaterBtNode>().HasValue ? this.Child<IRepeaterBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.ISelectBtNode:
			_o.Child.Value = (this.Child<ISelectBtNode>().HasValue ? this.Child<ISelectBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.ISequenceBtNode:
			_o.Child.Value = (this.Child<ISequenceBtNode>().HasValue ? this.Child<ISequenceBtNode>().Value.UnPack() : null);
			break;
		case TBtNode.IStartBtNode:
			_o.Child.Value = (this.Child<IStartBtNode>().HasValue ? this.Child<IStartBtNode>().Value.UnPack() : null);
			break;
		}
		_o.MaxRepeatTimes = MaxRepeatTimes;
		_o.ExitCondition = (ExitCondition.HasValue ? ExitCondition.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IRepeaterBtNode> Pack(FlatBufferBuilder builder, IRepeaterBtNodeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset descOffset = ((_o.Desc == null) ? default(StringOffset) : builder.CreateString(_o.Desc));
		Offset<IFixProcessor> fixProcessorOffset = ((_o.FixProcessor == null) ? default(Offset<IFixProcessor>) : IFixProcessor.Pack(builder, _o.FixProcessor));
		TBtNode child_type = ((_o.Child != null) ? _o.Child.Type : TBtNode.NONE);
		int childOffset = ((_o.Child != null) ? TBtNodeUnion.Pack(builder, _o.Child) : 0);
		Offset<IConditionGroup> exitConditionOffset = ((_o.ExitCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.ExitCondition));
		return CreateIRepeaterBtNode(builder, _o.Type, _o.Id, descOffset, fixProcessorOffset, _o._FoldedForTree, _o.Disabled, child_type, childOffset, _o.MaxRepeatTimes, exitConditionOffset, _o.NullMask);
	}
}
