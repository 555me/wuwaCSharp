using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomStackSplitInfo : IMessage<PhantomStackSplitInfo>, IMessage, IEquatable<PhantomStackSplitInfo>, IDeepCloneable<PhantomStackSplitInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomStackSplitInfo> _parser = new MessageParser<PhantomStackSplitInfo>((Func<PhantomStackSplitInfo>)(() => new PhantomStackSplitInfo()));

	private UnknownFieldSet _unknownFields;

	public const int OperateItemFieldNumber = 1;

	private PhantomItem operateItem_;

	public const int OperateBeforeCountFieldNumber = 2;

	private int operateBeforeCount_;

	public const int RemainderItemFieldNumber = 3;

	private PhantomItem remainderItem_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomStackSplitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomItem OperateItem
	{
		get
		{
			return operateItem_;
		}
		set
		{
			operateItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OperateBeforeCount
	{
		get
		{
			return operateBeforeCount_;
		}
		set
		{
			operateBeforeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomItem RemainderItem
	{
		get
		{
			return remainderItem_;
		}
		set
		{
			remainderItem_ = value;
		}
	}

	public static PhantomStackSplitInfo Create()
	{
		return new PhantomStackSplitInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomStackSplitInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomStackSplitInfo(PhantomStackSplitInfo other)
		: this()
	{
		operateItem_ = ((other.operateItem_ != null) ? other.operateItem_.Clone() : null);
		operateBeforeCount_ = other.operateBeforeCount_;
		remainderItem_ = ((other.remainderItem_ != null) ? other.remainderItem_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomStackSplitInfo Clone()
	{
		return new PhantomStackSplitInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomStackSplitInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomStackSplitInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(OperateItem, other.OperateItem))
		{
			return false;
		}
		if (OperateBeforeCount != other.OperateBeforeCount)
		{
			return false;
		}
		if (!object.Equals(RemainderItem, other.RemainderItem))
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
		if (operateItem_ != null)
		{
			num ^= OperateItem.GetHashCode();
		}
		if (OperateBeforeCount != 0)
		{
			num ^= OperateBeforeCount.GetHashCode();
		}
		if (remainderItem_ != null)
		{
			num ^= RemainderItem.GetHashCode();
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
		if (operateItem_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)OperateItem);
		}
		if (OperateBeforeCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(OperateBeforeCount);
		}
		if (remainderItem_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)RemainderItem);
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
		if (operateItem_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OperateItem);
		}
		if (OperateBeforeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OperateBeforeCount);
		}
		if (remainderItem_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RemainderItem);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomStackSplitInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.operateItem_ != null)
		{
			if (operateItem_ == null)
			{
				OperateItem = new PhantomItem();
			}
			OperateItem.MergeFrom(other.OperateItem);
		}
		if (other.OperateBeforeCount != 0)
		{
			OperateBeforeCount = other.OperateBeforeCount;
		}
		if (other.remainderItem_ != null)
		{
			if (remainderItem_ == null)
			{
				RemainderItem = new PhantomItem();
			}
			RemainderItem.MergeFrom(other.RemainderItem);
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
			case 10u:
				if (operateItem_ == null)
				{
					OperateItem = new PhantomItem();
				}
				input.ReadMessage((IMessage)(object)OperateItem);
				break;
			case 16u:
				OperateBeforeCount = input.ReadInt32();
				break;
			case 26u:
				if (remainderItem_ == null)
				{
					RemainderItem = new PhantomItem();
				}
				input.ReadMessage((IMessage)(object)RemainderItem);
				break;
			}
		}
	}
}
