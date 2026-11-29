using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerRankScoreRange : IMessage<RoleTowerRankScoreRange>, IMessage, IEquatable<RoleTowerRankScoreRange>, IDeepCloneable<RoleTowerRankScoreRange>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerRankScoreRange> _parser = new MessageParser<RoleTowerRankScoreRange>((Func<RoleTowerRankScoreRange>)(() => new RoleTowerRankScoreRange()));

	private UnknownFieldSet _unknownFields;

	public const int PercentCodeFieldNumber = 1;

	private uint percentCode_;

	public const int MaxScoreFieldNumber = 2;

	private ulong maxScore_;

	public const int MinScoreFieldNumber = 3;

	private ulong minScore_;

	public const int HasScoreFieldNumber = 4;

	private bool hasScore_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerRankScoreRange> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PercentCode
	{
		get
		{
			return percentCode_;
		}
		set
		{
			percentCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MaxScore
	{
		get
		{
			return maxScore_;
		}
		set
		{
			maxScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MinScore
	{
		get
		{
			return minScore_;
		}
		set
		{
			minScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScore
	{
		get
		{
			return hasScore_;
		}
		set
		{
			hasScore_ = value;
		}
	}

	public static RoleTowerRankScoreRange Create()
	{
		return new RoleTowerRankScoreRange();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankScoreRange()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankScoreRange(RoleTowerRankScoreRange other)
		: this()
	{
		percentCode_ = other.percentCode_;
		maxScore_ = other.maxScore_;
		minScore_ = other.minScore_;
		hasScore_ = other.hasScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankScoreRange Clone()
	{
		return new RoleTowerRankScoreRange(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerRankScoreRange);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerRankScoreRange other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PercentCode != other.PercentCode)
		{
			return false;
		}
		if (MaxScore != other.MaxScore)
		{
			return false;
		}
		if (MinScore != other.MinScore)
		{
			return false;
		}
		if (HasScore != other.HasScore)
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
		if (PercentCode != 0)
		{
			num ^= PercentCode.GetHashCode();
		}
		if (MaxScore != 0L)
		{
			num ^= MaxScore.GetHashCode();
		}
		if (MinScore != 0L)
		{
			num ^= MinScore.GetHashCode();
		}
		if (HasScore)
		{
			num ^= HasScore.GetHashCode();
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
		if (PercentCode != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteUInt32(PercentCode);
		}
		if (MaxScore != 0L)
		{
			output.WriteRawTag((byte)17);
			output.WriteFixed64(MaxScore);
		}
		if (MinScore != 0L)
		{
			output.WriteRawTag((byte)25);
			output.WriteFixed64(MinScore);
		}
		if (HasScore)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(HasScore);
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
		if (PercentCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PercentCode);
		}
		if (MaxScore != 0L)
		{
			num += 9;
		}
		if (MinScore != 0L)
		{
			num += 9;
		}
		if (HasScore)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerRankScoreRange other)
	{
		if (other != null)
		{
			if (other.PercentCode != 0)
			{
				PercentCode = other.PercentCode;
			}
			if (other.MaxScore != 0L)
			{
				MaxScore = other.MaxScore;
			}
			if (other.MinScore != 0L)
			{
				MinScore = other.MinScore;
			}
			if (other.HasScore)
			{
				HasScore = other.HasScore;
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
				PercentCode = input.ReadUInt32();
				break;
			case 17u:
				MaxScore = input.ReadFixed64();
				break;
			case 25u:
				MinScore = input.ReadFixed64();
				break;
			case 32u:
				HasScore = input.ReadBool();
				break;
			}
		}
	}
}
