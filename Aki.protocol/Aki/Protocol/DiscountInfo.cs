using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiscountInfo : IMessage<DiscountInfo>, IMessage, IEquatable<DiscountInfo>, IDeepCloneable<DiscountInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BuffPriceFieldNumber = 1;

	private static readonly Codec<int, int> _map_buffPrice_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 10u);

	private readonly MapField<int, int> buffPrice_ = new MapField<int, int>();

	public const int DiscountedFieldNumber = 2;

	private int discounted_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> BuffPrice => buffPrice_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Discounted
	{
		get
		{
			return discounted_;
		}
		set
		{
			discounted_ = value;
		}
	}

	public static DiscountInfo Create()
	{
		return new DiscountInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiscountInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiscountInfo(DiscountInfo other)
		: this()
	{
		buffPrice_ = other.buffPrice_.Clone();
		discounted_ = other.discounted_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiscountInfo Clone()
	{
		return new DiscountInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiscountInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiscountInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!BuffPrice.Equals(other.BuffPrice))
		{
			return false;
		}
		if (Discounted != other.Discounted)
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
		num ^= ((object)BuffPrice).GetHashCode();
		if (Discounted != 0)
		{
			num ^= Discounted.GetHashCode();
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
		buffPrice_.WriteTo(ref output, _map_buffPrice_codec);
		if (Discounted != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Discounted);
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
		num += buffPrice_.CalculateSize(_map_buffPrice_codec);
		if (Discounted != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Discounted);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiscountInfo other)
	{
		if (other != null)
		{
			buffPrice_.MergeFrom((IDictionary<int, int>)other.buffPrice_);
			if (other.Discounted != 0)
			{
				Discounted = other.Discounted;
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
				buffPrice_.AddEntriesFrom(ref input, _map_buffPrice_codec);
				break;
			case 16u:
				Discounted = input.ReadInt32();
				break;
			}
		}
	}
}
