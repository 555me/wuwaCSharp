using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPermanentRogueRandomEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemOptionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemOptionType.RogueRandomEvent;
			}
			return (ESystemOptionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SystemOptionsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool KeepPreTalkItem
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

	public int EventId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IPermanentRogueRandomEvent GetRootAsIPermanentRogueRandomEvent(ByteBuffer _bb)
	{
		return GetRootAsIPermanentRogueRandomEvent(_bb, default);
	}

	public static IPermanentRogueRandomEvent GetRootAsIPermanentRogueRandomEvent(ByteBuffer _bb, IPermanentRogueRandomEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPermanentRogueRandomEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISystemOption? SystemOptions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISystemOption).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPermanentRogueRandomEvent> CreateIPermanentRogueRandomEvent(FlatBufferBuilder builder, ESystemOptionType Type = ESystemOptionType.RogueRandomEvent, VectorOffset SystemOptionsOffset = default(VectorOffset), bool KeepPreTalkItem = false, int EventId = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddEventId(builder, EventId);
		AddSystemOptions(builder, SystemOptionsOffset);
		AddNullMask(builder, NullMask);
		AddKeepPreTalkItem(builder, KeepPreTalkItem);
		AddType(builder, Type);
		return EndIPermanentRogueRandomEvent(builder);
	}

	public static void StartIPermanentRogueRandomEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemOptionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSystemOptions(FlatBufferBuilder builder, VectorOffset systemOptionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, systemOptionsOffset.Value, 0);
	}

	public static VectorOffset CreateSystemOptionsVector(FlatBufferBuilder builder, Offset<ISystemOption>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemOptionsVectorBlock(FlatBufferBuilder builder, Offset<ISystemOption>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISystemOption>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemOptionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISystemOption>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISystemOption>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSystemOptionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISystemOption>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSystemOptionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddKeepPreTalkItem(FlatBufferBuilder builder, bool keepPreTalkItem)
	{
		builder.AddBool(2, keepPreTalkItem, false);
	}

	public static void AddEventId(FlatBufferBuilder builder, int eventId)
	{
		builder.AddInt(3, eventId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPermanentRogueRandomEvent> EndIPermanentRogueRandomEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPermanentRogueRandomEvent>(builder.EndTable());
	}

	public IPermanentRogueRandomEventT UnPack()
	{
		IPermanentRogueRandomEventT permanentRogueRandomEventT = new IPermanentRogueRandomEventT();
		UnPackTo(permanentRogueRandomEventT);
		return permanentRogueRandomEventT;
	}

	public void UnPackTo(IPermanentRogueRandomEventT _o)
	{
		_o.Type = Type;
		_o.SystemOptions = new List<ISystemOptionT>();
		for (int i = 0; i < SystemOptionsLength; i++)
		{
			_o.SystemOptions.Add(SystemOptions(i).HasValue ? SystemOptions(i).Value.UnPack() : null);
		}
		_o.KeepPreTalkItem = KeepPreTalkItem;
		_o.EventId = EventId;
		_o.NullMask = NullMask;
	}

	public static Offset<IPermanentRogueRandomEvent> Pack(FlatBufferBuilder builder, IPermanentRogueRandomEventT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset systemOptionsOffset = default;
		if (_o.SystemOptions != null)
		{
			Offset<ISystemOption>[] array = new Offset<ISystemOption>[_o.SystemOptions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISystemOption.Pack(builder, _o.SystemOptions[i]);
			}
			systemOptionsOffset = CreateSystemOptionsVector(builder, array);
		}
		return CreateIPermanentRogueRandomEvent(builder, _o.Type, systemOptionsOffset, _o.KeepPreTalkItem, _o.EventId, _o.NullMask);
	}
}
