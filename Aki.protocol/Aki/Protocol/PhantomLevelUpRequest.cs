using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomLevelUpRequest)]
public sealed class PhantomLevelUpRequest : IMessage<PhantomLevelUpRequest>, IMessage, IEquatable<PhantomLevelUpRequest>, IDeepCloneable<PhantomLevelUpRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 14;

	private int incId_;

	public const int ConsumeListFieldNumber = 8;

	private static readonly FieldCodec<PhantomConsumeItem> _repeated_consumeList_codec = FieldCodec.ForMessage<PhantomConsumeItem>(66u, PhantomConsumeItem.Parser);

	private readonly RepeatedField<PhantomConsumeItem> consumeList_ = new RepeatedField<PhantomConsumeItem>();

	public const int IdentifyCountFieldNumber = 2;

	private int identifyCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomConsumeItem> ConsumeList => consumeList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IdentifyCount
	{
		get
		{
			return identifyCount_;
		}
		set
		{
			identifyCount_ = value;
		}
	}

	public static PhantomLevelUpRequest Create()
	{
		return new PhantomLevelUpRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomLevelUpRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomLevelUpRequest(PhantomLevelUpRequest other)
		: this()
	{
		incId_ = other.incId_;
		consumeList_ = other.consumeList_.Clone();
		identifyCount_ = other.identifyCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomLevelUpRequest Clone()
	{
		return new PhantomLevelUpRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomLevelUpRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomLevelUpRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (!consumeList_.Equals(other.consumeList_))
		{
			return false;
		}
		if (IdentifyCount != other.IdentifyCount)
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		num ^= ((object)consumeList_).GetHashCode();
		if (IdentifyCount != 0)
		{
			num ^= IdentifyCount.GetHashCode();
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
		if (IdentifyCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(IdentifyCount);
		}
		consumeList_.WriteTo(ref output, _repeated_consumeList_codec);
		if (IncId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(IncId);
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
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		num += consumeList_.CalculateSize(_repeated_consumeList_codec);
		if (IdentifyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IdentifyCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomLevelUpRequest other)
	{
		if (other != null)
		{
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			consumeList_.Add((IEnumerable<PhantomConsumeItem>)other.consumeList_);
			if (other.IdentifyCount != 0)
			{
				IdentifyCount = other.IdentifyCount;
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
			case 16u:
				IdentifyCount = input.ReadInt32();
				break;
			case 66u:
				consumeList_.AddEntriesFrom(ref input, _repeated_consumeList_codec);
				break;
			case 112u:
				IncId = input.ReadInt32();
				break;
			}
		}
	}
}
