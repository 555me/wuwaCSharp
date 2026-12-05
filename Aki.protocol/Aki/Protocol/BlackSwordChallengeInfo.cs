using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BlackSwordChallengeInfo : IMessage<BlackSwordChallengeInfo>, IMessage, IEquatable<BlackSwordChallengeInfo>, IDeepCloneable<BlackSwordChallengeInfo>, IBufferMessage
{
	private static readonly MessageParser<BlackSwordChallengeInfo> _parser = new MessageParser<BlackSwordChallengeInfo>((Func<BlackSwordChallengeInfo>)(() => new BlackSwordChallengeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int LevelPlayIdFieldNumber = 1;

	private int levelPlayId_;

	public const int IsUnLockedFieldNumber = 2;

	private bool isUnLocked_;

	public const int CompleteNumberFieldNumber = 3;

	private int completeNumber_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BlackSwordChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelPlayId
	{
		get
		{
			return levelPlayId_;
		}
		set
		{
			levelPlayId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUnLocked
	{
		get
		{
			return isUnLocked_;
		}
		set
		{
			isUnLocked_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CompleteNumber
	{
		get
		{
			return completeNumber_;
		}
		set
		{
			completeNumber_ = value;
		}
	}

	public static BlackSwordChallengeInfo Create()
	{
		return new BlackSwordChallengeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackSwordChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackSwordChallengeInfo(BlackSwordChallengeInfo other)
		: this()
	{
		levelPlayId_ = other.levelPlayId_;
		isUnLocked_ = other.isUnLocked_;
		completeNumber_ = other.completeNumber_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackSwordChallengeInfo Clone()
	{
		return new BlackSwordChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BlackSwordChallengeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BlackSwordChallengeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelPlayId != other.LevelPlayId)
		{
			return false;
		}
		if (IsUnLocked != other.IsUnLocked)
		{
			return false;
		}
		if (CompleteNumber != other.CompleteNumber)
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
		if (LevelPlayId != 0)
		{
			num ^= LevelPlayId.GetHashCode();
		}
		if (IsUnLocked)
		{
			num ^= IsUnLocked.GetHashCode();
		}
		if (CompleteNumber != 0)
		{
			num ^= CompleteNumber.GetHashCode();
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
		if (LevelPlayId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelPlayId);
		}
		if (IsUnLocked)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsUnLocked);
		}
		if (CompleteNumber != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CompleteNumber);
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
		if (LevelPlayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelPlayId);
		}
		if (IsUnLocked)
		{
			num += 2;
		}
		if (CompleteNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteNumber);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BlackSwordChallengeInfo other)
	{
		if (other != null)
		{
			if (other.LevelPlayId != 0)
			{
				LevelPlayId = other.LevelPlayId;
			}
			if (other.IsUnLocked)
			{
				IsUnLocked = other.IsUnLocked;
			}
			if (other.CompleteNumber != 0)
			{
				CompleteNumber = other.CompleteNumber;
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
				LevelPlayId = input.ReadInt32();
				break;
			case 16u:
				IsUnLocked = input.ReadBool();
				break;
			case 24u:
				CompleteNumber = input.ReadInt32();
				break;
			}
		}
	}
}
