using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionWithCustomLoading : IFlatbufferObject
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

	public int ConfigId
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

	public static ITeleportTransitionWithCustomLoading GetRootAsITeleportTransitionWithCustomLoading(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionWithCustomLoading(_bb, default);
	}

	public static ITeleportTransitionWithCustomLoading GetRootAsITeleportTransitionWithCustomLoading(ByteBuffer _bb, ITeleportTransitionWithCustomLoading obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionWithCustomLoading __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportTransitionWithCustomLoading> CreateITeleportTransitionWithCustomLoading(FlatBufferBuilder builder, ETeleportTransitionType Type = ETeleportTransitionType.PlayMp4, int ConfigId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfigId(builder, ConfigId);
		AddType(builder, Type);
		return EndITeleportTransitionWithCustomLoading(builder);
	}

	public static void StartITeleportTransitionWithCustomLoading(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConfigId(FlatBufferBuilder builder, int configId)
	{
		builder.AddInt(1, configId, 0);
	}

	public static Offset<ITeleportTransitionWithCustomLoading> EndITeleportTransitionWithCustomLoading(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportTransitionWithCustomLoading>(builder.EndTable());
	}

	public ITeleportTransitionWithCustomLoadingT UnPack()
	{
		ITeleportTransitionWithCustomLoadingT teleportTransitionWithCustomLoadingT = new ITeleportTransitionWithCustomLoadingT();
		UnPackTo(teleportTransitionWithCustomLoadingT);
		return teleportTransitionWithCustomLoadingT;
	}

	public void UnPackTo(ITeleportTransitionWithCustomLoadingT _o)
	{
		_o.Type = Type;
		_o.ConfigId = ConfigId;
	}

	public static Offset<ITeleportTransitionWithCustomLoading> Pack(FlatBufferBuilder builder, ITeleportTransitionWithCustomLoadingT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITeleportTransitionWithCustomLoading(builder, _o.Type, _o.ConfigId);
	}
}
