using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DiceGameMatchEmojiSendRequest)]
public sealed class DiceGameMatchEmojiSendRequest : IMessage<DiceGameMatchEmojiSendRequest>, IMessage, IEquatable<DiceGameMatchEmojiSendRequest>, IDeepCloneable<DiceGameMatchEmojiSendRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MatchIdFieldNumber = 11;

	private long matchId_;

	public const int EmojiIdFieldNumber = 3;

	private int emojiId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MatchId
	{
		get
		{
			return matchId_;
		}
		set
		{
			matchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EmojiId
	{
		get
		{
			return emojiId_;
		}
		set
		{
			emojiId_ = value;
		}
	}

	public static DiceGameMatchEmojiSendRequest Create()
	{
		return new DiceGameMatchEmojiSendRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchEmojiSendRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchEmojiSendRequest(DiceGameMatchEmojiSendRequest other)
		: this()
	{
		matchId_ = other.matchId_;
		emojiId_ = other.emojiId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchEmojiSendRequest Clone()
	{
		return new DiceGameMatchEmojiSendRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchEmojiSendRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchEmojiSendRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MatchId != other.MatchId)
		{
			return false;
		}
		if (EmojiId != other.EmojiId)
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
		if (MatchId != 0L)
		{
			num ^= MatchId.GetHashCode();
		}
		if (EmojiId != 0)
		{
			num ^= EmojiId.GetHashCode();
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
		if (EmojiId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(EmojiId);
		}
		if (MatchId != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(MatchId);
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
		if (MatchId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MatchId);
		}
		if (EmojiId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EmojiId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchEmojiSendRequest other)
	{
		if (other != null)
		{
			if (other.MatchId != 0L)
			{
				MatchId = other.MatchId;
			}
			if (other.EmojiId != 0)
			{
				EmojiId = other.EmojiId;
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
				EmojiId = input.ReadInt32();
				break;
			case 88u:
				MatchId = input.ReadInt64();
				break;
			}
		}
	}
}
