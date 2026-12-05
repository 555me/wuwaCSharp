using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MowTowerResultNotify)]
public sealed class MowTowerResultNotify : IMessage<MowTowerResultNotify>, IMessage, IEquatable<MowTowerResultNotify>, IDeepCloneable<MowTowerResultNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelsIdFieldNumber = 2;

	private int levelsId_;

	public const int FirstKilMonsterScoreFieldNumber = 15;

	private int firstKilMonsterScore_;

	public const int FirstTimerScoreFieldNumber = 3;

	private int firstTimerScore_;

	public const int SecondKilMonsterScoreFieldNumber = 14;

	private int secondKilMonsterScore_;

	public const int SecondTimerScoreFieldNumber = 11;

	private int secondTimerScore_;

	public const int HighScoreFieldNumber = 9;

	private int highScore_;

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
	public int FirstKilMonsterScore
	{
		get
		{
			return firstKilMonsterScore_;
		}
		set
		{
			firstKilMonsterScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FirstTimerScore
	{
		get
		{
			return firstTimerScore_;
		}
		set
		{
			firstTimerScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SecondKilMonsterScore
	{
		get
		{
			return secondKilMonsterScore_;
		}
		set
		{
			secondKilMonsterScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SecondTimerScore
	{
		get
		{
			return secondTimerScore_;
		}
		set
		{
			secondTimerScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HighScore
	{
		get
		{
			return highScore_;
		}
		set
		{
			highScore_ = value;
		}
	}

	public static MowTowerResultNotify Create()
	{
		return new MowTowerResultNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerResultNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerResultNotify(MowTowerResultNotify other)
		: this()
	{
		levelsId_ = other.levelsId_;
		firstKilMonsterScore_ = other.firstKilMonsterScore_;
		firstTimerScore_ = other.firstTimerScore_;
		secondKilMonsterScore_ = other.secondKilMonsterScore_;
		secondTimerScore_ = other.secondTimerScore_;
		highScore_ = other.highScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerResultNotify Clone()
	{
		return new MowTowerResultNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MowTowerResultNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MowTowerResultNotify other)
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
		if (FirstKilMonsterScore != other.FirstKilMonsterScore)
		{
			return false;
		}
		if (FirstTimerScore != other.FirstTimerScore)
		{
			return false;
		}
		if (SecondKilMonsterScore != other.SecondKilMonsterScore)
		{
			return false;
		}
		if (SecondTimerScore != other.SecondTimerScore)
		{
			return false;
		}
		if (HighScore != other.HighScore)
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
		if (FirstKilMonsterScore != 0)
		{
			num ^= FirstKilMonsterScore.GetHashCode();
		}
		if (FirstTimerScore != 0)
		{
			num ^= FirstTimerScore.GetHashCode();
		}
		if (SecondKilMonsterScore != 0)
		{
			num ^= SecondKilMonsterScore.GetHashCode();
		}
		if (SecondTimerScore != 0)
		{
			num ^= SecondTimerScore.GetHashCode();
		}
		if (HighScore != 0)
		{
			num ^= HighScore.GetHashCode();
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
		if (LevelsId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LevelsId);
		}
		if (FirstTimerScore != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(FirstTimerScore);
		}
		if (HighScore != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(HighScore);
		}
		if (SecondTimerScore != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(SecondTimerScore);
		}
		if (SecondKilMonsterScore != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(SecondKilMonsterScore);
		}
		if (FirstKilMonsterScore != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(FirstKilMonsterScore);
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
		if (FirstKilMonsterScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstKilMonsterScore);
		}
		if (FirstTimerScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstTimerScore);
		}
		if (SecondKilMonsterScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondKilMonsterScore);
		}
		if (SecondTimerScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondTimerScore);
		}
		if (HighScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MowTowerResultNotify other)
	{
		if (other != null)
		{
			if (other.LevelsId != 0)
			{
				LevelsId = other.LevelsId;
			}
			if (other.FirstKilMonsterScore != 0)
			{
				FirstKilMonsterScore = other.FirstKilMonsterScore;
			}
			if (other.FirstTimerScore != 0)
			{
				FirstTimerScore = other.FirstTimerScore;
			}
			if (other.SecondKilMonsterScore != 0)
			{
				SecondKilMonsterScore = other.SecondKilMonsterScore;
			}
			if (other.SecondTimerScore != 0)
			{
				SecondTimerScore = other.SecondTimerScore;
			}
			if (other.HighScore != 0)
			{
				HighScore = other.HighScore;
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
			case 16u:
				LevelsId = input.ReadInt32();
				break;
			case 24u:
				FirstTimerScore = input.ReadInt32();
				break;
			case 72u:
				HighScore = input.ReadInt32();
				break;
			case 88u:
				SecondTimerScore = input.ReadInt32();
				break;
			case 112u:
				SecondKilMonsterScore = input.ReadInt32();
				break;
			case 120u:
				FirstKilMonsterScore = input.ReadInt32();
				break;
			}
		}
	}
}
