using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ISkipToInstanceDungeonNode : IFlatbufferObject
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

	public int ChildQuestId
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

	public bool IsTeleport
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

	public bool IsFastMode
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

	public static ISkipToInstanceDungeonNode GetRootAsISkipToInstanceDungeonNode(ByteBuffer _bb)
	{
		return GetRootAsISkipToInstanceDungeonNode(_bb, default);
	}

	public static ISkipToInstanceDungeonNode GetRootAsISkipToInstanceDungeonNode(ByteBuffer _bb, ISkipToInstanceDungeonNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISkipToInstanceDungeonNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISkipToInstanceDungeonNode> CreateISkipToInstanceDungeonNode(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int ChildQuestId = 0, bool IsTeleport = false, bool IsFastMode = false)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddChildQuestId(builder, ChildQuestId);
		AddIsFastMode(builder, IsFastMode);
		AddIsTeleport(builder, IsTeleport);
		AddType(builder, Type);
		return EndISkipToInstanceDungeonNode(builder);
	}

	public static void StartISkipToInstanceDungeonNode(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddChildQuestId(FlatBufferBuilder builder, int childQuestId)
	{
		builder.AddInt(1, childQuestId, 0);
	}

	public static void AddIsTeleport(FlatBufferBuilder builder, bool isTeleport)
	{
		builder.AddBool(2, isTeleport, false);
	}

	public static void AddIsFastMode(FlatBufferBuilder builder, bool isFastMode)
	{
		builder.AddBool(3, isFastMode, false);
	}

	public static Offset<ISkipToInstanceDungeonNode> EndISkipToInstanceDungeonNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISkipToInstanceDungeonNode>(builder.EndTable());
	}

	public ISkipToInstanceDungeonNodeT UnPack()
	{
		ISkipToInstanceDungeonNodeT skipToInstanceDungeonNodeT = new ISkipToInstanceDungeonNodeT();
		UnPackTo(skipToInstanceDungeonNodeT);
		return skipToInstanceDungeonNodeT;
	}

	public void UnPackTo(ISkipToInstanceDungeonNodeT _o)
	{
		_o.Type = Type;
		_o.ChildQuestId = ChildQuestId;
		_o.IsTeleport = IsTeleport;
		_o.IsFastMode = IsFastMode;
	}

	public static Offset<ISkipToInstanceDungeonNode> Pack(FlatBufferBuilder builder, ISkipToInstanceDungeonNodeT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISkipToInstanceDungeonNode(builder, _o.Type, _o.ChildQuestId, _o.IsTeleport, _o.IsFastMode);
	}
}
