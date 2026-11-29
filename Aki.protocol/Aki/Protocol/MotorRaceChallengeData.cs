using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorRaceChallengeData : IMessage<MotorRaceChallengeData>, IMessage, IEquatable<MotorRaceChallengeData>, IDeepCloneable<MotorRaceChallengeData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RankSFieldNumber = 1;

	private int rankS_;

	public const int RankAFieldNumber = 2;

	private int rankA_;

	public const int RankBFieldNumber = 3;

	private int rankB_;

	public const int ScoreFieldNumber = 4;

	private int score_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RankS
	{
		get
		{
			return rankS_;
		}
		set
		{
			rankS_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RankA
	{
		get
		{
			return rankA_;
		}
		set
		{
			rankA_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RankB
	{
		get
		{
			return rankB_;
		}
		set
		{
			rankB_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	public static MotorRaceChallengeData Create()
	{
		return new MotorRaceChallengeData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorRaceChallengeData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorRaceChallengeData(MotorRaceChallengeData other)
		: this()
	{
		rankS_ = other.rankS_;
		rankA_ = other.rankA_;
		rankB_ = other.rankB_;
		score_ = other.score_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorRaceChallengeData Clone()
	{
		return new MotorRaceChallengeData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorRaceChallengeData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorRaceChallengeData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RankS != other.RankS)
		{
			return false;
		}
		if (RankA != other.RankA)
		{
			return false;
		}
		if (RankB != other.RankB)
		{
			return false;
		}
		if (Score != other.Score)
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
		if (RankS != 0)
		{
			num ^= RankS.GetHashCode();
		}
		if (RankA != 0)
		{
			num ^= RankA.GetHashCode();
		}
		if (RankB != 0)
		{
			num ^= RankB.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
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
		if (RankS != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RankS);
		}
		if (RankA != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RankA);
		}
		if (RankB != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RankB);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Score);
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
		if (RankS != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankS);
		}
		if (RankA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankA);
		}
		if (RankB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankB);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorRaceChallengeData other)
	{
		if (other != null)
		{
			if (other.RankS != 0)
			{
				RankS = other.RankS;
			}
			if (other.RankA != 0)
			{
				RankA = other.RankA;
			}
			if (other.RankB != 0)
			{
				RankB = other.RankB;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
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
				RankS = input.ReadInt32();
				break;
			case 16u:
				RankA = input.ReadInt32();
				break;
			case 24u:
				RankB = input.ReadInt32();
				break;
			case 32u:
				Score = input.ReadInt32();
				break;
			}
		}
	}
}
