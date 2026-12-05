using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleHandCardInfoUpdateNotify)]
public sealed class PhantomBattleHandCardInfoUpdateNotify : IMessage<PhantomBattleHandCardInfoUpdateNotify>, IMessage, IEquatable<PhantomBattleHandCardInfoUpdateNotify>, IDeepCloneable<PhantomBattleHandCardInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleHandCardInfoFieldNumber = 3;

	private static readonly FieldCodec<PhantomBattleHandCardInfo> _repeated_phantomBattleHandCardInfo_codec = FieldCodec.ForMessage<PhantomBattleHandCardInfo>(26u, Aki.Protocol.PhantomBattleHandCardInfo.Parser);

	private readonly RepeatedField<PhantomBattleHandCardInfo> phantomBattleHandCardInfo_ = new RepeatedField<PhantomBattleHandCardInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleHandCardInfo> PhantomBattleHandCardInfo => phantomBattleHandCardInfo_;

	public static PhantomBattleHandCardInfoUpdateNotify Create()
	{
		return new PhantomBattleHandCardInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleHandCardInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleHandCardInfoUpdateNotify(PhantomBattleHandCardInfoUpdateNotify other)
		: this()
	{
		phantomBattleHandCardInfo_ = other.phantomBattleHandCardInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleHandCardInfoUpdateNotify Clone()
	{
		return new PhantomBattleHandCardInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleHandCardInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleHandCardInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantomBattleHandCardInfo_.Equals(other.phantomBattleHandCardInfo_))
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
		num ^= ((object)phantomBattleHandCardInfo_).GetHashCode();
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
		phantomBattleHandCardInfo_.WriteTo(ref output, _repeated_phantomBattleHandCardInfo_codec);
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
		num += phantomBattleHandCardInfo_.CalculateSize(_repeated_phantomBattleHandCardInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleHandCardInfoUpdateNotify other)
	{
		if (other != null)
		{
			phantomBattleHandCardInfo_.Add((IEnumerable<PhantomBattleHandCardInfo>)other.phantomBattleHandCardInfo_);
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
			if (num != 26)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				phantomBattleHandCardInfo_.AddEntriesFrom(ref input, _repeated_phantomBattleHandCardInfo_codec);
			}
		}
	}
}
