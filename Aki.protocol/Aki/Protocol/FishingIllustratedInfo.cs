using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FishingIllustratedInfo : IMessage<FishingIllustratedInfo>, IMessage, IEquatable<FishingIllustratedInfo>, IDeepCloneable<FishingIllustratedInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IllustratedListFieldNumber = 1;

	private static readonly FieldCodec<OneFishingIllustratedInfo> _repeated_illustratedList_codec = FieldCodec.ForMessage<OneFishingIllustratedInfo>(10u, OneFishingIllustratedInfo.Parser);

	private readonly RepeatedField<OneFishingIllustratedInfo> illustratedList_ = new RepeatedField<OneFishingIllustratedInfo>();

	public const int RewardedIdFieldNumber = 2;

	private static readonly FieldCodec<FishingIllustratedRewardInfo> _repeated_rewardedId_codec = FieldCodec.ForMessage<FishingIllustratedRewardInfo>(18u, FishingIllustratedRewardInfo.Parser);

	private readonly RepeatedField<FishingIllustratedRewardInfo> rewardedId_ = new RepeatedField<FishingIllustratedRewardInfo>();

	public const int UnlockDetectionsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockDetections_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockDetections_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OneFishingIllustratedInfo> IllustratedList => illustratedList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingIllustratedRewardInfo> RewardedId => rewardedId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockDetections => unlockDetections_;

	public static FishingIllustratedInfo Create()
	{
		return new FishingIllustratedInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingIllustratedInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingIllustratedInfo(FishingIllustratedInfo other)
		: this()
	{
		illustratedList_ = other.illustratedList_.Clone();
		rewardedId_ = other.rewardedId_.Clone();
		unlockDetections_ = other.unlockDetections_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingIllustratedInfo Clone()
	{
		return new FishingIllustratedInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingIllustratedInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingIllustratedInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!illustratedList_.Equals(other.illustratedList_))
		{
			return false;
		}
		if (!rewardedId_.Equals(other.rewardedId_))
		{
			return false;
		}
		if (!unlockDetections_.Equals(other.unlockDetections_))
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
		num ^= ((object)illustratedList_).GetHashCode();
		num ^= ((object)rewardedId_).GetHashCode();
		num ^= ((object)unlockDetections_).GetHashCode();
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
		illustratedList_.WriteTo(ref output, _repeated_illustratedList_codec);
		rewardedId_.WriteTo(ref output, _repeated_rewardedId_codec);
		unlockDetections_.WriteTo(ref output, _repeated_unlockDetections_codec);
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
		num += illustratedList_.CalculateSize(_repeated_illustratedList_codec);
		num += rewardedId_.CalculateSize(_repeated_rewardedId_codec);
		num += unlockDetections_.CalculateSize(_repeated_unlockDetections_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingIllustratedInfo other)
	{
		if (other != null)
		{
			illustratedList_.Add((IEnumerable<OneFishingIllustratedInfo>)other.illustratedList_);
			rewardedId_.Add((IEnumerable<FishingIllustratedRewardInfo>)other.rewardedId_);
			unlockDetections_.Add((IEnumerable<int>)other.unlockDetections_);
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
				illustratedList_.AddEntriesFrom(ref input, _repeated_illustratedList_codec);
				break;
			case 18u:
				rewardedId_.AddEntriesFrom(ref input, _repeated_rewardedId_codec);
				break;
			case 24u:
			case 26u:
				unlockDetections_.AddEntriesFrom(ref input, _repeated_unlockDetections_codec);
				break;
			}
		}
	}
}
