using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PayShopTabConfigInfo : IMessage<PayShopTabConfigInfo>, IMessage, IEquatable<PayShopTabConfigInfo>, IDeepCloneable<PayShopTabConfigInfo>, IBufferMessage
{
	private static readonly MessageParser<PayShopTabConfigInfo> _parser = new MessageParser<PayShopTabConfigInfo>((Func<PayShopTabConfigInfo>)(() => new PayShopTabConfigInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ShopIdFieldNumber = 1;

	private int shopId_;

	public const int TabIdFieldNumber = 2;

	private int tabId_;

	public const int SortFieldNumber = 3;

	private int sort_;

	public const int NameFieldNumber = 4;

	private string name_ = "";

	public const int LogicFieldNumber = 5;

	private int logic_;

	public const int EnableFieldNumber = 6;

	private bool enable_;

	public const int BeginTimeFieldNumber = 7;

	private long beginTime_;

	public const int EndTimeFieldNumber = 8;

	private long endTime_;

	public const int TabSelectSpritePathFieldNumber = 9;

	private string tabSelectSpritePath_ = "";

	public const int TabContentPathFieldNumber = 10;

	private string tabContentPath_ = "";

	public const int MoneyFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_money_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> money_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PayShopTabConfigInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int TabId
	{
		get
		{
			return tabId_;
		}
		set
		{
			tabId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Sort
	{
		get
		{
			return sort_;
		}
		set
		{
			sort_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Logic
	{
		get
		{
			return logic_;
		}
		set
		{
			logic_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Enable
	{
		get
		{
			return enable_;
		}
		set
		{
			enable_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeginTime
	{
		get
		{
			return beginTime_;
		}
		set
		{
			beginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TabSelectSpritePath
	{
		get
		{
			return tabSelectSpritePath_;
		}
		set
		{
			tabSelectSpritePath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TabContentPath
	{
		get
		{
			return tabContentPath_;
		}
		set
		{
			tabContentPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Money => money_;

	public static PayShopTabConfigInfo Create()
	{
		return new PayShopTabConfigInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopTabConfigInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopTabConfigInfo(PayShopTabConfigInfo other)
		: this()
	{
		shopId_ = other.shopId_;
		tabId_ = other.tabId_;
		sort_ = other.sort_;
		name_ = other.name_;
		logic_ = other.logic_;
		enable_ = other.enable_;
		beginTime_ = other.beginTime_;
		endTime_ = other.endTime_;
		tabSelectSpritePath_ = other.tabSelectSpritePath_;
		tabContentPath_ = other.tabContentPath_;
		money_ = other.money_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopTabConfigInfo Clone()
	{
		return new PayShopTabConfigInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PayShopTabConfigInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PayShopTabConfigInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ShopId != other.ShopId)
		{
			return false;
		}
		if (TabId != other.TabId)
		{
			return false;
		}
		if (Sort != other.Sort)
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (Logic != other.Logic)
		{
			return false;
		}
		if (Enable != other.Enable)
		{
			return false;
		}
		if (BeginTime != other.BeginTime)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (TabSelectSpritePath != other.TabSelectSpritePath)
		{
			return false;
		}
		if (TabContentPath != other.TabContentPath)
		{
			return false;
		}
		if (!money_.Equals(other.money_))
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
		if (ShopId != 0)
		{
			num ^= ShopId.GetHashCode();
		}
		if (TabId != 0)
		{
			num ^= TabId.GetHashCode();
		}
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Logic != 0)
		{
			num ^= Logic.GetHashCode();
		}
		if (Enable)
		{
			num ^= Enable.GetHashCode();
		}
		if (BeginTime != 0L)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (TabSelectSpritePath.Length != 0)
		{
			num ^= TabSelectSpritePath.GetHashCode();
		}
		if (TabContentPath.Length != 0)
		{
			num ^= TabContentPath.GetHashCode();
		}
		num ^= ((object)money_).GetHashCode();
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
		if (ShopId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ShopId);
		}
		if (TabId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TabId);
		}
		if (Sort != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Sort);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(Name);
		}
		if (Logic != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Logic);
		}
		if (Enable)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(Enable);
		}
		if (BeginTime != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(BeginTime);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(EndTime);
		}
		if (TabSelectSpritePath.Length != 0)
		{
			output.WriteRawTag((byte)74);
			output.WriteString(TabSelectSpritePath);
		}
		if (TabContentPath.Length != 0)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(TabContentPath);
		}
		money_.WriteTo(ref output, _repeated_money_codec);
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
		if (ShopId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShopId);
		}
		if (TabId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TabId);
		}
		if (Sort != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Logic != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Logic);
		}
		if (Enable)
		{
			num += 2;
		}
		if (BeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (TabSelectSpritePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TabSelectSpritePath);
		}
		if (TabContentPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TabContentPath);
		}
		num += money_.CalculateSize(_repeated_money_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PayShopTabConfigInfo other)
	{
		if (other != null)
		{
			if (other.ShopId != 0)
			{
				ShopId = other.ShopId;
			}
			if (other.TabId != 0)
			{
				TabId = other.TabId;
			}
			if (other.Sort != 0)
			{
				Sort = other.Sort;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			if (other.Logic != 0)
			{
				Logic = other.Logic;
			}
			if (other.Enable)
			{
				Enable = other.Enable;
			}
			if (other.BeginTime != 0L)
			{
				BeginTime = other.BeginTime;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			if (other.TabSelectSpritePath.Length != 0)
			{
				TabSelectSpritePath = other.TabSelectSpritePath;
			}
			if (other.TabContentPath.Length != 0)
			{
				TabContentPath = other.TabContentPath;
			}
			money_.Add((IEnumerable<int>)other.money_);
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
				ShopId = input.ReadInt32();
				break;
			case 16u:
				TabId = input.ReadInt32();
				break;
			case 24u:
				Sort = input.ReadInt32();
				break;
			case 34u:
				Name = input.ReadString();
				break;
			case 40u:
				Logic = input.ReadInt32();
				break;
			case 48u:
				Enable = input.ReadBool();
				break;
			case 56u:
				BeginTime = input.ReadInt64();
				break;
			case 64u:
				EndTime = input.ReadInt64();
				break;
			case 74u:
				TabSelectSpritePath = input.ReadString();
				break;
			case 82u:
				TabContentPath = input.ReadString();
				break;
			case 88u:
			case 90u:
				money_.AddEntriesFrom(ref input, _repeated_money_codec);
				break;
			}
		}
	}
}
