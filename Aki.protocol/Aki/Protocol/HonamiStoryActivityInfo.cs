using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryActivityInfo : IMessage<HonamiStoryActivityInfo>, IMessage, IEquatable<HonamiStoryActivityInfo>, IDeepCloneable<HonamiStoryActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryPlayerBagInfoFieldNumber = 1;

	private HonamiStoryPlayerBagInfo honamiStoryPlayerBagInfo_;

	public const int ActivatedTalentIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_activatedTalentId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> activatedTalentId_ = new RepeatedField<int>();

	public const int HonamiStoryItemCollectionInfosFieldNumber = 3;

	private static readonly FieldCodec<HonamiStoryItemCollectionInfo> _repeated_honamiStoryItemCollectionInfos_codec = FieldCodec.ForMessage<HonamiStoryItemCollectionInfo>(26u, HonamiStoryItemCollectionInfo.Parser);

	private readonly RepeatedField<HonamiStoryItemCollectionInfo> honamiStoryItemCollectionInfos_ = new RepeatedField<HonamiStoryItemCollectionInfo>();

	public const int HonamiStoryMascotInfosFieldNumber = 4;

	private static readonly FieldCodec<HonamiStoryMascotInfo> _repeated_honamiStoryMascotInfos_codec = FieldCodec.ForMessage<HonamiStoryMascotInfo>(34u, HonamiStoryMascotInfo.Parser);

	private readonly RepeatedField<HonamiStoryMascotInfo> honamiStoryMascotInfos_ = new RepeatedField<HonamiStoryMascotInfo>();

	public const int HonamiStoryAreaInfosFieldNumber = 5;

	private static readonly FieldCodec<HonamiStoryAreaInfo> _repeated_honamiStoryAreaInfos_codec = FieldCodec.ForMessage<HonamiStoryAreaInfo>(42u, HonamiStoryAreaInfo.Parser);

	private readonly RepeatedField<HonamiStoryAreaInfo> honamiStoryAreaInfos_ = new RepeatedField<HonamiStoryAreaInfo>();

	public const int HonamiStoryLimitTaskFieldNumber = 6;

	private static readonly FieldCodec<ConditionTask> _repeated_honamiStoryLimitTask_codec = FieldCodec.ForMessage<ConditionTask>(50u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> honamiStoryLimitTask_ = new RepeatedField<ConditionTask>();

	public const int AreaTaskFieldNumber = 7;

	private static readonly FieldCodec<ConditionTask> _repeated_areaTask_codec = FieldCodec.ForMessage<ConditionTask>(58u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> areaTask_ = new RepeatedField<ConditionTask>();

	public const int HonamiStoryScoreRewardInfosFieldNumber = 8;

	private static readonly FieldCodec<HonamiStoryScoreRewardInfo> _repeated_honamiStoryScoreRewardInfos_codec = FieldCodec.ForMessage<HonamiStoryScoreRewardInfo>(66u, HonamiStoryScoreRewardInfo.Parser);

	private readonly RepeatedField<HonamiStoryScoreRewardInfo> honamiStoryScoreRewardInfos_ = new RepeatedField<HonamiStoryScoreRewardInfo>();

	public const int LifeSupportLevelFieldNumber = 10;

	private int lifeSupportLevel_;

	public const int LimitShopConsumeItemNumFieldNumber = 11;

	private int limitShopConsumeItemNum_;

	public const int HonamiStoryTopInfosFieldNumber = 12;

	private static readonly FieldCodec<HonamiStoryTopInfo> _repeated_honamiStoryTopInfos_codec = FieldCodec.ForMessage<HonamiStoryTopInfo>(98u, HonamiStoryTopInfo.Parser);

	private readonly RepeatedField<HonamiStoryTopInfo> honamiStoryTopInfos_ = new RepeatedField<HonamiStoryTopInfo>();

	public const int HonamiStoryTalentInfosFieldNumber = 13;

	private static readonly FieldCodec<HonamiStoryTalentInfo> _repeated_honamiStoryTalentInfos_codec = FieldCodec.ForMessage<HonamiStoryTalentInfo>(106u, HonamiStoryTalentInfo.Parser);

	private readonly RepeatedField<HonamiStoryTalentInfo> honamiStoryTalentInfos_ = new RepeatedField<HonamiStoryTalentInfo>();

	public const int HonamiStoryResidentTaskFieldNumber = 14;

	private static readonly FieldCodec<ConditionTask> _repeated_honamiStoryResidentTask_codec = FieldCodec.ForMessage<ConditionTask>(114u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> honamiStoryResidentTask_ = new RepeatedField<ConditionTask>();

	public const int TotalRevenueFieldNumber = 15;

	private int totalRevenue_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryPlayerBagInfo HonamiStoryPlayerBagInfo
	{
		get
		{
			return honamiStoryPlayerBagInfo_;
		}
		set
		{
			honamiStoryPlayerBagInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ActivatedTalentId => activatedTalentId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryItemCollectionInfo> HonamiStoryItemCollectionInfos => honamiStoryItemCollectionInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryMascotInfo> HonamiStoryMascotInfos => honamiStoryMascotInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryAreaInfo> HonamiStoryAreaInfos => honamiStoryAreaInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> HonamiStoryLimitTask => honamiStoryLimitTask_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> AreaTask => areaTask_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryScoreRewardInfo> HonamiStoryScoreRewardInfos => honamiStoryScoreRewardInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LifeSupportLevel
	{
		get
		{
			return lifeSupportLevel_;
		}
		set
		{
			lifeSupportLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LimitShopConsumeItemNum
	{
		get
		{
			return limitShopConsumeItemNum_;
		}
		set
		{
			limitShopConsumeItemNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryTopInfo> HonamiStoryTopInfos => honamiStoryTopInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryTalentInfo> HonamiStoryTalentInfos => honamiStoryTalentInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> HonamiStoryResidentTask => honamiStoryResidentTask_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalRevenue
	{
		get
		{
			return totalRevenue_;
		}
		set
		{
			totalRevenue_ = value;
		}
	}

	public static HonamiStoryActivityInfo Create()
	{
		return new HonamiStoryActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryActivityInfo(HonamiStoryActivityInfo other)
		: this()
	{
		honamiStoryPlayerBagInfo_ = ((other.honamiStoryPlayerBagInfo_ != null) ? other.honamiStoryPlayerBagInfo_.Clone() : null);
		activatedTalentId_ = other.activatedTalentId_.Clone();
		honamiStoryItemCollectionInfos_ = other.honamiStoryItemCollectionInfos_.Clone();
		honamiStoryMascotInfos_ = other.honamiStoryMascotInfos_.Clone();
		honamiStoryAreaInfos_ = other.honamiStoryAreaInfos_.Clone();
		honamiStoryLimitTask_ = other.honamiStoryLimitTask_.Clone();
		areaTask_ = other.areaTask_.Clone();
		honamiStoryScoreRewardInfos_ = other.honamiStoryScoreRewardInfos_.Clone();
		lifeSupportLevel_ = other.lifeSupportLevel_;
		limitShopConsumeItemNum_ = other.limitShopConsumeItemNum_;
		honamiStoryTopInfos_ = other.honamiStoryTopInfos_.Clone();
		honamiStoryTalentInfos_ = other.honamiStoryTalentInfos_.Clone();
		honamiStoryResidentTask_ = other.honamiStoryResidentTask_.Clone();
		totalRevenue_ = other.totalRevenue_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryActivityInfo Clone()
	{
		return new HonamiStoryActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(HonamiStoryPlayerBagInfo, other.HonamiStoryPlayerBagInfo))
		{
			return false;
		}
		if (!activatedTalentId_.Equals(other.activatedTalentId_))
		{
			return false;
		}
		if (!honamiStoryItemCollectionInfos_.Equals(other.honamiStoryItemCollectionInfos_))
		{
			return false;
		}
		if (!honamiStoryMascotInfos_.Equals(other.honamiStoryMascotInfos_))
		{
			return false;
		}
		if (!honamiStoryAreaInfos_.Equals(other.honamiStoryAreaInfos_))
		{
			return false;
		}
		if (!honamiStoryLimitTask_.Equals(other.honamiStoryLimitTask_))
		{
			return false;
		}
		if (!areaTask_.Equals(other.areaTask_))
		{
			return false;
		}
		if (!honamiStoryScoreRewardInfos_.Equals(other.honamiStoryScoreRewardInfos_))
		{
			return false;
		}
		if (LifeSupportLevel != other.LifeSupportLevel)
		{
			return false;
		}
		if (LimitShopConsumeItemNum != other.LimitShopConsumeItemNum)
		{
			return false;
		}
		if (!honamiStoryTopInfos_.Equals(other.honamiStoryTopInfos_))
		{
			return false;
		}
		if (!honamiStoryTalentInfos_.Equals(other.honamiStoryTalentInfos_))
		{
			return false;
		}
		if (!honamiStoryResidentTask_.Equals(other.honamiStoryResidentTask_))
		{
			return false;
		}
		if (TotalRevenue != other.TotalRevenue)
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
		if (honamiStoryPlayerBagInfo_ != null)
		{
			num ^= HonamiStoryPlayerBagInfo.GetHashCode();
		}
		num ^= ((object)activatedTalentId_).GetHashCode();
		num ^= ((object)honamiStoryItemCollectionInfos_).GetHashCode();
		num ^= ((object)honamiStoryMascotInfos_).GetHashCode();
		num ^= ((object)honamiStoryAreaInfos_).GetHashCode();
		num ^= ((object)honamiStoryLimitTask_).GetHashCode();
		num ^= ((object)areaTask_).GetHashCode();
		num ^= ((object)honamiStoryScoreRewardInfos_).GetHashCode();
		if (LifeSupportLevel != 0)
		{
			num ^= LifeSupportLevel.GetHashCode();
		}
		if (LimitShopConsumeItemNum != 0)
		{
			num ^= LimitShopConsumeItemNum.GetHashCode();
		}
		num ^= ((object)honamiStoryTopInfos_).GetHashCode();
		num ^= ((object)honamiStoryTalentInfos_).GetHashCode();
		num ^= ((object)honamiStoryResidentTask_).GetHashCode();
		if (TotalRevenue != 0)
		{
			num ^= TotalRevenue.GetHashCode();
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
		if (honamiStoryPlayerBagInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)HonamiStoryPlayerBagInfo);
		}
		activatedTalentId_.WriteTo(ref output, _repeated_activatedTalentId_codec);
		honamiStoryItemCollectionInfos_.WriteTo(ref output, _repeated_honamiStoryItemCollectionInfos_codec);
		honamiStoryMascotInfos_.WriteTo(ref output, _repeated_honamiStoryMascotInfos_codec);
		honamiStoryAreaInfos_.WriteTo(ref output, _repeated_honamiStoryAreaInfos_codec);
		honamiStoryLimitTask_.WriteTo(ref output, _repeated_honamiStoryLimitTask_codec);
		areaTask_.WriteTo(ref output, _repeated_areaTask_codec);
		honamiStoryScoreRewardInfos_.WriteTo(ref output, _repeated_honamiStoryScoreRewardInfos_codec);
		if (LifeSupportLevel != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(LifeSupportLevel);
		}
		if (LimitShopConsumeItemNum != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(LimitShopConsumeItemNum);
		}
		honamiStoryTopInfos_.WriteTo(ref output, _repeated_honamiStoryTopInfos_codec);
		honamiStoryTalentInfos_.WriteTo(ref output, _repeated_honamiStoryTalentInfos_codec);
		honamiStoryResidentTask_.WriteTo(ref output, _repeated_honamiStoryResidentTask_codec);
		if (TotalRevenue != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(TotalRevenue);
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
		if (honamiStoryPlayerBagInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryPlayerBagInfo);
		}
		num += activatedTalentId_.CalculateSize(_repeated_activatedTalentId_codec);
		num += honamiStoryItemCollectionInfos_.CalculateSize(_repeated_honamiStoryItemCollectionInfos_codec);
		num += honamiStoryMascotInfos_.CalculateSize(_repeated_honamiStoryMascotInfos_codec);
		num += honamiStoryAreaInfos_.CalculateSize(_repeated_honamiStoryAreaInfos_codec);
		num += honamiStoryLimitTask_.CalculateSize(_repeated_honamiStoryLimitTask_codec);
		num += areaTask_.CalculateSize(_repeated_areaTask_codec);
		num += honamiStoryScoreRewardInfos_.CalculateSize(_repeated_honamiStoryScoreRewardInfos_codec);
		if (LifeSupportLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LifeSupportLevel);
		}
		if (LimitShopConsumeItemNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LimitShopConsumeItemNum);
		}
		num += honamiStoryTopInfos_.CalculateSize(_repeated_honamiStoryTopInfos_codec);
		num += honamiStoryTalentInfos_.CalculateSize(_repeated_honamiStoryTalentInfos_codec);
		num += honamiStoryResidentTask_.CalculateSize(_repeated_honamiStoryResidentTask_codec);
		if (TotalRevenue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalRevenue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryActivityInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.honamiStoryPlayerBagInfo_ != null)
		{
			if (honamiStoryPlayerBagInfo_ == null)
			{
				HonamiStoryPlayerBagInfo = new HonamiStoryPlayerBagInfo();
			}
			HonamiStoryPlayerBagInfo.MergeFrom(other.HonamiStoryPlayerBagInfo);
		}
		activatedTalentId_.Add((IEnumerable<int>)other.activatedTalentId_);
		honamiStoryItemCollectionInfos_.Add((IEnumerable<HonamiStoryItemCollectionInfo>)other.honamiStoryItemCollectionInfos_);
		honamiStoryMascotInfos_.Add((IEnumerable<HonamiStoryMascotInfo>)other.honamiStoryMascotInfos_);
		honamiStoryAreaInfos_.Add((IEnumerable<HonamiStoryAreaInfo>)other.honamiStoryAreaInfos_);
		honamiStoryLimitTask_.Add((IEnumerable<ConditionTask>)other.honamiStoryLimitTask_);
		areaTask_.Add((IEnumerable<ConditionTask>)other.areaTask_);
		honamiStoryScoreRewardInfos_.Add((IEnumerable<HonamiStoryScoreRewardInfo>)other.honamiStoryScoreRewardInfos_);
		if (other.LifeSupportLevel != 0)
		{
			LifeSupportLevel = other.LifeSupportLevel;
		}
		if (other.LimitShopConsumeItemNum != 0)
		{
			LimitShopConsumeItemNum = other.LimitShopConsumeItemNum;
		}
		honamiStoryTopInfos_.Add((IEnumerable<HonamiStoryTopInfo>)other.honamiStoryTopInfos_);
		honamiStoryTalentInfos_.Add((IEnumerable<HonamiStoryTalentInfo>)other.honamiStoryTalentInfos_);
		honamiStoryResidentTask_.Add((IEnumerable<ConditionTask>)other.honamiStoryResidentTask_);
		if (other.TotalRevenue != 0)
		{
			TotalRevenue = other.TotalRevenue;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				if (honamiStoryPlayerBagInfo_ == null)
				{
					HonamiStoryPlayerBagInfo = new HonamiStoryPlayerBagInfo();
				}
				input.ReadMessage((IMessage)(object)HonamiStoryPlayerBagInfo);
				break;
			case 16u:
			case 18u:
				activatedTalentId_.AddEntriesFrom(ref input, _repeated_activatedTalentId_codec);
				break;
			case 26u:
				honamiStoryItemCollectionInfos_.AddEntriesFrom(ref input, _repeated_honamiStoryItemCollectionInfos_codec);
				break;
			case 34u:
				honamiStoryMascotInfos_.AddEntriesFrom(ref input, _repeated_honamiStoryMascotInfos_codec);
				break;
			case 42u:
				honamiStoryAreaInfos_.AddEntriesFrom(ref input, _repeated_honamiStoryAreaInfos_codec);
				break;
			case 50u:
				honamiStoryLimitTask_.AddEntriesFrom(ref input, _repeated_honamiStoryLimitTask_codec);
				break;
			case 58u:
				areaTask_.AddEntriesFrom(ref input, _repeated_areaTask_codec);
				break;
			case 66u:
				honamiStoryScoreRewardInfos_.AddEntriesFrom(ref input, _repeated_honamiStoryScoreRewardInfos_codec);
				break;
			case 80u:
				LifeSupportLevel = input.ReadInt32();
				break;
			case 88u:
				LimitShopConsumeItemNum = input.ReadInt32();
				break;
			case 98u:
				honamiStoryTopInfos_.AddEntriesFrom(ref input, _repeated_honamiStoryTopInfos_codec);
				break;
			case 106u:
				honamiStoryTalentInfos_.AddEntriesFrom(ref input, _repeated_honamiStoryTalentInfos_codec);
				break;
			case 114u:
				honamiStoryResidentTask_.AddEntriesFrom(ref input, _repeated_honamiStoryResidentTask_codec);
				break;
			case 120u:
				TotalRevenue = input.ReadInt32();
				break;
			}
		}
	}
}
