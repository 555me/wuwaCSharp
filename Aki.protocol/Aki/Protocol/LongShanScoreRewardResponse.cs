using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LongShanScoreRewardResponse)]
public sealed class LongShanScoreRewardResponse : IMessage<LongShanScoreRewardResponse>, IMessage, IEquatable<LongShanScoreRewardResponse>, IDeepCloneable<LongShanScoreRewardResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorFieldNumber = 2;

	private ErrorCode error_;

	public const int ScoreRewardedIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_scoreRewardedIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> scoreRewardedIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Error
	{
		get
		{
			return error_;
		}
		set
		{
			error_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ScoreRewardedIds => scoreRewardedIds_;

	public static LongShanScoreRewardResponse Create()
	{
		return new LongShanScoreRewardResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongShanScoreRewardResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongShanScoreRewardResponse(LongShanScoreRewardResponse other)
		: this()
	{
		error_ = other.error_;
		scoreRewardedIds_ = other.scoreRewardedIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongShanScoreRewardResponse Clone()
	{
		return new LongShanScoreRewardResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LongShanScoreRewardResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LongShanScoreRewardResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Error != other.Error)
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
		if (Error != ErrorCode.Success)
		{
			num ^= Error.GetHashCode();
		}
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
		if (Error != ErrorCode.Success)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Error);
		}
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
		if (Error != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Error);
		}
		num += scoreRewardedIds_.CalculateSize(_repeated_scoreRewardedIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LongShanScoreRewardResponse other)
	{
		if (other != null)
		{
			if (other.Error != ErrorCode.Success)
			{
				Error = other.Error;
			}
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
			case 16u:
				Error = (ErrorCode)input.ReadEnum();
				break;
			case 72u:
			case 74u:
				scoreRewardedIds_.AddEntriesFrom(ref input, _repeated_scoreRewardedIds_codec);
				break;
			}
		}
	}
}
