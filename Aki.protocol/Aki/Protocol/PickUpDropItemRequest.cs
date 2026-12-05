using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PickUpDropItemRequest)]
public sealed class PickUpDropItemRequest : IMessage<PickUpDropItemRequest>, IMessage, IEquatable<PickUpDropItemRequest>, IDeepCloneable<PickUpDropItemRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DropEntityIdFieldNumber = 2;

	private long dropEntityId_;

	public const int ItemGetFlowFieldNumber = 11;

	private SecItemGetFlowData itemGetFlow_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DropEntityId
	{
		get
		{
			return dropEntityId_;
		}
		set
		{
			dropEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecItemGetFlowData ItemGetFlow
	{
		get
		{
			return itemGetFlow_;
		}
		set
		{
			itemGetFlow_ = value;
		}
	}

	public static PickUpDropItemRequest Create()
	{
		return new PickUpDropItemRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PickUpDropItemRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PickUpDropItemRequest(PickUpDropItemRequest other)
		: this()
	{
		dropEntityId_ = other.dropEntityId_;
		itemGetFlow_ = ((other.itemGetFlow_ != null) ? other.itemGetFlow_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PickUpDropItemRequest Clone()
	{
		return new PickUpDropItemRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PickUpDropItemRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PickUpDropItemRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DropEntityId != other.DropEntityId)
		{
			return false;
		}
		if (!object.Equals(ItemGetFlow, other.ItemGetFlow))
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
		if (DropEntityId != 0L)
		{
			num ^= DropEntityId.GetHashCode();
		}
		if (itemGetFlow_ != null)
		{
			num ^= ItemGetFlow.GetHashCode();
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
		if (DropEntityId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(DropEntityId);
		}
		if (itemGetFlow_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)ItemGetFlow);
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
		if (DropEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DropEntityId);
		}
		if (itemGetFlow_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ItemGetFlow);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PickUpDropItemRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.DropEntityId != 0L)
		{
			DropEntityId = other.DropEntityId;
		}
		if (other.itemGetFlow_ != null)
		{
			if (itemGetFlow_ == null)
			{
				ItemGetFlow = new SecItemGetFlowData();
			}
			ItemGetFlow.MergeFrom(other.ItemGetFlow);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 16u:
				DropEntityId = input.ReadInt64();
				break;
			case 90u:
				if (itemGetFlow_ == null)
				{
					ItemGetFlow = new SecItemGetFlowData();
				}
				input.ReadMessage((IMessage)(object)ItemGetFlow);
				break;
			}
		}
	}
}
