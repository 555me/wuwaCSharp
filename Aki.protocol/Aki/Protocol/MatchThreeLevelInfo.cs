using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MatchThreeLevelInfo : IMessage<MatchThreeLevelInfo>, IMessage, IEquatable<MatchThreeLevelInfo>, IDeepCloneable<MatchThreeLevelInfo>, IBufferMessage
{
	public enum EndLessOneofCase
	{
		None = 0,
		Score = 4
	}

	private static readonly MessageParser<MatchThreeLevelInfo> _parser = new MessageParser<MatchThreeLevelInfo>((Func<MatchThreeLevelInfo>)(() => new MatchThreeLevelInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int UnlockTimeFieldNumber = 2;

	private long unlockTime_;

	public const int FirstPassFieldNumber = 3;

	private bool firstPass_;

	public const int ScoreFieldNumber = 4;

	private object endLess_;

	private EndLessOneofCase endLessCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MatchThreeLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnlockTime
	{
		get
		{
			return unlockTime_;
		}
		set
		{
			unlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FirstPass
	{
		get
		{
			return firstPass_;
		}
		set
		{
			firstPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Score
	{
		get
		{
			if (!HasScore)
			{
				return 0;
			}
			return (int)endLess_;
		}
		set
		{
			endLess_ = value;
			endLessCase_ = EndLessOneofCase.Score;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScore => endLessCase_ == EndLessOneofCase.Score;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EndLessOneofCase EndLessCase => endLessCase_;

	public static MatchThreeLevelInfo Create()
	{
		return new MatchThreeLevelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchThreeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchThreeLevelInfo(MatchThreeLevelInfo other)
		: this()
	{
		id_ = other.id_;
		unlockTime_ = other.unlockTime_;
		firstPass_ = other.firstPass_;
		if (other.EndLessCase == EndLessOneofCase.Score)
		{
			Score = other.Score;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchThreeLevelInfo Clone()
	{
		return new MatchThreeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScore()
	{
		if (HasScore)
		{
			ClearEndLess();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEndLess()
	{
		endLessCase_ = EndLessOneofCase.None;
		endLess_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MatchThreeLevelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MatchThreeLevelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (FirstPass != other.FirstPass)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (EndLessCase != other.EndLessCase)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (FirstPass)
		{
			num ^= FirstPass.GetHashCode();
		}
		if (HasScore)
		{
			num ^= Score.GetHashCode();
		}
		num ^= (int)endLessCase_;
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(UnlockTime);
		}
		if (FirstPass)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(FirstPass);
		}
		if (HasScore)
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (FirstPass)
		{
			num += 2;
		}
		if (HasScore)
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
	public void MergeFrom(MatchThreeLevelInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			if (other.FirstPass)
			{
				FirstPass = other.FirstPass;
			}
			if (other.EndLessCase == EndLessOneofCase.Score)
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
				Id = input.ReadInt32();
				break;
			case 16u:
				UnlockTime = input.ReadInt64();
				break;
			case 24u:
				FirstPass = input.ReadBool();
				break;
			case 32u:
				Score = input.ReadInt32();
				break;
			}
		}
	}
}
