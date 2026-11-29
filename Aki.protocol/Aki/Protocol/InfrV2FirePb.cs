using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InfrV2FirePb : IMessage<InfrV2FirePb>, IMessage, IEquatable<InfrV2FirePb>, IDeepCloneable<InfrV2FirePb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FireExpFieldNumber = 1;

	private long fireExp_;

	public const int FireLevelFieldNumber = 2;

	private int fireLevel_;

	public const int FireLevelReachTimeFieldNumber = 3;

	private long fireLevelReachTime_;

	public const int FireStatusFieldNumber = 4;

	private InfrV2StatusPb fireStatus_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FireExp
	{
		get
		{
			return fireExp_;
		}
		set
		{
			fireExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FireLevel
	{
		get
		{
			return fireLevel_;
		}
		set
		{
			fireLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FireLevelReachTime
	{
		get
		{
			return fireLevelReachTime_;
		}
		set
		{
			fireLevelReachTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2StatusPb FireStatus
	{
		get
		{
			return fireStatus_;
		}
		set
		{
			fireStatus_ = value;
		}
	}

	public static InfrV2FirePb Create()
	{
		return new InfrV2FirePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2FirePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2FirePb(InfrV2FirePb other)
		: this()
	{
		fireExp_ = other.fireExp_;
		fireLevel_ = other.fireLevel_;
		fireLevelReachTime_ = other.fireLevelReachTime_;
		fireStatus_ = other.fireStatus_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2FirePb Clone()
	{
		return new InfrV2FirePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfrV2FirePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfrV2FirePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FireExp != other.FireExp)
		{
			return false;
		}
		if (FireLevel != other.FireLevel)
		{
			return false;
		}
		if (FireLevelReachTime != other.FireLevelReachTime)
		{
			return false;
		}
		if (FireStatus != other.FireStatus)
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
		if (FireExp != 0L)
		{
			num ^= FireExp.GetHashCode();
		}
		if (FireLevel != 0)
		{
			num ^= FireLevel.GetHashCode();
		}
		if (FireLevelReachTime != 0L)
		{
			num ^= FireLevelReachTime.GetHashCode();
		}
		if (FireStatus != InfrV2StatusPb.InfrV2StatusLock)
		{
			num ^= FireStatus.GetHashCode();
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
		if (FireExp != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(FireExp);
		}
		if (FireLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FireLevel);
		}
		if (FireLevelReachTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(FireLevelReachTime);
		}
		if (FireStatus != InfrV2StatusPb.InfrV2StatusLock)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)FireStatus);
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
		if (FireExp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FireExp);
		}
		if (FireLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FireLevel);
		}
		if (FireLevelReachTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FireLevelReachTime);
		}
		if (FireStatus != InfrV2StatusPb.InfrV2StatusLock)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FireStatus);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfrV2FirePb other)
	{
		if (other != null)
		{
			if (other.FireExp != 0L)
			{
				FireExp = other.FireExp;
			}
			if (other.FireLevel != 0)
			{
				FireLevel = other.FireLevel;
			}
			if (other.FireLevelReachTime != 0L)
			{
				FireLevelReachTime = other.FireLevelReachTime;
			}
			if (other.FireStatus != InfrV2StatusPb.InfrV2StatusLock)
			{
				FireStatus = other.FireStatus;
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
				FireExp = input.ReadInt64();
				break;
			case 16u:
				FireLevel = input.ReadInt32();
				break;
			case 24u:
				FireLevelReachTime = input.ReadInt64();
				break;
			case 32u:
				FireStatus = (InfrV2StatusPb)input.ReadEnum();
				break;
			}
		}
	}
}
