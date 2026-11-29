using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetNpcTwoPersonPerform : IFlatbufferObject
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

	public string GroupPerformMark
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ENpcGroupPerformNpcType NpcType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return ENpcGroupPerformNpcType.LevelBCommonMale;
			}
			return (ENpcGroupPerformNpcType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EWaitInteractNpcMontageWaitType WaitInteractNpcType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EWaitInteractNpcMontageWaitType.WaitForMontage;
			}
			return (EWaitInteractNpcMontageWaitType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetNpcTwoPersonPerform GetRootAsISetNpcTwoPersonPerform(ByteBuffer _bb)
	{
		return GetRootAsISetNpcTwoPersonPerform(_bb, default);
	}

	public static ISetNpcTwoPersonPerform GetRootAsISetNpcTwoPersonPerform(ByteBuffer _bb, ISetNpcTwoPersonPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetNpcTwoPersonPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGroupPerformMarkBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetGroupPerformMarkArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<ISetNpcTwoPersonPerform> CreateISetNpcTwoPersonPerform(FlatBufferBuilder builder, ENpcGroupPerformType Type = ENpcGroupPerformType.HandInHand, Offset<IPlayerInitiator> InitiatorOffset = default(Offset<IPlayerInitiator>), int Target = 0, StringOffset GroupPerformMarkOffset = default(StringOffset), ENpcGroupPerformNpcType NpcType = ENpcGroupPerformNpcType.LevelBCommonMale, EWaitInteractNpcMontageWaitType WaitInteractNpcType = EWaitInteractNpcMontageWaitType.WaitForMontage, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddGroupPerformMark(builder, GroupPerformMarkOffset);
		AddTarget(builder, Target);
		AddInitiator(builder, InitiatorOffset);
		AddNullMask(builder, NullMask);
		AddWaitInteractNpcType(builder, WaitInteractNpcType);
		AddNpcType(builder, NpcType);
		AddType(builder, Type);
		return EndISetNpcTwoPersonPerform(builder);
	}

	public static void StartISetNpcTwoPersonPerform(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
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

	public static void AddGroupPerformMark(FlatBufferBuilder builder, StringOffset groupPerformMarkOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, groupPerformMarkOffset.Value, 0);
	}

	public static void AddNpcType(FlatBufferBuilder builder, ENpcGroupPerformNpcType npcType)
	{
		builder.AddByte(4, (byte)npcType, (byte)0);
	}

	public static void AddWaitInteractNpcType(FlatBufferBuilder builder, EWaitInteractNpcMontageWaitType waitInteractNpcType)
	{
		builder.AddByte(5, (byte)waitInteractNpcType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ISetNpcTwoPersonPerform> EndISetNpcTwoPersonPerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetNpcTwoPersonPerform>(builder.EndTable());
	}

	public ISetNpcTwoPersonPerformT UnPack()
	{
		ISetNpcTwoPersonPerformT setNpcTwoPersonPerformT = new ISetNpcTwoPersonPerformT();
		UnPackTo(setNpcTwoPersonPerformT);
		return setNpcTwoPersonPerformT;
	}

	public void UnPackTo(ISetNpcTwoPersonPerformT _o)
	{
		_o.Type = Type;
		_o.Initiator = (Initiator.HasValue ? Initiator.Value.UnPack() : null);
		_o.Target = Target;
		_o.GroupPerformMark = GroupPerformMark;
		_o.NpcType = NpcType;
		_o.WaitInteractNpcType = WaitInteractNpcType;
		_o.NullMask = NullMask;
	}

	public static Offset<ISetNpcTwoPersonPerform> Pack(FlatBufferBuilder builder, ISetNpcTwoPersonPerformT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayerInitiator> initiatorOffset = ((_o.Initiator == null) ? default(Offset<IPlayerInitiator>) : IPlayerInitiator.Pack(builder, _o.Initiator));
		StringOffset groupPerformMarkOffset = ((_o.GroupPerformMark == null) ? default(StringOffset) : builder.CreateString(_o.GroupPerformMark));
		return CreateISetNpcTwoPersonPerform(builder, _o.Type, initiatorOffset, _o.Target, groupPerformMarkOffset, _o.NpcType, _o.WaitInteractNpcType, _o.NullMask);
	}
}
