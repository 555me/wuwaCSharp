using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ITeleportToCurDungeonTrackPosition : IFlatbufferObject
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

	public int NodeId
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

	public int NodeIndex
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ITeleportToCurDungeonTrackPosition GetRootAsITeleportToCurDungeonTrackPosition(ByteBuffer _bb)
	{
		return GetRootAsITeleportToCurDungeonTrackPosition(_bb, default);
	}

	public static ITeleportToCurDungeonTrackPosition GetRootAsITeleportToCurDungeonTrackPosition(ByteBuffer _bb, ITeleportToCurDungeonTrackPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportToCurDungeonTrackPosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportToCurDungeonTrackPosition> CreateITeleportToCurDungeonTrackPosition(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int NodeId = 0, int NodeIndex = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddNodeIndex(builder, NodeIndex);
		AddNodeId(builder, NodeId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndITeleportToCurDungeonTrackPosition(builder);
	}

	public static void StartITeleportToCurDungeonTrackPosition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddNodeId(FlatBufferBuilder builder, int nodeId)
	{
		builder.AddInt(1, nodeId, 0);
	}

	public static void AddNodeIndex(FlatBufferBuilder builder, int nodeIndex)
	{
		builder.AddInt(2, nodeIndex, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITeleportToCurDungeonTrackPosition> EndITeleportToCurDungeonTrackPosition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportToCurDungeonTrackPosition>(builder.EndTable());
	}

	public ITeleportToCurDungeonTrackPositionT UnPack()
	{
		ITeleportToCurDungeonTrackPositionT teleportToCurDungeonTrackPositionT = new ITeleportToCurDungeonTrackPositionT();
		UnPackTo(teleportToCurDungeonTrackPositionT);
		return teleportToCurDungeonTrackPositionT;
	}

	public void UnPackTo(ITeleportToCurDungeonTrackPositionT _o)
	{
		_o.Type = Type;
		_o.NodeId = NodeId;
		_o.NodeIndex = NodeIndex;
		_o.NullMask = NullMask;
	}

	public static Offset<ITeleportToCurDungeonTrackPosition> Pack(FlatBufferBuilder builder, ITeleportToCurDungeonTrackPositionT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITeleportToCurDungeonTrackPosition(builder, _o.Type, _o.NodeId, _o.NodeIndex, _o.NullMask);
	}
}
