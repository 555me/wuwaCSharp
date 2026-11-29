using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FailRollbackData : IMessage<FailRollbackData>, IMessage, IEquatable<FailRollbackData>, IDeepCloneable<FailRollbackData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FailNodeIdFieldNumber = 1;

	private int failNodeId_;

	public const int FailReasonFieldNumber = 2;

	private FailReason failReason_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FailNodeId
	{
		get
		{
			return failNodeId_;
		}
		set
		{
			failNodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FailReason FailReason
	{
		get
		{
			return failReason_;
		}
		set
		{
			failReason_ = value;
		}
	}

	public static FailRollbackData Create()
	{
		return new FailRollbackData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FailRollbackData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FailRollbackData(FailRollbackData other)
		: this()
	{
		failNodeId_ = other.failNodeId_;
		failReason_ = other.failReason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FailRollbackData Clone()
	{
		return new FailRollbackData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FailRollbackData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FailRollbackData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FailNodeId != other.FailNodeId)
		{
			return false;
		}
		if (FailReason != other.FailReason)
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
		if (FailNodeId != 0)
		{
			num ^= FailNodeId.GetHashCode();
		}
		if (FailReason != FailReason.DefaultFail)
		{
			num ^= FailReason.GetHashCode();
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
		if (FailNodeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FailNodeId);
		}
		if (FailReason != FailReason.DefaultFail)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)FailReason);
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
		if (FailNodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailNodeId);
		}
		if (FailReason != FailReason.DefaultFail)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FailReason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FailRollbackData other)
	{
		if (other != null)
		{
			if (other.FailNodeId != 0)
			{
				FailNodeId = other.FailNodeId;
			}
			if (other.FailReason != FailReason.DefaultFail)
			{
				FailReason = other.FailReason;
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
				FailNodeId = input.ReadInt32();
				break;
			case 16u:
				FailReason = (FailReason)input.ReadEnum();
				break;
			}
		}
	}
}
