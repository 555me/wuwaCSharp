using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameItemUpdateInfo : IMessage<DiceGameItemUpdateInfo>, IMessage, IEquatable<DiceGameItemUpdateInfo>, IDeepCloneable<DiceGameItemUpdateInfo>, IBufferMessage
{
	private static readonly MessageParser<DiceGameItemUpdateInfo> _parser = new MessageParser<DiceGameItemUpdateInfo>((Func<DiceGameItemUpdateInfo>)(() => new DiceGameItemUpdateInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ItemTypeFieldNumber = 1;

	private DiceGameItemType itemType_;

	public const int ConfigIdFieldNumber = 2;

	private int configId_;

	public const int AddCountFieldNumber = 3;

	private int addCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameItemUpdateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameItemType ItemType
	{
		get
		{
			return itemType_;
		}
		set
		{
			itemType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AddCount
	{
		get
		{
			return addCount_;
		}
		set
		{
			addCount_ = value;
		}
	}

	public static DiceGameItemUpdateInfo Create()
	{
		return new DiceGameItemUpdateInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameItemUpdateInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameItemUpdateInfo(DiceGameItemUpdateInfo other)
		: this()
	{
		itemType_ = other.itemType_;
		configId_ = other.configId_;
		addCount_ = other.addCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameItemUpdateInfo Clone()
	{
		return new DiceGameItemUpdateInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameItemUpdateInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameItemUpdateInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemType != other.ItemType)
		{
			return false;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (AddCount != other.AddCount)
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
		if (ItemType != DiceGameItemType.DiceGameItemDice)
		{
			num ^= ItemType.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (AddCount != 0)
		{
			num ^= AddCount.GetHashCode();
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
		if (ItemType != DiceGameItemType.DiceGameItemDice)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)ItemType);
		}
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ConfigId);
		}
		if (AddCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(AddCount);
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
		if (ItemType != DiceGameItemType.DiceGameItemDice)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ItemType);
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (AddCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameItemUpdateInfo other)
	{
		if (other != null)
		{
			if (other.ItemType != DiceGameItemType.DiceGameItemDice)
			{
				ItemType = other.ItemType;
			}
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.AddCount != 0)
			{
				AddCount = other.AddCount;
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
				ItemType = (DiceGameItemType)input.ReadEnum();
				break;
			case 16u:
				ConfigId = input.ReadInt32();
				break;
			case 24u:
				AddCount = input.ReadInt32();
				break;
			}
		}
	}
}
