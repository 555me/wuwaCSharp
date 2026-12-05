using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportDungeonPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DungeonId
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

	public IVectorInfo? TeleportPos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITeleportDungeonPos GetRootAsITeleportDungeonPos(ByteBuffer _bb)
	{
		return GetRootAsITeleportDungeonPos(_bb, default);
	}

	public static ITeleportDungeonPos GetRootAsITeleportDungeonPos(ByteBuffer _bb, ITeleportDungeonPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportDungeonPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportDungeonPos> CreateITeleportDungeonPos(FlatBufferBuilder builder, int DungeonId = 0, Offset<IVectorInfo> TeleportPosOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTeleportPos(builder, TeleportPosOffset);
		AddDungeonId(builder, DungeonId);
		return EndITeleportDungeonPos(builder);
	}

	public static void StartITeleportDungeonPos(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(0, dungeonId, 0);
	}

	public static void AddTeleportPos(FlatBufferBuilder builder, Offset<IVectorInfo> teleportPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, teleportPosOffset.Value, 0);
	}

	public static Offset<ITeleportDungeonPos> EndITeleportDungeonPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportDungeonPos>(builder.EndTable());
	}

	public ITeleportDungeonPosT UnPack()
	{
		ITeleportDungeonPosT teleportDungeonPosT = new ITeleportDungeonPosT();
		UnPackTo(teleportDungeonPosT);
		return teleportDungeonPosT;
	}

	public void UnPackTo(ITeleportDungeonPosT _o)
	{
		_o.DungeonId = DungeonId;
		_o.TeleportPos = (TeleportPos.HasValue ? TeleportPos.Value.UnPack() : null);
	}

	public static Offset<ITeleportDungeonPos> Pack(FlatBufferBuilder builder, ITeleportDungeonPosT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> teleportPosOffset = ((_o.TeleportPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.TeleportPos));
		return CreateITeleportDungeonPos(builder, _o.DungeonId, teleportPosOffset);
	}
}
