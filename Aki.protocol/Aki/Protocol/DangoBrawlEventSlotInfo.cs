using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlEventSlotInfo : IMessage<DangoBrawlEventSlotInfo>, IMessage, IEquatable<DangoBrawlEventSlotInfo>, IDeepCloneable<DangoBrawlEventSlotInfo>, IBufferMessage
{
	private static readonly MessageParser<DangoBrawlEventSlotInfo> _parser = new MessageParser<DangoBrawlEventSlotInfo>((Func<DangoBrawlEventSlotInfo>)(() => new DangoBrawlEventSlotInfo()));

	private UnknownFieldSet _unknownFields;

	public const int EventConfigIdFieldNumber = 1;

	private int eventConfigId_;

	public const int RefreshedCountFieldNumber = 2;

	private int refreshedCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DangoBrawlEventSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EventConfigId
	{
		get
		{
			return eventConfigId_;
		}
		set
		{
			eventConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshedCount
	{
		get
		{
			return refreshedCount_;
		}
		set
		{
			refreshedCount_ = value;
		}
	}

	public static DangoBrawlEventSlotInfo Create()
	{
		return new DangoBrawlEventSlotInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlEventSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlEventSlotInfo(DangoBrawlEventSlotInfo other)
		: this()
	{
		eventConfigId_ = other.eventConfigId_;
		refreshedCount_ = other.refreshedCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlEventSlotInfo Clone()
	{
		return new DangoBrawlEventSlotInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlEventSlotInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlEventSlotInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EventConfigId != other.EventConfigId)
		{
			return false;
		}
		if (RefreshedCount != other.RefreshedCount)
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
		if (EventConfigId != 0)
		{
			num ^= EventConfigId.GetHashCode();
		}
		if (RefreshedCount != 0)
		{
			num ^= RefreshedCount.GetHashCode();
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
		if (EventConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(EventConfigId);
		}
		if (RefreshedCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RefreshedCount);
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
		if (EventConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventConfigId);
		}
		if (RefreshedCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshedCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlEventSlotInfo other)
	{
		if (other != null)
		{
			if (other.EventConfigId != 0)
			{
				EventConfigId = other.EventConfigId;
			}
			if (other.RefreshedCount != 0)
			{
				RefreshedCount = other.RefreshedCount;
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
				EventConfigId = input.ReadInt32();
				break;
			case 16u:
				RefreshedCount = input.ReadInt32();
				break;
			}
		}
	}
}
