using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CaughtInfo : IMessage<CaughtInfo>, IMessage, IEquatable<CaughtInfo>, IDeepCloneable<CaughtInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AttackerFieldNumber = 1;

	private long attacker_;

	public const int CaughtInfoIdFieldNumber = 2;

	private long caughtInfoId_;

	public const int IsEndFieldNumber = 3;

	private bool isEnd_;

	public const int FightStateFieldNumber = 4;

	private int fightState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Attacker
	{
		get
		{
			return attacker_;
		}
		set
		{
			attacker_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CaughtInfoId
	{
		get
		{
			return caughtInfoId_;
		}
		set
		{
			caughtInfoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsEnd
	{
		get
		{
			return isEnd_;
		}
		set
		{
			isEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FightState
	{
		get
		{
			return fightState_;
		}
		set
		{
			fightState_ = value;
		}
	}

	public static CaughtInfo Create()
	{
		return new CaughtInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CaughtInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CaughtInfo(CaughtInfo other)
		: this()
	{
		attacker_ = other.attacker_;
		caughtInfoId_ = other.caughtInfoId_;
		isEnd_ = other.isEnd_;
		fightState_ = other.fightState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CaughtInfo Clone()
	{
		return new CaughtInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CaughtInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CaughtInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Attacker != other.Attacker)
		{
			return false;
		}
		if (CaughtInfoId != other.CaughtInfoId)
		{
			return false;
		}
		if (IsEnd != other.IsEnd)
		{
			return false;
		}
		if (FightState != other.FightState)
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
		if (Attacker != 0L)
		{
			num ^= Attacker.GetHashCode();
		}
		if (CaughtInfoId != 0L)
		{
			num ^= CaughtInfoId.GetHashCode();
		}
		if (IsEnd)
		{
			num ^= IsEnd.GetHashCode();
		}
		if (FightState != 0)
		{
			num ^= FightState.GetHashCode();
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
		if (Attacker != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(Attacker);
		}
		if (CaughtInfoId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(CaughtInfoId);
		}
		if (IsEnd)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsEnd);
		}
		if (FightState != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(FightState);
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
		if (Attacker != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Attacker);
		}
		if (CaughtInfoId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CaughtInfoId);
		}
		if (IsEnd)
		{
			num += 2;
		}
		if (FightState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FightState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CaughtInfo other)
	{
		if (other != null)
		{
			if (other.Attacker != 0L)
			{
				Attacker = other.Attacker;
			}
			if (other.CaughtInfoId != 0L)
			{
				CaughtInfoId = other.CaughtInfoId;
			}
			if (other.IsEnd)
			{
				IsEnd = other.IsEnd;
			}
			if (other.FightState != 0)
			{
				FightState = other.FightState;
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
				Attacker = input.ReadInt64();
				break;
			case 16u:
				CaughtInfoId = input.ReadInt64();
				break;
			case 24u:
				IsEnd = input.ReadBool();
				break;
			case 32u:
				FightState = input.ReadInt32();
				break;
			}
		}
	}
}
