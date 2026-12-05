using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoverRogueCurrencyNotify)]
public sealed class RoverRogueCurrencyNotify : IMessage<RoverRogueCurrencyNotify>, IMessage, IEquatable<RoverRogueCurrencyNotify>, IDeepCloneable<RoverRogueCurrencyNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ResurrectionRestFieldNumber = 1;

	private int resurrectionRest_;

	public const int ItemDataFieldNumber = 13;

	private static readonly FieldCodec<RoverRogueItemCurrencyData> _repeated_itemData_codec = FieldCodec.ForMessage<RoverRogueItemCurrencyData>(106u, RoverRogueItemCurrencyData.Parser);

	private readonly RepeatedField<RoverRogueItemCurrencyData> itemData_ = new RepeatedField<RoverRogueItemCurrencyData>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ResurrectionRest
	{
		get
		{
			return resurrectionRest_;
		}
		set
		{
			resurrectionRest_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueItemCurrencyData> ItemData => itemData_;

	public static RoverRogueCurrencyNotify Create()
	{
		return new RoverRogueCurrencyNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueCurrencyNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueCurrencyNotify(RoverRogueCurrencyNotify other)
		: this()
	{
		resurrectionRest_ = other.resurrectionRest_;
		itemData_ = other.itemData_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueCurrencyNotify Clone()
	{
		return new RoverRogueCurrencyNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueCurrencyNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueCurrencyNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ResurrectionRest != other.ResurrectionRest)
		{
			return false;
		}
		if (!itemData_.Equals(other.itemData_))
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
		if (ResurrectionRest != 0)
		{
			num ^= ResurrectionRest.GetHashCode();
		}
		num ^= ((object)itemData_).GetHashCode();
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
		if (ResurrectionRest != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ResurrectionRest);
		}
		itemData_.WriteTo(ref output, _repeated_itemData_codec);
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
		if (ResurrectionRest != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ResurrectionRest);
		}
		num += itemData_.CalculateSize(_repeated_itemData_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueCurrencyNotify other)
	{
		if (other != null)
		{
			if (other.ResurrectionRest != 0)
			{
				ResurrectionRest = other.ResurrectionRest;
			}
			itemData_.Add((IEnumerable<RoverRogueItemCurrencyData>)other.itemData_);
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
				ResurrectionRest = input.ReadInt32();
				break;
			case 106u:
				itemData_.AddEntriesFrom(ref input, _repeated_itemData_codec);
				break;
			}
		}
	}
}
