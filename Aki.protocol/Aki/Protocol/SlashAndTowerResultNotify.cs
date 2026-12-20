using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SlashAndTowerResultNotify)]
public sealed class SlashAndTowerResultNotify : IMessage<SlashAndTowerResultNotify>, IMessage, IEquatable<SlashAndTowerResultNotify>, IDeepCloneable<SlashAndTowerResultNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelsIdFieldNumber = 13;

	private int levelsId_;

	public const int FirstKillMonsterScoreFieldNumber = 11;

	private int firstKillMonsterScore_;

	public const int FirstRoundScoreFieldNumber = 12;

	private int firstRoundScore_;

	public const int SecondKillMonsterScoreFieldNumber = 15;

	private int secondKillMonsterScore_;

	public const int SecondRoundScoreFieldNumber = 7;

	private int secondRoundScore_;

	public const int FirstFormationFieldNumber = 10;

	private BattleFormation firstFormation_;

	public const int SecondFormationFieldNumber = 8;

	private BattleFormation secondFormation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelsId
	{
		get
		{
			return levelsId_;
		}
		set
		{
			levelsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FirstKillMonsterScore
	{
		get
		{
			return firstKillMonsterScore_;
		}
		set
		{
			firstKillMonsterScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FirstRoundScore
	{
		get
		{
			return firstRoundScore_;
		}
		set
		{
			firstRoundScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SecondKillMonsterScore
	{
		get
		{
			return secondKillMonsterScore_;
		}
		set
		{
			secondKillMonsterScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SecondRoundScore
	{
		get
		{
			return secondRoundScore_;
		}
		set
		{
			secondRoundScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleFormation FirstFormation
	{
		get
		{
			return firstFormation_;
		}
		set
		{
			firstFormation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleFormation SecondFormation
	{
		get
		{
			return secondFormation_;
		}
		set
		{
			secondFormation_ = value;
		}
	}

	public static SlashAndTowerResultNotify Create()
	{
		return new SlashAndTowerResultNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashAndTowerResultNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashAndTowerResultNotify(SlashAndTowerResultNotify other)
		: this()
	{
		levelsId_ = other.levelsId_;
		firstKillMonsterScore_ = other.firstKillMonsterScore_;
		firstRoundScore_ = other.firstRoundScore_;
		secondKillMonsterScore_ = other.secondKillMonsterScore_;
		secondRoundScore_ = other.secondRoundScore_;
		firstFormation_ = ((other.firstFormation_ != null) ? other.firstFormation_.Clone() : null);
		secondFormation_ = ((other.secondFormation_ != null) ? other.secondFormation_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashAndTowerResultNotify Clone()
	{
		return new SlashAndTowerResultNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SlashAndTowerResultNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SlashAndTowerResultNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelsId != other.LevelsId)
		{
			return false;
		}
		if (FirstKillMonsterScore != other.FirstKillMonsterScore)
		{
			return false;
		}
		if (FirstRoundScore != other.FirstRoundScore)
		{
			return false;
		}
		if (SecondKillMonsterScore != other.SecondKillMonsterScore)
		{
			return false;
		}
		if (SecondRoundScore != other.SecondRoundScore)
		{
			return false;
		}
		if (!object.Equals(FirstFormation, other.FirstFormation))
		{
			return false;
		}
		if (!object.Equals(SecondFormation, other.SecondFormation))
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
		if (LevelsId != 0)
		{
			num ^= LevelsId.GetHashCode();
		}
		if (FirstKillMonsterScore != 0)
		{
			num ^= FirstKillMonsterScore.GetHashCode();
		}
		if (FirstRoundScore != 0)
		{
			num ^= FirstRoundScore.GetHashCode();
		}
		if (SecondKillMonsterScore != 0)
		{
			num ^= SecondKillMonsterScore.GetHashCode();
		}
		if (SecondRoundScore != 0)
		{
			num ^= SecondRoundScore.GetHashCode();
		}
		if (firstFormation_ != null)
		{
			num ^= FirstFormation.GetHashCode();
		}
		if (secondFormation_ != null)
		{
			num ^= SecondFormation.GetHashCode();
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
		if (SecondRoundScore != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(SecondRoundScore);
		}
		if (secondFormation_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)SecondFormation);
		}
		if (firstFormation_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)FirstFormation);
		}
		if (FirstKillMonsterScore != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(FirstKillMonsterScore);
		}
		if (FirstRoundScore != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(FirstRoundScore);
		}
		if (LevelsId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(LevelsId);
		}
		if (SecondKillMonsterScore != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(SecondKillMonsterScore);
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
		if (LevelsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelsId);
		}
		if (FirstKillMonsterScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstKillMonsterScore);
		}
		if (FirstRoundScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstRoundScore);
		}
		if (SecondKillMonsterScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondKillMonsterScore);
		}
		if (SecondRoundScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondRoundScore);
		}
		if (firstFormation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FirstFormation);
		}
		if (secondFormation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SecondFormation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SlashAndTowerResultNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.LevelsId != 0)
		{
			LevelsId = other.LevelsId;
		}
		if (other.FirstKillMonsterScore != 0)
		{
			FirstKillMonsterScore = other.FirstKillMonsterScore;
		}
		if (other.FirstRoundScore != 0)
		{
			FirstRoundScore = other.FirstRoundScore;
		}
		if (other.SecondKillMonsterScore != 0)
		{
			SecondKillMonsterScore = other.SecondKillMonsterScore;
		}
		if (other.SecondRoundScore != 0)
		{
			SecondRoundScore = other.SecondRoundScore;
		}
		if (other.firstFormation_ != null)
		{
			if (firstFormation_ == null)
			{
				FirstFormation = new BattleFormation();
			}
			FirstFormation.MergeFrom(other.FirstFormation);
		}
		if (other.secondFormation_ != null)
		{
			if (secondFormation_ == null)
			{
				SecondFormation = new BattleFormation();
			}
			SecondFormation.MergeFrom(other.SecondFormation);
		}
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
			case 56u:
				SecondRoundScore = input.ReadInt32();
				break;
			case 66u:
				if (secondFormation_ == null)
				{
					SecondFormation = new BattleFormation();
				}
				input.ReadMessage((IMessage)(object)SecondFormation);
				break;
			case 82u:
				if (firstFormation_ == null)
				{
					FirstFormation = new BattleFormation();
				}
				input.ReadMessage((IMessage)(object)FirstFormation);
				break;
			case 88u:
				FirstKillMonsterScore = input.ReadInt32();
				break;
			case 96u:
				FirstRoundScore = input.ReadInt32();
				break;
			case 104u:
				LevelsId = input.ReadInt32();
				break;
			case 120u:
				SecondKillMonsterScore = input.ReadInt32();
				break;
			}
		}
	}
}
