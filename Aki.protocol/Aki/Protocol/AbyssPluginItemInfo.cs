using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AbyssPluginItemInfo : IMessage<AbyssPluginItemInfo>, IMessage, IEquatable<AbyssPluginItemInfo>, IDeepCloneable<AbyssPluginItemInfo>, IBufferMessage
{
	private static readonly MessageParser<AbyssPluginItemInfo> _parser = new MessageParser<AbyssPluginItemInfo>((Func<AbyssPluginItemInfo>)(() => new AbyssPluginItemInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int itemId_;

	public const int CountFieldNumber = 2;

	private int count_;

	public const int IncrIdFieldNumber = 3;

	private int incrId_;

	public const int FuncValueFieldNumber = 4;

	private int funcValue_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AbyssPluginItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemId
	{
		get
		{
			return itemId_;
		}
		set
		{
			itemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Count
	{
		get
		{
			return count_;
		}
		set
		{
			count_ = value;
		}
	}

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

	public static AbyssPluginItemInfo Create()
	{
		return new AbyssPluginItemInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssPluginItemInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssPluginItemInfo(AbyssPluginItemInfo other)
		: this()
	{
		itemId_ = other.itemId_;
		count_ = other.count_;
		incrId_ = other.incrId_;
		funcValue_ = other.funcValue_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssPluginItemInfo Clone()
	{
		return new AbyssPluginItemInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssPluginItemInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssPluginItemInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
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
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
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
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ItemId);
		}
		if (Count != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Count);
		}
		if (IncrId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(IncrId);
		}
		if (FuncValue != 0)
		{
			output.WriteRawTag((byte)32);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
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
	public void MergeFrom(AbyssPluginItemInfo other)
	{
		if (other != null)
		{
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
			}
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
			case 8u:
				ItemId = input.ReadInt32();
				break;
			case 16u:
				Count = input.ReadInt32();
				break;
			case 24u:
				IncrId = input.ReadInt32();
				break;
			case 32u:
				FuncValue = input.ReadInt32();
				break;
			}
		}
	}
}
