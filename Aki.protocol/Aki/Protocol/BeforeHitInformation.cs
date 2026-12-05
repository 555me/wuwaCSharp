using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BeforeHitInformation : IMessage<BeforeHitInformation>, IMessage, IEquatable<BeforeHitInformation>, IDeepCloneable<BeforeHitInformation>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private long id_;

	public const int FightStateFieldNumber = 2;

	private int fightState_;

	public const int TriggerCounterTypeFieldNumber = 3;

	private int triggerCounterType_;

	public const int CounterAnIndexFieldNumber = 4;

	private int counterAnIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Id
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TriggerCounterType
	{
		get
		{
			return triggerCounterType_;
		}
		set
		{
			triggerCounterType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CounterAnIndex
	{
		get
		{
			return counterAnIndex_;
		}
		set
		{
			counterAnIndex_ = value;
		}
	}

	public static BeforeHitInformation Create()
	{
		return new BeforeHitInformation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeforeHitInformation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeforeHitInformation(BeforeHitInformation other)
		: this()
	{
		id_ = other.id_;
		fightState_ = other.fightState_;
		triggerCounterType_ = other.triggerCounterType_;
		counterAnIndex_ = other.counterAnIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeforeHitInformation Clone()
	{
		return new BeforeHitInformation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BeforeHitInformation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BeforeHitInformation other)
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
		if (FightState != other.FightState)
		{
			return false;
		}
		if (TriggerCounterType != other.TriggerCounterType)
		{
			return false;
		}
		if (CounterAnIndex != other.CounterAnIndex)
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
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (FightState != 0)
		{
			num ^= FightState.GetHashCode();
		}
		if (TriggerCounterType != 0)
		{
			num ^= TriggerCounterType.GetHashCode();
		}
		if (CounterAnIndex != 0)
		{
			num ^= CounterAnIndex.GetHashCode();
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
		if (Id != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(Id);
		}
		if (FightState != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FightState);
		}
		if (TriggerCounterType != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TriggerCounterType);
		}
		if (CounterAnIndex != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CounterAnIndex);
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
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		if (FightState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FightState);
		}
		if (TriggerCounterType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerCounterType);
		}
		if (CounterAnIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CounterAnIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BeforeHitInformation other)
	{
		if (other != null)
		{
			if (other.Id != 0L)
			{
				Id = other.Id;
			}
			if (other.FightState != 0)
			{
				FightState = other.FightState;
			}
			if (other.TriggerCounterType != 0)
			{
				TriggerCounterType = other.TriggerCounterType;
			}
			if (other.CounterAnIndex != 0)
			{
				CounterAnIndex = other.CounterAnIndex;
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
				Id = input.ReadInt64();
				break;
			case 16u:
				FightState = input.ReadInt32();
				break;
			case 24u:
				TriggerCounterType = input.ReadInt32();
				break;
			case 32u:
				CounterAnIndex = input.ReadInt32();
				break;
			}
		}
	}
}
