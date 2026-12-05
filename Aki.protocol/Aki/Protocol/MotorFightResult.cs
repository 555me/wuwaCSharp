using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorFightResult : IMessage<MotorFightResult>, IMessage, IEquatable<MotorFightResult>, IDeepCloneable<MotorFightResult>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ResultCommonFieldNumber = 1;

	private MotorFightResultBase resultCommon_;

	public const int IsBestScoreFieldNumber = 8;

	private bool isBestScore_;

	public const int RewardItemMapFieldNumber = 9;

	private static readonly Codec<int, int> _map_rewardItemMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 74u);

	private readonly MapField<int, int> rewardItemMap_ = new MapField<int, int>();

	public const int IsFirstClearFieldNumber = 10;

	private bool isFirstClear_;

	public const int CostTimeFieldNumber = 11;

	private long costTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightResultBase ResultCommon
	{
		get
		{
			return resultCommon_;
		}
		set
		{
			resultCommon_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsBestScore
	{
		get
		{
			return isBestScore_;
		}
		set
		{
			isBestScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> RewardItemMap => rewardItemMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFirstClear
	{
		get
		{
			return isFirstClear_;
		}
		set
		{
			isFirstClear_ = value;
		}
	}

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

	public static MotorFightResult Create()
	{
		return new MotorFightResult();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightResult()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightResult(MotorFightResult other)
		: this()
	{
		resultCommon_ = ((other.resultCommon_ != null) ? other.resultCommon_.Clone() : null);
		isBestScore_ = other.isBestScore_;
		rewardItemMap_ = other.rewardItemMap_.Clone();
		isFirstClear_ = other.isFirstClear_;
		costTime_ = other.costTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightResult Clone()
	{
		return new MotorFightResult(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightResult);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightResult other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ResultCommon, other.ResultCommon))
		{
			return false;
		}
		if (IsBestScore != other.IsBestScore)
		{
			return false;
		}
		if (!RewardItemMap.Equals(other.RewardItemMap))
		{
			return false;
		}
		if (IsFirstClear != other.IsFirstClear)
		{
			return false;
		}
		if (CostTime != other.CostTime)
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
		if (resultCommon_ != null)
		{
			num ^= ResultCommon.GetHashCode();
		}
		if (IsBestScore)
		{
			num ^= IsBestScore.GetHashCode();
		}
		num ^= ((object)RewardItemMap).GetHashCode();
		if (IsFirstClear)
		{
			num ^= IsFirstClear.GetHashCode();
		}
		if (CostTime != 0L)
		{
			num ^= CostTime.GetHashCode();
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
		if (resultCommon_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)ResultCommon);
		}
		if (IsBestScore)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsBestScore);
		}
		rewardItemMap_.WriteTo(ref output, _map_rewardItemMap_codec);
		if (IsFirstClear)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsFirstClear);
		}
		if (CostTime != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(CostTime);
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
		if (resultCommon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ResultCommon);
		}
		if (IsBestScore)
		{
			num += 2;
		}
		num += rewardItemMap_.CalculateSize(_map_rewardItemMap_codec);
		if (IsFirstClear)
		{
			num += 2;
		}
		if (CostTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CostTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightResult other)
	{
		if (other == null)
		{
			return;
		}
		if (other.resultCommon_ != null)
		{
			if (resultCommon_ == null)
			{
				ResultCommon = new MotorFightResultBase();
			}
			ResultCommon.MergeFrom(other.ResultCommon);
		}
		if (other.IsBestScore)
		{
			IsBestScore = other.IsBestScore;
		}
		rewardItemMap_.MergeFrom((IDictionary<int, int>)other.rewardItemMap_);
		if (other.IsFirstClear)
		{
			IsFirstClear = other.IsFirstClear;
		}
		if (other.CostTime != 0L)
		{
			CostTime = other.CostTime;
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
				if (resultCommon_ == null)
				{
					ResultCommon = new MotorFightResultBase();
				}
				input.ReadMessage((IMessage)(object)ResultCommon);
				break;
			case 64u:
				IsBestScore = input.ReadBool();
				break;
			case 74u:
				rewardItemMap_.AddEntriesFrom(ref input, _map_rewardItemMap_codec);
				break;
			case 80u:
				IsFirstClear = input.ReadBool();
				break;
			case 88u:
				CostTime = input.ReadInt64();
				break;
			}
		}
	}
}
