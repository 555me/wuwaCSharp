using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomStackMergeInfo : IMessage<PhantomStackMergeInfo>, IMessage, IEquatable<PhantomStackMergeInfo>, IDeepCloneable<PhantomStackMergeInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomStackMergeInfo> _parser = new MessageParser<PhantomStackMergeInfo>((Func<PhantomStackMergeInfo>)(() => new PhantomStackMergeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int MergedIncrIdFieldNumber = 1;

	private int mergedIncrId_;

	public const int RepresentativeItemFieldNumber = 2;

	private PhantomItem representativeItem_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomStackMergeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MergedIncrId
	{
		get
		{
			return mergedIncrId_;
		}
		set
		{
			mergedIncrId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomItem RepresentativeItem
	{
		get
		{
			return representativeItem_;
		}
		set
		{
			representativeItem_ = value;
		}
	}

	public static PhantomStackMergeInfo Create()
	{
		return new PhantomStackMergeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomStackMergeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomStackMergeInfo(PhantomStackMergeInfo other)
		: this()
	{
		mergedIncrId_ = other.mergedIncrId_;
		representativeItem_ = ((other.representativeItem_ != null) ? other.representativeItem_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomStackMergeInfo Clone()
	{
		return new PhantomStackMergeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomStackMergeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomStackMergeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MergedIncrId != other.MergedIncrId)
		{
			return false;
		}
		if (!object.Equals(RepresentativeItem, other.RepresentativeItem))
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
		if (MergedIncrId != 0)
		{
			num ^= MergedIncrId.GetHashCode();
		}
		if (representativeItem_ != null)
		{
			num ^= RepresentativeItem.GetHashCode();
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
		if (MergedIncrId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MergedIncrId);
		}
		if (representativeItem_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)RepresentativeItem);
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
		if (MergedIncrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MergedIncrId);
		}
		if (representativeItem_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RepresentativeItem);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomStackMergeInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.MergedIncrId != 0)
		{
			MergedIncrId = other.MergedIncrId;
		}
		if (other.representativeItem_ != null)
		{
			if (representativeItem_ == null)
			{
				RepresentativeItem = new PhantomItem();
			}
			RepresentativeItem.MergeFrom(other.RepresentativeItem);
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
				MergedIncrId = input.ReadInt32();
				break;
			case 18u:
				if (representativeItem_ == null)
				{
					RepresentativeItem = new PhantomItem();
				}
				input.ReadMessage((IMessage)(object)RepresentativeItem);
				break;
			}
		}
	}
}
