using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GatherTaskRecordNotify)]
public sealed class GatherTaskRecordNotify : IMessage<GatherTaskRecordNotify>, IMessage, IEquatable<GatherTaskRecordNotify>, IDeepCloneable<GatherTaskRecordNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TaskDoneInfoFieldNumber = 9;

	private static readonly FieldCodec<TaskDoneInfo> _repeated_taskDoneInfo_codec = FieldCodec.ForMessage<TaskDoneInfo>(74u, Aki.Protocol.TaskDoneInfo.Parser);

	private readonly RepeatedField<TaskDoneInfo> taskDoneInfo_ = new RepeatedField<TaskDoneInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TaskDoneInfo> TaskDoneInfo => taskDoneInfo_;

	public static GatherTaskRecordNotify Create()
	{
		return new GatherTaskRecordNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GatherTaskRecordNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GatherTaskRecordNotify(GatherTaskRecordNotify other)
		: this()
	{
		taskDoneInfo_ = other.taskDoneInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GatherTaskRecordNotify Clone()
	{
		return new GatherTaskRecordNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GatherTaskRecordNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GatherTaskRecordNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!taskDoneInfo_.Equals(other.taskDoneInfo_))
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
		num ^= ((object)taskDoneInfo_).GetHashCode();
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
		taskDoneInfo_.WriteTo(ref output, _repeated_taskDoneInfo_codec);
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
		num += taskDoneInfo_.CalculateSize(_repeated_taskDoneInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GatherTaskRecordNotify other)
	{
		if (other != null)
		{
			taskDoneInfo_.Add((IEnumerable<TaskDoneInfo>)other.taskDoneInfo_);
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
			if (num != 74)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				taskDoneInfo_.AddEntriesFrom(ref input, _repeated_taskDoneInfo_codec);
			}
		}
	}
}
