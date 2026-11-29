using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WeaponResonUpRequest)]
public sealed class WeaponResonUpRequest : IMessage<WeaponResonUpRequest>, IMessage, IEquatable<WeaponResonUpRequest>, IDeepCloneable<WeaponResonUpRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 8;

	private int incId_;

	public const int ConsumeListFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_consumeList_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> consumeList_ = new RepeatedField<int>();

	public const int ConsumeItemListFieldNumber = 4;

	private static readonly FieldCodec<WeaponConsumeItem> _repeated_consumeItemList_codec = FieldCodec.ForMessage<WeaponConsumeItem>(34u, WeaponConsumeItem.Parser);

	private readonly RepeatedField<WeaponConsumeItem> consumeItemList_ = new RepeatedField<WeaponConsumeItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ConsumeList => consumeList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WeaponConsumeItem> ConsumeItemList => consumeItemList_;

	public static WeaponResonUpRequest Create()
	{
		return new WeaponResonUpRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponResonUpRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponResonUpRequest(WeaponResonUpRequest other)
		: this()
	{
		incId_ = other.incId_;
		consumeList_ = other.consumeList_.Clone();
		consumeItemList_ = other.consumeItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponResonUpRequest Clone()
	{
		return new WeaponResonUpRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeaponResonUpRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeaponResonUpRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (!consumeList_.Equals(other.consumeList_))
		{
			return false;
		}
		if (!consumeItemList_.Equals(other.consumeItemList_))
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		num ^= ((object)consumeList_).GetHashCode();
		num ^= ((object)consumeItemList_).GetHashCode();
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
		consumeItemList_.WriteTo(ref output, _repeated_consumeItemList_codec);
		if (IncId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(IncId);
		}
		consumeList_.WriteTo(ref output, _repeated_consumeList_codec);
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
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		num += consumeList_.CalculateSize(_repeated_consumeList_codec);
		num += consumeItemList_.CalculateSize(_repeated_consumeItemList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeaponResonUpRequest other)
	{
		if (other != null)
		{
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			consumeList_.Add((IEnumerable<int>)other.consumeList_);
			consumeItemList_.Add((IEnumerable<WeaponConsumeItem>)other.consumeItemList_);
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
			case 34u:
				consumeItemList_.AddEntriesFrom(ref input, _repeated_consumeItemList_codec);
				break;
			case 64u:
				IncId = input.ReadInt32();
				break;
			case 96u:
			case 98u:
				consumeList_.AddEntriesFrom(ref input, _repeated_consumeList_codec);
				break;
			}
		}
	}
}
