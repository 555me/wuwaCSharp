using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ScratchCardRewardResponse)]
public sealed class ScratchCardRewardResponse : IMessage<ScratchCardRewardResponse>, IMessage, IEquatable<ScratchCardRewardResponse>, IDeepCloneable<ScratchCardRewardResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OpenTypeFieldNumber = 7;

	private int openType_;

	public const int OpenIndexFieldNumber = 10;

	private static readonly Codec<int, ScratchCardRewardData> _map_openIndex_codec = new Codec<int, ScratchCardRewardData>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<ScratchCardRewardData>(18u, ScratchCardRewardData.Parser), 82u);

	private readonly MapField<int, ScratchCardRewardData> openIndex_ = new MapField<int, ScratchCardRewardData>();

	public const int ItemMapFieldNumber = 2;

	private static readonly Codec<int, int> _map_itemMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<int, int> itemMap_ = new MapField<int, int>();

	public const int LeftRewardItemFieldNumber = 13;

	private static readonly Codec<int, int> _map_leftRewardItem_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 106u);

	private readonly MapField<int, int> leftRewardItem_ = new MapField<int, int>();

	public const int ErrorFieldNumber = 12;

	private ErrorCode error_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OpenType
	{
		get
		{
			return openType_;
		}
		set
		{
			openType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, ScratchCardRewardData> OpenIndex => openIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> ItemMap => itemMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> LeftRewardItem => leftRewardItem_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Error
	{
		get
		{
			return error_;
		}
		set
		{
			error_ = value;
		}
	}

	public static ScratchCardRewardResponse Create()
	{
		return new ScratchCardRewardResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScratchCardRewardResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScratchCardRewardResponse(ScratchCardRewardResponse other)
		: this()
	{
		openType_ = other.openType_;
		openIndex_ = other.openIndex_.Clone();
		itemMap_ = other.itemMap_.Clone();
		leftRewardItem_ = other.leftRewardItem_.Clone();
		error_ = other.error_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScratchCardRewardResponse Clone()
	{
		return new ScratchCardRewardResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ScratchCardRewardResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ScratchCardRewardResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OpenType != other.OpenType)
		{
			return false;
		}
		if (!OpenIndex.Equals(other.OpenIndex))
		{
			return false;
		}
		if (!ItemMap.Equals(other.ItemMap))
		{
			return false;
		}
		if (!LeftRewardItem.Equals(other.LeftRewardItem))
		{
			return false;
		}
		if (Error != other.Error)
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
		if (OpenType != 0)
		{
			num ^= OpenType.GetHashCode();
		}
		num ^= ((object)OpenIndex).GetHashCode();
		num ^= ((object)ItemMap).GetHashCode();
		num ^= ((object)LeftRewardItem).GetHashCode();
		if (Error != ErrorCode.Success)
		{
			num ^= Error.GetHashCode();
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
		itemMap_.WriteTo(ref output, _map_itemMap_codec);
		if (OpenType != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(OpenType);
		}
		openIndex_.WriteTo(ref output, _map_openIndex_codec);
		if (Error != ErrorCode.Success)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)Error);
		}
		leftRewardItem_.WriteTo(ref output, _map_leftRewardItem_codec);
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
		if (OpenType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OpenType);
		}
		num += openIndex_.CalculateSize(_map_openIndex_codec);
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		num += leftRewardItem_.CalculateSize(_map_leftRewardItem_codec);
		if (Error != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Error);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ScratchCardRewardResponse other)
	{
		if (other != null)
		{
			if (other.OpenType != 0)
			{
				OpenType = other.OpenType;
			}
			openIndex_.MergeFrom((IDictionary<int, ScratchCardRewardData>)other.openIndex_);
			itemMap_.MergeFrom((IDictionary<int, int>)other.itemMap_);
			leftRewardItem_.MergeFrom((IDictionary<int, int>)other.leftRewardItem_);
			if (other.Error != ErrorCode.Success)
			{
				Error = other.Error;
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
			case 18u:
				itemMap_.AddEntriesFrom(ref input, _map_itemMap_codec);
				break;
			case 56u:
				OpenType = input.ReadInt32();
				break;
			case 82u:
				openIndex_.AddEntriesFrom(ref input, _map_openIndex_codec);
				break;
			case 96u:
				Error = (ErrorCode)input.ReadEnum();
				break;
			case 106u:
				leftRewardItem_.AddEntriesFrom(ref input, _map_leftRewardItem_codec);
				break;
			}
		}
	}
}
