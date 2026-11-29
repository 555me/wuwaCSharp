using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FRUnitResourcesChangeAction : IMessage<FRUnitResourcesChangeAction>, IMessage, IEquatable<FRUnitResourcesChangeAction>, IDeepCloneable<FRUnitResourcesChangeAction>, IBufferMessage
{
	private static readonly MessageParser<FRUnitResourcesChangeAction> _parser = new MessageParser<FRUnitResourcesChangeAction>((Func<FRUnitResourcesChangeAction>)(() => new FRUnitResourcesChangeAction()));

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private FRUnitResourcesChangeType type_;

	public const int ChangeCountFieldNumber = 2;

	private long changeCount_;

	public const int TargetUnitIncIdFieldNumber = 3;

	private int targetUnitIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FRUnitResourcesChangeAction> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitResourcesChangeType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ChangeCount
	{
		get
		{
			return changeCount_;
		}
		set
		{
			changeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetUnitIncId
	{
		get
		{
			return targetUnitIncId_;
		}
		set
		{
			targetUnitIncId_ = value;
		}
	}

	public static FRUnitResourcesChangeAction Create()
	{
		return new FRUnitResourcesChangeAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitResourcesChangeAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitResourcesChangeAction(FRUnitResourcesChangeAction other)
		: this()
	{
		type_ = other.type_;
		changeCount_ = other.changeCount_;
		targetUnitIncId_ = other.targetUnitIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitResourcesChangeAction Clone()
	{
		return new FRUnitResourcesChangeAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FRUnitResourcesChangeAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FRUnitResourcesChangeAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (ChangeCount != other.ChangeCount)
		{
			return false;
		}
		if (TargetUnitIncId != other.TargetUnitIncId)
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
		if (Type != FRUnitResourcesChangeType.UnitBaseSalary)
		{
			num ^= Type.GetHashCode();
		}
		if (ChangeCount != 0L)
		{
			num ^= ChangeCount.GetHashCode();
		}
		if (TargetUnitIncId != 0)
		{
			num ^= TargetUnitIncId.GetHashCode();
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
		if (Type != FRUnitResourcesChangeType.UnitBaseSalary)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Type);
		}
		if (ChangeCount != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(ChangeCount);
		}
		if (TargetUnitIncId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TargetUnitIncId);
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
		if (Type != FRUnitResourcesChangeType.UnitBaseSalary)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (ChangeCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ChangeCount);
		}
		if (TargetUnitIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetUnitIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FRUnitResourcesChangeAction other)
	{
		if (other != null)
		{
			if (other.Type != FRUnitResourcesChangeType.UnitBaseSalary)
			{
				Type = other.Type;
			}
			if (other.ChangeCount != 0L)
			{
				ChangeCount = other.ChangeCount;
			}
			if (other.TargetUnitIncId != 0)
			{
				TargetUnitIncId = other.TargetUnitIncId;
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
				Type = (FRUnitResourcesChangeType)input.ReadEnum();
				break;
			case 16u:
				ChangeCount = input.ReadInt64();
				break;
			case 24u:
				TargetUnitIncId = input.ReadInt32();
				break;
			}
		}
	}
}
