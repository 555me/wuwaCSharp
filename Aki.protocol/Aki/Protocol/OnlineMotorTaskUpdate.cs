using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OnlineMotorTaskUpdate : IMessage<OnlineMotorTaskUpdate>, IMessage, IEquatable<OnlineMotorTaskUpdate>, IDeepCloneable<OnlineMotorTaskUpdate>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelTasksFieldNumber = 1;

	private static readonly FieldCodec<OnlineMotorTask> _repeated_levelTasks_codec = FieldCodec.ForMessage<OnlineMotorTask>(10u, OnlineMotorTask.Parser);

	private readonly RepeatedField<OnlineMotorTask> levelTasks_ = new RepeatedField<OnlineMotorTask>();

	public const int GlobalTasksFieldNumber = 2;

	private static readonly FieldCodec<OnlineMotorTask> _repeated_globalTasks_codec = FieldCodec.ForMessage<OnlineMotorTask>(18u, OnlineMotorTask.Parser);

	private readonly RepeatedField<OnlineMotorTask> globalTasks_ = new RepeatedField<OnlineMotorTask>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OnlineMotorTask> LevelTasks => levelTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OnlineMotorTask> GlobalTasks => globalTasks_;

	public static OnlineMotorTaskUpdate Create()
	{
		return new OnlineMotorTaskUpdate();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorTaskUpdate()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorTaskUpdate(OnlineMotorTaskUpdate other)
		: this()
	{
		levelTasks_ = other.levelTasks_.Clone();
		globalTasks_ = other.globalTasks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorTaskUpdate Clone()
	{
		return new OnlineMotorTaskUpdate(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OnlineMotorTaskUpdate);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OnlineMotorTaskUpdate other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!levelTasks_.Equals(other.levelTasks_))
		{
			return false;
		}
		if (!globalTasks_.Equals(other.globalTasks_))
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
		num ^= ((object)levelTasks_).GetHashCode();
		num ^= ((object)globalTasks_).GetHashCode();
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
		levelTasks_.WriteTo(ref output, _repeated_levelTasks_codec);
		globalTasks_.WriteTo(ref output, _repeated_globalTasks_codec);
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
		num += levelTasks_.CalculateSize(_repeated_levelTasks_codec);
		num += globalTasks_.CalculateSize(_repeated_globalTasks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OnlineMotorTaskUpdate other)
	{
		if (other != null)
		{
			levelTasks_.Add((IEnumerable<OnlineMotorTask>)other.levelTasks_);
			globalTasks_.Add((IEnumerable<OnlineMotorTask>)other.globalTasks_);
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
			case 10u:
				levelTasks_.AddEntriesFrom(ref input, _repeated_levelTasks_codec);
				break;
			case 18u:
				globalTasks_.AddEntriesFrom(ref input, _repeated_globalTasks_codec);
				break;
			}
		}
	}
}
