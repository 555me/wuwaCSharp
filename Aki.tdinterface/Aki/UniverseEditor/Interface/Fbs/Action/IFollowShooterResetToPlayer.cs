using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFollowShooterResetToPlayer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowShooterLeisureInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowShooterLeisureInteractType.ResetToPlayer;
			}
			return (EFollowShooterLeisureInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFollowShooterResetToPlayer GetRootAsIFollowShooterResetToPlayer(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterResetToPlayer(_bb, default);
	}

	public static IFollowShooterResetToPlayer GetRootAsIFollowShooterResetToPlayer(ByteBuffer _bb, IFollowShooterResetToPlayer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterResetToPlayer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFollowShooterResetToPlayer> CreateIFollowShooterResetToPlayer(FlatBufferBuilder builder, EFollowShooterLeisureInteractType Type = EFollowShooterLeisureInteractType.ResetToPlayer)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFollowShooterResetToPlayer(builder);
	}

	public static void StartIFollowShooterResetToPlayer(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFollowShooterLeisureInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFollowShooterResetToPlayer> EndIFollowShooterResetToPlayer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowShooterResetToPlayer>(builder.EndTable());
	}

	public IFollowShooterResetToPlayerT UnPack()
	{
		IFollowShooterResetToPlayerT followShooterResetToPlayerT = new IFollowShooterResetToPlayerT();
		UnPackTo(followShooterResetToPlayerT);
		return followShooterResetToPlayerT;
	}

	public void UnPackTo(IFollowShooterResetToPlayerT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFollowShooterResetToPlayer> Pack(FlatBufferBuilder builder, IFollowShooterResetToPlayerT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFollowShooterResetToPlayer(builder, _o.Type);
	}
}
