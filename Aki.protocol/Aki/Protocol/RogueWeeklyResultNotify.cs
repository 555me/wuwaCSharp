using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueWeeklyResultNotify)]
public sealed class RogueWeeklyResultNotify : IMessage<RogueWeeklyResultNotify>, IMessage, IEquatable<RogueWeeklyResultNotify>, IDeepCloneable<RogueWeeklyResultNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurLayerFieldNumber = 11;

	private int curLayer_;

	public const int MaxLayerFieldNumber = 4;

	private int maxLayer_;

	public const int ScoreFieldNumber = 10;

	private int score_;

	public const int ExtraScoreFieldNumber = 9;

	private int extraScore_;

	public const int UseRecommendRoleFieldNumber = 7;

	private bool useRecommendRole_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurLayer
	{
		get
		{
			return curLayer_;
		}
		set
		{
			curLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxLayer
	{
		get
		{
			return maxLayer_;
		}
		set
		{
			maxLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExtraScore
	{
		get
		{
			return extraScore_;
		}
		set
		{
			extraScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseRecommendRole
	{
		get
		{
			return useRecommendRole_;
		}
		set
		{
			useRecommendRole_ = value;
		}
	}

	public static RogueWeeklyResultNotify Create()
	{
		return new RogueWeeklyResultNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyResultNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyResultNotify(RogueWeeklyResultNotify other)
		: this()
	{
		curLayer_ = other.curLayer_;
		maxLayer_ = other.maxLayer_;
		score_ = other.score_;
		extraScore_ = other.extraScore_;
		useRecommendRole_ = other.useRecommendRole_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyResultNotify Clone()
	{
		return new RogueWeeklyResultNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWeeklyResultNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWeeklyResultNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurLayer != other.CurLayer)
		{
			return false;
		}
		if (MaxLayer != other.MaxLayer)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (ExtraScore != other.ExtraScore)
		{
			return false;
		}
		if (UseRecommendRole != other.UseRecommendRole)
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
		if (CurLayer != 0)
		{
			num ^= CurLayer.GetHashCode();
		}
		if (MaxLayer != 0)
		{
			num ^= MaxLayer.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (ExtraScore != 0)
		{
			num ^= ExtraScore.GetHashCode();
		}
		if (UseRecommendRole)
		{
			num ^= UseRecommendRole.GetHashCode();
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
		if (MaxLayer != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MaxLayer);
		}
		if (UseRecommendRole)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(UseRecommendRole);
		}
		if (ExtraScore != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ExtraScore);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(Score);
		}
		if (CurLayer != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(CurLayer);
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
		if (CurLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurLayer);
		}
		if (MaxLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLayer);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (ExtraScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraScore);
		}
		if (UseRecommendRole)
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
	public void MergeFrom(RogueWeeklyResultNotify other)
	{
		if (other != null)
		{
			if (other.CurLayer != 0)
			{
				CurLayer = other.CurLayer;
			}
			if (other.MaxLayer != 0)
			{
				MaxLayer = other.MaxLayer;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.ExtraScore != 0)
			{
				ExtraScore = other.ExtraScore;
			}
			if (other.UseRecommendRole)
			{
				UseRecommendRole = other.UseRecommendRole;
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
			case 32u:
				MaxLayer = input.ReadInt32();
				break;
			case 56u:
				UseRecommendRole = input.ReadBool();
				break;
			case 72u:
				ExtraScore = input.ReadInt32();
				break;
			case 80u:
				Score = input.ReadInt32();
				break;
			case 88u:
				CurLayer = input.ReadInt32();
				break;
			}
		}
	}
}
