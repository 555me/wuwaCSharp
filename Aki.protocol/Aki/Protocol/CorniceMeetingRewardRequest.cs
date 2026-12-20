using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CorniceMeetingRewardRequest)]
public sealed class CorniceMeetingRewardRequest : IMessage<CorniceMeetingRewardRequest>, IMessage, IEquatable<CorniceMeetingRewardRequest>, IDeepCloneable<CorniceMeetingRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelPlayIdFieldNumber = 3;

	private int levelPlayId_;

	public const int ScoreIndexFieldNumber = 8;

	private int scoreIndex_;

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
	public int ScoreIndex
	{
		get
		{
			return scoreIndex_;
		}
		set
		{
			scoreIndex_ = value;
		}
	}

	public static CorniceMeetingRewardRequest Create()
	{
		return new CorniceMeetingRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceMeetingRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceMeetingRewardRequest(CorniceMeetingRewardRequest other)
		: this()
	{
		levelPlayId_ = other.levelPlayId_;
		scoreIndex_ = other.scoreIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceMeetingRewardRequest Clone()
	{
		return new CorniceMeetingRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CorniceMeetingRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CorniceMeetingRewardRequest other)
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
		if (ScoreIndex != other.ScoreIndex)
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
		if (ScoreIndex != 0)
		{
			num ^= ScoreIndex.GetHashCode();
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
			output.WriteRawTag((byte)24);
			output.WriteInt32(LevelPlayId);
		}
		if (ScoreIndex != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(ScoreIndex);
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
		if (ScoreIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CorniceMeetingRewardRequest other)
	{
		if (other != null)
		{
			if (other.LevelPlayId != 0)
			{
				LevelPlayId = other.LevelPlayId;
			}
			if (other.ScoreIndex != 0)
			{
				ScoreIndex = other.ScoreIndex;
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
			case 24u:
				LevelPlayId = input.ReadInt32();
				break;
			case 64u:
				ScoreIndex = input.ReadInt32();
				break;
			}
		}
	}
}
