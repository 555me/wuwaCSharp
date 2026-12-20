using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MechaSyncActivityInfo : IMessage<MechaSyncActivityInfo>, IMessage, IEquatable<MechaSyncActivityInfo>, IDeepCloneable<MechaSyncActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConditionTasksFieldNumber = 1;

	private static readonly FieldCodec<ConditionTask> _repeated_conditionTasks_codec = FieldCodec.ForMessage<ConditionTask>(10u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> conditionTasks_ = new RepeatedField<ConditionTask>();

	public const int LevelInfosFieldNumber = 2;

	private static readonly FieldCodec<MechaSyncLevelInfo> _repeated_levelInfos_codec = FieldCodec.ForMessage<MechaSyncLevelInfo>(18u, MechaSyncLevelInfo.Parser);

	private readonly RepeatedField<MechaSyncLevelInfo> levelInfos_ = new RepeatedField<MechaSyncLevelInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> ConditionTasks => conditionTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MechaSyncLevelInfo> LevelInfos => levelInfos_;

	public static MechaSyncActivityInfo Create()
	{
		return new MechaSyncActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSyncActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSyncActivityInfo(MechaSyncActivityInfo other)
		: this()
	{
		conditionTasks_ = other.conditionTasks_.Clone();
		levelInfos_ = other.levelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSyncActivityInfo Clone()
	{
		return new MechaSyncActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaSyncActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaSyncActivityInfo other)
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
		if (!levelInfos_.Equals(other.levelInfos_))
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
		num ^= ((object)levelInfos_).GetHashCode();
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
		levelInfos_.WriteTo(ref output, _repeated_levelInfos_codec);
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
		num += levelInfos_.CalculateSize(_repeated_levelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaSyncActivityInfo other)
	{
		if (other != null)
		{
			conditionTasks_.Add((IEnumerable<ConditionTask>)other.conditionTasks_);
			levelInfos_.Add((IEnumerable<MechaSyncLevelInfo>)other.levelInfos_);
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
				conditionTasks_.AddEntriesFrom(ref input, _repeated_conditionTasks_codec);
				break;
			case 18u:
				levelInfos_.AddEntriesFrom(ref input, _repeated_levelInfos_codec);
				break;
			}
		}
	}
}
