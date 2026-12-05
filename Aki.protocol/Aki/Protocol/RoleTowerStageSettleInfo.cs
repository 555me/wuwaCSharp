using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerStageSettleInfo : IMessage<RoleTowerStageSettleInfo>, IMessage, IEquatable<RoleTowerStageSettleInfo>, IDeepCloneable<RoleTowerStageSettleInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 1;

	private int challengeId_;

	public const int StageIdFieldNumber = 2;

	private int stageId_;

	public const int StageRecordFieldNumber = 3;

	private RoleTowerStageRecord stageRecord_;

	public const int GainTokensFieldNumber = 4;

	private static readonly FieldCodec<RoleTowerTokenCount> _repeated_gainTokens_codec = FieldCodec.ForMessage<RoleTowerTokenCount>(34u, RoleTowerTokenCount.Parser);

	private readonly RepeatedField<RoleTowerTokenCount> gainTokens_ = new RepeatedField<RoleTowerTokenCount>();

	public const int AssistRolesFieldNumber = 5;

	private static readonly FieldCodec<RoleTowerAssistRoleInfo> _repeated_assistRoles_codec = FieldCodec.ForMessage<RoleTowerAssistRoleInfo>(42u, RoleTowerAssistRoleInfo.Parser);

	private readonly RepeatedField<RoleTowerAssistRoleInfo> assistRoles_ = new RepeatedField<RoleTowerAssistRoleInfo>();

	public const int BeforeTeamStarFieldNumber = 6;

	private int beforeTeamStar_;

	public const int AfterTeamStarFieldNumber = 7;

	private int afterTeamStar_;

	public const int PhantomExpFieldNumber = 8;

	private int phantomExp_;

	public const int BeforePhantomLevelFieldNumber = 9;

	private int beforePhantomLevel_;

	public const int AfterPhantomLevelFieldNumber = 10;

	private int afterPhantomLevel_;

	public const int CurPhantomExpFieldNumber = 11;

	private int curPhantomExp_;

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
	public int StageId
	{
		get
		{
			return stageId_;
		}
		set
		{
			stageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageRecord StageRecord
	{
		get
		{
			return stageRecord_;
		}
		set
		{
			stageRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerTokenCount> GainTokens => gainTokens_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerAssistRoleInfo> AssistRoles => assistRoles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BeforeTeamStar
	{
		get
		{
			return beforeTeamStar_;
		}
		set
		{
			beforeTeamStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AfterTeamStar
	{
		get
		{
			return afterTeamStar_;
		}
		set
		{
			afterTeamStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomExp
	{
		get
		{
			return phantomExp_;
		}
		set
		{
			phantomExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BeforePhantomLevel
	{
		get
		{
			return beforePhantomLevel_;
		}
		set
		{
			beforePhantomLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AfterPhantomLevel
	{
		get
		{
			return afterPhantomLevel_;
		}
		set
		{
			afterPhantomLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurPhantomExp
	{
		get
		{
			return curPhantomExp_;
		}
		set
		{
			curPhantomExp_ = value;
		}
	}

	public static RoleTowerStageSettleInfo Create()
	{
		return new RoleTowerStageSettleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageSettleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageSettleInfo(RoleTowerStageSettleInfo other)
		: this()
	{
		challengeId_ = other.challengeId_;
		stageId_ = other.stageId_;
		stageRecord_ = ((other.stageRecord_ != null) ? other.stageRecord_.Clone() : null);
		gainTokens_ = other.gainTokens_.Clone();
		assistRoles_ = other.assistRoles_.Clone();
		beforeTeamStar_ = other.beforeTeamStar_;
		afterTeamStar_ = other.afterTeamStar_;
		phantomExp_ = other.phantomExp_;
		beforePhantomLevel_ = other.beforePhantomLevel_;
		afterPhantomLevel_ = other.afterPhantomLevel_;
		curPhantomExp_ = other.curPhantomExp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageSettleInfo Clone()
	{
		return new RoleTowerStageSettleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerStageSettleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerStageSettleInfo other)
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
		if (StageId != other.StageId)
		{
			return false;
		}
		if (!object.Equals(StageRecord, other.StageRecord))
		{
			return false;
		}
		if (!gainTokens_.Equals(other.gainTokens_))
		{
			return false;
		}
		if (!assistRoles_.Equals(other.assistRoles_))
		{
			return false;
		}
		if (BeforeTeamStar != other.BeforeTeamStar)
		{
			return false;
		}
		if (AfterTeamStar != other.AfterTeamStar)
		{
			return false;
		}
		if (PhantomExp != other.PhantomExp)
		{
			return false;
		}
		if (BeforePhantomLevel != other.BeforePhantomLevel)
		{
			return false;
		}
		if (AfterPhantomLevel != other.AfterPhantomLevel)
		{
			return false;
		}
		if (CurPhantomExp != other.CurPhantomExp)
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
		if (StageId != 0)
		{
			num ^= StageId.GetHashCode();
		}
		if (stageRecord_ != null)
		{
			num ^= StageRecord.GetHashCode();
		}
		num ^= ((object)gainTokens_).GetHashCode();
		num ^= ((object)assistRoles_).GetHashCode();
		if (BeforeTeamStar != 0)
		{
			num ^= BeforeTeamStar.GetHashCode();
		}
		if (AfterTeamStar != 0)
		{
			num ^= AfterTeamStar.GetHashCode();
		}
		if (PhantomExp != 0)
		{
			num ^= PhantomExp.GetHashCode();
		}
		if (BeforePhantomLevel != 0)
		{
			num ^= BeforePhantomLevel.GetHashCode();
		}
		if (AfterPhantomLevel != 0)
		{
			num ^= AfterPhantomLevel.GetHashCode();
		}
		if (CurPhantomExp != 0)
		{
			num ^= CurPhantomExp.GetHashCode();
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
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ChallengeId);
		}
		if (StageId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(StageId);
		}
		if (stageRecord_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)StageRecord);
		}
		gainTokens_.WriteTo(ref output, _repeated_gainTokens_codec);
		assistRoles_.WriteTo(ref output, _repeated_assistRoles_codec);
		if (BeforeTeamStar != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(BeforeTeamStar);
		}
		if (AfterTeamStar != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(AfterTeamStar);
		}
		if (PhantomExp != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(PhantomExp);
		}
		if (BeforePhantomLevel != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(BeforePhantomLevel);
		}
		if (AfterPhantomLevel != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(AfterPhantomLevel);
		}
		if (CurPhantomExp != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(CurPhantomExp);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (StageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageId);
		}
		if (stageRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StageRecord);
		}
		num += gainTokens_.CalculateSize(_repeated_gainTokens_codec);
		num += assistRoles_.CalculateSize(_repeated_assistRoles_codec);
		if (BeforeTeamStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeforeTeamStar);
		}
		if (AfterTeamStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AfterTeamStar);
		}
		if (PhantomExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomExp);
		}
		if (BeforePhantomLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeforePhantomLevel);
		}
		if (AfterPhantomLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AfterPhantomLevel);
		}
		if (CurPhantomExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurPhantomExp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerStageSettleInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ChallengeId != 0)
		{
			ChallengeId = other.ChallengeId;
		}
		if (other.StageId != 0)
		{
			StageId = other.StageId;
		}
		if (other.stageRecord_ != null)
		{
			if (stageRecord_ == null)
			{
				StageRecord = new RoleTowerStageRecord();
			}
			StageRecord.MergeFrom(other.StageRecord);
		}
		gainTokens_.Add((IEnumerable<RoleTowerTokenCount>)other.gainTokens_);
		assistRoles_.Add((IEnumerable<RoleTowerAssistRoleInfo>)other.assistRoles_);
		if (other.BeforeTeamStar != 0)
		{
			BeforeTeamStar = other.BeforeTeamStar;
		}
		if (other.AfterTeamStar != 0)
		{
			AfterTeamStar = other.AfterTeamStar;
		}
		if (other.PhantomExp != 0)
		{
			PhantomExp = other.PhantomExp;
		}
		if (other.BeforePhantomLevel != 0)
		{
			BeforePhantomLevel = other.BeforePhantomLevel;
		}
		if (other.AfterPhantomLevel != 0)
		{
			AfterPhantomLevel = other.AfterPhantomLevel;
		}
		if (other.CurPhantomExp != 0)
		{
			CurPhantomExp = other.CurPhantomExp;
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
			case 8u:
				ChallengeId = input.ReadInt32();
				break;
			case 16u:
				StageId = input.ReadInt32();
				break;
			case 26u:
				if (stageRecord_ == null)
				{
					StageRecord = new RoleTowerStageRecord();
				}
				input.ReadMessage((IMessage)(object)StageRecord);
				break;
			case 34u:
				gainTokens_.AddEntriesFrom(ref input, _repeated_gainTokens_codec);
				break;
			case 42u:
				assistRoles_.AddEntriesFrom(ref input, _repeated_assistRoles_codec);
				break;
			case 48u:
				BeforeTeamStar = input.ReadInt32();
				break;
			case 56u:
				AfterTeamStar = input.ReadInt32();
				break;
			case 64u:
				PhantomExp = input.ReadInt32();
				break;
			case 72u:
				BeforePhantomLevel = input.ReadInt32();
				break;
			case 80u:
				AfterPhantomLevel = input.ReadInt32();
				break;
			case 88u:
				CurPhantomExp = input.ReadInt32();
				break;
			}
		}
	}
}
