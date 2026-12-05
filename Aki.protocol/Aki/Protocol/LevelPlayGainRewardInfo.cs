using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LevelPlayGainRewardInfo : IMessage<LevelPlayGainRewardInfo>, IMessage, IEquatable<LevelPlayGainRewardInfo>, IDeepCloneable<LevelPlayGainRewardInfo>, IBufferMessage
{
	private static readonly MessageParser<LevelPlayGainRewardInfo> _parser = new MessageParser<LevelPlayGainRewardInfo>((Func<LevelPlayGainRewardInfo>)(() => new LevelPlayGainRewardInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RewardNodeIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_rewardNodeIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> rewardNodeIds_ = new RepeatedField<int>();

	public const int TreasureBoxIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_treasureBoxIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> treasureBoxIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LevelPlayGainRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardNodeIds => rewardNodeIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TreasureBoxIds => treasureBoxIds_;

	public static LevelPlayGainRewardInfo Create()
	{
		return new LevelPlayGainRewardInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayGainRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayGainRewardInfo(LevelPlayGainRewardInfo other)
		: this()
	{
		rewardNodeIds_ = other.rewardNodeIds_.Clone();
		treasureBoxIds_ = other.treasureBoxIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayGainRewardInfo Clone()
	{
		return new LevelPlayGainRewardInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LevelPlayGainRewardInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LevelPlayGainRewardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rewardNodeIds_.Equals(other.rewardNodeIds_))
		{
			return false;
		}
		if (!treasureBoxIds_.Equals(other.treasureBoxIds_))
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
		num ^= ((object)rewardNodeIds_).GetHashCode();
		num ^= ((object)treasureBoxIds_).GetHashCode();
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
		rewardNodeIds_.WriteTo(ref output, _repeated_rewardNodeIds_codec);
		treasureBoxIds_.WriteTo(ref output, _repeated_treasureBoxIds_codec);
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
		num += rewardNodeIds_.CalculateSize(_repeated_rewardNodeIds_codec);
		num += treasureBoxIds_.CalculateSize(_repeated_treasureBoxIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LevelPlayGainRewardInfo other)
	{
		if (other != null)
		{
			rewardNodeIds_.Add((IEnumerable<int>)other.rewardNodeIds_);
			treasureBoxIds_.Add((IEnumerable<int>)other.treasureBoxIds_);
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
			case 10u:
				rewardNodeIds_.AddEntriesFrom(ref input, _repeated_rewardNodeIds_codec);
				break;
			case 16u:
			case 18u:
				treasureBoxIds_.AddEntriesFrom(ref input, _repeated_treasureBoxIds_codec);
				break;
			}
		}
	}
}
