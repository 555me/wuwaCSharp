using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlowEndNotify)]
public sealed class FlowEndNotify : IMessage<FlowEndNotify>, IMessage, IEquatable<FlowEndNotify>, IDeepCloneable<FlowEndNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FlowIncIdFieldNumber = 7;

	private long flowIncId_;

	public const int AsyncFieldNumber = 8;

	private bool async_;

	public const int IsFinishedFieldNumber = 14;

	private bool isFinished_;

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
	public bool Async
	{
		get
		{
			return async_;
		}
		set
		{
			async_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFinished
	{
		get
		{
			return isFinished_;
		}
		set
		{
			isFinished_ = value;
		}
	}

	public static FlowEndNotify Create()
	{
		return new FlowEndNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowEndNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowEndNotify(FlowEndNotify other)
		: this()
	{
		flowIncId_ = other.flowIncId_;
		async_ = other.async_;
		isFinished_ = other.isFinished_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowEndNotify Clone()
	{
		return new FlowEndNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowEndNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowEndNotify other)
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
		if (Async != other.Async)
		{
			return false;
		}
		if (IsFinished != other.IsFinished)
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
		if (Async)
		{
			num ^= Async.GetHashCode();
		}
		if (IsFinished)
		{
			num ^= IsFinished.GetHashCode();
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
		if (FlowIncId != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(FlowIncId);
		}
		if (Async)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(Async);
		}
		if (IsFinished)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(IsFinished);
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
		if (Async)
		{
			num += 2;
		}
		if (IsFinished)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlowEndNotify other)
	{
		if (other != null)
		{
			if (other.FlowIncId != 0L)
			{
				FlowIncId = other.FlowIncId;
			}
			if (other.Async)
			{
				Async = other.Async;
			}
			if (other.IsFinished)
			{
				IsFinished = other.IsFinished;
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
			case 56u:
				FlowIncId = input.ReadInt64();
				break;
			case 64u:
				Async = input.ReadBool();
				break;
			case 112u:
				IsFinished = input.ReadBool();
				break;
			}
		}
	}
}
