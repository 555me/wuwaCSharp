using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NormalItemAddNotify)]
public sealed class NormalItemAddNotify : IMessage<NormalItemAddNotify>, IMessage, IEquatable<NormalItemAddNotify>, IDeepCloneable<NormalItemAddNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NormalItemListFieldNumber = 1;

	private static readonly FieldCodec<NormalItem> _repeated_normalItemList_codec = FieldCodec.ForMessage<NormalItem>(10u, NormalItem.Parser);

	private readonly RepeatedField<NormalItem> normalItemList_ = new RepeatedField<NormalItem>();

	public const int NoTipsFieldNumber = 15;

	private bool noTips_;

	public const int ReasonFieldNumber = 12;

	private int reason_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	public static NormalItemAddNotify Create()
	{
		return new NormalItemAddNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalItemAddNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalItemAddNotify(NormalItemAddNotify other)
		: this()
	{
		normalItemList_ = other.normalItemList_.Clone();
		noTips_ = other.noTips_;
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalItemAddNotify Clone()
	{
		return new NormalItemAddNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NormalItemAddNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NormalItemAddNotify other)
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
		if (Reason != other.Reason)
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
		if (Reason != 0)
		{
			num ^= Reason.GetHashCode();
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
		if (Reason != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Reason);
		}
		if (NoTips)
		{
			output.WriteRawTag((byte)120);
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
		if (Reason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NormalItemAddNotify other)
	{
		if (other != null)
		{
			normalItemList_.Add((IEnumerable<NormalItem>)other.normalItemList_);
			if (other.NoTips)
			{
				NoTips = other.NoTips;
			}
			if (other.Reason != 0)
			{
				Reason = other.Reason;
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
				normalItemList_.AddEntriesFrom(ref input, _repeated_normalItemList_codec);
				break;
			case 96u:
				Reason = input.ReadInt32();
				break;
			case 120u:
				NoTips = input.ReadBool();
				break;
			}
		}
	}
}
