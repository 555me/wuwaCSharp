using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RhythmPlayerRankingSubLevelInfo : IMessage<RhythmPlayerRankingSubLevelInfo>, IMessage, IEquatable<RhythmPlayerRankingSubLevelInfo>, IDeepCloneable<RhythmPlayerRankingSubLevelInfo>, IBufferMessage
{
	private static readonly MessageParser<RhythmPlayerRankingSubLevelInfo> _parser = new MessageParser<RhythmPlayerRankingSubLevelInfo>((Func<RhythmPlayerRankingSubLevelInfo>)(() => new RhythmPlayerRankingSubLevelInfo()));

	private UnknownFieldSet _unknownFields;

	public const int SubLevelIdFieldNumber = 1;

	private int subLevelId_;

	public const int RhythmRoleIdFieldNumber = 2;

	private int rhythmRoleId_;

	public const int ScoreFieldNumber = 3;

	private int score_;

	public const int AccuracyFieldNumber = 4;

	private int accuracy_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RhythmPlayerRankingSubLevelInfo> Parser => _parser;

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
	public int RhythmRoleId
	{
		get
		{
			return rhythmRoleId_;
		}
		set
		{
			rhythmRoleId_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Accuracy
	{
		get
		{
			return accuracy_;
		}
		set
		{
			accuracy_ = value;
		}
	}

	public static RhythmPlayerRankingSubLevelInfo Create()
	{
		return new RhythmPlayerRankingSubLevelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmPlayerRankingSubLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmPlayerRankingSubLevelInfo(RhythmPlayerRankingSubLevelInfo other)
		: this()
	{
		subLevelId_ = other.subLevelId_;
		rhythmRoleId_ = other.rhythmRoleId_;
		score_ = other.score_;
		accuracy_ = other.accuracy_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmPlayerRankingSubLevelInfo Clone()
	{
		return new RhythmPlayerRankingSubLevelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RhythmPlayerRankingSubLevelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RhythmPlayerRankingSubLevelInfo other)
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
		if (RhythmRoleId != other.RhythmRoleId)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (Accuracy != other.Accuracy)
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
		if (RhythmRoleId != 0)
		{
			num ^= RhythmRoleId.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Accuracy != 0)
		{
			num ^= Accuracy.GetHashCode();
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
		if (RhythmRoleId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RhythmRoleId);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Score);
		}
		if (Accuracy != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Accuracy);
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
		if (RhythmRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RhythmRoleId);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Accuracy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Accuracy);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RhythmPlayerRankingSubLevelInfo other)
	{
		if (other != null)
		{
			if (other.SubLevelId != 0)
			{
				SubLevelId = other.SubLevelId;
			}
			if (other.RhythmRoleId != 0)
			{
				RhythmRoleId = other.RhythmRoleId;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.Accuracy != 0)
			{
				Accuracy = other.Accuracy;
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
				RhythmRoleId = input.ReadInt32();
				break;
			case 24u:
				Score = input.ReadInt32();
				break;
			case 32u:
				Accuracy = input.ReadInt32();
				break;
			}
		}
	}
}
