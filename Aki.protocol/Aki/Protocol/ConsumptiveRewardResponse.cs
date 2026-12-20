using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ConsumptiveRewardResponse)]
public sealed class ConsumptiveRewardResponse : IMessage<ConsumptiveRewardResponse>, IMessage, IEquatable<ConsumptiveRewardResponse>, IDeepCloneable<ConsumptiveRewardResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 8;

	private ErrorCode errorCode_;

	public const int TaskInfoFieldNumber = 12;

	private ConsumptiveTaskInfo taskInfo_;

	public const int TaskInfosFieldNumber = 13;

	private static readonly FieldCodec<ConsumptiveTaskInfo> _repeated_taskInfos_codec = FieldCodec.ForMessage<ConsumptiveTaskInfo>(106u, ConsumptiveTaskInfo.Parser);

	private readonly RepeatedField<ConsumptiveTaskInfo> taskInfos_ = new RepeatedField<ConsumptiveTaskInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskInfo TaskInfo
	{
		get
		{
			return taskInfo_;
		}
		set
		{
			taskInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConsumptiveTaskInfo> TaskInfos => taskInfos_;

	public static ConsumptiveRewardResponse Create()
	{
		return new ConsumptiveRewardResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveRewardResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveRewardResponse(ConsumptiveRewardResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		taskInfo_ = ((other.taskInfo_ != null) ? other.taskInfo_.Clone() : null);
		taskInfos_ = other.taskInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveRewardResponse Clone()
	{
		return new ConsumptiveRewardResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConsumptiveRewardResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConsumptiveRewardResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!object.Equals(TaskInfo, other.TaskInfo))
		{
			return false;
		}
		if (!taskInfos_.Equals(other.taskInfos_))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (taskInfo_ != null)
		{
			num ^= TaskInfo.GetHashCode();
		}
		num ^= ((object)taskInfos_).GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)ErrorCode);
		}
		if (taskInfo_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)TaskInfo);
		}
		taskInfos_.WriteTo(ref output, _repeated_taskInfos_codec);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (taskInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TaskInfo);
		}
		num += taskInfos_.CalculateSize(_repeated_taskInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConsumptiveRewardResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.taskInfo_ != null)
		{
			if (taskInfo_ == null)
			{
				TaskInfo = new ConsumptiveTaskInfo();
			}
			TaskInfo.MergeFrom(other.TaskInfo);
		}
		taskInfos_.Add((IEnumerable<ConsumptiveTaskInfo>)other.taskInfos_);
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 64u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 98u:
				if (taskInfo_ == null)
				{
					TaskInfo = new ConsumptiveTaskInfo();
				}
				input.ReadMessage((IMessage)(object)TaskInfo);
				break;
			case 106u:
				taskInfos_.AddEntriesFrom(ref input, _repeated_taskInfos_codec);
				break;
			}
		}
	}
}
