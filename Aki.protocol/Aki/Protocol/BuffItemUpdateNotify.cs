using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BuffItemUpdateNotify)]
public sealed class BuffItemUpdateNotify : IMessage<BuffItemUpdateNotify>, IMessage, IEquatable<BuffItemUpdateNotify>, IDeepCloneable<BuffItemUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BuffItemFieldNumber = 15;

	private BuffItem buffItem_;

	public const int EquipItemListFieldNumber = 7;

	private static readonly FieldCodec<EquipBuffItem> _repeated_equipItemList_codec = FieldCodec.ForMessage<EquipBuffItem>(58u, EquipBuffItem.Parser);

	private readonly RepeatedField<EquipBuffItem> equipItemList_ = new RepeatedField<EquipBuffItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffItem BuffItem
	{
		get
		{
			return buffItem_;
		}
		set
		{
			buffItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EquipBuffItem> EquipItemList => equipItemList_;

	public static BuffItemUpdateNotify Create()
	{
		return new BuffItemUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffItemUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffItemUpdateNotify(BuffItemUpdateNotify other)
		: this()
	{
		buffItem_ = ((other.buffItem_ != null) ? other.buffItem_.Clone() : null);
		equipItemList_ = other.equipItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffItemUpdateNotify Clone()
	{
		return new BuffItemUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BuffItemUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BuffItemUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(BuffItem, other.BuffItem))
		{
			return false;
		}
		if (!equipItemList_.Equals(other.equipItemList_))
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
		if (buffItem_ != null)
		{
			num ^= BuffItem.GetHashCode();
		}
		num ^= ((object)equipItemList_).GetHashCode();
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
		equipItemList_.WriteTo(ref output, _repeated_equipItemList_codec);
		if (buffItem_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)BuffItem);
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
		if (buffItem_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffItem);
		}
		num += equipItemList_.CalculateSize(_repeated_equipItemList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BuffItemUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.buffItem_ != null)
		{
			if (buffItem_ == null)
			{
				BuffItem = new BuffItem();
			}
			BuffItem.MergeFrom(other.BuffItem);
		}
		equipItemList_.Add((IEnumerable<EquipBuffItem>)other.equipItemList_);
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
			case 58u:
				equipItemList_.AddEntriesFrom(ref input, _repeated_equipItemList_codec);
				break;
			case 122u:
				if (buffItem_ == null)
				{
					BuffItem = new BuffItem();
				}
				input.ReadMessage((IMessage)(object)BuffItem);
				break;
			}
		}
	}
}
