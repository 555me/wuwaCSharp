using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DailyAdventureTaskUpdateNotify)]
public sealed class DailyAdventureTaskUpdateNotify : IMessage<DailyAdventureTaskUpdateNotify>, IMessage, IEquatable<DailyAdventureTaskUpdateNotify>, IDeepCloneable<DailyAdventureTaskUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DailyAdventureActivityTasksFieldNumber = 5;

	private static readonly FieldCodec<DailyAdventureActivityTask> _repeated_dailyAdventureActivityTasks_codec = FieldCodec.ForMessage<DailyAdventureActivityTask>(42u, DailyAdventureActivityTask.Parser);

	private readonly RepeatedField<DailyAdventureActivityTask> dailyAdventureActivityTasks_ = new RepeatedField<DailyAdventureActivityTask>();

	public const int ResetDailyFieldNumber = 7;

	private bool resetDaily_;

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
	public bool ResetDaily
	{
		get
		{
			return resetDaily_;
		}
		set
		{
			resetDaily_ = value;
		}
	}

	public static DailyAdventureTaskUpdateNotify Create()
	{
		return new DailyAdventureTaskUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyAdventureTaskUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyAdventureTaskUpdateNotify(DailyAdventureTaskUpdateNotify other)
		: this()
	{
		dailyAdventureActivityTasks_ = other.dailyAdventureActivityTasks_.Clone();
		resetDaily_ = other.resetDaily_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyAdventureTaskUpdateNotify Clone()
	{
		return new DailyAdventureTaskUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DailyAdventureTaskUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DailyAdventureTaskUpdateNotify other)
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
		if (ResetDaily != other.ResetDaily)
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
		if (ResetDaily)
		{
			num ^= ResetDaily.GetHashCode();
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
		dailyAdventureActivityTasks_.WriteTo(ref output, _repeated_dailyAdventureActivityTasks_codec);
		if (ResetDaily)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(ResetDaily);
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
		num += dailyAdventureActivityTasks_.CalculateSize(_repeated_dailyAdventureActivityTasks_codec);
		if (ResetDaily)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DailyAdventureTaskUpdateNotify other)
	{
		if (other != null)
		{
			dailyAdventureActivityTasks_.Add((IEnumerable<DailyAdventureActivityTask>)other.dailyAdventureActivityTasks_);
			if (other.ResetDaily)
			{
				ResetDaily = other.ResetDaily;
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
			case 42u:
				dailyAdventureActivityTasks_.AddEntriesFrom(ref input, _repeated_dailyAdventureActivityTasks_codec);
				break;
			case 56u:
				ResetDaily = input.ReadBool();
				break;
			}
		}
	}
}
