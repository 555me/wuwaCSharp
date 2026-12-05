using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BossPilingActivityInfo : IMessage<BossPilingActivityInfo>, IMessage, IEquatable<BossPilingActivityInfo>, IDeepCloneable<BossPilingActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConditionTasksFieldNumber = 1;

	private static readonly FieldCodec<ConditionTask> _repeated_conditionTasks_codec = FieldCodec.ForMessage<ConditionTask>(10u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> conditionTasks_ = new RepeatedField<ConditionTask>();

	public const int BossPilingLevelInfosFieldNumber = 2;

	private static readonly FieldCodec<BossPilingLevelInfo> _repeated_bossPilingLevelInfos_codec = FieldCodec.ForMessage<BossPilingLevelInfo>(18u, BossPilingLevelInfo.Parser);

	private readonly RepeatedField<BossPilingLevelInfo> bossPilingLevelInfos_ = new RepeatedField<BossPilingLevelInfo>();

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
	public RepeatedField<BossPilingLevelInfo> BossPilingLevelInfos => bossPilingLevelInfos_;

	public static BossPilingActivityInfo Create()
	{
		return new BossPilingActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingActivityInfo(BossPilingActivityInfo other)
		: this()
	{
		conditionTasks_ = other.conditionTasks_.Clone();
		bossPilingLevelInfos_ = other.bossPilingLevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingActivityInfo Clone()
	{
		return new BossPilingActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BossPilingActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BossPilingActivityInfo other)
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
		if (!bossPilingLevelInfos_.Equals(other.bossPilingLevelInfos_))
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
		num ^= ((object)bossPilingLevelInfos_).GetHashCode();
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
		bossPilingLevelInfos_.WriteTo(ref output, _repeated_bossPilingLevelInfos_codec);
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
		num += bossPilingLevelInfos_.CalculateSize(_repeated_bossPilingLevelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BossPilingActivityInfo other)
	{
		if (other != null)
		{
			conditionTasks_.Add((IEnumerable<ConditionTask>)other.conditionTasks_);
			bossPilingLevelInfos_.Add((IEnumerable<BossPilingLevelInfo>)other.bossPilingLevelInfos_);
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
				bossPilingLevelInfos_.AddEntriesFrom(ref input, _repeated_bossPilingLevelInfos_codec);
				break;
			}
		}
	}
}
