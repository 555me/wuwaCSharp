using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BattleScoreNotify)]
public sealed class BattleScoreNotify : IMessage<BattleScoreNotify>, IMessage, IEquatable<BattleScoreNotify>, IDeepCloneable<BattleScoreNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BattleScoreConfIdFieldNumber = 9;

	private int battleScoreConfId_;

	public const int ScoreTotalFieldNumber = 2;

	private int scoreTotal_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BattleScoreConfId
	{
		get
		{
			return battleScoreConfId_;
		}
		set
		{
			battleScoreConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ScoreTotal
	{
		get
		{
			return scoreTotal_;
		}
		set
		{
			scoreTotal_ = value;
		}
	}

	public static BattleScoreNotify Create()
	{
		return new BattleScoreNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleScoreNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleScoreNotify(BattleScoreNotify other)
		: this()
	{
		battleScoreConfId_ = other.battleScoreConfId_;
		scoreTotal_ = other.scoreTotal_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleScoreNotify Clone()
	{
		return new BattleScoreNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BattleScoreNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattleScoreNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BattleScoreConfId != other.BattleScoreConfId)
		{
			return false;
		}
		if (ScoreTotal != other.ScoreTotal)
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
		if (BattleScoreConfId != 0)
		{
			num ^= BattleScoreConfId.GetHashCode();
		}
		if (ScoreTotal != 0)
		{
			num ^= ScoreTotal.GetHashCode();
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
		if (ScoreTotal != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ScoreTotal);
		}
		if (BattleScoreConfId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(BattleScoreConfId);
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
		if (BattleScoreConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleScoreConfId);
		}
		if (ScoreTotal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreTotal);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattleScoreNotify other)
	{
		if (other != null)
		{
			if (other.BattleScoreConfId != 0)
			{
				BattleScoreConfId = other.BattleScoreConfId;
			}
			if (other.ScoreTotal != 0)
			{
				ScoreTotal = other.ScoreTotal;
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
				ScoreTotal = input.ReadInt32();
				break;
			case 72u:
				BattleScoreConfId = input.ReadInt32();
				break;
			}
		}
	}
}
