using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ITeleportToLevelPlayCenter : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITeleportToLevelPlayCenter GetRootAsITeleportToLevelPlayCenter(ByteBuffer _bb)
	{
		return GetRootAsITeleportToLevelPlayCenter(_bb, default);
	}

	public static ITeleportToLevelPlayCenter GetRootAsITeleportToLevelPlayCenter(ByteBuffer _bb, ITeleportToLevelPlayCenter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportToLevelPlayCenter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportToLevelPlayCenter> CreateITeleportToLevelPlayCenter(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int LevelPlayId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLevelPlayId(builder, LevelPlayId);
		AddType(builder, Type);
		return EndITeleportToLevelPlayCenter(builder);
	}

	public static void StartITeleportToLevelPlayCenter(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelPlayId(FlatBufferBuilder builder, int levelPlayId)
	{
		builder.AddInt(1, levelPlayId, 0);
	}

	public static Offset<ITeleportToLevelPlayCenter> EndITeleportToLevelPlayCenter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportToLevelPlayCenter>(builder.EndTable());
	}

	public ITeleportToLevelPlayCenterT UnPack()
	{
		ITeleportToLevelPlayCenterT teleportToLevelPlayCenterT = new ITeleportToLevelPlayCenterT();
		UnPackTo(teleportToLevelPlayCenterT);
		return teleportToLevelPlayCenterT;
	}

	public void UnPackTo(ITeleportToLevelPlayCenterT _o)
	{
		_o.Type = Type;
		_o.LevelPlayId = LevelPlayId;
	}

	public static Offset<ITeleportToLevelPlayCenter> Pack(FlatBufferBuilder builder, ITeleportToLevelPlayCenterT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITeleportToLevelPlayCenter(builder, _o.Type, _o.LevelPlayId);
	}
}
