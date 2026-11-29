using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerRankRangeTable : IMessage<RoleTowerRankRangeTable>, IMessage, IEquatable<RoleTowerRankRangeTable>, IDeepCloneable<RoleTowerRankRangeTable>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int TotalCountFieldNumber = 2;

	private long totalCount_;

	public const int BuildUnixTimeFieldNumber = 3;

	private long buildUnixTime_;

	public const int MaxPercentCodeFieldNumber = 4;

	private uint maxPercentCode_;

	public const int RangesFieldNumber = 5;

	private static readonly FieldCodec<RoleTowerRankScoreRange> _repeated_ranges_codec = FieldCodec.ForMessage<RoleTowerRankScoreRange>(42u, RoleTowerRankScoreRange.Parser);

	private readonly RepeatedField<RoleTowerRankScoreRange> ranges_ = new RepeatedField<RoleTowerRankScoreRange>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public long TotalCount
	{
		get
		{
			return totalCount_;
		}
		set
		{
			totalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BuildUnixTime
	{
		get
		{
			return buildUnixTime_;
		}
		set
		{
			buildUnixTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MaxPercentCode
	{
		get
		{
			return maxPercentCode_;
		}
		set
		{
			maxPercentCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerRankScoreRange> Ranges => ranges_;

	public static RoleTowerRankRangeTable Create()
	{
		return new RoleTowerRankRangeTable();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankRangeTable()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankRangeTable(RoleTowerRankRangeTable other)
		: this()
	{
		levelId_ = other.levelId_;
		totalCount_ = other.totalCount_;
		buildUnixTime_ = other.buildUnixTime_;
		maxPercentCode_ = other.maxPercentCode_;
		ranges_ = other.ranges_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankRangeTable Clone()
	{
		return new RoleTowerRankRangeTable(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerRankRangeTable);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerRankRangeTable other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (TotalCount != other.TotalCount)
		{
			return false;
		}
		if (BuildUnixTime != other.BuildUnixTime)
		{
			return false;
		}
		if (MaxPercentCode != other.MaxPercentCode)
		{
			return false;
		}
		if (!ranges_.Equals(other.ranges_))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (TotalCount != 0L)
		{
			num ^= TotalCount.GetHashCode();
		}
		if (BuildUnixTime != 0L)
		{
			num ^= BuildUnixTime.GetHashCode();
		}
		if (MaxPercentCode != 0)
		{
			num ^= MaxPercentCode.GetHashCode();
		}
		num ^= ((object)ranges_).GetHashCode();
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
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelId);
		}
		if (TotalCount != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(TotalCount);
		}
		if (BuildUnixTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(BuildUnixTime);
		}
		if (MaxPercentCode != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteUInt32(MaxPercentCode);
		}
		ranges_.WriteTo(ref output, _repeated_ranges_codec);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (TotalCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotalCount);
		}
		if (BuildUnixTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BuildUnixTime);
		}
		if (MaxPercentCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MaxPercentCode);
		}
		num += ranges_.CalculateSize(_repeated_ranges_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerRankRangeTable other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.TotalCount != 0L)
			{
				TotalCount = other.TotalCount;
			}
			if (other.BuildUnixTime != 0L)
			{
				BuildUnixTime = other.BuildUnixTime;
			}
			if (other.MaxPercentCode != 0)
			{
				MaxPercentCode = other.MaxPercentCode;
			}
			ranges_.Add((IEnumerable<RoleTowerRankScoreRange>)other.ranges_);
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
				LevelId = input.ReadInt32();
				break;
			case 16u:
				TotalCount = input.ReadInt64();
				break;
			case 24u:
				BuildUnixTime = input.ReadInt64();
				break;
			case 32u:
				MaxPercentCode = input.ReadUInt32();
				break;
			case 42u:
				ranges_.AddEntriesFrom(ref input, _repeated_ranges_codec);
				break;
			}
		}
	}
}
