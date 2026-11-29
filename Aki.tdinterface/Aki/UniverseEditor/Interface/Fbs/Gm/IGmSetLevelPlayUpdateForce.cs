using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IGmSetLevelPlayUpdateForce : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGmSetLevelPlayUpdateForce GetRootAsIGmSetLevelPlayUpdateForce(ByteBuffer _bb)
	{
		return GetRootAsIGmSetLevelPlayUpdateForce(_bb, default);
	}

	public static IGmSetLevelPlayUpdateForce GetRootAsIGmSetLevelPlayUpdateForce(ByteBuffer _bb, IGmSetLevelPlayUpdateForce obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGmSetLevelPlayUpdateForce __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGmSetLevelPlayUpdateForce> CreateIGmSetLevelPlayUpdateForce(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int LevelPlayId = 0, bool IsTeleport = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLevelPlayId(builder, LevelPlayId);
		AddIsTeleport(builder, IsTeleport);
		AddType(builder, Type);
		return EndIGmSetLevelPlayUpdateForce(builder);
	}

	public static void StartIGmSetLevelPlayUpdateForce(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelPlayId(FlatBufferBuilder builder, int levelPlayId)
	{
		builder.AddInt(1, levelPlayId, 0);
	}

	public static void AddIsTeleport(FlatBufferBuilder builder, bool isTeleport)
	{
		builder.AddBool(2, isTeleport, false);
	}

	public static Offset<IGmSetLevelPlayUpdateForce> EndIGmSetLevelPlayUpdateForce(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGmSetLevelPlayUpdateForce>(builder.EndTable());
	}

	public IGmSetLevelPlayUpdateForceT UnPack()
	{
		IGmSetLevelPlayUpdateForceT gmSetLevelPlayUpdateForceT = new IGmSetLevelPlayUpdateForceT();
		UnPackTo(gmSetLevelPlayUpdateForceT);
		return gmSetLevelPlayUpdateForceT;
	}

	public void UnPackTo(IGmSetLevelPlayUpdateForceT _o)
	{
		_o.Type = Type;
		_o.LevelPlayId = LevelPlayId;
		_o.IsTeleport = IsTeleport;
	}

	public static Offset<IGmSetLevelPlayUpdateForce> Pack(FlatBufferBuilder builder, IGmSetLevelPlayUpdateForceT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGmSetLevelPlayUpdateForce(builder, _o.Type, _o.LevelPlayId, _o.IsTeleport);
	}
}
