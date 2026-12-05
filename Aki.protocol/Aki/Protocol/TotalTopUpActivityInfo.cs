using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TotalTopUpActivityInfo : IMessage<TotalTopUpActivityInfo>, IMessage, IEquatable<TotalTopUpActivityInfo>, IDeepCloneable<TotalTopUpActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ScoreFieldNumber = 1;

	private int score_;

	public const int TotalTopUpRewardInfosFieldNumber = 2;

	private static readonly FieldCodec<TotalTopUpRewardInfo> _repeated_totalTopUpRewardInfos_codec = FieldCodec.ForMessage<TotalTopUpRewardInfo>(18u, TotalTopUpRewardInfo.Parser);

	private readonly RepeatedField<TotalTopUpRewardInfo> totalTopUpRewardInfos_ = new RepeatedField<TotalTopUpRewardInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TotalTopUpRewardInfo> TotalTopUpRewardInfos => totalTopUpRewardInfos_;

	public static TotalTopUpActivityInfo Create()
	{
		return new TotalTopUpActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpActivityInfo(TotalTopUpActivityInfo other)
		: this()
	{
		score_ = other.score_;
		totalTopUpRewardInfos_ = other.totalTopUpRewardInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpActivityInfo Clone()
	{
		return new TotalTopUpActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TotalTopUpActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TotalTopUpActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (!totalTopUpRewardInfos_.Equals(other.totalTopUpRewardInfos_))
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
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		num ^= ((object)totalTopUpRewardInfos_).GetHashCode();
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
		if (Score != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Score);
		}
		totalTopUpRewardInfos_.WriteTo(ref output, _repeated_totalTopUpRewardInfos_codec);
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
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		num += totalTopUpRewardInfos_.CalculateSize(_repeated_totalTopUpRewardInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TotalTopUpActivityInfo other)
	{
		if (other != null)
		{
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			totalTopUpRewardInfos_.Add((IEnumerable<TotalTopUpRewardInfo>)other.totalTopUpRewardInfos_);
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
			case 8u:
				Score = input.ReadInt32();
				break;
			case 18u:
				totalTopUpRewardInfos_.AddEntriesFrom(ref input, _repeated_totalTopUpRewardInfos_codec);
				break;
			}
		}
	}
}
