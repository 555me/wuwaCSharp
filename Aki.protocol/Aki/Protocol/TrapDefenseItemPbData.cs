using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseItemPbData : IMessage<TrapDefenseItemPbData>, IMessage, IEquatable<TrapDefenseItemPbData>, IDeepCloneable<TrapDefenseItemPbData>, IBufferMessage
{
	private static readonly MessageParser<TrapDefenseItemPbData> _parser = new MessageParser<TrapDefenseItemPbData>((Func<TrapDefenseItemPbData>)(() => new TrapDefenseItemPbData()));

	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int configId_;

	public const int CarryCountFieldNumber = 2;

	private int carryCount_;

	public const int CarryLimitFieldNumber = 3;

	private int carryLimit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrapDefenseItemPbData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int CarryCount
	{
		get
		{
			return carryCount_;
		}
		set
		{
			carryCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CarryLimit
	{
		get
		{
			return carryLimit_;
		}
		set
		{
			carryLimit_ = value;
		}
	}

	public static TrapDefenseItemPbData Create()
	{
		return new TrapDefenseItemPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseItemPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseItemPbData(TrapDefenseItemPbData other)
		: this()
	{
		configId_ = other.configId_;
		carryCount_ = other.carryCount_;
		carryLimit_ = other.carryLimit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseItemPbData Clone()
	{
		return new TrapDefenseItemPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseItemPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseItemPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (CarryCount != other.CarryCount)
		{
			return false;
		}
		if (CarryLimit != other.CarryLimit)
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
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (CarryCount != 0)
		{
			num ^= CarryCount.GetHashCode();
		}
		if (CarryLimit != 0)
		{
			num ^= CarryLimit.GetHashCode();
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
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConfigId);
		}
		if (CarryCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CarryCount);
		}
		if (CarryLimit != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CarryLimit);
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
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (CarryCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CarryCount);
		}
		if (CarryLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CarryLimit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseItemPbData other)
	{
		if (other != null)
		{
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.CarryCount != 0)
			{
				CarryCount = other.CarryCount;
			}
			if (other.CarryLimit != 0)
			{
				CarryLimit = other.CarryLimit;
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
				ConfigId = input.ReadInt32();
				break;
			case 16u:
				CarryCount = input.ReadInt32();
				break;
			case 24u:
				CarryLimit = input.ReadInt32();
				break;
			}
		}
	}
}
