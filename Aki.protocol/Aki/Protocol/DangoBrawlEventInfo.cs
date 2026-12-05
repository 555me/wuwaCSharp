using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlEventInfo : IMessage<DangoBrawlEventInfo>, IMessage, IEquatable<DangoBrawlEventInfo>, IDeepCloneable<DangoBrawlEventInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SlotsFieldNumber = 1;

	private static readonly FieldCodec<DangoBrawlEventSlotInfo> _repeated_slots_codec = FieldCodec.ForMessage<DangoBrawlEventSlotInfo>(10u, DangoBrawlEventSlotInfo.Parser);

	private readonly RepeatedField<DangoBrawlEventSlotInfo> slots_ = new RepeatedField<DangoBrawlEventSlotInfo>();

	public const int PerSlotRefreshLimitFieldNumber = 2;

	private int perSlotRefreshLimit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DangoBrawlEventSlotInfo> Slots => slots_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PerSlotRefreshLimit
	{
		get
		{
			return perSlotRefreshLimit_;
		}
		set
		{
			perSlotRefreshLimit_ = value;
		}
	}

	public static DangoBrawlEventInfo Create()
	{
		return new DangoBrawlEventInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlEventInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlEventInfo(DangoBrawlEventInfo other)
		: this()
	{
		slots_ = other.slots_.Clone();
		perSlotRefreshLimit_ = other.perSlotRefreshLimit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlEventInfo Clone()
	{
		return new DangoBrawlEventInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlEventInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlEventInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!slots_.Equals(other.slots_))
		{
			return false;
		}
		if (PerSlotRefreshLimit != other.PerSlotRefreshLimit)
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
		num ^= ((object)slots_).GetHashCode();
		if (PerSlotRefreshLimit != 0)
		{
			num ^= PerSlotRefreshLimit.GetHashCode();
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
		slots_.WriteTo(ref output, _repeated_slots_codec);
		if (PerSlotRefreshLimit != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PerSlotRefreshLimit);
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
		num += slots_.CalculateSize(_repeated_slots_codec);
		if (PerSlotRefreshLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PerSlotRefreshLimit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlEventInfo other)
	{
		if (other != null)
		{
			slots_.Add((IEnumerable<DangoBrawlEventSlotInfo>)other.slots_);
			if (other.PerSlotRefreshLimit != 0)
			{
				PerSlotRefreshLimit = other.PerSlotRefreshLimit;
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
			case 10u:
				slots_.AddEntriesFrom(ref input, _repeated_slots_codec);
				break;
			case 16u:
				PerSlotRefreshLimit = input.ReadInt32();
				break;
			}
		}
	}
}
