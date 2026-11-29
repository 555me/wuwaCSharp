using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IActivateTeleport : IFlatbufferObject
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

	public int TeleportId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActivateTeleport GetRootAsIActivateTeleport(ByteBuffer _bb)
	{
		return GetRootAsIActivateTeleport(_bb, default);
	}

	public static IActivateTeleport GetRootAsIActivateTeleport(ByteBuffer _bb, IActivateTeleport obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActivateTeleport __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActivateTeleport> CreateIActivateTeleport(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int TeleportId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTeleportId(builder, TeleportId);
		AddType(builder, Type);
		return EndIActivateTeleport(builder);
	}

	public static void StartIActivateTeleport(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTeleportId(FlatBufferBuilder builder, int teleportId)
	{
		builder.AddInt(1, teleportId, 0);
	}

	public static Offset<IActivateTeleport> EndIActivateTeleport(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActivateTeleport>(builder.EndTable());
	}

	public IActivateTeleportT UnPack()
	{
		IActivateTeleportT activateTeleportT = new IActivateTeleportT();
		UnPackTo(activateTeleportT);
		return activateTeleportT;
	}

	public void UnPackTo(IActivateTeleportT _o)
	{
		_o.Type = Type;
		_o.TeleportId = TeleportId;
	}

	public static Offset<IActivateTeleport> Pack(FlatBufferBuilder builder, IActivateTeleportT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActivateTeleport(builder, _o.Type, _o.TeleportId);
	}
}
