using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IRunningTree : IFlatbufferObject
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

	public bool IsOccupy
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsHide
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsSuspend
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EQuestStatus QuestStatus
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EQuestStatus.None;
			}
			return (EQuestStatus)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IRunningTreeConfig? Tree
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IRunningTreeConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IRunningTree GetRootAsIRunningTree(ByteBuffer _bb)
	{
		return GetRootAsIRunningTree(_bb, default);
	}

	public static IRunningTree GetRootAsIRunningTree(ByteBuffer _bb, IRunningTree obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRunningTree __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRunningTree> CreateIRunningTree(FlatBufferBuilder builder, int Id = 0, bool IsOccupy = false, bool IsHide = false, bool IsSuspend = false, EQuestStatus QuestStatus = EQuestStatus.None, Offset<IRunningTreeConfig> TreeOffset = default(Offset<IRunningTreeConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddTree(builder, TreeOffset);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddQuestStatus(builder, QuestStatus);
		AddIsSuspend(builder, IsSuspend);
		AddIsHide(builder, IsHide);
		AddIsOccupy(builder, IsOccupy);
		return EndIRunningTree(builder);
	}

	public static void StartIRunningTree(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddIsOccupy(FlatBufferBuilder builder, bool isOccupy)
	{
		builder.AddBool(1, isOccupy, false);
	}

	public static void AddIsHide(FlatBufferBuilder builder, bool isHide)
	{
		builder.AddBool(2, isHide, false);
	}

	public static void AddIsSuspend(FlatBufferBuilder builder, bool isSuspend)
	{
		builder.AddBool(3, isSuspend, false);
	}

	public static void AddQuestStatus(FlatBufferBuilder builder, EQuestStatus questStatus)
	{
		builder.AddByte(4, (byte)questStatus, (byte)0);
	}

	public static void AddTree(FlatBufferBuilder builder, Offset<IRunningTreeConfig> treeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, treeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IRunningTree> EndIRunningTree(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRunningTree>(builder.EndTable());
	}

	public IRunningTreeT UnPack()
	{
		IRunningTreeT runningTreeT = new IRunningTreeT();
		UnPackTo(runningTreeT);
		return runningTreeT;
	}

	public void UnPackTo(IRunningTreeT _o)
	{
		_o.Id = Id;
		_o.IsOccupy = IsOccupy;
		_o.IsHide = IsHide;
		_o.IsSuspend = IsSuspend;
		_o.QuestStatus = QuestStatus;
		_o.Tree = (Tree.HasValue ? Tree.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IRunningTree> Pack(FlatBufferBuilder builder, IRunningTreeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IRunningTreeConfig> treeOffset = ((_o.Tree == null) ? default(Offset<IRunningTreeConfig>) : IRunningTreeConfig.Pack(builder, _o.Tree));
		return CreateIRunningTree(builder, _o.Id, _o.IsOccupy, _o.IsHide, _o.IsSuspend, _o.QuestStatus, treeOffset, _o.NullMask);
	}
}
