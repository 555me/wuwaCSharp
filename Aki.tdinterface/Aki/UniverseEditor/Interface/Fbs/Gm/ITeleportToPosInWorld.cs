using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ITeleportToPosInWorld : IFlatbufferObject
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

	public IPosA? Pos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int DungeonId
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

	public static ITeleportToPosInWorld GetRootAsITeleportToPosInWorld(ByteBuffer _bb)
	{
		return GetRootAsITeleportToPosInWorld(_bb, default);
	}

	public static ITeleportToPosInWorld GetRootAsITeleportToPosInWorld(ByteBuffer _bb, ITeleportToPosInWorld obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportToPosInWorld __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportToPosInWorld> CreateITeleportToPosInWorld(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, Offset<IPosA> PosOffset = default(Offset<IPosA>), int DungeonId = 0, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDungeonId(builder, DungeonId);
		AddPos(builder, PosOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndITeleportToPosInWorld(builder);
	}

	public static void StartITeleportToPosInWorld(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IPosA> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, posOffset.Value, 0);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(2, dungeonId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITeleportToPosInWorld> EndITeleportToPosInWorld(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportToPosInWorld>(builder.EndTable());
	}

	public ITeleportToPosInWorldT UnPack()
	{
		ITeleportToPosInWorldT teleportToPosInWorldT = new ITeleportToPosInWorldT();
		UnPackTo(teleportToPosInWorldT);
		return teleportToPosInWorldT;
	}

	public void UnPackTo(ITeleportToPosInWorldT _o)
	{
		_o.Type = Type;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
		_o.DungeonId = DungeonId;
		_o.NullMask = NullMask;
	}

	public static Offset<ITeleportToPosInWorld> Pack(FlatBufferBuilder builder, ITeleportToPosInWorldT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosA> posOffset = ((_o.Pos == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.Pos));
		return CreateITeleportToPosInWorld(builder, _o.Type, posOffset, _o.DungeonId, _o.NullMask);
	}
}
