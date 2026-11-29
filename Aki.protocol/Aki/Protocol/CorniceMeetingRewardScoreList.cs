using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CorniceMeetingRewardScoreList : IMessage<CorniceMeetingRewardScoreList>, IMessage, IEquatable<CorniceMeetingRewardScoreList>, IDeepCloneable<CorniceMeetingRewardScoreList>, IBufferMessage
{
	private static readonly MessageParser<CorniceMeetingRewardScoreList> _parser = new MessageParser<CorniceMeetingRewardScoreList>((Func<CorniceMeetingRewardScoreList>)(() => new CorniceMeetingRewardScoreList()));

	private UnknownFieldSet _unknownFields;

	public const int ScoreIndexesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_scoreIndexes_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> scoreIndexes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CorniceMeetingRewardScoreList> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ScoreIndexes => scoreIndexes_;

	public static CorniceMeetingRewardScoreList Create()
	{
		return new CorniceMeetingRewardScoreList();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceMeetingRewardScoreList()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceMeetingRewardScoreList(CorniceMeetingRewardScoreList other)
		: this()
	{
		scoreIndexes_ = other.scoreIndexes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceMeetingRewardScoreList Clone()
	{
		return new CorniceMeetingRewardScoreList(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CorniceMeetingRewardScoreList);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CorniceMeetingRewardScoreList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!scoreIndexes_.Equals(other.scoreIndexes_))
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
		num ^= ((object)scoreIndexes_).GetHashCode();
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
		scoreIndexes_.WriteTo(ref output, _repeated_scoreIndexes_codec);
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
		num += scoreIndexes_.CalculateSize(_repeated_scoreIndexes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CorniceMeetingRewardScoreList other)
	{
		if (other != null)
		{
			scoreIndexes_.Add((IEnumerable<int>)other.scoreIndexes_);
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
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				scoreIndexes_.AddEntriesFrom(ref input, _repeated_scoreIndexes_codec);
			}
		}
	}
}
