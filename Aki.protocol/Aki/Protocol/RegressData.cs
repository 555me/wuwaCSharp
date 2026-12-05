using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RegressData : IMessage<RegressData>, IMessage, IEquatable<RegressData>, IDeepCloneable<RegressData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityTasksFieldNumber = 1;

	private static readonly FieldCodec<ActivityTask> _repeated_activityTasks_codec = FieldCodec.ForMessage<ActivityTask>(10u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> activityTasks_ = new RepeatedField<ActivityTask>();

	public const int SignRewardsFieldNumber = 2;

	private static readonly FieldCodec<ActivityTask> _repeated_signRewards_codec = FieldCodec.ForMessage<ActivityTask>(18u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> signRewards_ = new RepeatedField<ActivityTask>();

	public const int ScoreRewardsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_scoreRewards_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> scoreRewards_ = new RepeatedField<int>();

	public const int GradeIdFieldNumber = 4;

	private int gradeId_;

	public const int EndTimeFieldNumber = 6;

	private long endTime_;

	public const int NextRefreshTimeFieldNumber = 7;

	private long nextRefreshTime_;

	public const int BossDoubleCountFieldNumber = 8;

	private int bossDoubleCount_;

	public const int WeekDoubleCountFieldNumber = 9;

	private int weekDoubleCount_;

	public const int QuestionnaireFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_questionnaire_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> questionnaire_ = new RepeatedField<int>();

	public const int QuestionFieldNumber = 13;

	private static readonly FieldCodec<QuestionTask> _repeated_question_codec = FieldCodec.ForMessage<QuestionTask>(106u, QuestionTask.Parser);

	private readonly RepeatedField<QuestionTask> question_ = new RepeatedField<QuestionTask>();

	public const int BossDoubleUnLockFieldNumber = 11;

	private bool bossDoubleUnLock_;

	public const int WeekDoubleUnLockFieldNumber = 12;

	private bool weekDoubleUnLock_;

	public const int PayScoreRewardsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_payScoreRewards_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> payScoreRewards_ = new RepeatedField<int>();

	public const int DisposableRewardFieldNumber = 15;

	private bool disposableReward_;

	public const int RoleInfoFieldNumber = 16;

	private static readonly FieldCodec<NewTrialRoleInfo> _repeated_roleInfo_codec = FieldCodec.ForMessage<NewTrialRoleInfo>(130u, NewTrialRoleInfo.Parser);

	private readonly RepeatedField<NewTrialRoleInfo> roleInfo_ = new RepeatedField<NewTrialRoleInfo>();

	public const int PayRewardUnlockFieldNumber = 17;

	private bool payRewardUnlock_;

	public const int CurUseTrialRoleIdFieldNumber = 18;

	private int curUseTrialRoleId_;

	public const int CurUseRoleInfoFieldNumber = 19;

	private roleInfo curUseRoleInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> ActivityTasks => activityTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> SignRewards => signRewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ScoreRewards => scoreRewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GradeId
	{
		get
		{
			return gradeId_;
		}
		set
		{
			gradeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NextRefreshTime
	{
		get
		{
			return nextRefreshTime_;
		}
		set
		{
			nextRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BossDoubleCount
	{
		get
		{
			return bossDoubleCount_;
		}
		set
		{
			bossDoubleCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeekDoubleCount
	{
		get
		{
			return weekDoubleCount_;
		}
		set
		{
			weekDoubleCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Questionnaire => questionnaire_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<QuestionTask> Question => question_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BossDoubleUnLock
	{
		get
		{
			return bossDoubleUnLock_;
		}
		set
		{
			bossDoubleUnLock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool WeekDoubleUnLock
	{
		get
		{
			return weekDoubleUnLock_;
		}
		set
		{
			weekDoubleUnLock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PayScoreRewards => payScoreRewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DisposableReward
	{
		get
		{
			return disposableReward_;
		}
		set
		{
			disposableReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NewTrialRoleInfo> RoleInfo => roleInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PayRewardUnlock
	{
		get
		{
			return payRewardUnlock_;
		}
		set
		{
			payRewardUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurUseTrialRoleId
	{
		get
		{
			return curUseTrialRoleId_;
		}
		set
		{
			curUseTrialRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public roleInfo CurUseRoleInfo
	{
		get
		{
			return curUseRoleInfo_;
		}
		set
		{
			curUseRoleInfo_ = value;
		}
	}

	public static RegressData Create()
	{
		return new RegressData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegressData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegressData(RegressData other)
		: this()
	{
		activityTasks_ = other.activityTasks_.Clone();
		signRewards_ = other.signRewards_.Clone();
		scoreRewards_ = other.scoreRewards_.Clone();
		gradeId_ = other.gradeId_;
		endTime_ = other.endTime_;
		nextRefreshTime_ = other.nextRefreshTime_;
		bossDoubleCount_ = other.bossDoubleCount_;
		weekDoubleCount_ = other.weekDoubleCount_;
		questionnaire_ = other.questionnaire_.Clone();
		question_ = other.question_.Clone();
		bossDoubleUnLock_ = other.bossDoubleUnLock_;
		weekDoubleUnLock_ = other.weekDoubleUnLock_;
		payScoreRewards_ = other.payScoreRewards_.Clone();
		disposableReward_ = other.disposableReward_;
		roleInfo_ = other.roleInfo_.Clone();
		payRewardUnlock_ = other.payRewardUnlock_;
		curUseTrialRoleId_ = other.curUseTrialRoleId_;
		curUseRoleInfo_ = ((other.curUseRoleInfo_ != null) ? other.curUseRoleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegressData Clone()
	{
		return new RegressData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RegressData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RegressData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!activityTasks_.Equals(other.activityTasks_))
		{
			return false;
		}
		if (!signRewards_.Equals(other.signRewards_))
		{
			return false;
		}
		if (!scoreRewards_.Equals(other.scoreRewards_))
		{
			return false;
		}
		if (GradeId != other.GradeId)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (NextRefreshTime != other.NextRefreshTime)
		{
			return false;
		}
		if (BossDoubleCount != other.BossDoubleCount)
		{
			return false;
		}
		if (WeekDoubleCount != other.WeekDoubleCount)
		{
			return false;
		}
		if (!questionnaire_.Equals(other.questionnaire_))
		{
			return false;
		}
		if (!question_.Equals(other.question_))
		{
			return false;
		}
		if (BossDoubleUnLock != other.BossDoubleUnLock)
		{
			return false;
		}
		if (WeekDoubleUnLock != other.WeekDoubleUnLock)
		{
			return false;
		}
		if (!payScoreRewards_.Equals(other.payScoreRewards_))
		{
			return false;
		}
		if (DisposableReward != other.DisposableReward)
		{
			return false;
		}
		if (!roleInfo_.Equals(other.roleInfo_))
		{
			return false;
		}
		if (PayRewardUnlock != other.PayRewardUnlock)
		{
			return false;
		}
		if (CurUseTrialRoleId != other.CurUseTrialRoleId)
		{
			return false;
		}
		if (!object.Equals(CurUseRoleInfo, other.CurUseRoleInfo))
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
		num ^= ((object)activityTasks_).GetHashCode();
		num ^= ((object)signRewards_).GetHashCode();
		num ^= ((object)scoreRewards_).GetHashCode();
		if (GradeId != 0)
		{
			num ^= GradeId.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (NextRefreshTime != 0L)
		{
			num ^= NextRefreshTime.GetHashCode();
		}
		if (BossDoubleCount != 0)
		{
			num ^= BossDoubleCount.GetHashCode();
		}
		if (WeekDoubleCount != 0)
		{
			num ^= WeekDoubleCount.GetHashCode();
		}
		num ^= ((object)questionnaire_).GetHashCode();
		num ^= ((object)question_).GetHashCode();
		if (BossDoubleUnLock)
		{
			num ^= BossDoubleUnLock.GetHashCode();
		}
		if (WeekDoubleUnLock)
		{
			num ^= WeekDoubleUnLock.GetHashCode();
		}
		num ^= ((object)payScoreRewards_).GetHashCode();
		if (DisposableReward)
		{
			num ^= DisposableReward.GetHashCode();
		}
		num ^= ((object)roleInfo_).GetHashCode();
		if (PayRewardUnlock)
		{
			num ^= PayRewardUnlock.GetHashCode();
		}
		if (CurUseTrialRoleId != 0)
		{
			num ^= CurUseTrialRoleId.GetHashCode();
		}
		if (curUseRoleInfo_ != null)
		{
			num ^= CurUseRoleInfo.GetHashCode();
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
		activityTasks_.WriteTo(ref output, _repeated_activityTasks_codec);
		signRewards_.WriteTo(ref output, _repeated_signRewards_codec);
		scoreRewards_.WriteTo(ref output, _repeated_scoreRewards_codec);
		if (GradeId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(GradeId);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(EndTime);
		}
		if (NextRefreshTime != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(NextRefreshTime);
		}
		if (BossDoubleCount != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(BossDoubleCount);
		}
		if (WeekDoubleCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(WeekDoubleCount);
		}
		questionnaire_.WriteTo(ref output, _repeated_questionnaire_codec);
		if (BossDoubleUnLock)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(BossDoubleUnLock);
		}
		if (WeekDoubleUnLock)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(WeekDoubleUnLock);
		}
		question_.WriteTo(ref output, _repeated_question_codec);
		payScoreRewards_.WriteTo(ref output, _repeated_payScoreRewards_codec);
		if (DisposableReward)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(DisposableReward);
		}
		roleInfo_.WriteTo(ref output, _repeated_roleInfo_codec);
		if (PayRewardUnlock)
		{
			output.WriteRawTag((byte)136, (byte)1);
			output.WriteBool(PayRewardUnlock);
		}
		if (CurUseTrialRoleId != 0)
		{
			output.WriteRawTag((byte)144, (byte)1);
			output.WriteInt32(CurUseTrialRoleId);
		}
		if (curUseRoleInfo_ != null)
		{
			output.WriteRawTag((byte)154, (byte)1);
			output.WriteMessage((IMessage)(object)CurUseRoleInfo);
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
		num += activityTasks_.CalculateSize(_repeated_activityTasks_codec);
		num += signRewards_.CalculateSize(_repeated_signRewards_codec);
		num += scoreRewards_.CalculateSize(_repeated_scoreRewards_codec);
		if (GradeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GradeId);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (NextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextRefreshTime);
		}
		if (BossDoubleCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossDoubleCount);
		}
		if (WeekDoubleCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeekDoubleCount);
		}
		num += questionnaire_.CalculateSize(_repeated_questionnaire_codec);
		num += question_.CalculateSize(_repeated_question_codec);
		if (BossDoubleUnLock)
		{
			num += 2;
		}
		if (WeekDoubleUnLock)
		{
			num += 2;
		}
		num += payScoreRewards_.CalculateSize(_repeated_payScoreRewards_codec);
		if (DisposableReward)
		{
			num += 2;
		}
		num += roleInfo_.CalculateSize(_repeated_roleInfo_codec);
		if (PayRewardUnlock)
		{
			num += 3;
		}
		if (CurUseTrialRoleId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CurUseTrialRoleId);
		}
		if (curUseRoleInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CurUseRoleInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RegressData other)
	{
		if (other == null)
		{
			return;
		}
		activityTasks_.Add((IEnumerable<ActivityTask>)other.activityTasks_);
		signRewards_.Add((IEnumerable<ActivityTask>)other.signRewards_);
		scoreRewards_.Add((IEnumerable<int>)other.scoreRewards_);
		if (other.GradeId != 0)
		{
			GradeId = other.GradeId;
		}
		if (other.EndTime != 0L)
		{
			EndTime = other.EndTime;
		}
		if (other.NextRefreshTime != 0L)
		{
			NextRefreshTime = other.NextRefreshTime;
		}
		if (other.BossDoubleCount != 0)
		{
			BossDoubleCount = other.BossDoubleCount;
		}
		if (other.WeekDoubleCount != 0)
		{
			WeekDoubleCount = other.WeekDoubleCount;
		}
		questionnaire_.Add((IEnumerable<int>)other.questionnaire_);
		question_.Add((IEnumerable<QuestionTask>)other.question_);
		if (other.BossDoubleUnLock)
		{
			BossDoubleUnLock = other.BossDoubleUnLock;
		}
		if (other.WeekDoubleUnLock)
		{
			WeekDoubleUnLock = other.WeekDoubleUnLock;
		}
		payScoreRewards_.Add((IEnumerable<int>)other.payScoreRewards_);
		if (other.DisposableReward)
		{
			DisposableReward = other.DisposableReward;
		}
		roleInfo_.Add((IEnumerable<NewTrialRoleInfo>)other.roleInfo_);
		if (other.PayRewardUnlock)
		{
			PayRewardUnlock = other.PayRewardUnlock;
		}
		if (other.CurUseTrialRoleId != 0)
		{
			CurUseTrialRoleId = other.CurUseTrialRoleId;
		}
		if (other.curUseRoleInfo_ != null)
		{
			if (curUseRoleInfo_ == null)
			{
				CurUseRoleInfo = new roleInfo();
			}
			CurUseRoleInfo.MergeFrom(other.CurUseRoleInfo);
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
				activityTasks_.AddEntriesFrom(ref input, _repeated_activityTasks_codec);
				break;
			case 18u:
				signRewards_.AddEntriesFrom(ref input, _repeated_signRewards_codec);
				break;
			case 24u:
			case 26u:
				scoreRewards_.AddEntriesFrom(ref input, _repeated_scoreRewards_codec);
				break;
			case 32u:
				GradeId = input.ReadInt32();
				break;
			case 48u:
				EndTime = input.ReadInt64();
				break;
			case 56u:
				NextRefreshTime = input.ReadInt64();
				break;
			case 64u:
				BossDoubleCount = input.ReadInt32();
				break;
			case 72u:
				WeekDoubleCount = input.ReadInt32();
				break;
			case 80u:
			case 82u:
				questionnaire_.AddEntriesFrom(ref input, _repeated_questionnaire_codec);
				break;
			case 88u:
				BossDoubleUnLock = input.ReadBool();
				break;
			case 96u:
				WeekDoubleUnLock = input.ReadBool();
				break;
			case 106u:
				question_.AddEntriesFrom(ref input, _repeated_question_codec);
				break;
			case 112u:
			case 114u:
				payScoreRewards_.AddEntriesFrom(ref input, _repeated_payScoreRewards_codec);
				break;
			case 120u:
				DisposableReward = input.ReadBool();
				break;
			case 130u:
				roleInfo_.AddEntriesFrom(ref input, _repeated_roleInfo_codec);
				break;
			case 136u:
				PayRewardUnlock = input.ReadBool();
				break;
			case 144u:
				CurUseTrialRoleId = input.ReadInt32();
				break;
			case 154u:
				if (curUseRoleInfo_ == null)
				{
					CurUseRoleInfo = new roleInfo();
				}
				input.ReadMessage((IMessage)(object)CurUseRoleInfo);
				break;
			}
		}
	}
}
