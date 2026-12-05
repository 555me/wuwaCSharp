using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AwakeItemVehicleRequest)]
public sealed class AwakeItemVehicleRequest : IMessage<AwakeItemVehicleRequest>, IMessage, IEquatable<AwakeItemVehicleRequest>, IDeepCloneable<AwakeItemVehicleRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemIDFieldNumber = 14;

	private int itemID_;

	public const int PosEntityIdFieldNumber = 15;

	private int posEntityId_;

	public const int PointKeyFieldNumber = 10;

	private string pointKey_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemID
	{
		get
		{
			return itemID_;
		}
		set
		{
			itemID_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PosEntityId
	{
		get
		{
			return posEntityId_;
		}
		set
		{
			posEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PointKey
	{
		get
		{
			return pointKey_;
		}
		set
		{
			pointKey_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static AwakeItemVehicleRequest Create()
	{
		return new AwakeItemVehicleRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AwakeItemVehicleRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AwakeItemVehicleRequest(AwakeItemVehicleRequest other)
		: this()
	{
		itemID_ = other.itemID_;
		posEntityId_ = other.posEntityId_;
		pointKey_ = other.pointKey_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AwakeItemVehicleRequest Clone()
	{
		return new AwakeItemVehicleRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AwakeItemVehicleRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AwakeItemVehicleRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemID != other.ItemID)
		{
			return false;
		}
		if (PosEntityId != other.PosEntityId)
		{
			return false;
		}
		if (PointKey != other.PointKey)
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
		if (ItemID != 0)
		{
			num ^= ItemID.GetHashCode();
		}
		if (PosEntityId != 0)
		{
			num ^= PosEntityId.GetHashCode();
		}
		if (PointKey.Length != 0)
		{
			num ^= PointKey.GetHashCode();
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
		if (PointKey.Length != 0)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(PointKey);
		}
		if (ItemID != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ItemID);
		}
		if (PosEntityId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(PosEntityId);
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
		if (ItemID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemID);
		}
		if (PosEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PosEntityId);
		}
		if (PointKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PointKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AwakeItemVehicleRequest other)
	{
		if (other != null)
		{
			if (other.ItemID != 0)
			{
				ItemID = other.ItemID;
			}
			if (other.PosEntityId != 0)
			{
				PosEntityId = other.PosEntityId;
			}
			if (other.PointKey.Length != 0)
			{
				PointKey = other.PointKey;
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
			case 82u:
				PointKey = input.ReadString();
				break;
			case 112u:
				ItemID = input.ReadInt32();
				break;
			case 120u:
				PosEntityId = input.ReadInt32();
				break;
			}
		}
	}
}
