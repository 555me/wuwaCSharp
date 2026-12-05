using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RemoveBuffByIdS2cRequestNotify)]
public sealed class RemoveBuffByIdS2cRequestNotify : IMessage<RemoveBuffByIdS2cRequestNotify>, IMessage, IEquatable<RemoveBuffByIdS2cRequestNotify>, IDeepCloneable<RemoveBuffByIdS2cRequestNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BuffIdFieldNumber = 8;

	private long buffId_;

	public const int StackCountFieldNumber = 14;

	private int stackCount_;

	public const int ReasonFieldNumber = 13;

	private int reason_;

	public const int InstigatorIdFieldNumber = 4;

	private long instigatorId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int StackCount
	{
		get
		{
			return stackCount_;
		}
		set
		{
			stackCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long InstigatorId
	{
		get
		{
			return instigatorId_;
		}
		set
		{
			instigatorId_ = value;
		}
	}

	public static RemoveBuffByIdS2cRequestNotify Create()
	{
		return new RemoveBuffByIdS2cRequestNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveBuffByIdS2cRequestNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveBuffByIdS2cRequestNotify(RemoveBuffByIdS2cRequestNotify other)
		: this()
	{
		buffId_ = other.buffId_;
		stackCount_ = other.stackCount_;
		reason_ = other.reason_;
		instigatorId_ = other.instigatorId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveBuffByIdS2cRequestNotify Clone()
	{
		return new RemoveBuffByIdS2cRequestNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RemoveBuffByIdS2cRequestNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RemoveBuffByIdS2cRequestNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuffId != other.BuffId)
		{
			return false;
		}
		if (StackCount != other.StackCount)
		{
			return false;
		}
		if (Reason != other.Reason)
		{
			return false;
		}
		if (InstigatorId != other.InstigatorId)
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
		if (BuffId != 0L)
		{
			num ^= BuffId.GetHashCode();
		}
		if (StackCount != 0)
		{
			num ^= StackCount.GetHashCode();
		}
		if (Reason != 0)
		{
			num ^= Reason.GetHashCode();
		}
		if (InstigatorId != 0L)
		{
			num ^= InstigatorId.GetHashCode();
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
		if (InstigatorId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(InstigatorId);
		}
		if (BuffId != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(BuffId);
		}
		if (Reason != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(Reason);
		}
		if (StackCount != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(StackCount);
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
		if (BuffId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BuffId);
		}
		if (StackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StackCount);
		}
		if (Reason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reason);
		}
		if (InstigatorId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstigatorId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RemoveBuffByIdS2cRequestNotify other)
	{
		if (other != null)
		{
			if (other.BuffId != 0L)
			{
				BuffId = other.BuffId;
			}
			if (other.StackCount != 0)
			{
				StackCount = other.StackCount;
			}
			if (other.Reason != 0)
			{
				Reason = other.Reason;
			}
			if (other.InstigatorId != 0L)
			{
				InstigatorId = other.InstigatorId;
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
			case 32u:
				InstigatorId = input.ReadInt64();
				break;
			case 64u:
				BuffId = input.ReadInt64();
				break;
			case 104u:
				Reason = input.ReadInt32();
				break;
			case 112u:
				StackCount = input.ReadInt32();
				break;
			}
		}
	}
}
