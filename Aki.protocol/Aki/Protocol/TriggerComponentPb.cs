using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TriggerComponentPb : IMessage<TriggerComponentPb>, IMessage, IEquatable<TriggerComponentPb>, IDeepCloneable<TriggerComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TriggerCountFieldNumber = 1;

	private int triggerCount_;

	public const int ExitTriggerCountFieldNumber = 2;

	private int exitTriggerCount_;

	public const int ContextIdFieldNumber = 3;

	private long contextId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TriggerCount
	{
		get
		{
			return triggerCount_;
		}
		set
		{
			triggerCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExitTriggerCount
	{
		get
		{
			return exitTriggerCount_;
		}
		set
		{
			exitTriggerCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ContextId
	{
		get
		{
			return contextId_;
		}
		set
		{
			contextId_ = value;
		}
	}

	public static TriggerComponentPb Create()
	{
		return new TriggerComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TriggerComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TriggerComponentPb(TriggerComponentPb other)
		: this()
	{
		triggerCount_ = other.triggerCount_;
		exitTriggerCount_ = other.exitTriggerCount_;
		contextId_ = other.contextId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TriggerComponentPb Clone()
	{
		return new TriggerComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TriggerComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TriggerComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TriggerCount != other.TriggerCount)
		{
			return false;
		}
		if (ExitTriggerCount != other.ExitTriggerCount)
		{
			return false;
		}
		if (ContextId != other.ContextId)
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
		if (TriggerCount != 0)
		{
			num ^= TriggerCount.GetHashCode();
		}
		if (ExitTriggerCount != 0)
		{
			num ^= ExitTriggerCount.GetHashCode();
		}
		if (ContextId != 0L)
		{
			num ^= ContextId.GetHashCode();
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
		if (TriggerCount != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TriggerCount);
		}
		if (ExitTriggerCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ExitTriggerCount);
		}
		if (ContextId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(ContextId);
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
		if (TriggerCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerCount);
		}
		if (ExitTriggerCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExitTriggerCount);
		}
		if (ContextId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ContextId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TriggerComponentPb other)
	{
		if (other != null)
		{
			if (other.TriggerCount != 0)
			{
				TriggerCount = other.TriggerCount;
			}
			if (other.ExitTriggerCount != 0)
			{
				ExitTriggerCount = other.ExitTriggerCount;
			}
			if (other.ContextId != 0L)
			{
				ContextId = other.ContextId;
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
				TriggerCount = input.ReadInt32();
				break;
			case 16u:
				ExitTriggerCount = input.ReadInt32();
				break;
			case 24u:
				ContextId = input.ReadInt64();
				break;
			}
		}
	}
}
