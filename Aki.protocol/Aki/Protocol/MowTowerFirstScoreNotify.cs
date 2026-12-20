using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MowTowerFirstScoreNotify)]
public sealed class MowTowerFirstScoreNotify : IMessage<MowTowerFirstScoreNotify>, IMessage, IEquatable<MowTowerFirstScoreNotify>, IDeepCloneable<MowTowerFirstScoreNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelsIdFieldNumber = 6;

	private int levelsId_;

	public const int FirstKilMonsterScoreFieldNumber = 13;

	private int firstKilMonsterScore_;

	public const int FirstTimerScoreFieldNumber = 2;

	private int firstTimerScore_;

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

	public static MowTowerFirstScoreNotify Create()
	{
		return new MowTowerFirstScoreNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerFirstScoreNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerFirstScoreNotify(MowTowerFirstScoreNotify other)
		: this()
	{
		levelsId_ = other.levelsId_;
		firstKilMonsterScore_ = other.firstKilMonsterScore_;
		firstTimerScore_ = other.firstTimerScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerFirstScoreNotify Clone()
	{
		return new MowTowerFirstScoreNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MowTowerFirstScoreNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MowTowerFirstScoreNotify other)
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
		if (FirstTimerScore != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FirstTimerScore);
		}
		if (LevelsId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(LevelsId);
		}
		if (FirstKilMonsterScore != 0)
		{
			output.WriteRawTag((byte)104);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MowTowerFirstScoreNotify other)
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
				FirstTimerScore = input.ReadInt32();
				break;
			case 48u:
				LevelsId = input.ReadInt32();
				break;
			case 104u:
				FirstKilMonsterScore = input.ReadInt32();
				break;
			}
		}
	}
}
