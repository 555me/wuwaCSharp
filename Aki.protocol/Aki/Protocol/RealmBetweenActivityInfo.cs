using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RealmBetweenActivityInfo : IMessage<RealmBetweenActivityInfo>, IMessage, IEquatable<RealmBetweenActivityInfo>, IDeepCloneable<RealmBetweenActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityTasksFieldNumber = 1;

	private static readonly FieldCodec<ConditionTask> _repeated_activityTasks_codec = FieldCodec.ForMessage<ConditionTask>(10u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> activityTasks_ = new RepeatedField<ConditionTask>();

	public const int MonsterGainFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_monsterGain_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> monsterGain_ = new RepeatedField<int>();

	public const int GetFullRewardFieldNumber = 3;

	private bool getFullReward_;

	public const int RealmBetweenLevelFieldNumber = 4;

	private int realmBetweenLevel_;

	public const int UnLockAreasFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_unLockAreas_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> unLockAreas_ = new RepeatedField<int>();

	public const int SoarLevelsFieldNumber = 6;

	private static readonly FieldCodec<RealmBetweenMotorcycleInfo> _repeated_soarLevels_codec = FieldCodec.ForMessage<RealmBetweenMotorcycleInfo>(50u, RealmBetweenMotorcycleInfo.Parser);

	private readonly RepeatedField<RealmBetweenMotorcycleInfo> soarLevels_ = new RepeatedField<RealmBetweenMotorcycleInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> ActivityTasks => activityTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MonsterGain => monsterGain_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GetFullReward
	{
		get
		{
			return getFullReward_;
		}
		set
		{
			getFullReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RealmBetweenLevel
	{
		get
		{
			return realmBetweenLevel_;
		}
		set
		{
			realmBetweenLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnLockAreas => unLockAreas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RealmBetweenMotorcycleInfo> SoarLevels => soarLevels_;

	public static RealmBetweenActivityInfo Create()
	{
		return new RealmBetweenActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RealmBetweenActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RealmBetweenActivityInfo(RealmBetweenActivityInfo other)
		: this()
	{
		activityTasks_ = other.activityTasks_.Clone();
		monsterGain_ = other.monsterGain_.Clone();
		getFullReward_ = other.getFullReward_;
		realmBetweenLevel_ = other.realmBetweenLevel_;
		unLockAreas_ = other.unLockAreas_.Clone();
		soarLevels_ = other.soarLevels_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RealmBetweenActivityInfo Clone()
	{
		return new RealmBetweenActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RealmBetweenActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RealmBetweenActivityInfo other)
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
		if (!monsterGain_.Equals(other.monsterGain_))
		{
			return false;
		}
		if (GetFullReward != other.GetFullReward)
		{
			return false;
		}
		if (RealmBetweenLevel != other.RealmBetweenLevel)
		{
			return false;
		}
		if (!unLockAreas_.Equals(other.unLockAreas_))
		{
			return false;
		}
		if (!soarLevels_.Equals(other.soarLevels_))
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
		num ^= ((object)monsterGain_).GetHashCode();
		if (GetFullReward)
		{
			num ^= GetFullReward.GetHashCode();
		}
		if (RealmBetweenLevel != 0)
		{
			num ^= RealmBetweenLevel.GetHashCode();
		}
		num ^= ((object)unLockAreas_).GetHashCode();
		num ^= ((object)soarLevels_).GetHashCode();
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
		monsterGain_.WriteTo(ref output, _repeated_monsterGain_codec);
		if (GetFullReward)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(GetFullReward);
		}
		if (RealmBetweenLevel != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RealmBetweenLevel);
		}
		unLockAreas_.WriteTo(ref output, _repeated_unLockAreas_codec);
		soarLevels_.WriteTo(ref output, _repeated_soarLevels_codec);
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
		num += monsterGain_.CalculateSize(_repeated_monsterGain_codec);
		if (GetFullReward)
		{
			num += 2;
		}
		if (RealmBetweenLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RealmBetweenLevel);
		}
		num += unLockAreas_.CalculateSize(_repeated_unLockAreas_codec);
		num += soarLevels_.CalculateSize(_repeated_soarLevels_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RealmBetweenActivityInfo other)
	{
		if (other != null)
		{
			activityTasks_.Add((IEnumerable<ConditionTask>)other.activityTasks_);
			monsterGain_.Add((IEnumerable<int>)other.monsterGain_);
			if (other.GetFullReward)
			{
				GetFullReward = other.GetFullReward;
			}
			if (other.RealmBetweenLevel != 0)
			{
				RealmBetweenLevel = other.RealmBetweenLevel;
			}
			unLockAreas_.Add((IEnumerable<int>)other.unLockAreas_);
			soarLevels_.Add((IEnumerable<RealmBetweenMotorcycleInfo>)other.soarLevels_);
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
				activityTasks_.AddEntriesFrom(ref input, _repeated_activityTasks_codec);
				break;
			case 16u:
			case 18u:
				monsterGain_.AddEntriesFrom(ref input, _repeated_monsterGain_codec);
				break;
			case 24u:
				GetFullReward = input.ReadBool();
				break;
			case 32u:
				RealmBetweenLevel = input.ReadInt32();
				break;
			case 40u:
			case 42u:
				unLockAreas_.AddEntriesFrom(ref input, _repeated_unLockAreas_codec);
				break;
			case 50u:
				soarLevels_.AddEntriesFrom(ref input, _repeated_soarLevels_codec);
				break;
			}
		}
	}
}
