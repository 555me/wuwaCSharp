using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ShopInfoNotify)]
public sealed class ShopInfoNotify : IMessage<ShopInfoNotify>, IMessage, IEquatable<ShopInfoNotify>, IDeepCloneable<ShopInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int VersionStrFieldNumber = 15;

	private string versionStr_ = "";

	public const int ShopListFieldNumber = 12;

	private static readonly FieldCodec<ShopInfo> _repeated_shopList_codec = FieldCodec.ForMessage<ShopInfo>(98u, ShopInfo.Parser);

	private readonly RepeatedField<ShopInfo> shopList_ = new RepeatedField<ShopInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string VersionStr
	{
		get
		{
			return versionStr_;
		}
		set
		{
			versionStr_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ShopInfo> ShopList => shopList_;

	public static ShopInfoNotify Create()
	{
		return new ShopInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopInfoNotify(ShopInfoNotify other)
		: this()
	{
		versionStr_ = other.versionStr_;
		shopList_ = other.shopList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopInfoNotify Clone()
	{
		return new ShopInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShopInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShopInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (VersionStr != other.VersionStr)
		{
			return false;
		}
		if (!shopList_.Equals(other.shopList_))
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
		if (VersionStr.Length != 0)
		{
			num ^= VersionStr.GetHashCode();
		}
		num ^= ((object)shopList_).GetHashCode();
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
		shopList_.WriteTo(ref output, _repeated_shopList_codec);
		if (VersionStr.Length != 0)
		{
			output.WriteRawTag((byte)122);
			output.WriteString(VersionStr);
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
		if (VersionStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(VersionStr);
		}
		num += shopList_.CalculateSize(_repeated_shopList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShopInfoNotify other)
	{
		if (other != null)
		{
			if (other.VersionStr.Length != 0)
			{
				VersionStr = other.VersionStr;
			}
			shopList_.Add((IEnumerable<ShopInfo>)other.shopList_);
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
			case 98u:
				shopList_.AddEntriesFrom(ref input, _repeated_shopList_codec);
				break;
			case 122u:
				VersionStr = input.ReadString();
				break;
			}
		}
	}
}
