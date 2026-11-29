using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportToLatestResetPointType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportToLatestResetPointType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportToLatestResetPointType.Directly;
			}
			return (ETeleportToLatestResetPointType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITeleportToLatestResetPointType GetRootAsITeleportToLatestResetPointType(ByteBuffer _bb)
	{
		return GetRootAsITeleportToLatestResetPointType(_bb, default);
	}

	public static ITeleportToLatestResetPointType GetRootAsITeleportToLatestResetPointType(ByteBuffer _bb, ITeleportToLatestResetPointType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportToLatestResetPointType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportToLatestResetPointType> CreateITeleportToLatestResetPointType(FlatBufferBuilder builder, ETeleportToLatestResetPointType Type = ETeleportToLatestResetPointType.Directly)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITeleportToLatestResetPointType(builder);
	}

	public static void StartITeleportToLatestResetPointType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportToLatestResetPointType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITeleportToLatestResetPointType> EndITeleportToLatestResetPointType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportToLatestResetPointType>(builder.EndTable());
	}

	public ITeleportToLatestResetPointTypeT UnPack()
	{
		ITeleportToLatestResetPointTypeT teleportToLatestResetPointTypeT = new ITeleportToLatestResetPointTypeT();
		UnPackTo(teleportToLatestResetPointTypeT);
		return teleportToLatestResetPointTypeT;
	}

	public void UnPackTo(ITeleportToLatestResetPointTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITeleportToLatestResetPointType> Pack(FlatBufferBuilder builder, ITeleportToLatestResetPointTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITeleportToLatestResetPointType(builder, _o.Type);
	}
}
