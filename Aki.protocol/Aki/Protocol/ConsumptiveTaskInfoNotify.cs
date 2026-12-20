using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ConsumptiveTaskInfoNotify)]
public sealed class ConsumptiveTaskInfoNotify : IMessage<ConsumptiveTaskInfoNotify>, IMessage, IEquatable<ConsumptiveTaskInfoNotify>, IDeepCloneable<ConsumptiveTaskInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConsumptiveTaskInfoFieldNumber = 6;

	private ConsumptiveTaskInfo consumptiveTaskInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskInfo ConsumptiveTaskInfo
	{
		get
		{
			return consumptiveTaskInfo_;
		}
		set
		{
			consumptiveTaskInfo_ = value;
		}
	}

	public static ConsumptiveTaskInfoNotify Create()
	{
		return new ConsumptiveTaskInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskInfoNotify(ConsumptiveTaskInfoNotify other)
		: this()
	{
		consumptiveTaskInfo_ = ((other.consumptiveTaskInfo_ != null) ? other.consumptiveTaskInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskInfoNotify Clone()
	{
		return new ConsumptiveTaskInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConsumptiveTaskInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConsumptiveTaskInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ConsumptiveTaskInfo, other.ConsumptiveTaskInfo))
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
		if (consumptiveTaskInfo_ != null)
		{
			num ^= ConsumptiveTaskInfo.GetHashCode();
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
		if (consumptiveTaskInfo_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)ConsumptiveTaskInfo);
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
		if (consumptiveTaskInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ConsumptiveTaskInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConsumptiveTaskInfoNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.consumptiveTaskInfo_ != null)
		{
			if (consumptiveTaskInfo_ == null)
			{
				ConsumptiveTaskInfo = new ConsumptiveTaskInfo();
			}
			ConsumptiveTaskInfo.MergeFrom(other.ConsumptiveTaskInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			if (num != 50)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (consumptiveTaskInfo_ == null)
			{
				ConsumptiveTaskInfo = new ConsumptiveTaskInfo();
			}
			input.ReadMessage((IMessage)(object)ConsumptiveTaskInfo);
		}
	}
}
