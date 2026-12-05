using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerChallengeInfo : IMessage<RoleTowerChallengeInfo>, IMessage, IEquatable<RoleTowerChallengeInfo>, IDeepCloneable<RoleTowerChallengeInfo>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerChallengeInfo> _parser = new MessageParser<RoleTowerChallengeInfo>((Func<RoleTowerChallengeInfo>)(() => new RoleTowerChallengeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 1;

	private int challengeId_;

	public const int IsUnlockFieldNumber = 2;

	private bool isUnlock_;

	public const int UnlockTimeFieldNumber = 3;

	private long unlockTime_;

	public const int IsAllPassedFieldNumber = 4;

	private bool isAllPassed_;

	public const int HasSaveFieldNumber = 5;

	private bool hasSave_;

	public const int SaveBriefFieldNumber = 6;

	private RoleTowerChallengeSaveBrief saveBrief_;

	public const int BestRecordFieldNumber = 7;

	private RoleTowerBestRecord bestRecord_;

	public const int StageInfosFieldNumber = 8;

	private static readonly FieldCodec<RoleTowerStageInfo> _repeated_stageInfos_codec = FieldCodec.ForMessage<RoleTowerStageInfo>(66u, RoleTowerStageInfo.Parser);

	private readonly RepeatedField<RoleTowerStageInfo> stageInfos_ = new RepeatedField<RoleTowerStageInfo>();

	public const int RoleEnergyInfosFieldNumber = 9;

	private static readonly FieldCodec<RoleTowerRoleEnergyInfo> _repeated_roleEnergyInfos_codec = FieldCodec.ForMessage<RoleTowerRoleEnergyInfo>(74u, RoleTowerRoleEnergyInfo.Parser);

	private readonly RepeatedField<RoleTowerRoleEnergyInfo> roleEnergyInfos_ = new RepeatedField<RoleTowerRoleEnergyInfo>();

	public const int InitialTokensFieldNumber = 10;

	private static readonly Codec<int, int> _map_initialTokens_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 82u);

	private readonly MapField<int, int> initialTokens_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengeId
	{
		get
		{
			return challengeId_;
		}
		set
		{
			challengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUnlock
	{
		get
		{
			return isUnlock_;
		}
		set
		{
			isUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnlockTime
	{
		get
		{
			return unlockTime_;
		}
		set
		{
			unlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsAllPassed
	{
		get
		{
			return isAllPassed_;
		}
		set
		{
			isAllPassed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSave
	{
		get
		{
			return hasSave_;
		}
		set
		{
			hasSave_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSaveBrief SaveBrief
	{
		get
		{
			return saveBrief_;
		}
		set
		{
			saveBrief_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerBestRecord BestRecord
	{
		get
		{
			return bestRecord_;
		}
		set
		{
			bestRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerStageInfo> StageInfos => stageInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerRoleEnergyInfo> RoleEnergyInfos => roleEnergyInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> InitialTokens => initialTokens_;

	public static RoleTowerChallengeInfo Create()
	{
		return new RoleTowerChallengeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeInfo(RoleTowerChallengeInfo other)
		: this()
	{
		challengeId_ = other.challengeId_;
		isUnlock_ = other.isUnlock_;
		unlockTime_ = other.unlockTime_;
		isAllPassed_ = other.isAllPassed_;
		hasSave_ = other.hasSave_;
		saveBrief_ = ((other.saveBrief_ != null) ? other.saveBrief_.Clone() : null);
		bestRecord_ = ((other.bestRecord_ != null) ? other.bestRecord_.Clone() : null);
		stageInfos_ = other.stageInfos_.Clone();
		roleEnergyInfos_ = other.roleEnergyInfos_.Clone();
		initialTokens_ = other.initialTokens_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeInfo Clone()
	{
		return new RoleTowerChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerChallengeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerChallengeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (IsAllPassed != other.IsAllPassed)
		{
			return false;
		}
		if (HasSave != other.HasSave)
		{
			return false;
		}
		if (!object.Equals(SaveBrief, other.SaveBrief))
		{
			return false;
		}
		if (!object.Equals(BestRecord, other.BestRecord))
		{
			return false;
		}
		if (!stageInfos_.Equals(other.stageInfos_))
		{
			return false;
		}
		if (!roleEnergyInfos_.Equals(other.roleEnergyInfos_))
		{
			return false;
		}
		if (!InitialTokens.Equals(other.InitialTokens))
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (IsAllPassed)
		{
			num ^= IsAllPassed.GetHashCode();
		}
		if (HasSave)
		{
			num ^= HasSave.GetHashCode();
		}
		if (saveBrief_ != null)
		{
			num ^= SaveBrief.GetHashCode();
		}
		if (bestRecord_ != null)
		{
			num ^= BestRecord.GetHashCode();
		}
		num ^= ((object)stageInfos_).GetHashCode();
		num ^= ((object)roleEnergyInfos_).GetHashCode();
		num ^= ((object)InitialTokens).GetHashCode();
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
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ChallengeId);
		}
		if (IsUnlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsUnlock);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(UnlockTime);
		}
		if (IsAllPassed)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsAllPassed);
		}
		if (HasSave)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(HasSave);
		}
		if (saveBrief_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)SaveBrief);
		}
		if (bestRecord_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)BestRecord);
		}
		stageInfos_.WriteTo(ref output, _repeated_stageInfos_codec);
		roleEnergyInfos_.WriteTo(ref output, _repeated_roleEnergyInfos_codec);
		initialTokens_.WriteTo(ref output, _map_initialTokens_codec);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (IsUnlock)
		{
			num += 2;
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (IsAllPassed)
		{
			num += 2;
		}
		if (HasSave)
		{
			num += 2;
		}
		if (saveBrief_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SaveBrief);
		}
		if (bestRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BestRecord);
		}
		num += stageInfos_.CalculateSize(_repeated_stageInfos_codec);
		num += roleEnergyInfos_.CalculateSize(_repeated_roleEnergyInfos_codec);
		num += initialTokens_.CalculateSize(_map_initialTokens_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerChallengeInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ChallengeId != 0)
		{
			ChallengeId = other.ChallengeId;
		}
		if (other.IsUnlock)
		{
			IsUnlock = other.IsUnlock;
		}
		if (other.UnlockTime != 0L)
		{
			UnlockTime = other.UnlockTime;
		}
		if (other.IsAllPassed)
		{
			IsAllPassed = other.IsAllPassed;
		}
		if (other.HasSave)
		{
			HasSave = other.HasSave;
		}
		if (other.saveBrief_ != null)
		{
			if (saveBrief_ == null)
			{
				SaveBrief = new RoleTowerChallengeSaveBrief();
			}
			SaveBrief.MergeFrom(other.SaveBrief);
		}
		if (other.bestRecord_ != null)
		{
			if (bestRecord_ == null)
			{
				BestRecord = new RoleTowerBestRecord();
			}
			BestRecord.MergeFrom(other.BestRecord);
		}
		stageInfos_.Add((IEnumerable<RoleTowerStageInfo>)other.stageInfos_);
		roleEnergyInfos_.Add((IEnumerable<RoleTowerRoleEnergyInfo>)other.roleEnergyInfos_);
		initialTokens_.MergeFrom((IDictionary<int, int>)other.initialTokens_);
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
			case 8u:
				ChallengeId = input.ReadInt32();
				break;
			case 16u:
				IsUnlock = input.ReadBool();
				break;
			case 24u:
				UnlockTime = input.ReadInt64();
				break;
			case 32u:
				IsAllPassed = input.ReadBool();
				break;
			case 40u:
				HasSave = input.ReadBool();
				break;
			case 50u:
				if (saveBrief_ == null)
				{
					SaveBrief = new RoleTowerChallengeSaveBrief();
				}
				input.ReadMessage((IMessage)(object)SaveBrief);
				break;
			case 58u:
				if (bestRecord_ == null)
				{
					BestRecord = new RoleTowerBestRecord();
				}
				input.ReadMessage((IMessage)(object)BestRecord);
				break;
			case 66u:
				stageInfos_.AddEntriesFrom(ref input, _repeated_stageInfos_codec);
				break;
			case 74u:
				roleEnergyInfos_.AddEntriesFrom(ref input, _repeated_roleEnergyInfos_codec);
				break;
			case 82u:
				initialTokens_.AddEntriesFrom(ref input, _map_initialTokens_codec);
				break;
			}
		}
	}
}
