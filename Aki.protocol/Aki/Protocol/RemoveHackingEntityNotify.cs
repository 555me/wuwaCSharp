using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RemoveHackingEntityNotify)]
public sealed class RemoveHackingEntityNotify : IMessage<RemoveHackingEntityNotify>, IMessage, IEquatable<RemoveHackingEntityNotify>, IDeepCloneable<RemoveHackingEntityNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AuxiliaryMachineEntityIdFieldNumber = 8;

	private long auxiliaryMachineEntityId_;

	public const int HackingEntityIdFieldNumber = 12;

	private long hackingEntityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AuxiliaryMachineEntityId
	{
		get
		{
			return auxiliaryMachineEntityId_;
		}
		set
		{
			auxiliaryMachineEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HackingEntityId
	{
		get
		{
			return hackingEntityId_;
		}
		set
		{
			hackingEntityId_ = value;
		}
	}

	public static RemoveHackingEntityNotify Create()
	{
		return new RemoveHackingEntityNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveHackingEntityNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveHackingEntityNotify(RemoveHackingEntityNotify other)
		: this()
	{
		auxiliaryMachineEntityId_ = other.auxiliaryMachineEntityId_;
		hackingEntityId_ = other.hackingEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RemoveHackingEntityNotify Clone()
	{
		return new RemoveHackingEntityNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RemoveHackingEntityNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RemoveHackingEntityNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AuxiliaryMachineEntityId != other.AuxiliaryMachineEntityId)
		{
			return false;
		}
		if (HackingEntityId != other.HackingEntityId)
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
		if (AuxiliaryMachineEntityId != 0L)
		{
			num ^= AuxiliaryMachineEntityId.GetHashCode();
		}
		if (HackingEntityId != 0L)
		{
			num ^= HackingEntityId.GetHashCode();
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
		if (AuxiliaryMachineEntityId != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(AuxiliaryMachineEntityId);
		}
		if (HackingEntityId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(HackingEntityId);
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
		if (AuxiliaryMachineEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AuxiliaryMachineEntityId);
		}
		if (HackingEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HackingEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RemoveHackingEntityNotify other)
	{
		if (other != null)
		{
			if (other.AuxiliaryMachineEntityId != 0L)
			{
				AuxiliaryMachineEntityId = other.AuxiliaryMachineEntityId;
			}
			if (other.HackingEntityId != 0L)
			{
				HackingEntityId = other.HackingEntityId;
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
			case 64u:
				AuxiliaryMachineEntityId = input.ReadInt64();
				break;
			case 96u:
				HackingEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
