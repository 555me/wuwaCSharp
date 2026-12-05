using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueInsEntry : IMessage<RoverRogueInsEntry>, IMessage, IEquatable<RoverRogueInsEntry>, IDeepCloneable<RoverRogueInsEntry>, IBufferMessage
{
	private static readonly MessageParser<RoverRogueInsEntry> _parser = new MessageParser<RoverRogueInsEntry>((Func<RoverRogueInsEntry>)(() => new RoverRogueInsEntry()));

	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 1;

	private int instId_;

	public const int DifficultyNameFieldNumber = 2;

	private string difficultyName_ = "";

	public const int LevelFieldNumber = 3;

	private int level_;

	public const int ExpectedTimeMinSecFieldNumber = 4;

	private int expectedTimeMinSec_;

	public const int ExpectedTimeMaxSecFieldNumber = 5;

	private int expectedTimeMaxSec_;

	public const int UnlockedFieldNumber = 6;

	private bool unlocked_;

	public const int BestGradeFieldNumber = 7;

	private RoverRogueGrade bestGrade_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoverRogueInsEntry> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DifficultyName
	{
		get
		{
			return difficultyName_;
		}
		set
		{
			difficultyName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExpectedTimeMinSec
	{
		get
		{
			return expectedTimeMinSec_;
		}
		set
		{
			expectedTimeMinSec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExpectedTimeMaxSec
	{
		get
		{
			return expectedTimeMaxSec_;
		}
		set
		{
			expectedTimeMaxSec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Unlocked
	{
		get
		{
			return unlocked_;
		}
		set
		{
			unlocked_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGrade BestGrade
	{
		get
		{
			return bestGrade_;
		}
		set
		{
			bestGrade_ = value;
		}
	}

	public static RoverRogueInsEntry Create()
	{
		return new RoverRogueInsEntry();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueInsEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueInsEntry(RoverRogueInsEntry other)
		: this()
	{
		instId_ = other.instId_;
		difficultyName_ = other.difficultyName_;
		level_ = other.level_;
		expectedTimeMinSec_ = other.expectedTimeMinSec_;
		expectedTimeMaxSec_ = other.expectedTimeMaxSec_;
		unlocked_ = other.unlocked_;
		bestGrade_ = other.bestGrade_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueInsEntry Clone()
	{
		return new RoverRogueInsEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueInsEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueInsEntry other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (DifficultyName != other.DifficultyName)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (ExpectedTimeMinSec != other.ExpectedTimeMinSec)
		{
			return false;
		}
		if (ExpectedTimeMaxSec != other.ExpectedTimeMaxSec)
		{
			return false;
		}
		if (Unlocked != other.Unlocked)
		{
			return false;
		}
		if (BestGrade != other.BestGrade)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (DifficultyName.Length != 0)
		{
			num ^= DifficultyName.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (ExpectedTimeMinSec != 0)
		{
			num ^= ExpectedTimeMinSec.GetHashCode();
		}
		if (ExpectedTimeMaxSec != 0)
		{
			num ^= ExpectedTimeMaxSec.GetHashCode();
		}
		if (Unlocked)
		{
			num ^= Unlocked.GetHashCode();
		}
		if (BestGrade != RoverRogueGrade.B)
		{
			num ^= BestGrade.GetHashCode();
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(InstId);
		}
		if (DifficultyName.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(DifficultyName);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Level);
		}
		if (ExpectedTimeMinSec != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ExpectedTimeMinSec);
		}
		if (ExpectedTimeMaxSec != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ExpectedTimeMaxSec);
		}
		if (Unlocked)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(Unlocked);
		}
		if (BestGrade != RoverRogueGrade.B)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)BestGrade);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (DifficultyName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DifficultyName);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (ExpectedTimeMinSec != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpectedTimeMinSec);
		}
		if (ExpectedTimeMaxSec != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpectedTimeMaxSec);
		}
		if (Unlocked)
		{
			num += 2;
		}
		if (BestGrade != RoverRogueGrade.B)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BestGrade);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueInsEntry other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.DifficultyName.Length != 0)
			{
				DifficultyName = other.DifficultyName;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.ExpectedTimeMinSec != 0)
			{
				ExpectedTimeMinSec = other.ExpectedTimeMinSec;
			}
			if (other.ExpectedTimeMaxSec != 0)
			{
				ExpectedTimeMaxSec = other.ExpectedTimeMaxSec;
			}
			if (other.Unlocked)
			{
				Unlocked = other.Unlocked;
			}
			if (other.BestGrade != RoverRogueGrade.B)
			{
				BestGrade = other.BestGrade;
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
				InstId = input.ReadInt32();
				break;
			case 18u:
				DifficultyName = input.ReadString();
				break;
			case 24u:
				Level = input.ReadInt32();
				break;
			case 32u:
				ExpectedTimeMinSec = input.ReadInt32();
				break;
			case 40u:
				ExpectedTimeMaxSec = input.ReadInt32();
				break;
			case 48u:
				Unlocked = input.ReadBool();
				break;
			case 56u:
				BestGrade = (RoverRogueGrade)input.ReadEnum();
				break;
			}
		}
	}
}
