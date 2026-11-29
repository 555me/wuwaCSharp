using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolTaskTypePb : IMessage<SolarSchoolTaskTypePb>, IMessage, IEquatable<SolarSchoolTaskTypePb>, IDeepCloneable<SolarSchoolTaskTypePb>, IBufferMessage
{
	private static readonly MessageParser<SolarSchoolTaskTypePb> _parser = new MessageParser<SolarSchoolTaskTypePb>((Func<SolarSchoolTaskTypePb>)(() => new SolarSchoolTaskTypePb()));

	private UnknownFieldSet _unknownFields;

	public const int TaskTypeFieldNumber = 1;

	private SolarSchoolTaskType taskType_;

	public const int TaskFieldNumber = 2;

	private static readonly FieldCodec<ConditionTask> _repeated_task_codec = FieldCodec.ForMessage<ConditionTask>(18u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> task_ = new RepeatedField<ConditionTask>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SolarSchoolTaskTypePb> Parser => _parser;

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
	public RepeatedField<ConditionTask> Task => task_;

	public static SolarSchoolTaskTypePb Create()
	{
		return new SolarSchoolTaskTypePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolTaskTypePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolTaskTypePb(SolarSchoolTaskTypePb other)
		: this()
	{
		taskType_ = other.taskType_;
		task_ = other.task_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolTaskTypePb Clone()
	{
		return new SolarSchoolTaskTypePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolTaskTypePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolTaskTypePb other)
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
		if (!task_.Equals(other.task_))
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
		num ^= ((object)task_).GetHashCode();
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
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)TaskType);
		}
		task_.WriteTo(ref output, _repeated_task_codec);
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
		num += task_.CalculateSize(_repeated_task_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolTaskTypePb other)
	{
		if (other != null)
		{
			if (other.TaskType != SolarSchoolTaskType.SolarSchoolResident)
			{
				TaskType = other.TaskType;
			}
			task_.Add((IEnumerable<ConditionTask>)other.task_);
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
				TaskType = (SolarSchoolTaskType)input.ReadEnum();
				break;
			case 18u:
				task_.AddEntriesFrom(ref input, _repeated_task_codec);
				break;
			}
		}
	}
}
