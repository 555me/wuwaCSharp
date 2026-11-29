using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryAreaTaskInfoUpdateNotify)]
public sealed class HonamiStoryAreaTaskInfoUpdateNotify : IMessage<HonamiStoryAreaTaskInfoUpdateNotify>, IMessage, IEquatable<HonamiStoryAreaTaskInfoUpdateNotify>, IDeepCloneable<HonamiStoryAreaTaskInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConditionTasksFieldNumber = 13;

	private static readonly FieldCodec<ConditionTask> _repeated_conditionTasks_codec = FieldCodec.ForMessage<ConditionTask>(106u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> conditionTasks_ = new RepeatedField<ConditionTask>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> ConditionTasks => conditionTasks_;

	public static HonamiStoryAreaTaskInfoUpdateNotify Create()
	{
		return new HonamiStoryAreaTaskInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryAreaTaskInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryAreaTaskInfoUpdateNotify(HonamiStoryAreaTaskInfoUpdateNotify other)
		: this()
	{
		conditionTasks_ = other.conditionTasks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryAreaTaskInfoUpdateNotify Clone()
	{
		return new HonamiStoryAreaTaskInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryAreaTaskInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryAreaTaskInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!conditionTasks_.Equals(other.conditionTasks_))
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
		num ^= ((object)conditionTasks_).GetHashCode();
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
		conditionTasks_.WriteTo(ref output, _repeated_conditionTasks_codec);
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
		num += conditionTasks_.CalculateSize(_repeated_conditionTasks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryAreaTaskInfoUpdateNotify other)
	{
		if (other != null)
		{
			conditionTasks_.Add((IEnumerable<ConditionTask>)other.conditionTasks_);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				conditionTasks_.AddEntriesFrom(ref input, _repeated_conditionTasks_codec);
			}
		}
	}
}
