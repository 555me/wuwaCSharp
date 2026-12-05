using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RhythmSubLevelPb : IMessage<RhythmSubLevelPb>, IMessage, IEquatable<RhythmSubLevelPb>, IDeepCloneable<RhythmSubLevelPb>, IBufferMessage
{
	private static readonly MessageParser<RhythmSubLevelPb> _parser = new MessageParser<RhythmSubLevelPb>((Func<RhythmSubLevelPb>)(() => new RhythmSubLevelPb()));

	private UnknownFieldSet _unknownFields;

	public const int SubLevelIdFieldNumber = 1;

	private int subLevelId_;

	public const int ClearedFieldNumber = 2;

	private bool cleared_;

	public const int BestScoreFieldNumber = 3;

	private int bestScore_;

	public const int BestAccuracyFieldNumber = 4;

	private int bestAccuracy_;

	public const int BestRankFieldNumber = 5;

	private RhythmShipRank bestRank_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RhythmSubLevelPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SubLevelId
	{
		get
		{
			return subLevelId_;
		}
		set
		{
			subLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Cleared
	{
		get
		{
			return cleared_;
		}
		set
		{
			cleared_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BestScore
	{
		get
		{
			return bestScore_;
		}
		set
		{
			bestScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BestAccuracy
	{
		get
		{
			return bestAccuracy_;
		}
		set
		{
			bestAccuracy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmShipRank BestRank
	{
		get
		{
			return bestRank_;
		}
		set
		{
			bestRank_ = value;
		}
	}

	public static RhythmSubLevelPb Create()
	{
		return new RhythmSubLevelPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmSubLevelPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmSubLevelPb(RhythmSubLevelPb other)
		: this()
	{
		subLevelId_ = other.subLevelId_;
		cleared_ = other.cleared_;
		bestScore_ = other.bestScore_;
		bestAccuracy_ = other.bestAccuracy_;
		bestRank_ = other.bestRank_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmSubLevelPb Clone()
	{
		return new RhythmSubLevelPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RhythmSubLevelPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RhythmSubLevelPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SubLevelId != other.SubLevelId)
		{
			return false;
		}
		if (Cleared != other.Cleared)
		{
			return false;
		}
		if (BestScore != other.BestScore)
		{
			return false;
		}
		if (BestAccuracy != other.BestAccuracy)
		{
			return false;
		}
		if (BestRank != other.BestRank)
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
		if (SubLevelId != 0)
		{
			num ^= SubLevelId.GetHashCode();
		}
		if (Cleared)
		{
			num ^= Cleared.GetHashCode();
		}
		if (BestScore != 0)
		{
			num ^= BestScore.GetHashCode();
		}
		if (BestAccuracy != 0)
		{
			num ^= BestAccuracy.GetHashCode();
		}
		if (BestRank != RhythmShipRank.Undefined)
		{
			num ^= BestRank.GetHashCode();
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
		if (SubLevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SubLevelId);
		}
		if (Cleared)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Cleared);
		}
		if (BestScore != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(BestScore);
		}
		if (BestAccuracy != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BestAccuracy);
		}
		if (BestRank != RhythmShipRank.Undefined)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)BestRank);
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
		if (SubLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubLevelId);
		}
		if (Cleared)
		{
			num += 2;
		}
		if (BestScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BestScore);
		}
		if (BestAccuracy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BestAccuracy);
		}
		if (BestRank != RhythmShipRank.Undefined)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BestRank);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RhythmSubLevelPb other)
	{
		if (other != null)
		{
			if (other.SubLevelId != 0)
			{
				SubLevelId = other.SubLevelId;
			}
			if (other.Cleared)
			{
				Cleared = other.Cleared;
			}
			if (other.BestScore != 0)
			{
				BestScore = other.BestScore;
			}
			if (other.BestAccuracy != 0)
			{
				BestAccuracy = other.BestAccuracy;
			}
			if (other.BestRank != RhythmShipRank.Undefined)
			{
				BestRank = other.BestRank;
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
				SubLevelId = input.ReadInt32();
				break;
			case 16u:
				Cleared = input.ReadBool();
				break;
			case 24u:
				BestScore = input.ReadInt32();
				break;
			case 32u:
				BestAccuracy = input.ReadInt32();
				break;
			case 40u:
				BestRank = (RhythmShipRank)input.ReadEnum();
				break;
			}
		}
	}
}
