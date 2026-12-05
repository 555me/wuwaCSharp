using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerPhantomAttributeInfo : IMessage<RoleTowerPhantomAttributeInfo>, IMessage, IEquatable<RoleTowerPhantomAttributeInfo>, IDeepCloneable<RoleTowerPhantomAttributeInfo>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerPhantomAttributeInfo> _parser = new MessageParser<RoleTowerPhantomAttributeInfo>((Func<RoleTowerPhantomAttributeInfo>)(() => new RoleTowerPhantomAttributeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PhantomIdFieldNumber = 1;

	private int phantomId_;

	public const int SlotIndexFieldNumber = 2;

	private int slotIndex_;

	public const int TotalAttrsFieldNumber = 4;

	private RolePhantomPropInfo totalAttrs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerPhantomAttributeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomId
	{
		get
		{
			return phantomId_;
		}
		set
		{
			phantomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlotIndex
	{
		get
		{
			return slotIndex_;
		}
		set
		{
			slotIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RolePhantomPropInfo TotalAttrs
	{
		get
		{
			return totalAttrs_;
		}
		set
		{
			totalAttrs_ = value;
		}
	}

	public static RoleTowerPhantomAttributeInfo Create()
	{
		return new RoleTowerPhantomAttributeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPhantomAttributeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPhantomAttributeInfo(RoleTowerPhantomAttributeInfo other)
		: this()
	{
		phantomId_ = other.phantomId_;
		slotIndex_ = other.slotIndex_;
		totalAttrs_ = ((other.totalAttrs_ != null) ? other.totalAttrs_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPhantomAttributeInfo Clone()
	{
		return new RoleTowerPhantomAttributeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerPhantomAttributeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerPhantomAttributeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PhantomId != other.PhantomId)
		{
			return false;
		}
		if (SlotIndex != other.SlotIndex)
		{
			return false;
		}
		if (!object.Equals(TotalAttrs, other.TotalAttrs))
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
		if (PhantomId != 0)
		{
			num ^= PhantomId.GetHashCode();
		}
		if (SlotIndex != 0)
		{
			num ^= SlotIndex.GetHashCode();
		}
		if (totalAttrs_ != null)
		{
			num ^= TotalAttrs.GetHashCode();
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
		if (PhantomId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PhantomId);
		}
		if (SlotIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SlotIndex);
		}
		if (totalAttrs_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)TotalAttrs);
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
		if (PhantomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomId);
		}
		if (SlotIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotIndex);
		}
		if (totalAttrs_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TotalAttrs);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerPhantomAttributeInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PhantomId != 0)
		{
			PhantomId = other.PhantomId;
		}
		if (other.SlotIndex != 0)
		{
			SlotIndex = other.SlotIndex;
		}
		if (other.totalAttrs_ != null)
		{
			if (totalAttrs_ == null)
			{
				TotalAttrs = new RolePhantomPropInfo();
			}
			TotalAttrs.MergeFrom(other.TotalAttrs);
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
			case 8u:
				PhantomId = input.ReadInt32();
				break;
			case 16u:
				SlotIndex = input.ReadInt32();
				break;
			case 34u:
				if (totalAttrs_ == null)
				{
					TotalAttrs = new RolePhantomPropInfo();
				}
				input.ReadMessage((IMessage)(object)TotalAttrs);
				break;
			}
		}
	}
}
