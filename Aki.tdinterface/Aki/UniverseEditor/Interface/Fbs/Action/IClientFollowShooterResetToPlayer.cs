using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientFollowShooterResetToPlayer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientFollowShooterLeisureInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientFollowShooterLeisureInteractType.PlayAnimation;
			}
			return (EClientFollowShooterLeisureInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientFollowShooterResetToPlayer GetRootAsIClientFollowShooterResetToPlayer(ByteBuffer _bb)
	{
		return GetRootAsIClientFollowShooterResetToPlayer(_bb, default);
	}

	public static IClientFollowShooterResetToPlayer GetRootAsIClientFollowShooterResetToPlayer(ByteBuffer _bb, IClientFollowShooterResetToPlayer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientFollowShooterResetToPlayer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientFollowShooterResetToPlayer> CreateIClientFollowShooterResetToPlayer(FlatBufferBuilder builder, EClientFollowShooterLeisureInteractType Type = EClientFollowShooterLeisureInteractType.PlayAnimation)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClientFollowShooterResetToPlayer(builder);
	}

	public static void StartIClientFollowShooterResetToPlayer(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EClientFollowShooterLeisureInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClientFollowShooterResetToPlayer> EndIClientFollowShooterResetToPlayer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientFollowShooterResetToPlayer>(builder.EndTable());
	}

	public IClientFollowShooterResetToPlayerT UnPack()
	{
		IClientFollowShooterResetToPlayerT clientFollowShooterResetToPlayerT = new IClientFollowShooterResetToPlayerT();
		UnPackTo(clientFollowShooterResetToPlayerT);
		return clientFollowShooterResetToPlayerT;
	}

	public void UnPackTo(IClientFollowShooterResetToPlayerT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClientFollowShooterResetToPlayer> Pack(FlatBufferBuilder builder, IClientFollowShooterResetToPlayerT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientFollowShooterResetToPlayer(builder, _o.Type);
	}
}
