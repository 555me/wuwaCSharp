using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BuffEffectCd : IMessage<BuffEffectCd>, IMessage, IEquatable<BuffEffectCd>, IDeepCloneable<BuffEffectCd>, IBufferMessage
{
	private static readonly MessageParser<BuffEffectCd> _parser = new MessageParser<BuffEffectCd>((Func<BuffEffectCd>)(() => new BuffEffectCd()));

	private UnknownFieldSet _unknownFields;

	public const int BuffIdFieldNumber = 1;

	private long buffId_;

	public const int ListCdRemainingFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_listCdRemaining_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> listCdRemaining_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BuffEffectCd> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BuffId
	{
		get
		{
			return buffId_;
		}
		set
		{
			buffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ListCdRemaining => listCdRemaining_;

	public static BuffEffectCd Create()
	{
		return new BuffEffectCd();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffEffectCd()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffEffectCd(BuffEffectCd other)
		: this()
	{
		buffId_ = other.buffId_;
		listCdRemaining_ = other.listCdRemaining_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffEffectCd Clone()
	{
		return new BuffEffectCd(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BuffEffectCd);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BuffEffectCd other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuffId != other.BuffId)
		{
			return false;
		}
		if (!listCdRemaining_.Equals(other.listCdRemaining_))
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
		if (BuffId != 0L)
		{
			num ^= BuffId.GetHashCode();
		}
		num ^= ((object)listCdRemaining_).GetHashCode();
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
		if (BuffId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(BuffId);
		}
		listCdRemaining_.WriteTo(ref output, _repeated_listCdRemaining_codec);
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
		if (BuffId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BuffId);
		}
		num += listCdRemaining_.CalculateSize(_repeated_listCdRemaining_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BuffEffectCd other)
	{
		if (other != null)
		{
			if (other.BuffId != 0L)
			{
				BuffId = other.BuffId;
			}
			listCdRemaining_.Add((IEnumerable<int>)other.listCdRemaining_);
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
				BuffId = input.ReadInt64();
				break;
			case 16u:
			case 18u:
				listCdRemaining_.AddEntriesFrom(ref input, _repeated_listCdRemaining_codec);
				break;
			}
		}
	}
}
