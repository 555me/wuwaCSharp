using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return (ETeleportTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITeleportTransitionType GetRootAsITeleportTransitionType(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionType(_bb, default);
	}

	public static ITeleportTransitionType GetRootAsITeleportTransitionType(ByteBuffer _bb, ITeleportTransitionType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportTransitionType> CreateITeleportTransitionType(FlatBufferBuilder builder, ETeleportTransitionType Type = ETeleportTransitionType.PlayMp4)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITeleportTransitionType(builder);
	}

	public static void StartITeleportTransitionType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITeleportTransitionType> EndITeleportTransitionType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportTransitionType>(builder.EndTable());
	}

	public ITeleportTransitionTypeT UnPack()
	{
		ITeleportTransitionTypeT teleportTransitionTypeT = new ITeleportTransitionTypeT();
		UnPackTo(teleportTransitionTypeT);
		return teleportTransitionTypeT;
	}

	public void UnPackTo(ITeleportTransitionTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITeleportTransitionType> Pack(FlatBufferBuilder builder, ITeleportTransitionTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITeleportTransitionType(builder, _o.Type);
	}
}
