using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ConditionTaskData : IMessage<ConditionTaskData>, IMessage, IEquatable<ConditionTaskData>, IDeepCloneable<ConditionTaskData>, IBufferMessage
{
	private static readonly MessageParser<ConditionTaskData> _parser = new MessageParser<ConditionTaskData>((Func<ConditionTaskData>)(() => new ConditionTaskData()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int StatusFieldNumber = 2;

	private ConditionTaskStatus status_;

	public const int RateFieldNumber = 3;

	private int rate_;

	public const int TargetFieldNumber = 4;

	private int target_;

	public const int IsConditionUnlockFieldNumber = 6;

	private bool isConditionUnlock_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConditionTaskData> Parser => _parser;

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
	public ConditionTaskStatus Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Rate
	{
		get
		{
			return rate_;
		}
		set
		{
			rate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Target
	{
		get
		{
			return target_;
		}
		set
		{
			target_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsConditionUnlock
	{
		get
		{
			return isConditionUnlock_;
		}
		set
		{
			isConditionUnlock_ = value;
		}
	}

	public static ConditionTaskData Create()
	{
		return new ConditionTaskData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTaskData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTaskData(ConditionTaskData other)
		: this()
	{
		id_ = other.id_;
		status_ = other.status_;
		rate_ = other.rate_;
		target_ = other.target_;
		isConditionUnlock_ = other.isConditionUnlock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTaskData Clone()
	{
		return new ConditionTaskData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConditionTaskData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConditionTaskData other)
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
		if (Status != other.Status)
		{
			return false;
		}
		if (Rate != other.Rate)
		{
			return false;
		}
		if (Target != other.Target)
		{
			return false;
		}
		if (IsConditionUnlock != other.IsConditionUnlock)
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
		if (Status != ConditionTaskStatus.Undone)
		{
			num ^= Status.GetHashCode();
		}
		if (Rate != 0)
		{
			num ^= Rate.GetHashCode();
		}
		if (Target != 0)
		{
			num ^= Target.GetHashCode();
		}
		if (IsConditionUnlock)
		{
			num ^= IsConditionUnlock.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (Status != ConditionTaskStatus.Undone)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Status);
		}
		if (Rate != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Rate);
		}
		if (Target != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Target);
		}
		if (IsConditionUnlock)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsConditionUnlock);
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
		if (Status != ConditionTaskStatus.Undone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Status);
		}
		if (Rate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rate);
		}
		if (Target != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Target);
		}
		if (IsConditionUnlock)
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
	public void MergeFrom(ConditionTaskData other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.Status != ConditionTaskStatus.Undone)
			{
				Status = other.Status;
			}
			if (other.Rate != 0)
			{
				Rate = other.Rate;
			}
			if (other.Target != 0)
			{
				Target = other.Target;
			}
			if (other.IsConditionUnlock)
			{
				IsConditionUnlock = other.IsConditionUnlock;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				Status = (ConditionTaskStatus)input.ReadEnum();
				break;
			case 24u:
				Rate = input.ReadInt32();
				break;
			case 32u:
				Target = input.ReadInt32();
				break;
			case 48u:
				IsConditionUnlock = input.ReadBool();
				break;
			}
		}
	}
}
