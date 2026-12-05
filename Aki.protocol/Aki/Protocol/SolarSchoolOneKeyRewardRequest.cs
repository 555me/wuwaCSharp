using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SolarSchoolOneKeyRewardRequest)]
public sealed class SolarSchoolOneKeyRewardRequest : IMessage<SolarSchoolOneKeyRewardRequest>, IMessage, IEquatable<SolarSchoolOneKeyRewardRequest>, IDeepCloneable<SolarSchoolOneKeyRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TaskTypeFieldNumber = 5;

	private SolarSchoolTaskType taskType_;

	public const int TaskIdFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_taskId_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> taskId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolTaskType TaskType
	{
		get
		{
			return taskType_;
		}
		set
		{
			taskType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TaskId => taskId_;

	public static SolarSchoolOneKeyRewardRequest Create()
	{
		return new SolarSchoolOneKeyRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolOneKeyRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolOneKeyRewardRequest(SolarSchoolOneKeyRewardRequest other)
		: this()
	{
		taskType_ = other.taskType_;
		taskId_ = other.taskId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolOneKeyRewardRequest Clone()
	{
		return new SolarSchoolOneKeyRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolOneKeyRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolOneKeyRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TaskType != other.TaskType)
		{
			return false;
		}
		if (!taskId_.Equals(other.taskId_))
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
		if (TaskType != SolarSchoolTaskType.SolarSchoolResident)
		{
			num ^= TaskType.GetHashCode();
		}
		num ^= ((object)taskId_).GetHashCode();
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
		if (TaskType != SolarSchoolTaskType.SolarSchoolResident)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)TaskType);
		}
		taskId_.WriteTo(ref output, _repeated_taskId_codec);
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
		if (TaskType != SolarSchoolTaskType.SolarSchoolResident)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TaskType);
		}
		num += taskId_.CalculateSize(_repeated_taskId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolOneKeyRewardRequest other)
	{
		if (other != null)
		{
			if (other.TaskType != SolarSchoolTaskType.SolarSchoolResident)
			{
				TaskType = other.TaskType;
			}
			taskId_.Add((IEnumerable<int>)other.taskId_);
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
				TaskType = (SolarSchoolTaskType)input.ReadEnum();
				break;
			case 120u:
			case 122u:
				taskId_.AddEntriesFrom(ref input, _repeated_taskId_codec);
				break;
			}
		}
	}
}
