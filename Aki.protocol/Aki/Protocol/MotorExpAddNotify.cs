using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorExpAddNotify)]
public sealed class MotorExpAddNotify : IMessage<MotorExpAddNotify>, IMessage, IEquatable<MotorExpAddNotify>, IDeepCloneable<MotorExpAddNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurExpFieldNumber = 12;

	private int curExp_;

	public const int AddExpFieldNumber = 13;

	private int addExp_;

	public const int CurLevelFieldNumber = 14;

	private int curLevel_;

	public const int MotorExpLimitGainDailyFieldNumber = 4;

	private int motorExpLimitGainDaily_;

	public const int MotorExpMonsterDropDailyLimitFieldNumber = 15;

	private int motorExpMonsterDropDailyLimit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurExp
	{
		get
		{
			return curExp_;
		}
		set
		{
			curExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AddExp
	{
		get
		{
			return addExp_;
		}
		set
		{
			addExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurLevel
	{
		get
		{
			return curLevel_;
		}
		set
		{
			curLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MotorExpLimitGainDaily
	{
		get
		{
			return motorExpLimitGainDaily_;
		}
		set
		{
			motorExpLimitGainDaily_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MotorExpMonsterDropDailyLimit
	{
		get
		{
			return motorExpMonsterDropDailyLimit_;
		}
		set
		{
			motorExpMonsterDropDailyLimit_ = value;
		}
	}

	public static MotorExpAddNotify Create()
	{
		return new MotorExpAddNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorExpAddNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorExpAddNotify(MotorExpAddNotify other)
		: this()
	{
		curExp_ = other.curExp_;
		addExp_ = other.addExp_;
		curLevel_ = other.curLevel_;
		motorExpLimitGainDaily_ = other.motorExpLimitGainDaily_;
		motorExpMonsterDropDailyLimit_ = other.motorExpMonsterDropDailyLimit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorExpAddNotify Clone()
	{
		return new MotorExpAddNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorExpAddNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorExpAddNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurExp != other.CurExp)
		{
			return false;
		}
		if (AddExp != other.AddExp)
		{
			return false;
		}
		if (CurLevel != other.CurLevel)
		{
			return false;
		}
		if (MotorExpLimitGainDaily != other.MotorExpLimitGainDaily)
		{
			return false;
		}
		if (MotorExpMonsterDropDailyLimit != other.MotorExpMonsterDropDailyLimit)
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
		if (CurExp != 0)
		{
			num ^= CurExp.GetHashCode();
		}
		if (AddExp != 0)
		{
			num ^= AddExp.GetHashCode();
		}
		if (CurLevel != 0)
		{
			num ^= CurLevel.GetHashCode();
		}
		if (MotorExpLimitGainDaily != 0)
		{
			num ^= MotorExpLimitGainDaily.GetHashCode();
		}
		if (MotorExpMonsterDropDailyLimit != 0)
		{
			num ^= MotorExpMonsterDropDailyLimit.GetHashCode();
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
		if (MotorExpLimitGainDaily != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MotorExpLimitGainDaily);
		}
		if (CurExp != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(CurExp);
		}
		if (AddExp != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(AddExp);
		}
		if (CurLevel != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(CurLevel);
		}
		if (MotorExpMonsterDropDailyLimit != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(MotorExpMonsterDropDailyLimit);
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
		if (CurExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurExp);
		}
		if (AddExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddExp);
		}
		if (CurLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurLevel);
		}
		if (MotorExpLimitGainDaily != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MotorExpLimitGainDaily);
		}
		if (MotorExpMonsterDropDailyLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MotorExpMonsterDropDailyLimit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorExpAddNotify other)
	{
		if (other != null)
		{
			if (other.CurExp != 0)
			{
				CurExp = other.CurExp;
			}
			if (other.AddExp != 0)
			{
				AddExp = other.AddExp;
			}
			if (other.CurLevel != 0)
			{
				CurLevel = other.CurLevel;
			}
			if (other.MotorExpLimitGainDaily != 0)
			{
				MotorExpLimitGainDaily = other.MotorExpLimitGainDaily;
			}
			if (other.MotorExpMonsterDropDailyLimit != 0)
			{
				MotorExpMonsterDropDailyLimit = other.MotorExpMonsterDropDailyLimit;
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
				MotorExpLimitGainDaily = input.ReadInt32();
				break;
			case 96u:
				CurExp = input.ReadInt32();
				break;
			case 104u:
				AddExp = input.ReadInt32();
				break;
			case 112u:
				CurLevel = input.ReadInt32();
				break;
			case 120u:
				MotorExpMonsterDropDailyLimit = input.ReadInt32();
				break;
			}
		}
	}
}
