using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ItemFuncValueUpdateNotify)]
public sealed class ItemFuncValueUpdateNotify : IMessage<ItemFuncValueUpdateNotify>, IMessage, IEquatable<ItemFuncValueUpdateNotify>, IDeepCloneable<ItemFuncValueUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IncrIdFieldNumber = 5;

	private int incrId_;

	public const int FuncValueFieldNumber = 15;

	private int funcValue_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncrId
	{
		get
		{
			return incrId_;
		}
		set
		{
			incrId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FuncValue
	{
		get
		{
			return funcValue_;
		}
		set
		{
			funcValue_ = value;
		}
	}

	public static ItemFuncValueUpdateNotify Create()
	{
		return new ItemFuncValueUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemFuncValueUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemFuncValueUpdateNotify(ItemFuncValueUpdateNotify other)
		: this()
	{
		incrId_ = other.incrId_;
		funcValue_ = other.funcValue_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemFuncValueUpdateNotify Clone()
	{
		return new ItemFuncValueUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ItemFuncValueUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ItemFuncValueUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncrId != other.IncrId)
		{
			return false;
		}
		if (FuncValue != other.FuncValue)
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
		if (IncrId != 0)
		{
			num ^= IncrId.GetHashCode();
		}
		if (FuncValue != 0)
		{
			num ^= FuncValue.GetHashCode();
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
		if (IncrId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(IncrId);
		}
		if (FuncValue != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(FuncValue);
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
		if (IncrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncrId);
		}
		if (FuncValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FuncValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ItemFuncValueUpdateNotify other)
	{
		if (other != null)
		{
			if (other.IncrId != 0)
			{
				IncrId = other.IncrId;
			}
			if (other.FuncValue != 0)
			{
				FuncValue = other.FuncValue;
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
			case 40u:
				IncrId = input.ReadInt32();
				break;
			case 120u:
				FuncValue = input.ReadInt32();
				break;
			}
		}
	}
}
