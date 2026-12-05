using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IListenEntitySelfEventCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string EventKey
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool ResetAfterConditionMet
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IListenEntitySelfEventCondition GetRootAsIListenEntitySelfEventCondition(ByteBuffer _bb)
	{
		return GetRootAsIListenEntitySelfEventCondition(_bb, default);
	}

	public static IListenEntitySelfEventCondition GetRootAsIListenEntitySelfEventCondition(ByteBuffer _bb, IListenEntitySelfEventCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IListenEntitySelfEventCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEventKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEventKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IListenEntitySelfEventCondition> CreateIListenEntitySelfEventCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, StringOffset EventKeyOffset = default(StringOffset), bool ResetAfterConditionMet = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEventKey(builder, EventKeyOffset);
		AddNullMask(builder, NullMask);
		AddResetAfterConditionMet(builder, ResetAfterConditionMet);
		AddType(builder, Type);
		return EndIListenEntitySelfEventCondition(builder);
	}

	public static void StartIListenEntitySelfEventCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEventKey(FlatBufferBuilder builder, StringOffset eventKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, eventKeyOffset.Value, 0);
	}

	public static void AddResetAfterConditionMet(FlatBufferBuilder builder, bool resetAfterConditionMet)
	{
		builder.AddBool(2, resetAfterConditionMet, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IListenEntitySelfEventCondition> EndIListenEntitySelfEventCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IListenEntitySelfEventCondition>(builder.EndTable());
	}

	public IListenEntitySelfEventConditionT UnPack()
	{
		IListenEntitySelfEventConditionT listenEntitySelfEventConditionT = new IListenEntitySelfEventConditionT();
		UnPackTo(listenEntitySelfEventConditionT);
		return listenEntitySelfEventConditionT;
	}

	public void UnPackTo(IListenEntitySelfEventConditionT _o)
	{
		_o.Type = Type;
		_o.EventKey = EventKey;
		_o.ResetAfterConditionMet = ResetAfterConditionMet;
		_o.NullMask = NullMask;
	}

	public static Offset<IListenEntitySelfEventCondition> Pack(FlatBufferBuilder builder, IListenEntitySelfEventConditionT _o)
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
		StringOffset eventKeyOffset = ((_o.EventKey == null) ? default(StringOffset) : builder.CreateString(_o.EventKey));
		return CreateIListenEntitySelfEventCondition(builder, _o.Type, eventKeyOffset, _o.ResetAfterConditionMet, _o.NullMask);
	}
}
