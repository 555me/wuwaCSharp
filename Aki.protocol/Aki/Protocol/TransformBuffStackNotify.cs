using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TransformBuffStackNotify)]
public sealed class TransformBuffStackNotify : IMessage<TransformBuffStackNotify>, IMessage, IEquatable<TransformBuffStackNotify>, IDeepCloneable<TransformBuffStackNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BuffHandleFieldNumber = 14;

	private long buffHandle_;

	public const int BuffIdFieldNumber = 5;

	private long buffId_;

	public const int StackLimitFieldNumber = 6;

	private int stackLimit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BuffHandle
	{
		get
		{
			return buffHandle_;
		}
		set
		{
			buffHandle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BuffId
	{
		get
		{
			return buffId_;
		}
		set
		{
			buffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StackLimit
	{
		get
		{
			return stackLimit_;
		}
		set
		{
			stackLimit_ = value;
		}
	}

	public static TransformBuffStackNotify Create()
	{
		return new TransformBuffStackNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransformBuffStackNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransformBuffStackNotify(TransformBuffStackNotify other)
		: this()
	{
		buffHandle_ = other.buffHandle_;
		buffId_ = other.buffId_;
		stackLimit_ = other.stackLimit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransformBuffStackNotify Clone()
	{
		return new TransformBuffStackNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TransformBuffStackNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TransformBuffStackNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuffHandle != other.BuffHandle)
		{
			return false;
		}
		if (BuffId != other.BuffId)
		{
			return false;
		}
		if (StackLimit != other.StackLimit)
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
		if (BuffHandle != 0L)
		{
			num ^= BuffHandle.GetHashCode();
		}
		if (BuffId != 0L)
		{
			num ^= BuffId.GetHashCode();
		}
		if (StackLimit != 0)
		{
			num ^= StackLimit.GetHashCode();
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
		if (BuffId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(BuffId);
		}
		if (StackLimit != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(StackLimit);
		}
		if (BuffHandle != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(BuffHandle);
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
		if (BuffHandle != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BuffHandle);
		}
		if (BuffId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BuffId);
		}
		if (StackLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StackLimit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TransformBuffStackNotify other)
	{
		if (other != null)
		{
			if (other.BuffHandle != 0L)
			{
				BuffHandle = other.BuffHandle;
			}
			if (other.BuffId != 0L)
			{
				BuffId = other.BuffId;
			}
			if (other.StackLimit != 0)
			{
				StackLimit = other.StackLimit;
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
			case 40u:
				BuffId = input.ReadInt64();
				break;
			case 48u:
				StackLimit = input.ReadInt32();
				break;
			case 112u:
				BuffHandle = input.ReadInt64();
				break;
			}
		}
	}
}
