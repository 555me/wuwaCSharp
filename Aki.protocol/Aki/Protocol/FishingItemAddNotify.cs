using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingItemAddNotify)]
public sealed class FishingItemAddNotify : IMessage<FishingItemAddNotify>, IMessage, IEquatable<FishingItemAddNotify>, IDeepCloneable<FishingItemAddNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NetCabinItemFieldNumber = 10;

	private static readonly FieldCodec<FishingItemInfo> _repeated_netCabinItem_codec = FieldCodec.ForMessage<FishingItemInfo>(82u, FishingItemInfo.Parser);

	private readonly RepeatedField<FishingItemInfo> netCabinItem_ = new RepeatedField<FishingItemInfo>();

	public const int TempCabinItemFieldNumber = 2;

	private static readonly FieldCodec<FishingItemInfo> _repeated_tempCabinItem_codec = FieldCodec.ForMessage<FishingItemInfo>(18u, FishingItemInfo.Parser);

	private readonly RepeatedField<FishingItemInfo> tempCabinItem_ = new RepeatedField<FishingItemInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingItemInfo> NetCabinItem => netCabinItem_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingItemInfo> TempCabinItem => tempCabinItem_;

	public static FishingItemAddNotify Create()
	{
		return new FishingItemAddNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingItemAddNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingItemAddNotify(FishingItemAddNotify other)
		: this()
	{
		netCabinItem_ = other.netCabinItem_.Clone();
		tempCabinItem_ = other.tempCabinItem_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingItemAddNotify Clone()
	{
		return new FishingItemAddNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingItemAddNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingItemAddNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!netCabinItem_.Equals(other.netCabinItem_))
		{
			return false;
		}
		if (!tempCabinItem_.Equals(other.tempCabinItem_))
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
		num ^= ((object)netCabinItem_).GetHashCode();
		num ^= ((object)tempCabinItem_).GetHashCode();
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
		tempCabinItem_.WriteTo(ref output, _repeated_tempCabinItem_codec);
		netCabinItem_.WriteTo(ref output, _repeated_netCabinItem_codec);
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
		num += netCabinItem_.CalculateSize(_repeated_netCabinItem_codec);
		num += tempCabinItem_.CalculateSize(_repeated_tempCabinItem_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingItemAddNotify other)
	{
		if (other != null)
		{
			netCabinItem_.Add((IEnumerable<FishingItemInfo>)other.netCabinItem_);
			tempCabinItem_.Add((IEnumerable<FishingItemInfo>)other.tempCabinItem_);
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
				tempCabinItem_.AddEntriesFrom(ref input, _repeated_tempCabinItem_codec);
				break;
			case 82u:
				netCabinItem_.AddEntriesFrom(ref input, _repeated_netCabinItem_codec);
				break;
			}
		}
	}
}
