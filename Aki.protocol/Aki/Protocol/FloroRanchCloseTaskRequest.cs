using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FloroRanchCloseTaskRequest)]
public sealed class FloroRanchCloseTaskRequest : IMessage<FloroRanchCloseTaskRequest>, IMessage, IEquatable<FloroRanchCloseTaskRequest>, IDeepCloneable<FloroRanchCloseTaskRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 15;

	private int activityId_;

	public const int SubInsIdFieldNumber = 1;

	private int subInsId_;

	public const int TaskIncIdFieldNumber = 10;

	private int taskIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SubInsId
	{
		get
		{
			return subInsId_;
		}
		set
		{
			subInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TaskIncId
	{
		get
		{
			return taskIncId_;
		}
		set
		{
			taskIncId_ = value;
		}
	}

	public static FloroRanchCloseTaskRequest Create()
	{
		return new FloroRanchCloseTaskRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchCloseTaskRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchCloseTaskRequest(FloroRanchCloseTaskRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		subInsId_ = other.subInsId_;
		taskIncId_ = other.taskIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchCloseTaskRequest Clone()
	{
		return new FloroRanchCloseTaskRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchCloseTaskRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchCloseTaskRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (SubInsId != other.SubInsId)
		{
			return false;
		}
		if (TaskIncId != other.TaskIncId)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (SubInsId != 0)
		{
			num ^= SubInsId.GetHashCode();
		}
		if (TaskIncId != 0)
		{
			num ^= TaskIncId.GetHashCode();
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
		if (SubInsId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SubInsId);
		}
		if (TaskIncId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(TaskIncId);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ActivityId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (SubInsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubInsId);
		}
		if (TaskIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TaskIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchCloseTaskRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.SubInsId != 0)
			{
				SubInsId = other.SubInsId;
			}
			if (other.TaskIncId != 0)
			{
				TaskIncId = other.TaskIncId;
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
				SubInsId = input.ReadInt32();
				break;
			case 80u:
				TaskIncId = input.ReadInt32();
				break;
			case 120u:
				ActivityId = input.ReadInt32();
				break;
			}
		}
	}
}
