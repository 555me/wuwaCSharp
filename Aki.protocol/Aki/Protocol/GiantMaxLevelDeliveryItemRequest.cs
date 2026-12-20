using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GiantMaxLevelDeliveryItemRequest)]
public sealed class GiantMaxLevelDeliveryItemRequest : IMessage<GiantMaxLevelDeliveryItemRequest>, IMessage, IEquatable<GiantMaxLevelDeliveryItemRequest>, IDeepCloneable<GiantMaxLevelDeliveryItemRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GiantEcoTypeFieldNumber = 15;

	private GiantEcoNetType giantEcoType_;

	public const int ItemInfosFieldNumber = 9;

	private static readonly Codec<int, int> _map_itemInfos_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 74u);

	private readonly MapField<int, int> itemInfos_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantEcoNetType GiantEcoType
	{
		get
		{
			return giantEcoType_;
		}
		set
		{
			giantEcoType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> ItemInfos => itemInfos_;

	public static GiantMaxLevelDeliveryItemRequest Create()
	{
		return new GiantMaxLevelDeliveryItemRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantMaxLevelDeliveryItemRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantMaxLevelDeliveryItemRequest(GiantMaxLevelDeliveryItemRequest other)
		: this()
	{
		giantEcoType_ = other.giantEcoType_;
		itemInfos_ = other.itemInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantMaxLevelDeliveryItemRequest Clone()
	{
		return new GiantMaxLevelDeliveryItemRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GiantMaxLevelDeliveryItemRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GiantMaxLevelDeliveryItemRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GiantEcoType != other.GiantEcoType)
		{
			return false;
		}
		if (!ItemInfos.Equals(other.ItemInfos))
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
		if (GiantEcoType != GiantEcoNetType.Fire)
		{
			num ^= GiantEcoType.GetHashCode();
		}
		num ^= ((object)ItemInfos).GetHashCode();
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
		itemInfos_.WriteTo(ref output, _map_itemInfos_codec);
		if (GiantEcoType != GiantEcoNetType.Fire)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)GiantEcoType);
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
		if (GiantEcoType != GiantEcoNetType.Fire)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GiantEcoType);
		}
		num += itemInfos_.CalculateSize(_map_itemInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GiantMaxLevelDeliveryItemRequest other)
	{
		if (other != null)
		{
			if (other.GiantEcoType != GiantEcoNetType.Fire)
			{
				GiantEcoType = other.GiantEcoType;
			}
			itemInfos_.MergeFrom((IDictionary<int, int>)other.itemInfos_);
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
			case 74u:
				itemInfos_.AddEntriesFrom(ref input, _map_itemInfos_codec);
				break;
			case 120u:
				GiantEcoType = (GiantEcoNetType)input.ReadEnum();
				break;
			}
		}
	}
}
