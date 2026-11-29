using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorFightLevelPb : IMessage<MotorFightLevelPb>, IMessage, IEquatable<MotorFightLevelPb>, IDeepCloneable<MotorFightLevelPb>, IBufferMessage
{
	private static readonly MessageParser<MotorFightLevelPb> _parser = new MessageParser<MotorFightLevelPb>((Func<MotorFightLevelPb>)(() => new MotorFightLevelPb()));

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int OpenTimeFieldNumber = 2;

	private long openTime_;

	public const int ClearedFieldNumber = 3;

	private bool cleared_;

	public const int BestScoreFieldNumber = 4;

	private int bestScore_;

	public const int LastRoleIdFieldNumber = 5;

	private int lastRoleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotorFightLevelPb> Parser => _parser;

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
	public long OpenTime
	{
		get
		{
			return openTime_;
		}
		set
		{
			openTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Cleared
	{
		get
		{
			return cleared_;
		}
		set
		{
			cleared_ = value;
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
	public int LastRoleId
	{
		get
		{
			return lastRoleId_;
		}
		set
		{
			lastRoleId_ = value;
		}
	}

	public static MotorFightLevelPb Create()
	{
		return new MotorFightLevelPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightLevelPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightLevelPb(MotorFightLevelPb other)
		: this()
	{
		levelId_ = other.levelId_;
		openTime_ = other.openTime_;
		cleared_ = other.cleared_;
		bestScore_ = other.bestScore_;
		lastRoleId_ = other.lastRoleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightLevelPb Clone()
	{
		return new MotorFightLevelPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightLevelPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightLevelPb other)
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
		if (OpenTime != other.OpenTime)
		{
			return false;
		}
		if (Cleared != other.Cleared)
		{
			return false;
		}
		if (BestScore != other.BestScore)
		{
			return false;
		}
		if (LastRoleId != other.LastRoleId)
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
		if (OpenTime != 0L)
		{
			num ^= OpenTime.GetHashCode();
		}
		if (Cleared)
		{
			num ^= Cleared.GetHashCode();
		}
		if (BestScore != 0)
		{
			num ^= BestScore.GetHashCode();
		}
		if (LastRoleId != 0)
		{
			num ^= LastRoleId.GetHashCode();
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
		if (OpenTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(OpenTime);
		}
		if (Cleared)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(Cleared);
		}
		if (BestScore != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BestScore);
		}
		if (LastRoleId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(LastRoleId);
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
		if (OpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OpenTime);
		}
		if (Cleared)
		{
			num += 2;
		}
		if (BestScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BestScore);
		}
		if (LastRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastRoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightLevelPb other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.OpenTime != 0L)
			{
				OpenTime = other.OpenTime;
			}
			if (other.Cleared)
			{
				Cleared = other.Cleared;
			}
			if (other.BestScore != 0)
			{
				BestScore = other.BestScore;
			}
			if (other.LastRoleId != 0)
			{
				LastRoleId = other.LastRoleId;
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
				OpenTime = input.ReadInt64();
				break;
			case 24u:
				Cleared = input.ReadBool();
				break;
			case 32u:
				BestScore = input.ReadInt32();
				break;
			case 40u:
				LastRoleId = input.ReadInt32();
				break;
			}
		}
	}
}
