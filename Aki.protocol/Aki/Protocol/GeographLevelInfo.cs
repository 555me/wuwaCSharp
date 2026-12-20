using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GeographLevelInfo : IMessage<GeographLevelInfo>, IMessage, IEquatable<GeographLevelInfo>, IDeepCloneable<GeographLevelInfo>, IBufferMessage
{
	private static readonly MessageParser<GeographLevelInfo> _parser = new MessageParser<GeographLevelInfo>((Func<GeographLevelInfo>)(() => new GeographLevelInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int UnlockTimeFieldNumber = 2;

	private long unlockTime_;

	public const int GuessCountFieldNumber = 3;

	private int guessCount_;

	public const int BestScoreFieldNumber = 4;

	private int bestScore_;

	public const int UsedHintBitsFieldNumber = 5;

	private int usedHintBits_;

	public const int PhotoCompletedFieldNumber = 6;

	private bool photoCompleted_;

	public const int RewardedFieldNumber = 7;

	private bool rewarded_;

	public const int RecentGuessesFieldNumber = 8;

	private static readonly FieldCodec<GeographPoint> _repeated_recentGuesses_codec = FieldCodec.ForMessage<GeographPoint>(66u, GeographPoint.Parser);

	private readonly RepeatedField<GeographPoint> recentGuesses_ = new RepeatedField<GeographPoint>();

	public const int UnlockedHintCountFieldNumber = 9;

	private int unlockedHintCount_;

	public const int AnswerFieldNumber = 10;

	private GeographAnswer answer_;

	public const int MapLocationFieldNumber = 11;

	private GeographMapLocation mapLocation_;

	public const int PhotoTimeFieldNumber = 12;

	private long photoTime_;

	public const int UsedHintsFieldNumber = 13;

	private static readonly FieldCodec<GeographHint> _repeated_usedHints_codec = FieldCodec.ForMessage<GeographHint>(106u, GeographHint.Parser);

	private readonly RepeatedField<GeographHint> usedHints_ = new RepeatedField<GeographHint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GeographLevelInfo> Parser => _parser;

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
	public int GuessCount
	{
		get
		{
			return guessCount_;
		}
		set
		{
			guessCount_ = value;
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
	public int UsedHintBits
	{
		get
		{
			return usedHintBits_;
		}
		set
		{
			usedHintBits_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PhotoCompleted
	{
		get
		{
			return photoCompleted_;
		}
		set
		{
			photoCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Rewarded
	{
		get
		{
			return rewarded_;
		}
		set
		{
			rewarded_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GeographPoint> RecentGuesses => recentGuesses_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnlockedHintCount
	{
		get
		{
			return unlockedHintCount_;
		}
		set
		{
			unlockedHintCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GeographAnswer Answer
	{
		get
		{
			return answer_;
		}
		set
		{
			answer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GeographMapLocation MapLocation
	{
		get
		{
			return mapLocation_;
		}
		set
		{
			mapLocation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PhotoTime
	{
		get
		{
			return photoTime_;
		}
		set
		{
			photoTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GeographHint> UsedHints => usedHints_;

	public static GeographLevelInfo Create()
	{
		return new GeographLevelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GeographLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GeographLevelInfo(GeographLevelInfo other)
		: this()
	{
		id_ = other.id_;
		unlockTime_ = other.unlockTime_;
		guessCount_ = other.guessCount_;
		bestScore_ = other.bestScore_;
		usedHintBits_ = other.usedHintBits_;
		photoCompleted_ = other.photoCompleted_;
		rewarded_ = other.rewarded_;
		recentGuesses_ = other.recentGuesses_.Clone();
		unlockedHintCount_ = other.unlockedHintCount_;
		answer_ = ((other.answer_ != null) ? other.answer_.Clone() : null);
		mapLocation_ = ((other.mapLocation_ != null) ? other.mapLocation_.Clone() : null);
		photoTime_ = other.photoTime_;
		usedHints_ = other.usedHints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GeographLevelInfo Clone()
	{
		return new GeographLevelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GeographLevelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GeographLevelInfo other)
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
		if (GuessCount != other.GuessCount)
		{
			return false;
		}
		if (BestScore != other.BestScore)
		{
			return false;
		}
		if (UsedHintBits != other.UsedHintBits)
		{
			return false;
		}
		if (PhotoCompleted != other.PhotoCompleted)
		{
			return false;
		}
		if (Rewarded != other.Rewarded)
		{
			return false;
		}
		if (!recentGuesses_.Equals(other.recentGuesses_))
		{
			return false;
		}
		if (UnlockedHintCount != other.UnlockedHintCount)
		{
			return false;
		}
		if (!object.Equals(Answer, other.Answer))
		{
			return false;
		}
		if (!object.Equals(MapLocation, other.MapLocation))
		{
			return false;
		}
		if (PhotoTime != other.PhotoTime)
		{
			return false;
		}
		if (!usedHints_.Equals(other.usedHints_))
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
		if (GuessCount != 0)
		{
			num ^= GuessCount.GetHashCode();
		}
		if (BestScore != 0)
		{
			num ^= BestScore.GetHashCode();
		}
		if (UsedHintBits != 0)
		{
			num ^= UsedHintBits.GetHashCode();
		}
		if (PhotoCompleted)
		{
			num ^= PhotoCompleted.GetHashCode();
		}
		if (Rewarded)
		{
			num ^= Rewarded.GetHashCode();
		}
		num ^= ((object)recentGuesses_).GetHashCode();
		if (UnlockedHintCount != 0)
		{
			num ^= UnlockedHintCount.GetHashCode();
		}
		if (answer_ != null)
		{
			num ^= Answer.GetHashCode();
		}
		if (mapLocation_ != null)
		{
			num ^= MapLocation.GetHashCode();
		}
		if (PhotoTime != 0L)
		{
			num ^= PhotoTime.GetHashCode();
		}
		num ^= ((object)usedHints_).GetHashCode();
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
		if (GuessCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(GuessCount);
		}
		if (BestScore != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BestScore);
		}
		if (UsedHintBits != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(UsedHintBits);
		}
		if (PhotoCompleted)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(PhotoCompleted);
		}
		if (Rewarded)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(Rewarded);
		}
		recentGuesses_.WriteTo(ref output, _repeated_recentGuesses_codec);
		if (UnlockedHintCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(UnlockedHintCount);
		}
		if (answer_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)Answer);
		}
		if (mapLocation_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)MapLocation);
		}
		if (PhotoTime != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(PhotoTime);
		}
		usedHints_.WriteTo(ref output, _repeated_usedHints_codec);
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
		if (GuessCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuessCount);
		}
		if (BestScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BestScore);
		}
		if (UsedHintBits != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UsedHintBits);
		}
		if (PhotoCompleted)
		{
			num += 2;
		}
		if (Rewarded)
		{
			num += 2;
		}
		num += recentGuesses_.CalculateSize(_repeated_recentGuesses_codec);
		if (UnlockedHintCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockedHintCount);
		}
		if (answer_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Answer);
		}
		if (mapLocation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MapLocation);
		}
		if (PhotoTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PhotoTime);
		}
		num += usedHints_.CalculateSize(_repeated_usedHints_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GeographLevelInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.UnlockTime != 0L)
		{
			UnlockTime = other.UnlockTime;
		}
		if (other.GuessCount != 0)
		{
			GuessCount = other.GuessCount;
		}
		if (other.BestScore != 0)
		{
			BestScore = other.BestScore;
		}
		if (other.UsedHintBits != 0)
		{
			UsedHintBits = other.UsedHintBits;
		}
		if (other.PhotoCompleted)
		{
			PhotoCompleted = other.PhotoCompleted;
		}
		if (other.Rewarded)
		{
			Rewarded = other.Rewarded;
		}
		recentGuesses_.Add((IEnumerable<GeographPoint>)other.recentGuesses_);
		if (other.UnlockedHintCount != 0)
		{
			UnlockedHintCount = other.UnlockedHintCount;
		}
		if (other.answer_ != null)
		{
			if (answer_ == null)
			{
				Answer = new GeographAnswer();
			}
			Answer.MergeFrom(other.Answer);
		}
		if (other.mapLocation_ != null)
		{
			if (mapLocation_ == null)
			{
				MapLocation = new GeographMapLocation();
			}
			MapLocation.MergeFrom(other.MapLocation);
		}
		if (other.PhotoTime != 0L)
		{
			PhotoTime = other.PhotoTime;
		}
		usedHints_.Add((IEnumerable<GeographHint>)other.usedHints_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				GuessCount = input.ReadInt32();
				break;
			case 32u:
				BestScore = input.ReadInt32();
				break;
			case 40u:
				UsedHintBits = input.ReadInt32();
				break;
			case 48u:
				PhotoCompleted = input.ReadBool();
				break;
			case 56u:
				Rewarded = input.ReadBool();
				break;
			case 66u:
				recentGuesses_.AddEntriesFrom(ref input, _repeated_recentGuesses_codec);
				break;
			case 72u:
				UnlockedHintCount = input.ReadInt32();
				break;
			case 82u:
				if (answer_ == null)
				{
					Answer = new GeographAnswer();
				}
				input.ReadMessage((IMessage)(object)Answer);
				break;
			case 90u:
				if (mapLocation_ == null)
				{
					MapLocation = new GeographMapLocation();
				}
				input.ReadMessage((IMessage)(object)MapLocation);
				break;
			case 96u:
				PhotoTime = input.ReadInt64();
				break;
			case 106u:
				usedHints_.AddEntriesFrom(ref input, _repeated_usedHints_codec);
				break;
			}
		}
	}
}
