using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientFollowShooterLeisureInteractType : IFlatbufferObject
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

	public static IClientFollowShooterLeisureInteractType GetRootAsIClientFollowShooterLeisureInteractType(ByteBuffer _bb)
	{
		return GetRootAsIClientFollowShooterLeisureInteractType(_bb, default);
	}

	public static IClientFollowShooterLeisureInteractType GetRootAsIClientFollowShooterLeisureInteractType(ByteBuffer _bb, IClientFollowShooterLeisureInteractType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientFollowShooterLeisureInteractType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientFollowShooterLeisureInteractType> CreateIClientFollowShooterLeisureInteractType(FlatBufferBuilder builder, EClientFollowShooterLeisureInteractType Type = EClientFollowShooterLeisureInteractType.PlayAnimation)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClientFollowShooterLeisureInteractType(builder);
	}

	public static void StartIClientFollowShooterLeisureInteractType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EClientFollowShooterLeisureInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClientFollowShooterLeisureInteractType> EndIClientFollowShooterLeisureInteractType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientFollowShooterLeisureInteractType>(builder.EndTable());
	}

	public IClientFollowShooterLeisureInteractTypeT UnPack()
	{
		IClientFollowShooterLeisureInteractTypeT clientFollowShooterLeisureInteractTypeT = new IClientFollowShooterLeisureInteractTypeT();
		UnPackTo(clientFollowShooterLeisureInteractTypeT);
		return clientFollowShooterLeisureInteractTypeT;
	}

	public void UnPackTo(IClientFollowShooterLeisureInteractTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClientFollowShooterLeisureInteractType> Pack(FlatBufferBuilder builder, IClientFollowShooterLeisureInteractTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientFollowShooterLeisureInteractType(builder, _o.Type);
	}
}
