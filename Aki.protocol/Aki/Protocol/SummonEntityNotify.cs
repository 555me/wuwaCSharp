using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SummonEntityNotify)]
public sealed class SummonEntityNotify : IMessage<SummonEntityNotify>, IMessage, IEquatable<SummonEntityNotify>, IDeepCloneable<SummonEntityNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SummonerIdFieldNumber = 3;

	private long summonerId_;

	public const int SummonIdsFieldNumber = 14;

	private static readonly FieldCodec<long> _repeated_summonIds_codec = FieldCodec.ForInt64(114u);

	private readonly RepeatedField<long> summonIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SummonerId
	{
		get
		{
			return summonerId_;
		}
		set
		{
			summonerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> SummonIds => summonIds_;

	public static SummonEntityNotify Create()
	{
		return new SummonEntityNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonEntityNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonEntityNotify(SummonEntityNotify other)
		: this()
	{
		summonerId_ = other.summonerId_;
		summonIds_ = other.summonIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonEntityNotify Clone()
	{
		return new SummonEntityNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SummonEntityNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SummonEntityNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SummonerId != other.SummonerId)
		{
			return false;
		}
		if (!summonIds_.Equals(other.summonIds_))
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
		if (SummonerId != 0L)
		{
			num ^= SummonerId.GetHashCode();
		}
		num ^= ((object)summonIds_).GetHashCode();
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
		if (SummonerId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(SummonerId);
		}
		summonIds_.WriteTo(ref output, _repeated_summonIds_codec);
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
		if (SummonerId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SummonerId);
		}
		num += summonIds_.CalculateSize(_repeated_summonIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SummonEntityNotify other)
	{
		if (other != null)
		{
			if (other.SummonerId != 0L)
			{
				SummonerId = other.SummonerId;
			}
			summonIds_.Add((IEnumerable<long>)other.summonIds_);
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
				SummonerId = input.ReadInt64();
				break;
			case 112u:
			case 114u:
				summonIds_.AddEntriesFrom(ref input, _repeated_summonIds_codec);
				break;
			}
		}
	}
}
