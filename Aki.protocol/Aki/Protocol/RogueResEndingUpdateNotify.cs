using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResEndingUpdateNotify)]
public sealed class RogueResEndingUpdateNotify : IMessage<RogueResEndingUpdateNotify>, IMessage, IEquatable<RogueResEndingUpdateNotify>, IDeepCloneable<RogueResEndingUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EndingsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_endings_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> endings_ = new RepeatedField<int>();

	public const int EndingRewardIdsFieldNumber = 13;

	private static readonly FieldCodec<ActivityTask> _repeated_endingRewardIds_codec = FieldCodec.ForMessage<ActivityTask>(106u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> endingRewardIds_ = new RepeatedField<ActivityTask>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Endings => endings_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> EndingRewardIds => endingRewardIds_;

	public static RogueResEndingUpdateNotify Create()
	{
		return new RogueResEndingUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResEndingUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResEndingUpdateNotify(RogueResEndingUpdateNotify other)
		: this()
	{
		endings_ = other.endings_.Clone();
		endingRewardIds_ = other.endingRewardIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResEndingUpdateNotify Clone()
	{
		return new RogueResEndingUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResEndingUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResEndingUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!endings_.Equals(other.endings_))
		{
			return false;
		}
		if (!endingRewardIds_.Equals(other.endingRewardIds_))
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
		num ^= ((object)endings_).GetHashCode();
		num ^= ((object)endingRewardIds_).GetHashCode();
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
		endings_.WriteTo(ref output, _repeated_endings_codec);
		endingRewardIds_.WriteTo(ref output, _repeated_endingRewardIds_codec);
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
		num += endings_.CalculateSize(_repeated_endings_codec);
		num += endingRewardIds_.CalculateSize(_repeated_endingRewardIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResEndingUpdateNotify other)
	{
		if (other != null)
		{
			endings_.Add((IEnumerable<int>)other.endings_);
			endingRewardIds_.Add((IEnumerable<ActivityTask>)other.endingRewardIds_);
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
			case 32u:
			case 34u:
				endings_.AddEntriesFrom(ref input, _repeated_endings_codec);
				break;
			case 106u:
				endingRewardIds_.AddEntriesFrom(ref input, _repeated_endingRewardIds_codec);
				break;
			}
		}
	}
}
