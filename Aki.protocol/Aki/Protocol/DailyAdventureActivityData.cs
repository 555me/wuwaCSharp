using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DailyAdventureActivityData : IMessage<DailyAdventureActivityData>, IMessage, IEquatable<DailyAdventureActivityData>, IDeepCloneable<DailyAdventureActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DailyAdventureActivityTasksFieldNumber = 1;

	private static readonly FieldCodec<DailyAdventureActivityTask> _repeated_dailyAdventureActivityTasks_codec = FieldCodec.ForMessage<DailyAdventureActivityTask>(10u, DailyAdventureActivityTask.Parser);

	private readonly RepeatedField<DailyAdventureActivityTask> dailyAdventureActivityTasks_ = new RepeatedField<DailyAdventureActivityTask>();

	public const int PtRewardTakenFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_ptRewardTaken_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> ptRewardTaken_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DailyAdventureActivityTask> DailyAdventureActivityTasks => dailyAdventureActivityTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PtRewardTaken => ptRewardTaken_;

	public static DailyAdventureActivityData Create()
	{
		return new DailyAdventureActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyAdventureActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyAdventureActivityData(DailyAdventureActivityData other)
		: this()
	{
		dailyAdventureActivityTasks_ = other.dailyAdventureActivityTasks_.Clone();
		ptRewardTaken_ = other.ptRewardTaken_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyAdventureActivityData Clone()
	{
		return new DailyAdventureActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DailyAdventureActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DailyAdventureActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!dailyAdventureActivityTasks_.Equals(other.dailyAdventureActivityTasks_))
		{
			return false;
		}
		if (!ptRewardTaken_.Equals(other.ptRewardTaken_))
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
		num ^= ((object)dailyAdventureActivityTasks_).GetHashCode();
		num ^= ((object)ptRewardTaken_).GetHashCode();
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
		dailyAdventureActivityTasks_.WriteTo(ref output, _repeated_dailyAdventureActivityTasks_codec);
		ptRewardTaken_.WriteTo(ref output, _repeated_ptRewardTaken_codec);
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
		num += dailyAdventureActivityTasks_.CalculateSize(_repeated_dailyAdventureActivityTasks_codec);
		num += ptRewardTaken_.CalculateSize(_repeated_ptRewardTaken_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DailyAdventureActivityData other)
	{
		if (other != null)
		{
			dailyAdventureActivityTasks_.Add((IEnumerable<DailyAdventureActivityTask>)other.dailyAdventureActivityTasks_);
			ptRewardTaken_.Add((IEnumerable<int>)other.ptRewardTaken_);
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
				dailyAdventureActivityTasks_.AddEntriesFrom(ref input, _repeated_dailyAdventureActivityTasks_codec);
				break;
			case 16u:
			case 18u:
				ptRewardTaken_.AddEntriesFrom(ref input, _repeated_ptRewardTaken_codec);
				break;
			}
		}
	}
}
