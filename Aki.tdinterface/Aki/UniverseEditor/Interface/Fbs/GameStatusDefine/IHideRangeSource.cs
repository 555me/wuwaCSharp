using Aki.UniverseEditor.Interface.Fbs.Quest;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IHideRangeSource : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TBehaviorTreeType TreeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TBehaviorTreeType.BehaviorTreeFragment;
			}
			return (TBehaviorTreeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TreeId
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

	public int LevelId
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

	public int NodeId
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

	public int ActionId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IHideRangeSource GetRootAsIHideRangeSource(ByteBuffer _bb)
	{
		return GetRootAsIHideRangeSource(_bb, default);
	}

	public static IHideRangeSource GetRootAsIHideRangeSource(ByteBuffer _bb, IHideRangeSource obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideRangeSource __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHideRangeSource> CreateIHideRangeSource(FlatBufferBuilder builder, TBehaviorTreeType TreeType = TBehaviorTreeType.BehaviorTreeFragment, int TreeId = 0, int LevelId = 0, int NodeId = 0, int ActionId = 0, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddActionId(builder, ActionId);
		AddNodeId(builder, NodeId);
		AddLevelId(builder, LevelId);
		AddTreeId(builder, TreeId);
		AddNullMask(builder, NullMask);
		AddTreeType(builder, TreeType);
		return EndIHideRangeSource(builder);
	}

	public static void StartIHideRangeSource(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddTreeType(FlatBufferBuilder builder, TBehaviorTreeType treeType)
	{
		builder.AddByte(0, (byte)treeType, (byte)0);
	}

	public static void AddTreeId(FlatBufferBuilder builder, int treeId)
	{
		builder.AddInt(1, treeId, 0);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(2, levelId, 0);
	}

	public static void AddNodeId(FlatBufferBuilder builder, int nodeId)
	{
		builder.AddInt(3, nodeId, 0);
	}

	public static void AddActionId(FlatBufferBuilder builder, int actionId)
	{
		builder.AddInt(4, actionId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IHideRangeSource> EndIHideRangeSource(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHideRangeSource>(builder.EndTable());
	}

	public IHideRangeSourceT UnPack()
	{
		IHideRangeSourceT hideRangeSourceT = new IHideRangeSourceT();
		UnPackTo(hideRangeSourceT);
		return hideRangeSourceT;
	}

	public void UnPackTo(IHideRangeSourceT _o)
	{
		_o.TreeType = TreeType;
		_o.TreeId = TreeId;
		_o.LevelId = LevelId;
		_o.NodeId = NodeId;
		_o.ActionId = ActionId;
		_o.NullMask = NullMask;
	}

	public static Offset<IHideRangeSource> Pack(FlatBufferBuilder builder, IHideRangeSourceT _o)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHideRangeSource(builder, _o.TreeType, _o.TreeId, _o.LevelId, _o.NodeId, _o.ActionId, _o.NullMask);
	}
}
