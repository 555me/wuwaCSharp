using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GuessJokerLevelInfo : IMessage<GuessJokerLevelInfo>, IMessage, IEquatable<GuessJokerLevelInfo>, IDeepCloneable<GuessJokerLevelInfo>, IBufferMessage
{
	private static readonly MessageParser<GuessJokerLevelInfo> _parser = new MessageParser<GuessJokerLevelInfo>((Func<GuessJokerLevelInfo>)(() => new GuessJokerLevelInfo()));

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int LevelPassFieldNumber = 2;

	private bool levelPass_;

	public const int UnLockFieldNumber = 3;

	private bool unLock_;

	public const int RewardGetFieldNumber = 4;

	private bool rewardGet_;

	public const int PlayerWinFieldNumber = 5;

	private bool playerWin_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GuessJokerLevelInfo> Parser => _parser;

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
	public bool LevelPass
	{
		get
		{
			return levelPass_;
		}
		set
		{
			levelPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UnLock
	{
		get
		{
			return unLock_;
		}
		set
		{
			unLock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RewardGet
	{
		get
		{
			return rewardGet_;
		}
		set
		{
			rewardGet_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PlayerWin
	{
		get
		{
			return playerWin_;
		}
		set
		{
			playerWin_ = value;
		}
	}

	public static GuessJokerLevelInfo Create()
	{
		return new GuessJokerLevelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GuessJokerLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GuessJokerLevelInfo(GuessJokerLevelInfo other)
		: this()
	{
		levelId_ = other.levelId_;
		levelPass_ = other.levelPass_;
		unLock_ = other.unLock_;
		rewardGet_ = other.rewardGet_;
		playerWin_ = other.playerWin_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GuessJokerLevelInfo Clone()
	{
		return new GuessJokerLevelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GuessJokerLevelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GuessJokerLevelInfo other)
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
		if (LevelPass != other.LevelPass)
		{
			return false;
		}
		if (UnLock != other.UnLock)
		{
			return false;
		}
		if (RewardGet != other.RewardGet)
		{
			return false;
		}
		if (PlayerWin != other.PlayerWin)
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
		if (LevelPass)
		{
			num ^= LevelPass.GetHashCode();
		}
		if (UnLock)
		{
			num ^= UnLock.GetHashCode();
		}
		if (RewardGet)
		{
			num ^= RewardGet.GetHashCode();
		}
		if (PlayerWin)
		{
			num ^= PlayerWin.GetHashCode();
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
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelId);
		}
		if (LevelPass)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(LevelPass);
		}
		if (UnLock)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(UnLock);
		}
		if (RewardGet)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(RewardGet);
		}
		if (PlayerWin)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(PlayerWin);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (LevelPass)
		{
			num += 2;
		}
		if (UnLock)
		{
			num += 2;
		}
		if (RewardGet)
		{
			num += 2;
		}
		if (PlayerWin)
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
	public void MergeFrom(GuessJokerLevelInfo other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.LevelPass)
			{
				LevelPass = other.LevelPass;
			}
			if (other.UnLock)
			{
				UnLock = other.UnLock;
			}
			if (other.RewardGet)
			{
				RewardGet = other.RewardGet;
			}
			if (other.PlayerWin)
			{
				PlayerWin = other.PlayerWin;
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
				LevelId = input.ReadInt32();
				break;
			case 16u:
				LevelPass = input.ReadBool();
				break;
			case 24u:
				UnLock = input.ReadBool();
				break;
			case 32u:
				RewardGet = input.ReadBool();
				break;
			case 40u:
				PlayerWin = input.ReadBool();
				break;
			}
		}
	}
}
