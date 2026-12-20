using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NormalItemUpdateNotify)]
public sealed class NormalItemUpdateNotify : IMessage<NormalItemUpdateNotify>, IMessage, IEquatable<NormalItemUpdateNotify>, IDeepCloneable<NormalItemUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NormalItemListFieldNumber = 4;

	private static readonly FieldCodec<NormalItem> _repeated_normalItemList_codec = FieldCodec.ForMessage<NormalItem>(34u, NormalItem.Parser);

	private readonly RepeatedField<NormalItem> normalItemList_ = new RepeatedField<NormalItem>();

	public const int NoTipsFieldNumber = 14;

	private bool noTips_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NormalItem> NormalItemList => normalItemList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NoTips
	{
		get
		{
			return noTips_;
		}
		set
		{
			noTips_ = value;
		}
	}

	public static NormalItemUpdateNotify Create()
	{
		return new NormalItemUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalItemUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalItemUpdateNotify(NormalItemUpdateNotify other)
		: this()
	{
		normalItemList_ = other.normalItemList_.Clone();
		noTips_ = other.noTips_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalItemUpdateNotify Clone()
	{
		return new NormalItemUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NormalItemUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NormalItemUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!normalItemList_.Equals(other.normalItemList_))
		{
			return false;
		}
		if (NoTips != other.NoTips)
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
		num ^= ((object)normalItemList_).GetHashCode();
		if (NoTips)
		{
			num ^= NoTips.GetHashCode();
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
		normalItemList_.WriteTo(ref output, _repeated_normalItemList_codec);
		if (NoTips)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(NoTips);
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
		num += normalItemList_.CalculateSize(_repeated_normalItemList_codec);
		if (NoTips)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NormalItemUpdateNotify other)
	{
		if (other != null)
		{
			normalItemList_.Add((IEnumerable<NormalItem>)other.normalItemList_);
			if (other.NoTips)
			{
				NoTips = other.NoTips;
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
			case 34u:
				normalItemList_.AddEntriesFrom(ref input, _repeated_normalItemList_codec);
				break;
			case 112u:
				NoTips = input.ReadBool();
				break;
			}
		}
	}
}
