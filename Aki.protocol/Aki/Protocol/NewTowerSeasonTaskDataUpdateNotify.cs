using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewTowerSeasonTaskDataUpdateNotify)]
public sealed class NewTowerSeasonTaskDataUpdateNotify : IMessage<NewTowerSeasonTaskDataUpdateNotify>, IMessage, IEquatable<NewTowerSeasonTaskDataUpdateNotify>, IDeepCloneable<NewTowerSeasonTaskDataUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SeasonTasksFieldNumber = 7;

	private static readonly FieldCodec<ActivityTask> _repeated_seasonTasks_codec = FieldCodec.ForMessage<ActivityTask>(58u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> seasonTasks_ = new RepeatedField<ActivityTask>();

	public const int AddsFieldNumber = 14;

	private static readonly FieldCodec<ActivityTask> _repeated_adds_codec = FieldCodec.ForMessage<ActivityTask>(114u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> adds_ = new RepeatedField<ActivityTask>();

	public const int RemovesFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_removes_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> removes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> SeasonTasks => seasonTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> Adds => adds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Removes => removes_;

	public static NewTowerSeasonTaskDataUpdateNotify Create()
	{
		return new NewTowerSeasonTaskDataUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerSeasonTaskDataUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerSeasonTaskDataUpdateNotify(NewTowerSeasonTaskDataUpdateNotify other)
		: this()
	{
		seasonTasks_ = other.seasonTasks_.Clone();
		adds_ = other.adds_.Clone();
		removes_ = other.removes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerSeasonTaskDataUpdateNotify Clone()
	{
		return new NewTowerSeasonTaskDataUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerSeasonTaskDataUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerSeasonTaskDataUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!seasonTasks_.Equals(other.seasonTasks_))
		{
			return false;
		}
		if (!adds_.Equals(other.adds_))
		{
			return false;
		}
		if (!removes_.Equals(other.removes_))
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
		num ^= ((object)seasonTasks_).GetHashCode();
		num ^= ((object)adds_).GetHashCode();
		num ^= ((object)removes_).GetHashCode();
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
		seasonTasks_.WriteTo(ref output, _repeated_seasonTasks_codec);
		removes_.WriteTo(ref output, _repeated_removes_codec);
		adds_.WriteTo(ref output, _repeated_adds_codec);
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
		num += seasonTasks_.CalculateSize(_repeated_seasonTasks_codec);
		num += adds_.CalculateSize(_repeated_adds_codec);
		num += removes_.CalculateSize(_repeated_removes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerSeasonTaskDataUpdateNotify other)
	{
		if (other != null)
		{
			seasonTasks_.Add((IEnumerable<ActivityTask>)other.seasonTasks_);
			adds_.Add((IEnumerable<ActivityTask>)other.adds_);
			removes_.Add((IEnumerable<int>)other.removes_);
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
			case 58u:
				seasonTasks_.AddEntriesFrom(ref input, _repeated_seasonTasks_codec);
				break;
			case 72u:
			case 74u:
				removes_.AddEntriesFrom(ref input, _repeated_removes_codec);
				break;
			case 114u:
				adds_.AddEntriesFrom(ref input, _repeated_adds_codec);
				break;
			}
		}
	}
}
