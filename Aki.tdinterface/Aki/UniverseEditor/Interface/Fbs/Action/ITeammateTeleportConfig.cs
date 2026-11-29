using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeammateTeleportConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeammateTeleportType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeammateTeleportType.TelePortAfterTimeOut;
			}
			return (ETeammateTeleportType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITeammateTeleportConfig GetRootAsITeammateTeleportConfig(ByteBuffer _bb)
	{
		return GetRootAsITeammateTeleportConfig(_bb, default);
	}

	public static ITeammateTeleportConfig GetRootAsITeammateTeleportConfig(ByteBuffer _bb, ITeammateTeleportConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeammateTeleportConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeammateTeleportConfig> CreateITeammateTeleportConfig(FlatBufferBuilder builder, ETeammateTeleportType Type = ETeammateTeleportType.TelePortAfterTimeOut)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITeammateTeleportConfig(builder);
	}

	public static void StartITeammateTeleportConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETeammateTeleportType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITeammateTeleportConfig> EndITeammateTeleportConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeammateTeleportConfig>(builder.EndTable());
	}

	public ITeammateTeleportConfigT UnPack()
	{
		ITeammateTeleportConfigT teammateTeleportConfigT = new ITeammateTeleportConfigT();
		UnPackTo(teammateTeleportConfigT);
		return teammateTeleportConfigT;
	}

	public void UnPackTo(ITeammateTeleportConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITeammateTeleportConfig> Pack(FlatBufferBuilder builder, ITeammateTeleportConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITeammateTeleportConfig(builder, _o.Type);
	}
}
