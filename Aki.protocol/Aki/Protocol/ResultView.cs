using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ResultView : IMessage<ResultView>, IMessage, IEquatable<ResultView>, IDeepCloneable<ResultView>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SurvivorsGainDatasFieldNumber = 1;

	private static readonly FieldCodec<SurvivorsGainData> _repeated_survivorsGainDatas_codec = FieldCodec.ForMessage<SurvivorsGainData>(10u, SurvivorsGainData.Parser);

	private readonly RepeatedField<SurvivorsGainData> survivorsGainDatas_ = new RepeatedField<SurvivorsGainData>();

	public const int CostTimeFieldNumber = 2;

	private long costTime_;

	public const int WeaponMaxCountFieldNumber = 3;

	private int weaponMaxCount_;

	public const int WaveIdFieldNumber = 4;

	private int waveId_;

	public const int LevelIdFieldNumber = 5;

	private int levelId_;

	public const int InfiniteModeFieldNumber = 6;

	private bool infiniteMode_;

	public const int PointSkillFieldNumber = 7;

	private int pointSkill_;

	public const int IsFinishCondFieldNumber = 8;

	private bool isFinishCond_;

	public const int KillMonsterCountFieldNumber = 9;

	private int killMonsterCount_;

	public const int ReasonFieldNumber = 10;

	private int reason_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SurvivorsGainData> SurvivorsGainDatas => survivorsGainDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CostTime
	{
		get
		{
			return costTime_;
		}
		set
		{
			costTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponMaxCount
	{
		get
		{
			return weaponMaxCount_;
		}
		set
		{
			weaponMaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WaveId
	{
		get
		{
			return waveId_;
		}
		set
		{
			waveId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool InfiniteMode
	{
		get
		{
			return infiniteMode_;
		}
		set
		{
			infiniteMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PointSkill
	{
		get
		{
			return pointSkill_;
		}
		set
		{
			pointSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFinishCond
	{
		get
		{
			return isFinishCond_;
		}
		set
		{
			isFinishCond_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KillMonsterCount
	{
		get
		{
			return killMonsterCount_;
		}
		set
		{
			killMonsterCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	public static ResultView Create()
	{
		return new ResultView();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResultView()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResultView(ResultView other)
		: this()
	{
		survivorsGainDatas_ = other.survivorsGainDatas_.Clone();
		costTime_ = other.costTime_;
		weaponMaxCount_ = other.weaponMaxCount_;
		waveId_ = other.waveId_;
		levelId_ = other.levelId_;
		infiniteMode_ = other.infiniteMode_;
		pointSkill_ = other.pointSkill_;
		isFinishCond_ = other.isFinishCond_;
		killMonsterCount_ = other.killMonsterCount_;
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResultView Clone()
	{
		return new ResultView(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ResultView);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ResultView other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!survivorsGainDatas_.Equals(other.survivorsGainDatas_))
		{
			return false;
		}
		if (CostTime != other.CostTime)
		{
			return false;
		}
		if (WeaponMaxCount != other.WeaponMaxCount)
		{
			return false;
		}
		if (WaveId != other.WaveId)
		{
			return false;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (InfiniteMode != other.InfiniteMode)
		{
			return false;
		}
		if (PointSkill != other.PointSkill)
		{
			return false;
		}
		if (IsFinishCond != other.IsFinishCond)
		{
			return false;
		}
		if (KillMonsterCount != other.KillMonsterCount)
		{
			return false;
		}
		if (Reason != other.Reason)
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
		num ^= ((object)survivorsGainDatas_).GetHashCode();
		if (CostTime != 0L)
		{
			num ^= CostTime.GetHashCode();
		}
		if (WeaponMaxCount != 0)
		{
			num ^= WeaponMaxCount.GetHashCode();
		}
		if (WaveId != 0)
		{
			num ^= WaveId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (InfiniteMode)
		{
			num ^= InfiniteMode.GetHashCode();
		}
		if (PointSkill != 0)
		{
			num ^= PointSkill.GetHashCode();
		}
		if (IsFinishCond)
		{
			num ^= IsFinishCond.GetHashCode();
		}
		if (KillMonsterCount != 0)
		{
			num ^= KillMonsterCount.GetHashCode();
		}
		if (Reason != 0)
		{
			num ^= Reason.GetHashCode();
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
		survivorsGainDatas_.WriteTo(ref output, _repeated_survivorsGainDatas_codec);
		if (CostTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(CostTime);
		}
		if (WeaponMaxCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(WeaponMaxCount);
		}
		if (WaveId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(WaveId);
		}
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(LevelId);
		}
		if (InfiniteMode)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(InfiniteMode);
		}
		if (PointSkill != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(PointSkill);
		}
		if (IsFinishCond)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsFinishCond);
		}
		if (KillMonsterCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(KillMonsterCount);
		}
		if (Reason != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(Reason);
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
		num += survivorsGainDatas_.CalculateSize(_repeated_survivorsGainDatas_codec);
		if (CostTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CostTime);
		}
		if (WeaponMaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponMaxCount);
		}
		if (WaveId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (InfiniteMode)
		{
			num += 2;
		}
		if (PointSkill != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PointSkill);
		}
		if (IsFinishCond)
		{
			num += 2;
		}
		if (KillMonsterCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillMonsterCount);
		}
		if (Reason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ResultView other)
	{
		if (other != null)
		{
			survivorsGainDatas_.Add((IEnumerable<SurvivorsGainData>)other.survivorsGainDatas_);
			if (other.CostTime != 0L)
			{
				CostTime = other.CostTime;
			}
			if (other.WeaponMaxCount != 0)
			{
				WeaponMaxCount = other.WeaponMaxCount;
			}
			if (other.WaveId != 0)
			{
				WaveId = other.WaveId;
			}
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.InfiniteMode)
			{
				InfiniteMode = other.InfiniteMode;
			}
			if (other.PointSkill != 0)
			{
				PointSkill = other.PointSkill;
			}
			if (other.IsFinishCond)
			{
				IsFinishCond = other.IsFinishCond;
			}
			if (other.KillMonsterCount != 0)
			{
				KillMonsterCount = other.KillMonsterCount;
			}
			if (other.Reason != 0)
			{
				Reason = other.Reason;
			}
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
				survivorsGainDatas_.AddEntriesFrom(ref input, _repeated_survivorsGainDatas_codec);
				break;
			case 16u:
				CostTime = input.ReadInt64();
				break;
			case 24u:
				WeaponMaxCount = input.ReadInt32();
				break;
			case 32u:
				WaveId = input.ReadInt32();
				break;
			case 40u:
				LevelId = input.ReadInt32();
				break;
			case 48u:
				InfiniteMode = input.ReadBool();
				break;
			case 56u:
				PointSkill = input.ReadInt32();
				break;
			case 64u:
				IsFinishCond = input.ReadBool();
				break;
			case 72u:
				KillMonsterCount = input.ReadInt32();
				break;
			case 80u:
				Reason = input.ReadInt32();
				break;
			}
		}
	}
}
