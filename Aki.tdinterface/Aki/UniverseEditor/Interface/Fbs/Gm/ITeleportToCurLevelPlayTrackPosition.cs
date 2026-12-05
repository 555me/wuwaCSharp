using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ITeleportToCurLevelPlayTrackPosition : IFlatbufferObject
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

	public int NodeId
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

	public int NodeIndex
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ITeleportToCurLevelPlayTrackPosition GetRootAsITeleportToCurLevelPlayTrackPosition(ByteBuffer _bb)
	{
		return GetRootAsITeleportToCurLevelPlayTrackPosition(_bb, default);
	}

	public static ITeleportToCurLevelPlayTrackPosition GetRootAsITeleportToCurLevelPlayTrackPosition(ByteBuffer _bb, ITeleportToCurLevelPlayTrackPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportToCurLevelPlayTrackPosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportToCurLevelPlayTrackPosition> CreateITeleportToCurLevelPlayTrackPosition(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int LevelPlayId = 0, int NodeId = 0, int NodeIndex = 0, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddNodeIndex(builder, NodeIndex);
		AddNodeId(builder, NodeId);
		AddLevelPlayId(builder, LevelPlayId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndITeleportToCurLevelPlayTrackPosition(builder);
	}

	public static void StartITeleportToCurLevelPlayTrackPosition(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelPlayId(FlatBufferBuilder builder, int levelPlayId)
	{
		builder.AddInt(1, levelPlayId, 0);
	}

	public static void AddNodeId(FlatBufferBuilder builder, int nodeId)
	{
		builder.AddInt(2, nodeId, 0);
	}

	public static void AddNodeIndex(FlatBufferBuilder builder, int nodeIndex)
	{
		builder.AddInt(3, nodeIndex, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ITeleportToCurLevelPlayTrackPosition> EndITeleportToCurLevelPlayTrackPosition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportToCurLevelPlayTrackPosition>(builder.EndTable());
	}

	public ITeleportToCurLevelPlayTrackPositionT UnPack()
	{
		ITeleportToCurLevelPlayTrackPositionT teleportToCurLevelPlayTrackPositionT = new ITeleportToCurLevelPlayTrackPositionT();
		UnPackTo(teleportToCurLevelPlayTrackPositionT);
		return teleportToCurLevelPlayTrackPositionT;
	}

	public void UnPackTo(ITeleportToCurLevelPlayTrackPositionT _o)
	{
		_o.Type = Type;
		_o.LevelPlayId = LevelPlayId;
		_o.NodeId = NodeId;
		_o.NodeIndex = NodeIndex;
		_o.NullMask = NullMask;
	}

	public static Offset<ITeleportToCurLevelPlayTrackPosition> Pack(FlatBufferBuilder builder, ITeleportToCurLevelPlayTrackPositionT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITeleportToCurLevelPlayTrackPosition(builder, _o.Type, _o.LevelPlayId, _o.NodeId, _o.NodeIndex, _o.NullMask);
	}
}
