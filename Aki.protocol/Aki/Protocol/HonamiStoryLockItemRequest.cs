using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryLockItemRequest)]
public sealed class HonamiStoryLockItemRequest : IMessage<HonamiStoryLockItemRequest>, IMessage, IEquatable<HonamiStoryLockItemRequest>, IDeepCloneable<HonamiStoryLockItemRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BackPackIdFieldNumber = 1;

	private int backPackId_;

	public const int ItemUidFieldNumber = 14;

	private int itemUid_;

	public const int IsLockFieldNumber = 6;

	private bool isLock_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BackPackId
	{
		get
		{
			return backPackId_;
		}
		set
		{
			backPackId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemUid
	{
		get
		{
			return itemUid_;
		}
		set
		{
			itemUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsLock
	{
		get
		{
			return isLock_;
		}
		set
		{
			isLock_ = value;
		}
	}

	public static HonamiStoryLockItemRequest Create()
	{
		return new HonamiStoryLockItemRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryLockItemRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryLockItemRequest(HonamiStoryLockItemRequest other)
		: this()
	{
		backPackId_ = other.backPackId_;
		itemUid_ = other.itemUid_;
		isLock_ = other.isLock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryLockItemRequest Clone()
	{
		return new HonamiStoryLockItemRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryLockItemRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryLockItemRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BackPackId != other.BackPackId)
		{
			return false;
		}
		if (ItemUid != other.ItemUid)
		{
			return false;
		}
		if (IsLock != other.IsLock)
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
		if (BackPackId != 0)
		{
			num ^= BackPackId.GetHashCode();
		}
		if (ItemUid != 0)
		{
			num ^= ItemUid.GetHashCode();
		}
		if (IsLock)
		{
			num ^= IsLock.GetHashCode();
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
		if (BackPackId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BackPackId);
		}
		if (IsLock)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsLock);
		}
		if (ItemUid != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ItemUid);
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
		if (BackPackId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BackPackId);
		}
		if (ItemUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemUid);
		}
		if (IsLock)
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
	public void MergeFrom(HonamiStoryLockItemRequest other)
	{
		if (other != null)
		{
			if (other.BackPackId != 0)
			{
				BackPackId = other.BackPackId;
			}
			if (other.ItemUid != 0)
			{
				ItemUid = other.ItemUid;
			}
			if (other.IsLock)
			{
				IsLock = other.IsLock;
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
				BackPackId = input.ReadInt32();
				break;
			case 48u:
				IsLock = input.ReadBool();
				break;
			case 112u:
				ItemUid = input.ReadInt32();
				break;
			}
		}
	}
}
