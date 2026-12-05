using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetNpcHighFivePerform : IFlatbufferObject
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

	public IPlayerInitiator? Initiator
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayerInitiator).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Target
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

	public ENpcGroupPerformNpcType NpcType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ENpcGroupPerformNpcType.LevelBCommonMale;
			}
			return (ENpcGroupPerformNpcType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetNpcHighFivePerform GetRootAsISetNpcHighFivePerform(ByteBuffer _bb)
	{
		return GetRootAsISetNpcHighFivePerform(_bb, default);
	}

	public static ISetNpcHighFivePerform GetRootAsISetNpcHighFivePerform(ByteBuffer _bb, ISetNpcHighFivePerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetNpcHighFivePerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetNpcHighFivePerform> CreateISetNpcHighFivePerform(FlatBufferBuilder builder, ENpcGroupPerformType Type = ENpcGroupPerformType.HandInHand, Offset<IPlayerInitiator> InitiatorOffset = default(Offset<IPlayerInitiator>), int Target = 0, ENpcGroupPerformNpcType NpcType = ENpcGroupPerformNpcType.LevelBCommonMale)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTarget(builder, Target);
		AddInitiator(builder, InitiatorOffset);
		AddNpcType(builder, NpcType);
		AddType(builder, Type);
		return EndISetNpcHighFivePerform(builder);
	}

	public static void StartISetNpcHighFivePerform(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcGroupPerformType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddInitiator(FlatBufferBuilder builder, Offset<IPlayerInitiator> initiatorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, initiatorOffset.Value, 0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int target)
	{
		builder.AddInt(2, target, 0);
	}

	public static void AddNpcType(FlatBufferBuilder builder, ENpcGroupPerformNpcType npcType)
	{
		builder.AddByte(3, (byte)npcType, (byte)0);
	}

	public static Offset<ISetNpcHighFivePerform> EndISetNpcHighFivePerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetNpcHighFivePerform>(builder.EndTable());
	}

	public ISetNpcHighFivePerformT UnPack()
	{
		ISetNpcHighFivePerformT setNpcHighFivePerformT = new ISetNpcHighFivePerformT();
		UnPackTo(setNpcHighFivePerformT);
		return setNpcHighFivePerformT;
	}

	public void UnPackTo(ISetNpcHighFivePerformT _o)
	{
		_o.Type = Type;
		_o.Initiator = (Initiator.HasValue ? Initiator.Value.UnPack() : null);
		_o.Target = Target;
		_o.NpcType = NpcType;
	}

	public static Offset<ISetNpcHighFivePerform> Pack(FlatBufferBuilder builder, ISetNpcHighFivePerformT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayerInitiator> initiatorOffset = ((_o.Initiator == null) ? default(Offset<IPlayerInitiator>) : IPlayerInitiator.Pack(builder, _o.Initiator));
		return CreateISetNpcHighFivePerform(builder, _o.Type, initiatorOffset, _o.Target, _o.NpcType);
	}
}
