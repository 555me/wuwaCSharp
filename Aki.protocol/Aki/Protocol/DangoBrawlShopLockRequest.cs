using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DangoBrawlShopLockRequest)]
public sealed class DangoBrawlShopLockRequest : IMessage<DangoBrawlShopLockRequest>, IMessage, IEquatable<DangoBrawlShopLockRequest>, IDeepCloneable<DangoBrawlShopLockRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SlotUidFieldNumber = 6;

	private int slotUid_;

	public const int LockedFieldNumber = 12;

	private bool locked_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlotUid
	{
		get
		{
			return slotUid_;
		}
		set
		{
			slotUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Locked
	{
		get
		{
			return locked_;
		}
		set
		{
			locked_ = value;
		}
	}

	public static DangoBrawlShopLockRequest Create()
	{
		return new DangoBrawlShopLockRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopLockRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopLockRequest(DangoBrawlShopLockRequest other)
		: this()
	{
		slotUid_ = other.slotUid_;
		locked_ = other.locked_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopLockRequest Clone()
	{
		return new DangoBrawlShopLockRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlShopLockRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlShopLockRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SlotUid != other.SlotUid)
		{
			return false;
		}
		if (Locked != other.Locked)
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
		if (SlotUid != 0)
		{
			num ^= SlotUid.GetHashCode();
		}
		if (Locked)
		{
			num ^= Locked.GetHashCode();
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
		if (SlotUid != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(SlotUid);
		}
		if (Locked)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(Locked);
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
		if (SlotUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotUid);
		}
		if (Locked)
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
	public void MergeFrom(DangoBrawlShopLockRequest other)
	{
		if (other != null)
		{
			if (other.SlotUid != 0)
			{
				SlotUid = other.SlotUid;
			}
			if (other.Locked)
			{
				Locked = other.Locked;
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
			case 48u:
				SlotUid = input.ReadInt32();
				break;
			case 96u:
				Locked = input.ReadBool();
				break;
			}
		}
	}
}
