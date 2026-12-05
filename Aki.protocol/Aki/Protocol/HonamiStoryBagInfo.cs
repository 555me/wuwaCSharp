using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryBagInfo : IMessage<HonamiStoryBagInfo>, IMessage, IEquatable<HonamiStoryBagInfo>, IDeepCloneable<HonamiStoryBagInfo>, IBufferMessage
{
	private static readonly MessageParser<HonamiStoryBagInfo> _parser = new MessageParser<HonamiStoryBagInfo>((Func<HonamiStoryBagInfo>)(() => new HonamiStoryBagInfo()));

	private UnknownFieldSet _unknownFields;

	public const int BagConfigIdFieldNumber = 1;

	private int bagConfigId_;

	public const int WidthFieldNumber = 2;

	private int width_;

	public const int BagSizeFieldNumber = 3;

	private int bagSize_;

	public const int HonamiStoryBagItemInfosFieldNumber = 4;

	private static readonly FieldCodec<HonamiStoryBagItemInfo> _repeated_honamiStoryBagItemInfos_codec = FieldCodec.ForMessage<HonamiStoryBagItemInfo>(34u, HonamiStoryBagItemInfo.Parser);

	private readonly RepeatedField<HonamiStoryBagItemInfo> honamiStoryBagItemInfos_ = new RepeatedField<HonamiStoryBagItemInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HonamiStoryBagInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BagConfigId
	{
		get
		{
			return bagConfigId_;
		}
		set
		{
			bagConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Width
	{
		get
		{
			return width_;
		}
		set
		{
			width_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BagSize
	{
		get
		{
			return bagSize_;
		}
		set
		{
			bagSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryBagItemInfo> HonamiStoryBagItemInfos => honamiStoryBagItemInfos_;

	public static HonamiStoryBagInfo Create()
	{
		return new HonamiStoryBagInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagInfo(HonamiStoryBagInfo other)
		: this()
	{
		bagConfigId_ = other.bagConfigId_;
		width_ = other.width_;
		bagSize_ = other.bagSize_;
		honamiStoryBagItemInfos_ = other.honamiStoryBagItemInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagInfo Clone()
	{
		return new HonamiStoryBagInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryBagInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryBagInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BagConfigId != other.BagConfigId)
		{
			return false;
		}
		if (Width != other.Width)
		{
			return false;
		}
		if (BagSize != other.BagSize)
		{
			return false;
		}
		if (!honamiStoryBagItemInfos_.Equals(other.honamiStoryBagItemInfos_))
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
		if (BagConfigId != 0)
		{
			num ^= BagConfigId.GetHashCode();
		}
		if (Width != 0)
		{
			num ^= Width.GetHashCode();
		}
		if (BagSize != 0)
		{
			num ^= BagSize.GetHashCode();
		}
		num ^= ((object)honamiStoryBagItemInfos_).GetHashCode();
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
		if (BagConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BagConfigId);
		}
		if (Width != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Width);
		}
		if (BagSize != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(BagSize);
		}
		honamiStoryBagItemInfos_.WriteTo(ref output, _repeated_honamiStoryBagItemInfos_codec);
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
		if (BagConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BagConfigId);
		}
		if (Width != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Width);
		}
		if (BagSize != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BagSize);
		}
		num += honamiStoryBagItemInfos_.CalculateSize(_repeated_honamiStoryBagItemInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryBagInfo other)
	{
		if (other != null)
		{
			if (other.BagConfigId != 0)
			{
				BagConfigId = other.BagConfigId;
			}
			if (other.Width != 0)
			{
				Width = other.Width;
			}
			if (other.BagSize != 0)
			{
				BagSize = other.BagSize;
			}
			honamiStoryBagItemInfos_.Add((IEnumerable<HonamiStoryBagItemInfo>)other.honamiStoryBagItemInfos_);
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
				BagConfigId = input.ReadInt32();
				break;
			case 16u:
				Width = input.ReadInt32();
				break;
			case 24u:
				BagSize = input.ReadInt32();
				break;
			case 34u:
				honamiStoryBagItemInfos_.AddEntriesFrom(ref input, _repeated_honamiStoryBagItemInfos_codec);
				break;
			}
		}
	}
}
