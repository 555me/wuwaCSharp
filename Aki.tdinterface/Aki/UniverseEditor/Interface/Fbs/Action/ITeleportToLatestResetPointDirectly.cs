using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportToLatestResetPointDirectly : IFlatbufferObject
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

	public static ITeleportToLatestResetPointDirectly GetRootAsITeleportToLatestResetPointDirectly(ByteBuffer _bb)
	{
		return GetRootAsITeleportToLatestResetPointDirectly(_bb, default);
	}

	public static ITeleportToLatestResetPointDirectly GetRootAsITeleportToLatestResetPointDirectly(ByteBuffer _bb, ITeleportToLatestResetPointDirectly obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportToLatestResetPointDirectly __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportToLatestResetPointDirectly> CreateITeleportToLatestResetPointDirectly(FlatBufferBuilder builder, ETeleportToLatestResetPointType Type = ETeleportToLatestResetPointType.Directly)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITeleportToLatestResetPointDirectly(builder);
	}

	public static void StartITeleportToLatestResetPointDirectly(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportToLatestResetPointType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITeleportToLatestResetPointDirectly> EndITeleportToLatestResetPointDirectly(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportToLatestResetPointDirectly>(builder.EndTable());
	}

	public ITeleportToLatestResetPointDirectlyT UnPack()
	{
		ITeleportToLatestResetPointDirectlyT teleportToLatestResetPointDirectlyT = new ITeleportToLatestResetPointDirectlyT();
		UnPackTo(teleportToLatestResetPointDirectlyT);
		return teleportToLatestResetPointDirectlyT;
	}

	public void UnPackTo(ITeleportToLatestResetPointDirectlyT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITeleportToLatestResetPointDirectly> Pack(FlatBufferBuilder builder, ITeleportToLatestResetPointDirectlyT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITeleportToLatestResetPointDirectly(builder, _o.Type);
	}
}
