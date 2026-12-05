using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolSlotCellPb : IMessage<SolarSchoolSlotCellPb>, IMessage, IEquatable<SolarSchoolSlotCellPb>, IDeepCloneable<SolarSchoolSlotCellPb>, IBufferMessage
{
	private static readonly MessageParser<SolarSchoolSlotCellPb> _parser = new MessageParser<SolarSchoolSlotCellPb>((Func<SolarSchoolSlotCellPb>)(() => new SolarSchoolSlotCellPb()));

	private UnknownFieldSet _unknownFields;

	public const int WeekdayFieldNumber = 1;

	private int weekday_;

	public const int SlotFieldNumber = 2;

	private int slot_;

	public const int BehaviorIdFieldNumber = 3;

	private int behaviorId_;

	public const int ReplacedLowBehaviorIdFieldNumber = 4;

	private int replacedLowBehaviorId_;

	public const int FirstWeekdayFieldNumber = 5;

	private int firstWeekday_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SolarSchoolSlotCellPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Weekday
	{
		get
		{
			return weekday_;
		}
		set
		{
			weekday_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Slot
	{
		get
		{
			return slot_;
		}
		set
		{
			slot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BehaviorId
	{
		get
		{
			return behaviorId_;
		}
		set
		{
			behaviorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReplacedLowBehaviorId
	{
		get
		{
			return replacedLowBehaviorId_;
		}
		set
		{
			replacedLowBehaviorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FirstWeekday
	{
		get
		{
			return firstWeekday_;
		}
		set
		{
			firstWeekday_ = value;
		}
	}

	public static SolarSchoolSlotCellPb Create()
	{
		return new SolarSchoolSlotCellPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSlotCellPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSlotCellPb(SolarSchoolSlotCellPb other)
		: this()
	{
		weekday_ = other.weekday_;
		slot_ = other.slot_;
		behaviorId_ = other.behaviorId_;
		replacedLowBehaviorId_ = other.replacedLowBehaviorId_;
		firstWeekday_ = other.firstWeekday_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSlotCellPb Clone()
	{
		return new SolarSchoolSlotCellPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolSlotCellPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolSlotCellPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Weekday != other.Weekday)
		{
			return false;
		}
		if (Slot != other.Slot)
		{
			return false;
		}
		if (BehaviorId != other.BehaviorId)
		{
			return false;
		}
		if (ReplacedLowBehaviorId != other.ReplacedLowBehaviorId)
		{
			return false;
		}
		if (FirstWeekday != other.FirstWeekday)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (Weekday != 0)
		{
			num ^= Weekday.GetHashCode();
		}
		if (Slot != 0)
		{
			num ^= Slot.GetHashCode();
		}
		if (BehaviorId != 0)
		{
			num ^= BehaviorId.GetHashCode();
		}
		if (ReplacedLowBehaviorId != 0)
		{
			num ^= ReplacedLowBehaviorId.GetHashCode();
		}
		if (FirstWeekday != 0)
		{
			num ^= FirstWeekday.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (Weekday != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Weekday);
		}
		if (Slot != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Slot);
		}
		if (BehaviorId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(BehaviorId);
		}
		if (ReplacedLowBehaviorId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ReplacedLowBehaviorId);
		}
		if (FirstWeekday != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(FirstWeekday);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (Weekday != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weekday);
		}
		if (Slot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Slot);
		}
		if (BehaviorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BehaviorId);
		}
		if (ReplacedLowBehaviorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplacedLowBehaviorId);
		}
		if (FirstWeekday != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstWeekday);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolSlotCellPb other)
	{
		if (other != null)
		{
			if (other.Weekday != 0)
			{
				Weekday = other.Weekday;
			}
			if (other.Slot != 0)
			{
				Slot = other.Slot;
			}
			if (other.BehaviorId != 0)
			{
				BehaviorId = other.BehaviorId;
			}
			if (other.ReplacedLowBehaviorId != 0)
			{
				ReplacedLowBehaviorId = other.ReplacedLowBehaviorId;
			}
			if (other.FirstWeekday != 0)
			{
				FirstWeekday = other.FirstWeekday;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				Weekday = input.ReadInt32();
				break;
			case 16u:
				Slot = input.ReadInt32();
				break;
			case 24u:
				BehaviorId = input.ReadInt32();
				break;
			case 32u:
				ReplacedLowBehaviorId = input.ReadInt32();
				break;
			case 40u:
				FirstWeekday = input.ReadInt32();
				break;
			}
		}
	}
}
