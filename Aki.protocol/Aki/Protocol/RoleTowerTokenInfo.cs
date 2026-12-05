using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerTokenInfo : IMessage<RoleTowerTokenInfo>, IMessage, IEquatable<RoleTowerTokenInfo>, IDeepCloneable<RoleTowerTokenInfo>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerTokenInfo> _parser = new MessageParser<RoleTowerTokenInfo>((Func<RoleTowerTokenInfo>)(() => new RoleTowerTokenInfo()));

	private UnknownFieldSet _unknownFields;

	public const int TokenIdFieldNumber = 1;

	private int tokenId_;

	public const int ItemIdFieldNumber = 2;

	private int itemId_;

	public const int CountFieldNumber = 3;

	private int count_;

	public const int IsRecommendFieldNumber = 8;

	private bool isRecommend_;

	public const int RemainUseCountFieldNumber = 9;

	private int remainUseCount_;

	public const int CdEndTimeMsFieldNumber = 10;

	private long cdEndTimeMs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerTokenInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TokenId
	{
		get
		{
			return tokenId_;
		}
		set
		{
			tokenId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemId
	{
		get
		{
			return itemId_;
		}
		set
		{
			itemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Count
	{
		get
		{
			return count_;
		}
		set
		{
			count_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRecommend
	{
		get
		{
			return isRecommend_;
		}
		set
		{
			isRecommend_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RemainUseCount
	{
		get
		{
			return remainUseCount_;
		}
		set
		{
			remainUseCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CdEndTimeMs
	{
		get
		{
			return cdEndTimeMs_;
		}
		set
		{
			cdEndTimeMs_ = value;
		}
	}

	public static RoleTowerTokenInfo Create()
	{
		return new RoleTowerTokenInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTokenInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTokenInfo(RoleTowerTokenInfo other)
		: this()
	{
		tokenId_ = other.tokenId_;
		itemId_ = other.itemId_;
		count_ = other.count_;
		isRecommend_ = other.isRecommend_;
		remainUseCount_ = other.remainUseCount_;
		cdEndTimeMs_ = other.cdEndTimeMs_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTokenInfo Clone()
	{
		return new RoleTowerTokenInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerTokenInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerTokenInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TokenId != other.TokenId)
		{
			return false;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (IsRecommend != other.IsRecommend)
		{
			return false;
		}
		if (RemainUseCount != other.RemainUseCount)
		{
			return false;
		}
		if (CdEndTimeMs != other.CdEndTimeMs)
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
		if (TokenId != 0)
		{
			num ^= TokenId.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (IsRecommend)
		{
			num ^= IsRecommend.GetHashCode();
		}
		if (RemainUseCount != 0)
		{
			num ^= RemainUseCount.GetHashCode();
		}
		if (CdEndTimeMs != 0L)
		{
			num ^= CdEndTimeMs.GetHashCode();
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
		if (TokenId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TokenId);
		}
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ItemId);
		}
		if (Count != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Count);
		}
		if (IsRecommend)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsRecommend);
		}
		if (RemainUseCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(RemainUseCount);
		}
		if (CdEndTimeMs != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(CdEndTimeMs);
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
		if (TokenId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TokenId);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (IsRecommend)
		{
			num += 2;
		}
		if (RemainUseCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemainUseCount);
		}
		if (CdEndTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CdEndTimeMs);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerTokenInfo other)
	{
		if (other != null)
		{
			if (other.TokenId != 0)
			{
				TokenId = other.TokenId;
			}
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			if (other.IsRecommend)
			{
				IsRecommend = other.IsRecommend;
			}
			if (other.RemainUseCount != 0)
			{
				RemainUseCount = other.RemainUseCount;
			}
			if (other.CdEndTimeMs != 0L)
			{
				CdEndTimeMs = other.CdEndTimeMs;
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
				TokenId = input.ReadInt32();
				break;
			case 16u:
				ItemId = input.ReadInt32();
				break;
			case 24u:
				Count = input.ReadInt32();
				break;
			case 64u:
				IsRecommend = input.ReadBool();
				break;
			case 72u:
				RemainUseCount = input.ReadInt32();
				break;
			case 80u:
				CdEndTimeMs = input.ReadInt64();
				break;
			}
		}
	}
}
