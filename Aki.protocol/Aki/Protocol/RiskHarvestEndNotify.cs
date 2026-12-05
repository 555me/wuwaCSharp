using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RiskHarvestEndNotify)]
public sealed class RiskHarvestEndNotify : IMessage<RiskHarvestEndNotify>, IMessage, IEquatable<RiskHarvestEndNotify>, IDeepCloneable<RiskHarvestEndNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 12;

	private int id_;

	public const int TotalScoreFieldNumber = 10;

	private int totalScore_;

	public const int TimeScoreFieldNumber = 7;

	private int timeScore_;

	public const int MonsterScoreFieldNumber = 2;

	private int monsterScore_;

	public const int PassFieldNumber = 5;

	private bool pass_;

	public const int InstScoreFieldNumber = 15;

	private int instScore_;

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
	public int TotalScore
	{
		get
		{
			return totalScore_;
		}
		set
		{
			totalScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TimeScore
	{
		get
		{
			return timeScore_;
		}
		set
		{
			timeScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MonsterScore
	{
		get
		{
			return monsterScore_;
		}
		set
		{
			monsterScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Pass
	{
		get
		{
			return pass_;
		}
		set
		{
			pass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstScore
	{
		get
		{
			return instScore_;
		}
		set
		{
			instScore_ = value;
		}
	}

	public static RiskHarvestEndNotify Create()
	{
		return new RiskHarvestEndNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestEndNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestEndNotify(RiskHarvestEndNotify other)
		: this()
	{
		id_ = other.id_;
		totalScore_ = other.totalScore_;
		timeScore_ = other.timeScore_;
		monsterScore_ = other.monsterScore_;
		pass_ = other.pass_;
		instScore_ = other.instScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestEndNotify Clone()
	{
		return new RiskHarvestEndNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RiskHarvestEndNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RiskHarvestEndNotify other)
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
		if (TotalScore != other.TotalScore)
		{
			return false;
		}
		if (TimeScore != other.TimeScore)
		{
			return false;
		}
		if (MonsterScore != other.MonsterScore)
		{
			return false;
		}
		if (Pass != other.Pass)
		{
			return false;
		}
		if (InstScore != other.InstScore)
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
		if (TotalScore != 0)
		{
			num ^= TotalScore.GetHashCode();
		}
		if (TimeScore != 0)
		{
			num ^= TimeScore.GetHashCode();
		}
		if (MonsterScore != 0)
		{
			num ^= MonsterScore.GetHashCode();
		}
		if (Pass)
		{
			num ^= Pass.GetHashCode();
		}
		if (InstScore != 0)
		{
			num ^= InstScore.GetHashCode();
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
		if (MonsterScore != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MonsterScore);
		}
		if (Pass)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(Pass);
		}
		if (TimeScore != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(TimeScore);
		}
		if (TotalScore != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(TotalScore);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Id);
		}
		if (InstScore != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(InstScore);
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
		if (TotalScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalScore);
		}
		if (TimeScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeScore);
		}
		if (MonsterScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterScore);
		}
		if (Pass)
		{
			num += 2;
		}
		if (InstScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RiskHarvestEndNotify other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.TotalScore != 0)
			{
				TotalScore = other.TotalScore;
			}
			if (other.TimeScore != 0)
			{
				TimeScore = other.TimeScore;
			}
			if (other.MonsterScore != 0)
			{
				MonsterScore = other.MonsterScore;
			}
			if (other.Pass)
			{
				Pass = other.Pass;
			}
			if (other.InstScore != 0)
			{
				InstScore = other.InstScore;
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
				MonsterScore = input.ReadInt32();
				break;
			case 40u:
				Pass = input.ReadBool();
				break;
			case 56u:
				TimeScore = input.ReadInt32();
				break;
			case 80u:
				TotalScore = input.ReadInt32();
				break;
			case 96u:
				Id = input.ReadInt32();
				break;
			case 120u:
				InstScore = input.ReadInt32();
				break;
			}
		}
	}
}
