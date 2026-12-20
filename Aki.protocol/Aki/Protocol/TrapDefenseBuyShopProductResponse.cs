using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrapDefenseBuyShopProductResponse)]
public sealed class TrapDefenseBuyShopProductResponse : IMessage<TrapDefenseBuyShopProductResponse>, IMessage, IEquatable<TrapDefenseBuyShopProductResponse>, IDeepCloneable<TrapDefenseBuyShopProductResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 5;

	private ErrorCode errorCode_;

	public const int ShopInfoFieldNumber = 2;

	private TrapDefenseShopPanelInfo shopInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopPanelInfo ShopInfo
	{
		get
		{
			return shopInfo_;
		}
		set
		{
			shopInfo_ = value;
		}
	}

	public static TrapDefenseBuyShopProductResponse Create()
	{
		return new TrapDefenseBuyShopProductResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseBuyShopProductResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseBuyShopProductResponse(TrapDefenseBuyShopProductResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		shopInfo_ = ((other.shopInfo_ != null) ? other.shopInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseBuyShopProductResponse Clone()
	{
		return new TrapDefenseBuyShopProductResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseBuyShopProductResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseBuyShopProductResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!object.Equals(ShopInfo, other.ShopInfo))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (shopInfo_ != null)
		{
			num ^= ShopInfo.GetHashCode();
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
		if (shopInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)ShopInfo);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)ErrorCode);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (shopInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ShopInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseBuyShopProductResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.shopInfo_ != null)
		{
			if (shopInfo_ == null)
			{
				ShopInfo = new TrapDefenseShopPanelInfo();
			}
			ShopInfo.MergeFrom(other.ShopInfo);
		}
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
			case 18u:
				if (shopInfo_ == null)
				{
					ShopInfo = new TrapDefenseShopPanelInfo();
				}
				input.ReadMessage((IMessage)(object)ShopInfo);
				break;
			case 40u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
