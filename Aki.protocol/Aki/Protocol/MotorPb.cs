using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorPb : IMessage<MotorPb>, IMessage, IEquatable<MotorPb>, IDeepCloneable<MotorPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MotorLevelFieldNumber = 1;

	private int motorLevel_;

	public const int MotorExpFieldNumber = 2;

	private int motorExp_;

	public const int MotorRewardedLvMaxFieldNumber = 3;

	private int motorRewardedLvMax_;

	public const int UnlockedTreeFieldNumber = 4;

	private static readonly FieldCodec<MotorTechOneTreePb> _repeated_unlockedTree_codec = FieldCodec.ForMessage<MotorTechOneTreePb>(34u, MotorTechOneTreePb.Parser);

	private readonly RepeatedField<MotorTechOneTreePb> unlockedTree_ = new RepeatedField<MotorTechOneTreePb>();

	public const int TreeInUseFieldNumber = 5;

	private int treeInUse_;

	public const int TaskTreesFieldNumber = 6;

	private static readonly FieldCodec<MotorTaskTreePb> _repeated_taskTrees_codec = FieldCodec.ForMessage<MotorTaskTreePb>(50u, MotorTaskTreePb.Parser);

	private readonly RepeatedField<MotorTaskTreePb> taskTrees_ = new RepeatedField<MotorTaskTreePb>();

	public const int MotorExpLimitGainDailyFieldNumber = 7;

	private int motorExpLimitGainDaily_;

	public const int MotorExpMonsterDropDailyLimitFieldNumber = 8;

	private int motorExpMonsterDropDailyLimit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MotorLevel
	{
		get
		{
			return motorLevel_;
		}
		set
		{
			motorLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MotorExp
	{
		get
		{
			return motorExp_;
		}
		set
		{
			motorExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MotorRewardedLvMax
	{
		get
		{
			return motorRewardedLvMax_;
		}
		set
		{
			motorRewardedLvMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorTechOneTreePb> UnlockedTree => unlockedTree_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TreeInUse
	{
		get
		{
			return treeInUse_;
		}
		set
		{
			treeInUse_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorTaskTreePb> TaskTrees => taskTrees_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MotorExpLimitGainDaily
	{
		get
		{
			return motorExpLimitGainDaily_;
		}
		set
		{
			motorExpLimitGainDaily_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MotorExpMonsterDropDailyLimit
	{
		get
		{
			return motorExpMonsterDropDailyLimit_;
		}
		set
		{
			motorExpMonsterDropDailyLimit_ = value;
		}
	}

	public static MotorPb Create()
	{
		return new MotorPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorPb(MotorPb other)
		: this()
	{
		motorLevel_ = other.motorLevel_;
		motorExp_ = other.motorExp_;
		motorRewardedLvMax_ = other.motorRewardedLvMax_;
		unlockedTree_ = other.unlockedTree_.Clone();
		treeInUse_ = other.treeInUse_;
		taskTrees_ = other.taskTrees_.Clone();
		motorExpLimitGainDaily_ = other.motorExpLimitGainDaily_;
		motorExpMonsterDropDailyLimit_ = other.motorExpMonsterDropDailyLimit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorPb Clone()
	{
		return new MotorPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MotorLevel != other.MotorLevel)
		{
			return false;
		}
		if (MotorExp != other.MotorExp)
		{
			return false;
		}
		if (MotorRewardedLvMax != other.MotorRewardedLvMax)
		{
			return false;
		}
		if (!unlockedTree_.Equals(other.unlockedTree_))
		{
			return false;
		}
		if (TreeInUse != other.TreeInUse)
		{
			return false;
		}
		if (!taskTrees_.Equals(other.taskTrees_))
		{
			return false;
		}
		if (MotorExpLimitGainDaily != other.MotorExpLimitGainDaily)
		{
			return false;
		}
		if (MotorExpMonsterDropDailyLimit != other.MotorExpMonsterDropDailyLimit)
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
		if (MotorLevel != 0)
		{
			num ^= MotorLevel.GetHashCode();
		}
		if (MotorExp != 0)
		{
			num ^= MotorExp.GetHashCode();
		}
		if (MotorRewardedLvMax != 0)
		{
			num ^= MotorRewardedLvMax.GetHashCode();
		}
		num ^= ((object)unlockedTree_).GetHashCode();
		if (TreeInUse != 0)
		{
			num ^= TreeInUse.GetHashCode();
		}
		num ^= ((object)taskTrees_).GetHashCode();
		if (MotorExpLimitGainDaily != 0)
		{
			num ^= MotorExpLimitGainDaily.GetHashCode();
		}
		if (MotorExpMonsterDropDailyLimit != 0)
		{
			num ^= MotorExpMonsterDropDailyLimit.GetHashCode();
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
		if (MotorLevel != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MotorLevel);
		}
		if (MotorExp != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MotorExp);
		}
		if (MotorRewardedLvMax != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MotorRewardedLvMax);
		}
		unlockedTree_.WriteTo(ref output, _repeated_unlockedTree_codec);
		if (TreeInUse != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(TreeInUse);
		}
		taskTrees_.WriteTo(ref output, _repeated_taskTrees_codec);
		if (MotorExpLimitGainDaily != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(MotorExpLimitGainDaily);
		}
		if (MotorExpMonsterDropDailyLimit != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(MotorExpMonsterDropDailyLimit);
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
		if (MotorLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MotorLevel);
		}
		if (MotorExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MotorExp);
		}
		if (MotorRewardedLvMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MotorRewardedLvMax);
		}
		num += unlockedTree_.CalculateSize(_repeated_unlockedTree_codec);
		if (TreeInUse != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreeInUse);
		}
		num += taskTrees_.CalculateSize(_repeated_taskTrees_codec);
		if (MotorExpLimitGainDaily != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MotorExpLimitGainDaily);
		}
		if (MotorExpMonsterDropDailyLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MotorExpMonsterDropDailyLimit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorPb other)
	{
		if (other != null)
		{
			if (other.MotorLevel != 0)
			{
				MotorLevel = other.MotorLevel;
			}
			if (other.MotorExp != 0)
			{
				MotorExp = other.MotorExp;
			}
			if (other.MotorRewardedLvMax != 0)
			{
				MotorRewardedLvMax = other.MotorRewardedLvMax;
			}
			unlockedTree_.Add((IEnumerable<MotorTechOneTreePb>)other.unlockedTree_);
			if (other.TreeInUse != 0)
			{
				TreeInUse = other.TreeInUse;
			}
			taskTrees_.Add((IEnumerable<MotorTaskTreePb>)other.taskTrees_);
			if (other.MotorExpLimitGainDaily != 0)
			{
				MotorExpLimitGainDaily = other.MotorExpLimitGainDaily;
			}
			if (other.MotorExpMonsterDropDailyLimit != 0)
			{
				MotorExpMonsterDropDailyLimit = other.MotorExpMonsterDropDailyLimit;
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
			case 8u:
				MotorLevel = input.ReadInt32();
				break;
			case 16u:
				MotorExp = input.ReadInt32();
				break;
			case 24u:
				MotorRewardedLvMax = input.ReadInt32();
				break;
			case 34u:
				unlockedTree_.AddEntriesFrom(ref input, _repeated_unlockedTree_codec);
				break;
			case 40u:
				TreeInUse = input.ReadInt32();
				break;
			case 50u:
				taskTrees_.AddEntriesFrom(ref input, _repeated_taskTrees_codec);
				break;
			case 56u:
				MotorExpLimitGainDaily = input.ReadInt32();
				break;
			case 64u:
				MotorExpMonsterDropDailyLimit = input.ReadInt32();
				break;
			}
		}
	}
}
