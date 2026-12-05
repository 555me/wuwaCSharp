using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientTeleportConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientTeleportType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientTeleportType.RelativeEntityPos;
			}
			return (EClientTeleportType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientTeleportConfig GetRootAsIClientTeleportConfig(ByteBuffer _bb)
	{
		return GetRootAsIClientTeleportConfig(_bb, default);
	}

	public static IClientTeleportConfig GetRootAsIClientTeleportConfig(ByteBuffer _bb, IClientTeleportConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientTeleportConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientTeleportConfig> CreateIClientTeleportConfig(FlatBufferBuilder builder, EClientTeleportType Type = EClientTeleportType.RelativeEntityPos)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClientTeleportConfig(builder);
	}

	public static void StartIClientTeleportConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EClientTeleportType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClientTeleportConfig> EndIClientTeleportConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientTeleportConfig>(builder.EndTable());
	}

	public IClientTeleportConfigT UnPack()
	{
		IClientTeleportConfigT clientTeleportConfigT = new IClientTeleportConfigT();
		UnPackTo(clientTeleportConfigT);
		return clientTeleportConfigT;
	}

	public void UnPackTo(IClientTeleportConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClientTeleportConfig> Pack(FlatBufferBuilder builder, IClientTeleportConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientTeleportConfig(builder, _o.Type);
	}
}
