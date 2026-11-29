using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RiskHarvestActivityInfo : IMessage<RiskHarvestActivityInfo>, IMessage, IEquatable<RiskHarvestActivityInfo>, IDeepCloneable<RiskHarvestActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstInfosFieldNumber = 1;

	private static readonly FieldCodec<RiskHarvestInstInfo> _repeated_instInfos_codec = FieldCodec.ForMessage<RiskHarvestInstInfo>(10u, RiskHarvestInstInfo.Parser);

	private readonly RepeatedField<RiskHarvestInstInfo> instInfos_ = new RepeatedField<RiskHarvestInstInfo>();

	public const int RewardedScoresFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_rewardedScores_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> rewardedScores_ = new RepeatedField<int>();

	public const int RewardedBuffGroupsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_rewardedBuffGroups_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> rewardedBuffGroups_ = new RepeatedField<int>();

	public const int UnlockBuffGroupsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_unlockBuffGroups_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> unlockBuffGroups_ = new RepeatedField<int>();

	public const int RewardedBuffTypeIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_rewardedBuffTypeIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> rewardedBuffTypeIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RiskHarvestInstInfo> InstInfos => instInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardedScores => rewardedScores_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardedBuffGroups => rewardedBuffGroups_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockBuffGroups => unlockBuffGroups_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardedBuffTypeIds => rewardedBuffTypeIds_;

	public static RiskHarvestActivityInfo Create()
	{
		return new RiskHarvestActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestActivityInfo(RiskHarvestActivityInfo other)
		: this()
	{
		instInfos_ = other.instInfos_.Clone();
		rewardedScores_ = other.rewardedScores_.Clone();
		rewardedBuffGroups_ = other.rewardedBuffGroups_.Clone();
		unlockBuffGroups_ = other.unlockBuffGroups_.Clone();
		rewardedBuffTypeIds_ = other.rewardedBuffTypeIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestActivityInfo Clone()
	{
		return new RiskHarvestActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RiskHarvestActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RiskHarvestActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!instInfos_.Equals(other.instInfos_))
		{
			return false;
		}
		if (!rewardedScores_.Equals(other.rewardedScores_))
		{
			return false;
		}
		if (!rewardedBuffGroups_.Equals(other.rewardedBuffGroups_))
		{
			return false;
		}
		if (!unlockBuffGroups_.Equals(other.unlockBuffGroups_))
		{
			return false;
		}
		if (!rewardedBuffTypeIds_.Equals(other.rewardedBuffTypeIds_))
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
		num ^= ((object)instInfos_).GetHashCode();
		num ^= ((object)rewardedScores_).GetHashCode();
		num ^= ((object)rewardedBuffGroups_).GetHashCode();
		num ^= ((object)unlockBuffGroups_).GetHashCode();
		num ^= ((object)rewardedBuffTypeIds_).GetHashCode();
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
		instInfos_.WriteTo(ref output, _repeated_instInfos_codec);
		rewardedScores_.WriteTo(ref output, _repeated_rewardedScores_codec);
		rewardedBuffGroups_.WriteTo(ref output, _repeated_rewardedBuffGroups_codec);
		unlockBuffGroups_.WriteTo(ref output, _repeated_unlockBuffGroups_codec);
		rewardedBuffTypeIds_.WriteTo(ref output, _repeated_rewardedBuffTypeIds_codec);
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
		num += instInfos_.CalculateSize(_repeated_instInfos_codec);
		num += rewardedScores_.CalculateSize(_repeated_rewardedScores_codec);
		num += rewardedBuffGroups_.CalculateSize(_repeated_rewardedBuffGroups_codec);
		num += unlockBuffGroups_.CalculateSize(_repeated_unlockBuffGroups_codec);
		num += rewardedBuffTypeIds_.CalculateSize(_repeated_rewardedBuffTypeIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RiskHarvestActivityInfo other)
	{
		if (other != null)
		{
			instInfos_.Add((IEnumerable<RiskHarvestInstInfo>)other.instInfos_);
			rewardedScores_.Add((IEnumerable<int>)other.rewardedScores_);
			rewardedBuffGroups_.Add((IEnumerable<int>)other.rewardedBuffGroups_);
			unlockBuffGroups_.Add((IEnumerable<int>)other.unlockBuffGroups_);
			rewardedBuffTypeIds_.Add((IEnumerable<int>)other.rewardedBuffTypeIds_);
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
				instInfos_.AddEntriesFrom(ref input, _repeated_instInfos_codec);
				break;
			case 16u:
			case 18u:
				rewardedScores_.AddEntriesFrom(ref input, _repeated_rewardedScores_codec);
				break;
			case 24u:
			case 26u:
				rewardedBuffGroups_.AddEntriesFrom(ref input, _repeated_rewardedBuffGroups_codec);
				break;
			case 32u:
			case 34u:
				unlockBuffGroups_.AddEntriesFrom(ref input, _repeated_unlockBuffGroups_codec);
				break;
			case 40u:
			case 42u:
				rewardedBuffTypeIds_.AddEntriesFrom(ref input, _repeated_rewardedBuffTypeIds_codec);
				break;
			}
		}
	}
}
