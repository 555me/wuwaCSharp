using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CiacconaActivityPbData : IMessage<CiacconaActivityPbData>, IMessage, IEquatable<CiacconaActivityPbData>, IDeepCloneable<CiacconaActivityPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChapterDatasFieldNumber = 1;

	private static readonly FieldCodec<CiacconaChapterPbData> _repeated_chapterDatas_codec = FieldCodec.ForMessage<CiacconaChapterPbData>(10u, CiacconaChapterPbData.Parser);

	private readonly RepeatedField<CiacconaChapterPbData> chapterDatas_ = new RepeatedField<CiacconaChapterPbData>();

	public const int ScheduleRewardDatasFieldNumber = 2;

	private static readonly FieldCodec<CiacconaScheduleRewardPbData> _repeated_scheduleRewardDatas_codec = FieldCodec.ForMessage<CiacconaScheduleRewardPbData>(18u, CiacconaScheduleRewardPbData.Parser);

	private readonly RepeatedField<CiacconaScheduleRewardPbData> scheduleRewardDatas_ = new RepeatedField<CiacconaScheduleRewardPbData>();

	public const int ActivityResultDatasFieldNumber = 3;

	private static readonly FieldCodec<CiacconaActivityResultPbData> _repeated_activityResultDatas_codec = FieldCodec.ForMessage<CiacconaActivityResultPbData>(26u, CiacconaActivityResultPbData.Parser);

	private readonly RepeatedField<CiacconaActivityResultPbData> activityResultDatas_ = new RepeatedField<CiacconaActivityResultPbData>();

	public const int InspirationDataFieldNumber = 4;

	private CiacconaInspirationPbData inspirationData_;

	public const int State1UnlockFieldNumber = 5;

	private bool state1Unlock_;

	public const int State2UnlockFieldNumber = 6;

	private bool state2Unlock_;

	public const int LimitedStartTimeFieldNumber = 7;

	private long limitedStartTime_;

	public const int LimitedEndTimeFieldNumber = 8;

	private long limitedEndTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CiacconaChapterPbData> ChapterDatas => chapterDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CiacconaScheduleRewardPbData> ScheduleRewardDatas => scheduleRewardDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CiacconaActivityResultPbData> ActivityResultDatas => activityResultDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaInspirationPbData InspirationData
	{
		get
		{
			return inspirationData_;
		}
		set
		{
			inspirationData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool State1Unlock
	{
		get
		{
			return state1Unlock_;
		}
		set
		{
			state1Unlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool State2Unlock
	{
		get
		{
			return state2Unlock_;
		}
		set
		{
			state2Unlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitedStartTime
	{
		get
		{
			return limitedStartTime_;
		}
		set
		{
			limitedStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitedEndTime
	{
		get
		{
			return limitedEndTime_;
		}
		set
		{
			limitedEndTime_ = value;
		}
	}

	public static CiacconaActivityPbData Create()
	{
		return new CiacconaActivityPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaActivityPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaActivityPbData(CiacconaActivityPbData other)
		: this()
	{
		chapterDatas_ = other.chapterDatas_.Clone();
		scheduleRewardDatas_ = other.scheduleRewardDatas_.Clone();
		activityResultDatas_ = other.activityResultDatas_.Clone();
		inspirationData_ = ((other.inspirationData_ != null) ? other.inspirationData_.Clone() : null);
		state1Unlock_ = other.state1Unlock_;
		state2Unlock_ = other.state2Unlock_;
		limitedStartTime_ = other.limitedStartTime_;
		limitedEndTime_ = other.limitedEndTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaActivityPbData Clone()
	{
		return new CiacconaActivityPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CiacconaActivityPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CiacconaActivityPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!chapterDatas_.Equals(other.chapterDatas_))
		{
			return false;
		}
		if (!scheduleRewardDatas_.Equals(other.scheduleRewardDatas_))
		{
			return false;
		}
		if (!activityResultDatas_.Equals(other.activityResultDatas_))
		{
			return false;
		}
		if (!object.Equals(InspirationData, other.InspirationData))
		{
			return false;
		}
		if (State1Unlock != other.State1Unlock)
		{
			return false;
		}
		if (State2Unlock != other.State2Unlock)
		{
			return false;
		}
		if (LimitedStartTime != other.LimitedStartTime)
		{
			return false;
		}
		if (LimitedEndTime != other.LimitedEndTime)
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
		num ^= ((object)chapterDatas_).GetHashCode();
		num ^= ((object)scheduleRewardDatas_).GetHashCode();
		num ^= ((object)activityResultDatas_).GetHashCode();
		if (inspirationData_ != null)
		{
			num ^= InspirationData.GetHashCode();
		}
		if (State1Unlock)
		{
			num ^= State1Unlock.GetHashCode();
		}
		if (State2Unlock)
		{
			num ^= State2Unlock.GetHashCode();
		}
		if (LimitedStartTime != 0L)
		{
			num ^= LimitedStartTime.GetHashCode();
		}
		if (LimitedEndTime != 0L)
		{
			num ^= LimitedEndTime.GetHashCode();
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
		chapterDatas_.WriteTo(ref output, _repeated_chapterDatas_codec);
		scheduleRewardDatas_.WriteTo(ref output, _repeated_scheduleRewardDatas_codec);
		activityResultDatas_.WriteTo(ref output, _repeated_activityResultDatas_codec);
		if (inspirationData_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)InspirationData);
		}
		if (State1Unlock)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(State1Unlock);
		}
		if (State2Unlock)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(State2Unlock);
		}
		if (LimitedStartTime != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(LimitedStartTime);
		}
		if (LimitedEndTime != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(LimitedEndTime);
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
		num += chapterDatas_.CalculateSize(_repeated_chapterDatas_codec);
		num += scheduleRewardDatas_.CalculateSize(_repeated_scheduleRewardDatas_codec);
		num += activityResultDatas_.CalculateSize(_repeated_activityResultDatas_codec);
		if (inspirationData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InspirationData);
		}
		if (State1Unlock)
		{
			num += 2;
		}
		if (State2Unlock)
		{
			num += 2;
		}
		if (LimitedStartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitedStartTime);
		}
		if (LimitedEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitedEndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CiacconaActivityPbData other)
	{
		if (other == null)
		{
			return;
		}
		chapterDatas_.Add((IEnumerable<CiacconaChapterPbData>)other.chapterDatas_);
		scheduleRewardDatas_.Add((IEnumerable<CiacconaScheduleRewardPbData>)other.scheduleRewardDatas_);
		activityResultDatas_.Add((IEnumerable<CiacconaActivityResultPbData>)other.activityResultDatas_);
		if (other.inspirationData_ != null)
		{
			if (inspirationData_ == null)
			{
				InspirationData = new CiacconaInspirationPbData();
			}
			InspirationData.MergeFrom(other.InspirationData);
		}
		if (other.State1Unlock)
		{
			State1Unlock = other.State1Unlock;
		}
		if (other.State2Unlock)
		{
			State2Unlock = other.State2Unlock;
		}
		if (other.LimitedStartTime != 0L)
		{
			LimitedStartTime = other.LimitedStartTime;
		}
		if (other.LimitedEndTime != 0L)
		{
			LimitedEndTime = other.LimitedEndTime;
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
				chapterDatas_.AddEntriesFrom(ref input, _repeated_chapterDatas_codec);
				break;
			case 18u:
				scheduleRewardDatas_.AddEntriesFrom(ref input, _repeated_scheduleRewardDatas_codec);
				break;
			case 26u:
				activityResultDatas_.AddEntriesFrom(ref input, _repeated_activityResultDatas_codec);
				break;
			case 34u:
				if (inspirationData_ == null)
				{
					InspirationData = new CiacconaInspirationPbData();
				}
				input.ReadMessage((IMessage)(object)InspirationData);
				break;
			case 40u:
				State1Unlock = input.ReadBool();
				break;
			case 48u:
				State2Unlock = input.ReadBool();
				break;
			case 56u:
				LimitedStartTime = input.ReadInt64();
				break;
			case 64u:
				LimitedEndTime = input.ReadInt64();
				break;
			}
		}
	}
}
