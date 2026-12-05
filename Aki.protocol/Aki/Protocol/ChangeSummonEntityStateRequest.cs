using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChangeSummonEntityStateRequest)]
public sealed class ChangeSummonEntityStateRequest : IMessage<ChangeSummonEntityStateRequest>, IMessage, IEquatable<ChangeSummonEntityStateRequest>, IDeepCloneable<ChangeSummonEntityStateRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SummonEntityIdFieldNumber = 3;

	private long summonEntityId_;

	public const int TagIdFieldNumber = 7;

	private int tagId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SummonEntityId
	{
		get
		{
			return summonEntityId_;
		}
		set
		{
			summonEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TagId
	{
		get
		{
			return tagId_;
		}
		set
		{
			tagId_ = value;
		}
	}

	public static ChangeSummonEntityStateRequest Create()
	{
		return new ChangeSummonEntityStateRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeSummonEntityStateRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeSummonEntityStateRequest(ChangeSummonEntityStateRequest other)
		: this()
	{
		summonEntityId_ = other.summonEntityId_;
		tagId_ = other.tagId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeSummonEntityStateRequest Clone()
	{
		return new ChangeSummonEntityStateRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChangeSummonEntityStateRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChangeSummonEntityStateRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SummonEntityId != other.SummonEntityId)
		{
			return false;
		}
		if (TagId != other.TagId)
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
		if (SummonEntityId != 0L)
		{
			num ^= SummonEntityId.GetHashCode();
		}
		if (TagId != 0)
		{
			num ^= TagId.GetHashCode();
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
		if (SummonEntityId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(SummonEntityId);
		}
		if (TagId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(TagId);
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
		if (SummonEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SummonEntityId);
		}
		if (TagId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TagId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChangeSummonEntityStateRequest other)
	{
		if (other != null)
		{
			if (other.SummonEntityId != 0L)
			{
				SummonEntityId = other.SummonEntityId;
			}
			if (other.TagId != 0)
			{
				TagId = other.TagId;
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
			case 24u:
				SummonEntityId = input.ReadInt64();
				break;
			case 56u:
				TagId = input.ReadInt32();
				break;
			}
		}
	}
}
