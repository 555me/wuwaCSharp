using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetNpcHandInHandPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcGroupPerformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcGroupPerformType.HandInHand;
			}
			return (ENpcGroupPerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IHandInHandInitiator? Initiator
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IHandInHandInitiator).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Follower
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ISetNpcHandInHandPerform GetRootAsISetNpcHandInHandPerform(ByteBuffer _bb)
	{
		return GetRootAsISetNpcHandInHandPerform(_bb, default);
	}

	public static ISetNpcHandInHandPerform GetRootAsISetNpcHandInHandPerform(ByteBuffer _bb, ISetNpcHandInHandPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetNpcHandInHandPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetNpcHandInHandPerform> CreateISetNpcHandInHandPerform(FlatBufferBuilder builder, ENpcGroupPerformType Type = ENpcGroupPerformType.HandInHand, Offset<IHandInHandInitiator> InitiatorOffset = default(Offset<IHandInHandInitiator>), int Follower = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFollower(builder, Follower);
		AddInitiator(builder, InitiatorOffset);
		AddType(builder, Type);
		return EndISetNpcHandInHandPerform(builder);
	}

	public static void StartISetNpcHandInHandPerform(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcGroupPerformType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddInitiator(FlatBufferBuilder builder, Offset<IHandInHandInitiator> initiatorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, initiatorOffset.Value, 0);
	}

	public static void AddFollower(FlatBufferBuilder builder, int follower)
	{
		builder.AddInt(2, follower, 0);
	}

	public static Offset<ISetNpcHandInHandPerform> EndISetNpcHandInHandPerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetNpcHandInHandPerform>(builder.EndTable());
	}

	public ISetNpcHandInHandPerformT UnPack()
	{
		ISetNpcHandInHandPerformT setNpcHandInHandPerformT = new ISetNpcHandInHandPerformT();
		UnPackTo(setNpcHandInHandPerformT);
		return setNpcHandInHandPerformT;
	}

	public void UnPackTo(ISetNpcHandInHandPerformT _o)
	{
		_o.Type = Type;
		_o.Initiator = (Initiator.HasValue ? Initiator.Value.UnPack() : null);
		_o.Follower = Follower;
	}

	public static Offset<ISetNpcHandInHandPerform> Pack(FlatBufferBuilder builder, ISetNpcHandInHandPerformT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IHandInHandInitiator> initiatorOffset = ((_o.Initiator == null) ? default(Offset<IHandInHandInitiator>) : IHandInHandInitiator.Pack(builder, _o.Initiator));
		return CreateISetNpcHandInHandPerform(builder, _o.Type, initiatorOffset, _o.Follower);
	}
}
