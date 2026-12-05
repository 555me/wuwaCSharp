using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IOnlinePlayerConditionTargetParticipator : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOnlinePlayerConditionTarget Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOnlinePlayerConditionTarget.Host;
			}
			return (EOnlinePlayerConditionTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool AnyPlayer
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IOnlinePlayerConditionTargetParticipator GetRootAsIOnlinePlayerConditionTargetParticipator(ByteBuffer _bb)
	{
		return GetRootAsIOnlinePlayerConditionTargetParticipator(_bb, default);
	}

	public static IOnlinePlayerConditionTargetParticipator GetRootAsIOnlinePlayerConditionTargetParticipator(ByteBuffer _bb, IOnlinePlayerConditionTargetParticipator obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOnlinePlayerConditionTargetParticipator __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOnlinePlayerConditionTargetParticipator> CreateIOnlinePlayerConditionTargetParticipator(FlatBufferBuilder builder, EOnlinePlayerConditionTarget Type = EOnlinePlayerConditionTarget.Host, bool AnyPlayer = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAnyPlayer(builder, AnyPlayer);
		AddType(builder, Type);
		return EndIOnlinePlayerConditionTargetParticipator(builder);
	}

	public static void StartIOnlinePlayerConditionTargetParticipator(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EOnlinePlayerConditionTarget type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAnyPlayer(FlatBufferBuilder builder, bool anyPlayer)
	{
		builder.AddBool(1, anyPlayer, false);
	}

	public static Offset<IOnlinePlayerConditionTargetParticipator> EndIOnlinePlayerConditionTargetParticipator(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOnlinePlayerConditionTargetParticipator>(builder.EndTable());
	}

	public IOnlinePlayerConditionTargetParticipatorT UnPack()
	{
		IOnlinePlayerConditionTargetParticipatorT onlinePlayerConditionTargetParticipatorT = new IOnlinePlayerConditionTargetParticipatorT();
		UnPackTo(onlinePlayerConditionTargetParticipatorT);
		return onlinePlayerConditionTargetParticipatorT;
	}

	public void UnPackTo(IOnlinePlayerConditionTargetParticipatorT _o)
	{
		_o.Type = Type;
		_o.AnyPlayer = AnyPlayer;
	}

	public static Offset<IOnlinePlayerConditionTargetParticipator> Pack(FlatBufferBuilder builder, IOnlinePlayerConditionTargetParticipatorT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOnlinePlayerConditionTargetParticipator(builder, _o.Type, _o.AnyPlayer);
	}
}
