using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KurotatoShopPanelPbData : IMessage<KurotatoShopPanelPbData>, IMessage, IEquatable<KurotatoShopPanelPbData>, IDeepCloneable<KurotatoShopPanelPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemPbDatasFieldNumber = 1;

	private static readonly FieldCodec<KurotatoShopProductPbData> _repeated_itemPbDatas_codec = FieldCodec.ForMessage<KurotatoShopProductPbData>(10u, KurotatoShopProductPbData.Parser);

	private readonly RepeatedField<KurotatoShopProductPbData> itemPbDatas_ = new RepeatedField<KurotatoShopProductPbData>();

	public const int RefreshCostFieldNumber = 2;

	private int refreshCost_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KurotatoShopProductPbData> ItemPbDatas => itemPbDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshCost
	{
		get
		{
			return refreshCost_;
		}
		set
		{
			refreshCost_ = value;
		}
	}

	public static KurotatoShopPanelPbData Create()
	{
		return new KurotatoShopPanelPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopPanelPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopPanelPbData(KurotatoShopPanelPbData other)
		: this()
	{
		itemPbDatas_ = other.itemPbDatas_.Clone();
		refreshCost_ = other.refreshCost_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopPanelPbData Clone()
	{
		return new KurotatoShopPanelPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoShopPanelPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoShopPanelPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!itemPbDatas_.Equals(other.itemPbDatas_))
		{
			return false;
		}
		if (RefreshCost != other.RefreshCost)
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
		num ^= ((object)itemPbDatas_).GetHashCode();
		if (RefreshCost != 0)
		{
			num ^= RefreshCost.GetHashCode();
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
		itemPbDatas_.WriteTo(ref output, _repeated_itemPbDatas_codec);
		if (RefreshCost != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RefreshCost);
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
		num += itemPbDatas_.CalculateSize(_repeated_itemPbDatas_codec);
		if (RefreshCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshCost);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoShopPanelPbData other)
	{
		if (other != null)
		{
			itemPbDatas_.Add((IEnumerable<KurotatoShopProductPbData>)other.itemPbDatas_);
			if (other.RefreshCost != 0)
			{
				RefreshCost = other.RefreshCost;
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
			case 10u:
				itemPbDatas_.AddEntriesFrom(ref input, _repeated_itemPbDatas_codec);
				break;
			case 16u:
				RefreshCost = input.ReadInt32();
				break;
			}
		}
	}
}
