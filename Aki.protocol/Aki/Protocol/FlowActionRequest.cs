using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlowActionRequest)]
public sealed class FlowActionRequest : IMessage<FlowActionRequest>, IMessage, IEquatable<FlowActionRequest>, IDeepCloneable<FlowActionRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FlowIncIdFieldNumber = 14;

	private long flowIncId_;

	public const int ActionIdFieldNumber = 11;

	private int actionId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FlowIncId
	{
		get
		{
			return flowIncId_;
		}
		set
		{
			flowIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActionId
	{
		get
		{
			return actionId_;
		}
		set
		{
			actionId_ = value;
		}
	}

	public static FlowActionRequest Create()
	{
		return new FlowActionRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowActionRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowActionRequest(FlowActionRequest other)
		: this()
	{
		flowIncId_ = other.flowIncId_;
		actionId_ = other.actionId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowActionRequest Clone()
	{
		return new FlowActionRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowActionRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowActionRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FlowIncId != other.FlowIncId)
		{
			return false;
		}
		if (ActionId != other.ActionId)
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
		if (FlowIncId != 0L)
		{
			num ^= FlowIncId.GetHashCode();
		}
		if (ActionId != 0)
		{
			num ^= ActionId.GetHashCode();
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
		if (ActionId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(ActionId);
		}
		if (FlowIncId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(FlowIncId);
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
		if (FlowIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FlowIncId);
		}
		if (ActionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlowActionRequest other)
	{
		if (other != null)
		{
			if (other.FlowIncId != 0L)
			{
				FlowIncId = other.FlowIncId;
			}
			if (other.ActionId != 0)
			{
				ActionId = other.ActionId;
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
			case 88u:
				ActionId = input.ReadInt32();
				break;
			case 112u:
				FlowIncId = input.ReadInt64();
				break;
			}
		}
	}
}
