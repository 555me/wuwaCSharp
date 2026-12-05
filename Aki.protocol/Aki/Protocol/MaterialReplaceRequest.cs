using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MaterialReplaceRequest)]
public sealed class MaterialReplaceRequest : IMessage<MaterialReplaceRequest>, IMessage, IEquatable<MaterialReplaceRequest>, IDeepCloneable<MaterialReplaceRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetReplaceItemIdFieldNumber = 13;

	private int targetReplaceItemId_;

	public const int ConsumeItemIdFieldNumber = 12;

	private int consumeItemId_;

	public const int ConsumeItemNumFieldNumber = 15;

	private int consumeItemNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetReplaceItemId
	{
		get
		{
			return targetReplaceItemId_;
		}
		set
		{
			targetReplaceItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConsumeItemId
	{
		get
		{
			return consumeItemId_;
		}
		set
		{
			consumeItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConsumeItemNum
	{
		get
		{
			return consumeItemNum_;
		}
		set
		{
			consumeItemNum_ = value;
		}
	}

	public static MaterialReplaceRequest Create()
	{
		return new MaterialReplaceRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MaterialReplaceRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MaterialReplaceRequest(MaterialReplaceRequest other)
		: this()
	{
		targetReplaceItemId_ = other.targetReplaceItemId_;
		consumeItemId_ = other.consumeItemId_;
		consumeItemNum_ = other.consumeItemNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MaterialReplaceRequest Clone()
	{
		return new MaterialReplaceRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MaterialReplaceRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MaterialReplaceRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetReplaceItemId != other.TargetReplaceItemId)
		{
			return false;
		}
		if (ConsumeItemId != other.ConsumeItemId)
		{
			return false;
		}
		if (ConsumeItemNum != other.ConsumeItemNum)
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
		if (TargetReplaceItemId != 0)
		{
			num ^= TargetReplaceItemId.GetHashCode();
		}
		if (ConsumeItemId != 0)
		{
			num ^= ConsumeItemId.GetHashCode();
		}
		if (ConsumeItemNum != 0)
		{
			num ^= ConsumeItemNum.GetHashCode();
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
		if (ConsumeItemId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ConsumeItemId);
		}
		if (TargetReplaceItemId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TargetReplaceItemId);
		}
		if (ConsumeItemNum != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ConsumeItemNum);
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
		if (TargetReplaceItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetReplaceItemId);
		}
		if (ConsumeItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsumeItemId);
		}
		if (ConsumeItemNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsumeItemNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MaterialReplaceRequest other)
	{
		if (other != null)
		{
			if (other.TargetReplaceItemId != 0)
			{
				TargetReplaceItemId = other.TargetReplaceItemId;
			}
			if (other.ConsumeItemId != 0)
			{
				ConsumeItemId = other.ConsumeItemId;
			}
			if (other.ConsumeItemNum != 0)
			{
				ConsumeItemNum = other.ConsumeItemNum;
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
			case 96u:
				ConsumeItemId = input.ReadInt32();
				break;
			case 104u:
				TargetReplaceItemId = input.ReadInt32();
				break;
			case 120u:
				ConsumeItemNum = input.ReadInt32();
				break;
			}
		}
	}
}
