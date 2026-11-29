using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RiskHarvestStarRewardInfo : IMessage<RiskHarvestStarRewardInfo>, IMessage, IEquatable<RiskHarvestStarRewardInfo>, IDeepCloneable<RiskHarvestStarRewardInfo>, IBufferMessage
{
	private static readonly MessageParser<RiskHarvestStarRewardInfo> _parser = new MessageParser<RiskHarvestStarRewardInfo>((Func<RiskHarvestStarRewardInfo>)(() => new RiskHarvestStarRewardInfo()));

	private UnknownFieldSet _unknownFields;

	public const int TargetScoreFieldNumber = 1;

	private int targetScore_;

	public const int StarRewardStatesFieldNumber = 2;

	private StarRewardState starRewardStates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RiskHarvestStarRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetScore
	{
		get
		{
			return targetScore_;
		}
		set
		{
			targetScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StarRewardState StarRewardStates
	{
		get
		{
			return starRewardStates_;
		}
		set
		{
			starRewardStates_ = value;
		}
	}

	public static RiskHarvestStarRewardInfo Create()
	{
		return new RiskHarvestStarRewardInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestStarRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestStarRewardInfo(RiskHarvestStarRewardInfo other)
		: this()
	{
		targetScore_ = other.targetScore_;
		starRewardStates_ = other.starRewardStates_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestStarRewardInfo Clone()
	{
		return new RiskHarvestStarRewardInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RiskHarvestStarRewardInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RiskHarvestStarRewardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetScore != other.TargetScore)
		{
			return false;
		}
		if (StarRewardStates != other.StarRewardStates)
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
		if (TargetScore != 0)
		{
			num ^= TargetScore.GetHashCode();
		}
		if (StarRewardStates != StarRewardState.RiskHarvestCanNoReward)
		{
			num ^= StarRewardStates.GetHashCode();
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
		if (TargetScore != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TargetScore);
		}
		if (StarRewardStates != StarRewardState.RiskHarvestCanNoReward)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)StarRewardStates);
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
		if (TargetScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetScore);
		}
		if (StarRewardStates != StarRewardState.RiskHarvestCanNoReward)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StarRewardStates);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RiskHarvestStarRewardInfo other)
	{
		if (other != null)
		{
			if (other.TargetScore != 0)
			{
				TargetScore = other.TargetScore;
			}
			if (other.StarRewardStates != StarRewardState.RiskHarvestCanNoReward)
			{
				StarRewardStates = other.StarRewardStates;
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
				TargetScore = input.ReadInt32();
				break;
			case 16u:
				StarRewardStates = (StarRewardState)input.ReadEnum();
				break;
			}
		}
	}
}
