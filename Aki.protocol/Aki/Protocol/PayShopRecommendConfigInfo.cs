using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PayShopRecommendConfigInfo : IMessage<PayShopRecommendConfigInfo>, IMessage, IEquatable<PayShopRecommendConfigInfo>, IDeepCloneable<PayShopRecommendConfigInfo>, IBufferMessage
{
	private static readonly MessageParser<PayShopRecommendConfigInfo> _parser = new MessageParser<PayShopRecommendConfigInfo>((Func<PayShopRecommendConfigInfo>)(() => new PayShopRecommendConfigInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int RecommendTypeFieldNumber = 2;

	private int recommendType_;

	public const int RecommendIdFieldNumber = 3;

	private int recommendId_;

	public const int TabNameFieldNumber = 4;

	private string tabName_ = "";

	public const int PrefabPathFieldNumber = 5;

	private string prefabPath_ = "";

	public const int SortFieldNumber = 6;

	private int sort_;

	public const int ShowFieldNumber = 7;

	private bool show_;

	public const int TabImageFieldNumber = 8;

	private string tabImage_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PayShopRecommendConfigInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int RecommendType
	{
		get
		{
			return recommendType_;
		}
		set
		{
			recommendType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecommendId
	{
		get
		{
			return recommendId_;
		}
		set
		{
			recommendId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TabName
	{
		get
		{
			return tabName_;
		}
		set
		{
			tabName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PrefabPath
	{
		get
		{
			return prefabPath_;
		}
		set
		{
			prefabPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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
	public bool Show
	{
		get
		{
			return show_;
		}
		set
		{
			show_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TabImage
	{
		get
		{
			return tabImage_;
		}
		set
		{
			tabImage_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static PayShopRecommendConfigInfo Create()
	{
		return new PayShopRecommendConfigInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopRecommendConfigInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopRecommendConfigInfo(PayShopRecommendConfigInfo other)
		: this()
	{
		id_ = other.id_;
		recommendType_ = other.recommendType_;
		recommendId_ = other.recommendId_;
		tabName_ = other.tabName_;
		prefabPath_ = other.prefabPath_;
		sort_ = other.sort_;
		show_ = other.show_;
		tabImage_ = other.tabImage_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopRecommendConfigInfo Clone()
	{
		return new PayShopRecommendConfigInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PayShopRecommendConfigInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PayShopRecommendConfigInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (RecommendType != other.RecommendType)
		{
			return false;
		}
		if (RecommendId != other.RecommendId)
		{
			return false;
		}
		if (TabName != other.TabName)
		{
			return false;
		}
		if (PrefabPath != other.PrefabPath)
		{
			return false;
		}
		if (Sort != other.Sort)
		{
			return false;
		}
		if (Show != other.Show)
		{
			return false;
		}
		if (TabImage != other.TabImage)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (RecommendType != 0)
		{
			num ^= RecommendType.GetHashCode();
		}
		if (RecommendId != 0)
		{
			num ^= RecommendId.GetHashCode();
		}
		if (TabName.Length != 0)
		{
			num ^= TabName.GetHashCode();
		}
		if (PrefabPath.Length != 0)
		{
			num ^= PrefabPath.GetHashCode();
		}
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
		}
		if (Show)
		{
			num ^= Show.GetHashCode();
		}
		if (TabImage.Length != 0)
		{
			num ^= TabImage.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (RecommendType != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RecommendType);
		}
		if (RecommendId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RecommendId);
		}
		if (TabName.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(TabName);
		}
		if (PrefabPath.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(PrefabPath);
		}
		if (Sort != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Sort);
		}
		if (Show)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(Show);
		}
		if (TabImage.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(TabImage);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (RecommendType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecommendType);
		}
		if (RecommendId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecommendId);
		}
		if (TabName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TabName);
		}
		if (PrefabPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PrefabPath);
		}
		if (Sort != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		if (Show)
		{
			num += 2;
		}
		if (TabImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TabImage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PayShopRecommendConfigInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.RecommendType != 0)
			{
				RecommendType = other.RecommendType;
			}
			if (other.RecommendId != 0)
			{
				RecommendId = other.RecommendId;
			}
			if (other.TabName.Length != 0)
			{
				TabName = other.TabName;
			}
			if (other.PrefabPath.Length != 0)
			{
				PrefabPath = other.PrefabPath;
			}
			if (other.Sort != 0)
			{
				Sort = other.Sort;
			}
			if (other.Show)
			{
				Show = other.Show;
			}
			if (other.TabImage.Length != 0)
			{
				TabImage = other.TabImage;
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
			case 8u:
				Id = input.ReadInt32();
				break;
			case 16u:
				RecommendType = input.ReadInt32();
				break;
			case 24u:
				RecommendId = input.ReadInt32();
				break;
			case 34u:
				TabName = input.ReadString();
				break;
			case 42u:
				PrefabPath = input.ReadString();
				break;
			case 48u:
				Sort = input.ReadInt32();
				break;
			case 56u:
				Show = input.ReadBool();
				break;
			case 66u:
				TabImage = input.ReadString();
				break;
			}
		}
	}
}
