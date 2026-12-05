using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BattleAntiCheatingLogNotify)]
public sealed class BattleAntiCheatingLogNotify : IMessage<BattleAntiCheatingLogNotify>, IMessage, IEquatable<BattleAntiCheatingLogNotify>, IDeepCloneable<BattleAntiCheatingLogNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LogTypeFieldNumber = 4;

	private int logType_;

	public const int LogIdFieldNumber = 7;

	private long logId_;

	public const int RoomIdFieldNumber = 6;

	private long roomId_;

	public const int BattleIdFieldNumber = 11;

	private long battleId_;

	public const int InstIdFieldNumber = 15;

	private int instId_;

	public const int TimoutSpanFieldNumber = 13;

	private int timoutSpan_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LogType
	{
		get
		{
			return logType_;
		}
		set
		{
			logType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LogId
	{
		get
		{
			return logId_;
		}
		set
		{
			logId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RoomId
	{
		get
		{
			return roomId_;
		}
		set
		{
			roomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BattleId
	{
		get
		{
			return battleId_;
		}
		set
		{
			battleId_ = value;
		}
	}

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
	public int TimoutSpan
	{
		get
		{
			return timoutSpan_;
		}
		set
		{
			timoutSpan_ = value;
		}
	}

	public static BattleAntiCheatingLogNotify Create()
	{
		return new BattleAntiCheatingLogNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleAntiCheatingLogNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleAntiCheatingLogNotify(BattleAntiCheatingLogNotify other)
		: this()
	{
		logType_ = other.logType_;
		logId_ = other.logId_;
		roomId_ = other.roomId_;
		battleId_ = other.battleId_;
		instId_ = other.instId_;
		timoutSpan_ = other.timoutSpan_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleAntiCheatingLogNotify Clone()
	{
		return new BattleAntiCheatingLogNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BattleAntiCheatingLogNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattleAntiCheatingLogNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LogType != other.LogType)
		{
			return false;
		}
		if (LogId != other.LogId)
		{
			return false;
		}
		if (RoomId != other.RoomId)
		{
			return false;
		}
		if (BattleId != other.BattleId)
		{
			return false;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (TimoutSpan != other.TimoutSpan)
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
		if (LogType != 0)
		{
			num ^= LogType.GetHashCode();
		}
		if (LogId != 0L)
		{
			num ^= LogId.GetHashCode();
		}
		if (RoomId != 0L)
		{
			num ^= RoomId.GetHashCode();
		}
		if (BattleId != 0L)
		{
			num ^= BattleId.GetHashCode();
		}
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (TimoutSpan != 0)
		{
			num ^= TimoutSpan.GetHashCode();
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
		if (LogType != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(LogType);
		}
		if (RoomId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(RoomId);
		}
		if (LogId != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(LogId);
		}
		if (BattleId != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(BattleId);
		}
		if (TimoutSpan != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TimoutSpan);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(InstId);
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
		if (LogType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LogType);
		}
		if (LogId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LogId);
		}
		if (RoomId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RoomId);
		}
		if (BattleId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BattleId);
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (TimoutSpan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimoutSpan);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattleAntiCheatingLogNotify other)
	{
		if (other != null)
		{
			if (other.LogType != 0)
			{
				LogType = other.LogType;
			}
			if (other.LogId != 0L)
			{
				LogId = other.LogId;
			}
			if (other.RoomId != 0L)
			{
				RoomId = other.RoomId;
			}
			if (other.BattleId != 0L)
			{
				BattleId = other.BattleId;
			}
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.TimoutSpan != 0)
			{
				TimoutSpan = other.TimoutSpan;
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
				LogType = input.ReadInt32();
				break;
			case 48u:
				RoomId = input.ReadInt64();
				break;
			case 56u:
				LogId = input.ReadInt64();
				break;
			case 88u:
				BattleId = input.ReadInt64();
				break;
			case 104u:
				TimoutSpan = input.ReadInt32();
				break;
			case 120u:
				InstId = input.ReadInt32();
				break;
			}
		}
	}
}
