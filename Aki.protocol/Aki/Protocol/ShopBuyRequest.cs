using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ShopBuyRequest)]
public sealed class ShopBuyRequest : IMessage<ShopBuyRequest>, IMessage, IEquatable<ShopBuyRequest>, IDeepCloneable<ShopBuyRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int VersionStrFieldNumber = 4;

	private string versionStr_ = "";

	public const int ShopIdFieldNumber = 12;

	private int shopId_;

	public const int IdFieldNumber = 15;

	private int id_;

	public const int NumFieldNumber = 10;

	private int num_;

	public const int MoneyIdFieldNumber = 2;

	private int moneyId_;

	public const int InteractEntityIdFieldNumber = 13;

	private long interactEntityId_;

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
	public int ShopId
	{
		get
		{
			return shopId_;
		}
		set
		{
			shopId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Num
	{
		get
		{
			return num_;
		}
		set
		{
			num_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MoneyId
	{
		get
		{
			return moneyId_;
		}
		set
		{
			moneyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long InteractEntityId
	{
		get
		{
			return interactEntityId_;
		}
		set
		{
			interactEntityId_ = value;
		}
	}

	public static ShopBuyRequest Create()
	{
		return new ShopBuyRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopBuyRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopBuyRequest(ShopBuyRequest other)
		: this()
	{
		versionStr_ = other.versionStr_;
		shopId_ = other.shopId_;
		id_ = other.id_;
		num_ = other.num_;
		moneyId_ = other.moneyId_;
		interactEntityId_ = other.interactEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopBuyRequest Clone()
	{
		return new ShopBuyRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShopBuyRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShopBuyRequest other)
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
		if (ShopId != other.ShopId)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Num != other.Num)
		{
			return false;
		}
		if (MoneyId != other.MoneyId)
		{
			return false;
		}
		if (InteractEntityId != other.InteractEntityId)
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
		if (ShopId != 0)
		{
			num ^= ShopId.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Num != 0)
		{
			num ^= Num.GetHashCode();
		}
		if (MoneyId != 0)
		{
			num ^= MoneyId.GetHashCode();
		}
		if (InteractEntityId != 0L)
		{
			num ^= InteractEntityId.GetHashCode();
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
		if (MoneyId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MoneyId);
		}
		if (VersionStr.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(VersionStr);
		}
		if (Num != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(Num);
		}
		if (ShopId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ShopId);
		}
		if (InteractEntityId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(InteractEntityId);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(Id);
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
		if (ShopId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShopId);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Num != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Num);
		}
		if (MoneyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoneyId);
		}
		if (InteractEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InteractEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShopBuyRequest other)
	{
		if (other != null)
		{
			if (other.VersionStr.Length != 0)
			{
				VersionStr = other.VersionStr;
			}
			if (other.ShopId != 0)
			{
				ShopId = other.ShopId;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.Num != 0)
			{
				Num = other.Num;
			}
			if (other.MoneyId != 0)
			{
				MoneyId = other.MoneyId;
			}
			if (other.InteractEntityId != 0L)
			{
				InteractEntityId = other.InteractEntityId;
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
			case 16u:
				MoneyId = input.ReadInt32();
				break;
			case 34u:
				VersionStr = input.ReadString();
				break;
			case 80u:
				Num = input.ReadInt32();
				break;
			case 96u:
				ShopId = input.ReadInt32();
				break;
			case 104u:
				InteractEntityId = input.ReadInt64();
				break;
			case 120u:
				Id = input.ReadInt32();
				break;
			}
		}
	}
}
