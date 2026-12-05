using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ISkipToLevelPlayNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LevelPlayId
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

	public int ChildQuestId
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

	public bool IsTeleport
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISkipToLevelPlayNode GetRootAsISkipToLevelPlayNode(ByteBuffer _bb)
	{
		return GetRootAsISkipToLevelPlayNode(_bb, default);
	}

	public static ISkipToLevelPlayNode GetRootAsISkipToLevelPlayNode(ByteBuffer _bb, ISkipToLevelPlayNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISkipToLevelPlayNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISkipToLevelPlayNode> CreateISkipToLevelPlayNode(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int LevelPlayId = 0, int ChildQuestId = 0, bool IsTeleport = false)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddChildQuestId(builder, ChildQuestId);
		AddLevelPlayId(builder, LevelPlayId);
		AddIsTeleport(builder, IsTeleport);
		AddType(builder, Type);
		return EndISkipToLevelPlayNode(builder);
	}

	public static void StartISkipToLevelPlayNode(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelPlayId(FlatBufferBuilder builder, int levelPlayId)
	{
		builder.AddInt(1, levelPlayId, 0);
	}

	public static void AddChildQuestId(FlatBufferBuilder builder, int childQuestId)
	{
		builder.AddInt(2, childQuestId, 0);
	}

	public static void AddIsTeleport(FlatBufferBuilder builder, bool isTeleport)
	{
		builder.AddBool(3, isTeleport, false);
	}

	public static Offset<ISkipToLevelPlayNode> EndISkipToLevelPlayNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISkipToLevelPlayNode>(builder.EndTable());
	}

	public ISkipToLevelPlayNodeT UnPack()
	{
		ISkipToLevelPlayNodeT skipToLevelPlayNodeT = new ISkipToLevelPlayNodeT();
		UnPackTo(skipToLevelPlayNodeT);
		return skipToLevelPlayNodeT;
	}

	public void UnPackTo(ISkipToLevelPlayNodeT _o)
	{
		_o.Type = Type;
		_o.LevelPlayId = LevelPlayId;
		_o.ChildQuestId = ChildQuestId;
		_o.IsTeleport = IsTeleport;
	}

	public static Offset<ISkipToLevelPlayNode> Pack(FlatBufferBuilder builder, ISkipToLevelPlayNodeT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISkipToLevelPlayNode(builder, _o.Type, _o.LevelPlayId, _o.ChildQuestId, _o.IsTeleport);
	}
}
