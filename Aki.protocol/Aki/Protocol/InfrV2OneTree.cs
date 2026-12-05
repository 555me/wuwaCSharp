using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InfrV2OneTree : IMessage<InfrV2OneTree>, IMessage, IEquatable<InfrV2OneTree>, IDeepCloneable<InfrV2OneTree>, IBufferMessage
{
	private static readonly MessageParser<InfrV2OneTree> _parser = new MessageParser<InfrV2OneTree>((Func<InfrV2OneTree>)(() => new InfrV2OneTree()));

	private UnknownFieldSet _unknownFields;

	public const int TreeIdFieldNumber = 1;

	private int treeId_;

	public const int StatusFieldNumber = 2;

	private InfrV2StatusPb status_;

	public const int CompleteTimeFieldNumber = 3;

	private long completeTime_;

	public const int TotalGiftCountFieldNumber = 4;

	private long totalGiftCount_;

	public const int LastGiftTimeFieldNumber = 5;

	private long lastGiftTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<InfrV2OneTree> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TreeId
	{
		get
		{
			return treeId_;
		}
		set
		{
			treeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2StatusPb Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CompleteTime
	{
		get
		{
			return completeTime_;
		}
		set
		{
			completeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TotalGiftCount
	{
		get
		{
			return totalGiftCount_;
		}
		set
		{
			totalGiftCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LastGiftTime
	{
		get
		{
			return lastGiftTime_;
		}
		set
		{
			lastGiftTime_ = value;
		}
	}

	public static InfrV2OneTree Create()
	{
		return new InfrV2OneTree();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2OneTree()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2OneTree(InfrV2OneTree other)
		: this()
	{
		treeId_ = other.treeId_;
		status_ = other.status_;
		completeTime_ = other.completeTime_;
		totalGiftCount_ = other.totalGiftCount_;
		lastGiftTime_ = other.lastGiftTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2OneTree Clone()
	{
		return new InfrV2OneTree(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfrV2OneTree);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfrV2OneTree other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TreeId != other.TreeId)
		{
			return false;
		}
		if (Status != other.Status)
		{
			return false;
		}
		if (CompleteTime != other.CompleteTime)
		{
			return false;
		}
		if (TotalGiftCount != other.TotalGiftCount)
		{
			return false;
		}
		if (LastGiftTime != other.LastGiftTime)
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
		if (TreeId != 0)
		{
			num ^= TreeId.GetHashCode();
		}
		if (Status != InfrV2StatusPb.InfrV2StatusLock)
		{
			num ^= Status.GetHashCode();
		}
		if (CompleteTime != 0L)
		{
			num ^= CompleteTime.GetHashCode();
		}
		if (TotalGiftCount != 0L)
		{
			num ^= TotalGiftCount.GetHashCode();
		}
		if (LastGiftTime != 0L)
		{
			num ^= LastGiftTime.GetHashCode();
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
		if (TreeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TreeId);
		}
		if (Status != InfrV2StatusPb.InfrV2StatusLock)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Status);
		}
		if (CompleteTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(CompleteTime);
		}
		if (TotalGiftCount != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(TotalGiftCount);
		}
		if (LastGiftTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(LastGiftTime);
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
		if (TreeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreeId);
		}
		if (Status != InfrV2StatusPb.InfrV2StatusLock)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Status);
		}
		if (CompleteTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CompleteTime);
		}
		if (TotalGiftCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotalGiftCount);
		}
		if (LastGiftTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastGiftTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfrV2OneTree other)
	{
		if (other != null)
		{
			if (other.TreeId != 0)
			{
				TreeId = other.TreeId;
			}
			if (other.Status != InfrV2StatusPb.InfrV2StatusLock)
			{
				Status = other.Status;
			}
			if (other.CompleteTime != 0L)
			{
				CompleteTime = other.CompleteTime;
			}
			if (other.TotalGiftCount != 0L)
			{
				TotalGiftCount = other.TotalGiftCount;
			}
			if (other.LastGiftTime != 0L)
			{
				LastGiftTime = other.LastGiftTime;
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
				TreeId = input.ReadInt32();
				break;
			case 16u:
				Status = (InfrV2StatusPb)input.ReadEnum();
				break;
			case 24u:
				CompleteTime = input.ReadInt64();
				break;
			case 32u:
				TotalGiftCount = input.ReadInt64();
				break;
			case 40u:
				LastGiftTime = input.ReadInt64();
				break;
			}
		}
	}
}
