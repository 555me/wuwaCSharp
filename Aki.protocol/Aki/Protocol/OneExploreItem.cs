using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneExploreItem : IMessage<OneExploreItem>, IMessage, IEquatable<OneExploreItem>, IDeepCloneable<OneExploreItem>, IBufferMessage
{
	private static readonly MessageParser<OneExploreItem> _parser = new MessageParser<OneExploreItem>((Func<OneExploreItem>)(() => new OneExploreItem()));

	private UnknownFieldSet _unknownFields;

	public const int ExploreProgressIdFieldNumber = 1;

	private int exploreProgressId_;

	public const int ExplorePercentFieldNumber = 2;

	private int explorePercent_;

	public const int CurCountFieldNumber = 3;

	private int curCount_;

	public const int TotalCountFieldNumber = 4;

	private int totalCount_;

	public const int UnLockFieldNumber = 5;

	private bool unLock_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneExploreItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExploreProgressId
	{
		get
		{
			return exploreProgressId_;
		}
		set
		{
			exploreProgressId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExplorePercent
	{
		get
		{
			return explorePercent_;
		}
		set
		{
			explorePercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurCount
	{
		get
		{
			return curCount_;
		}
		set
		{
			curCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalCount
	{
		get
		{
			return totalCount_;
		}
		set
		{
			totalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UnLock
	{
		get
		{
			return unLock_;
		}
		set
		{
			unLock_ = value;
		}
	}

	public static OneExploreItem Create()
	{
		return new OneExploreItem();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneExploreItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneExploreItem(OneExploreItem other)
		: this()
	{
		exploreProgressId_ = other.exploreProgressId_;
		explorePercent_ = other.explorePercent_;
		curCount_ = other.curCount_;
		totalCount_ = other.totalCount_;
		unLock_ = other.unLock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneExploreItem Clone()
	{
		return new OneExploreItem(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneExploreItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneExploreItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ExploreProgressId != other.ExploreProgressId)
		{
			return false;
		}
		if (ExplorePercent != other.ExplorePercent)
		{
			return false;
		}
		if (CurCount != other.CurCount)
		{
			return false;
		}
		if (TotalCount != other.TotalCount)
		{
			return false;
		}
		if (UnLock != other.UnLock)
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
		if (ExploreProgressId != 0)
		{
			num ^= ExploreProgressId.GetHashCode();
		}
		if (ExplorePercent != 0)
		{
			num ^= ExplorePercent.GetHashCode();
		}
		if (CurCount != 0)
		{
			num ^= CurCount.GetHashCode();
		}
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
		}
		if (UnLock)
		{
			num ^= UnLock.GetHashCode();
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
		if (ExploreProgressId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ExploreProgressId);
		}
		if (ExplorePercent != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ExplorePercent);
		}
		if (CurCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CurCount);
		}
		if (TotalCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TotalCount);
		}
		if (UnLock)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(UnLock);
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
		if (ExploreProgressId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExploreProgressId);
		}
		if (ExplorePercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExplorePercent);
		}
		if (CurCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurCount);
		}
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		if (UnLock)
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
	public void MergeFrom(OneExploreItem other)
	{
		if (other != null)
		{
			if (other.ExploreProgressId != 0)
			{
				ExploreProgressId = other.ExploreProgressId;
			}
			if (other.ExplorePercent != 0)
			{
				ExplorePercent = other.ExplorePercent;
			}
			if (other.CurCount != 0)
			{
				CurCount = other.CurCount;
			}
			if (other.TotalCount != 0)
			{
				TotalCount = other.TotalCount;
			}
			if (other.UnLock)
			{
				UnLock = other.UnLock;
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
				ExploreProgressId = input.ReadInt32();
				break;
			case 16u:
				ExplorePercent = input.ReadInt32();
				break;
			case 24u:
				CurCount = input.ReadInt32();
				break;
			case 32u:
				TotalCount = input.ReadInt32();
				break;
			case 40u:
				UnLock = input.ReadBool();
				break;
			}
		}
	}
}
