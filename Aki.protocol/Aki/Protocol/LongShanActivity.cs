using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LongShanActivity : IMessage<LongShanActivity>, IMessage, IEquatable<LongShanActivity>, IDeepCloneable<LongShanActivity>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StagesFieldNumber = 1;

	private static readonly FieldCodec<LongShanStageInfo> _repeated_stages_codec = FieldCodec.ForMessage<LongShanStageInfo>(10u, LongShanStageInfo.Parser);

	private readonly RepeatedField<LongShanStageInfo> stages_ = new RepeatedField<LongShanStageInfo>();

	public const int ScoreRewardedIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_scoreRewardedIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> scoreRewardedIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LongShanStageInfo> Stages => stages_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ScoreRewardedIds => scoreRewardedIds_;

	public static LongShanActivity Create()
	{
		return new LongShanActivity();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongShanActivity()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongShanActivity(LongShanActivity other)
		: this()
	{
		stages_ = other.stages_.Clone();
		scoreRewardedIds_ = other.scoreRewardedIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongShanActivity Clone()
	{
		return new LongShanActivity(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LongShanActivity);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LongShanActivity other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!stages_.Equals(other.stages_))
		{
			return false;
		}
		if (!scoreRewardedIds_.Equals(other.scoreRewardedIds_))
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
		num ^= ((object)stages_).GetHashCode();
		num ^= ((object)scoreRewardedIds_).GetHashCode();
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
		stages_.WriteTo(ref output, _repeated_stages_codec);
		scoreRewardedIds_.WriteTo(ref output, _repeated_scoreRewardedIds_codec);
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
		num += stages_.CalculateSize(_repeated_stages_codec);
		num += scoreRewardedIds_.CalculateSize(_repeated_scoreRewardedIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LongShanActivity other)
	{
		if (other != null)
		{
			stages_.Add((IEnumerable<LongShanStageInfo>)other.stages_);
			scoreRewardedIds_.Add((IEnumerable<int>)other.scoreRewardedIds_);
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
				stages_.AddEntriesFrom(ref input, _repeated_stages_codec);
				break;
			case 16u:
			case 18u:
				scoreRewardedIds_.AddEntriesFrom(ref input, _repeated_scoreRewardedIds_codec);
				break;
			}
		}
	}
}
