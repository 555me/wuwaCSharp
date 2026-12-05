using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleActivityInfo : IMessage<PhantomBattleActivityInfo>, IMessage, IEquatable<PhantomBattleActivityInfo>, IDeepCloneable<PhantomBattleActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleChallengeInfosFieldNumber = 1;

	private static readonly FieldCodec<PhantomBattleChallengeInfo> _repeated_phantomBattleChallengeInfos_codec = FieldCodec.ForMessage<PhantomBattleChallengeInfo>(10u, PhantomBattleChallengeInfo.Parser);

	private readonly RepeatedField<PhantomBattleChallengeInfo> phantomBattleChallengeInfos_ = new RepeatedField<PhantomBattleChallengeInfo>();

	public const int ActivityTasksFieldNumber = 2;

	private static readonly FieldCodec<ActivityTask> _repeated_activityTasks_codec = FieldCodec.ForMessage<ActivityTask>(18u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> activityTasks_ = new RepeatedField<ActivityTask>();

	public const int PhantomBattleMasterInfoFieldNumber = 3;

	private PhantomBattleMasterInfo phantomBattleMasterInfo_;

	public const int PhantomBattleBadgeInfosFieldNumber = 4;

	private static readonly FieldCodec<PhantomBattleBadgeInfo> _repeated_phantomBattleBadgeInfos_codec = FieldCodec.ForMessage<PhantomBattleBadgeInfo>(34u, PhantomBattleBadgeInfo.Parser);

	private readonly RepeatedField<PhantomBattleBadgeInfo> phantomBattleBadgeInfos_ = new RepeatedField<PhantomBattleBadgeInfo>();

	public const int PhantomBattleBadgeRewardInfosFieldNumber = 5;

	private static readonly FieldCodec<PhantomBattleBadgeRewardInfo> _repeated_phantomBattleBadgeRewardInfos_codec = FieldCodec.ForMessage<PhantomBattleBadgeRewardInfo>(42u, PhantomBattleBadgeRewardInfo.Parser);

	private readonly RepeatedField<PhantomBattleBadgeRewardInfo> phantomBattleBadgeRewardInfos_ = new RepeatedField<PhantomBattleBadgeRewardInfo>();

	public const int PhantomBattleCardInfosFieldNumber = 6;

	private static readonly FieldCodec<PhantomBattleCardInfo> _repeated_phantomBattleCardInfos_codec = FieldCodec.ForMessage<PhantomBattleCardInfo>(50u, PhantomBattleCardInfo.Parser);

	private readonly RepeatedField<PhantomBattleCardInfo> phantomBattleCardInfos_ = new RepeatedField<PhantomBattleCardInfo>();

	public const int PhantomBattleCardRewardInfosFieldNumber = 7;

	private static readonly FieldCodec<PhantomBattleCardRewardInfo> _repeated_phantomBattleCardRewardInfos_codec = FieldCodec.ForMessage<PhantomBattleCardRewardInfo>(58u, PhantomBattleCardRewardInfo.Parser);

	private readonly RepeatedField<PhantomBattleCardRewardInfo> phantomBattleCardRewardInfos_ = new RepeatedField<PhantomBattleCardRewardInfo>();

	public const int PhantomBattleRoleInfosFieldNumber = 8;

	private static readonly FieldCodec<PhantomBattleRoleInfo> _repeated_phantomBattleRoleInfos_codec = FieldCodec.ForMessage<PhantomBattleRoleInfo>(66u, PhantomBattleRoleInfo.Parser);

	private readonly RepeatedField<PhantomBattleRoleInfo> phantomBattleRoleInfos_ = new RepeatedField<PhantomBattleRoleInfo>();

	public const int PhantomBattleCardGroupInfosFieldNumber = 9;

	private static readonly FieldCodec<PhantomBattleCardGroupInfo> _repeated_phantomBattleCardGroupInfos_codec = FieldCodec.ForMessage<PhantomBattleCardGroupInfo>(74u, PhantomBattleCardGroupInfo.Parser);

	private readonly RepeatedField<PhantomBattleCardGroupInfo> phantomBattleCardGroupInfos_ = new RepeatedField<PhantomBattleCardGroupInfo>();

	public const int TimeLimitShopEndTimeFieldNumber = 10;

	private long timeLimitShopEndTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleChallengeInfo> PhantomBattleChallengeInfos => phantomBattleChallengeInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> ActivityTasks => activityTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleMasterInfo PhantomBattleMasterInfo
	{
		get
		{
			return phantomBattleMasterInfo_;
		}
		set
		{
			phantomBattleMasterInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleBadgeInfo> PhantomBattleBadgeInfos => phantomBattleBadgeInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleBadgeRewardInfo> PhantomBattleBadgeRewardInfos => phantomBattleBadgeRewardInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleCardInfo> PhantomBattleCardInfos => phantomBattleCardInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleCardRewardInfo> PhantomBattleCardRewardInfos => phantomBattleCardRewardInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleRoleInfo> PhantomBattleRoleInfos => phantomBattleRoleInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleCardGroupInfo> PhantomBattleCardGroupInfos => phantomBattleCardGroupInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TimeLimitShopEndTime
	{
		get
		{
			return timeLimitShopEndTime_;
		}
		set
		{
			timeLimitShopEndTime_ = value;
		}
	}

	public static PhantomBattleActivityInfo Create()
	{
		return new PhantomBattleActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleActivityInfo(PhantomBattleActivityInfo other)
		: this()
	{
		phantomBattleChallengeInfos_ = other.phantomBattleChallengeInfos_.Clone();
		activityTasks_ = other.activityTasks_.Clone();
		phantomBattleMasterInfo_ = ((other.phantomBattleMasterInfo_ != null) ? other.phantomBattleMasterInfo_.Clone() : null);
		phantomBattleBadgeInfos_ = other.phantomBattleBadgeInfos_.Clone();
		phantomBattleBadgeRewardInfos_ = other.phantomBattleBadgeRewardInfos_.Clone();
		phantomBattleCardInfos_ = other.phantomBattleCardInfos_.Clone();
		phantomBattleCardRewardInfos_ = other.phantomBattleCardRewardInfos_.Clone();
		phantomBattleRoleInfos_ = other.phantomBattleRoleInfos_.Clone();
		phantomBattleCardGroupInfos_ = other.phantomBattleCardGroupInfos_.Clone();
		timeLimitShopEndTime_ = other.timeLimitShopEndTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleActivityInfo Clone()
	{
		return new PhantomBattleActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantomBattleChallengeInfos_.Equals(other.phantomBattleChallengeInfos_))
		{
			return false;
		}
		if (!activityTasks_.Equals(other.activityTasks_))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleMasterInfo, other.PhantomBattleMasterInfo))
		{
			return false;
		}
		if (!phantomBattleBadgeInfos_.Equals(other.phantomBattleBadgeInfos_))
		{
			return false;
		}
		if (!phantomBattleBadgeRewardInfos_.Equals(other.phantomBattleBadgeRewardInfos_))
		{
			return false;
		}
		if (!phantomBattleCardInfos_.Equals(other.phantomBattleCardInfos_))
		{
			return false;
		}
		if (!phantomBattleCardRewardInfos_.Equals(other.phantomBattleCardRewardInfos_))
		{
			return false;
		}
		if (!phantomBattleRoleInfos_.Equals(other.phantomBattleRoleInfos_))
		{
			return false;
		}
		if (!phantomBattleCardGroupInfos_.Equals(other.phantomBattleCardGroupInfos_))
		{
			return false;
		}
		if (TimeLimitShopEndTime != other.TimeLimitShopEndTime)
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
		num ^= ((object)phantomBattleChallengeInfos_).GetHashCode();
		num ^= ((object)activityTasks_).GetHashCode();
		if (phantomBattleMasterInfo_ != null)
		{
			num ^= PhantomBattleMasterInfo.GetHashCode();
		}
		num ^= ((object)phantomBattleBadgeInfos_).GetHashCode();
		num ^= ((object)phantomBattleBadgeRewardInfos_).GetHashCode();
		num ^= ((object)phantomBattleCardInfos_).GetHashCode();
		num ^= ((object)phantomBattleCardRewardInfos_).GetHashCode();
		num ^= ((object)phantomBattleRoleInfos_).GetHashCode();
		num ^= ((object)phantomBattleCardGroupInfos_).GetHashCode();
		if (TimeLimitShopEndTime != 0L)
		{
			num ^= TimeLimitShopEndTime.GetHashCode();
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
		phantomBattleChallengeInfos_.WriteTo(ref output, _repeated_phantomBattleChallengeInfos_codec);
		activityTasks_.WriteTo(ref output, _repeated_activityTasks_codec);
		if (phantomBattleMasterInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)PhantomBattleMasterInfo);
		}
		phantomBattleBadgeInfos_.WriteTo(ref output, _repeated_phantomBattleBadgeInfos_codec);
		phantomBattleBadgeRewardInfos_.WriteTo(ref output, _repeated_phantomBattleBadgeRewardInfos_codec);
		phantomBattleCardInfos_.WriteTo(ref output, _repeated_phantomBattleCardInfos_codec);
		phantomBattleCardRewardInfos_.WriteTo(ref output, _repeated_phantomBattleCardRewardInfos_codec);
		phantomBattleRoleInfos_.WriteTo(ref output, _repeated_phantomBattleRoleInfos_codec);
		phantomBattleCardGroupInfos_.WriteTo(ref output, _repeated_phantomBattleCardGroupInfos_codec);
		if (TimeLimitShopEndTime != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(TimeLimitShopEndTime);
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
		num += phantomBattleChallengeInfos_.CalculateSize(_repeated_phantomBattleChallengeInfos_codec);
		num += activityTasks_.CalculateSize(_repeated_activityTasks_codec);
		if (phantomBattleMasterInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleMasterInfo);
		}
		num += phantomBattleBadgeInfos_.CalculateSize(_repeated_phantomBattleBadgeInfos_codec);
		num += phantomBattleBadgeRewardInfos_.CalculateSize(_repeated_phantomBattleBadgeRewardInfos_codec);
		num += phantomBattleCardInfos_.CalculateSize(_repeated_phantomBattleCardInfos_codec);
		num += phantomBattleCardRewardInfos_.CalculateSize(_repeated_phantomBattleCardRewardInfos_codec);
		num += phantomBattleRoleInfos_.CalculateSize(_repeated_phantomBattleRoleInfos_codec);
		num += phantomBattleCardGroupInfos_.CalculateSize(_repeated_phantomBattleCardGroupInfos_codec);
		if (TimeLimitShopEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TimeLimitShopEndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleActivityInfo other)
	{
		if (other == null)
		{
			return;
		}
		phantomBattleChallengeInfos_.Add((IEnumerable<PhantomBattleChallengeInfo>)other.phantomBattleChallengeInfos_);
		activityTasks_.Add((IEnumerable<ActivityTask>)other.activityTasks_);
		if (other.phantomBattleMasterInfo_ != null)
		{
			if (phantomBattleMasterInfo_ == null)
			{
				PhantomBattleMasterInfo = new PhantomBattleMasterInfo();
			}
			PhantomBattleMasterInfo.MergeFrom(other.PhantomBattleMasterInfo);
		}
		phantomBattleBadgeInfos_.Add((IEnumerable<PhantomBattleBadgeInfo>)other.phantomBattleBadgeInfos_);
		phantomBattleBadgeRewardInfos_.Add((IEnumerable<PhantomBattleBadgeRewardInfo>)other.phantomBattleBadgeRewardInfos_);
		phantomBattleCardInfos_.Add((IEnumerable<PhantomBattleCardInfo>)other.phantomBattleCardInfos_);
		phantomBattleCardRewardInfos_.Add((IEnumerable<PhantomBattleCardRewardInfo>)other.phantomBattleCardRewardInfos_);
		phantomBattleRoleInfos_.Add((IEnumerable<PhantomBattleRoleInfo>)other.phantomBattleRoleInfos_);
		phantomBattleCardGroupInfos_.Add((IEnumerable<PhantomBattleCardGroupInfo>)other.phantomBattleCardGroupInfos_);
		if (other.TimeLimitShopEndTime != 0L)
		{
			TimeLimitShopEndTime = other.TimeLimitShopEndTime;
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
				phantomBattleChallengeInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleChallengeInfos_codec);
				break;
			case 18u:
				activityTasks_.AddEntriesFrom(ref input, _repeated_activityTasks_codec);
				break;
			case 26u:
				if (phantomBattleMasterInfo_ == null)
				{
					PhantomBattleMasterInfo = new PhantomBattleMasterInfo();
				}
				input.ReadMessage((IMessage)(object)PhantomBattleMasterInfo);
				break;
			case 34u:
				phantomBattleBadgeInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleBadgeInfos_codec);
				break;
			case 42u:
				phantomBattleBadgeRewardInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleBadgeRewardInfos_codec);
				break;
			case 50u:
				phantomBattleCardInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleCardInfos_codec);
				break;
			case 58u:
				phantomBattleCardRewardInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleCardRewardInfos_codec);
				break;
			case 66u:
				phantomBattleRoleInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleRoleInfos_codec);
				break;
			case 74u:
				phantomBattleCardGroupInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleCardGroupInfos_codec);
				break;
			case 80u:
				TimeLimitShopEndTime = input.ReadInt64();
				break;
			}
		}
	}
}
