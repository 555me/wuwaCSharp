using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleDealEffectCtx : IMessage<PhantomBattleDealEffectCtx>, IMessage, IEquatable<PhantomBattleDealEffectCtx>, IDeepCloneable<PhantomBattleDealEffectCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleHandCardInfosFieldNumber = 1;

	private static readonly FieldCodec<PhantomBattleHandCardInfo> _repeated_phantomBattleHandCardInfos_codec = FieldCodec.ForMessage<PhantomBattleHandCardInfo>(10u, PhantomBattleHandCardInfo.Parser);

	private readonly RepeatedField<PhantomBattleHandCardInfo> phantomBattleHandCardInfos_ = new RepeatedField<PhantomBattleHandCardInfo>();

	public const int CardLibraryNumFieldNumber = 2;

	private int cardLibraryNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleHandCardInfo> PhantomBattleHandCardInfos => phantomBattleHandCardInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardLibraryNum
	{
		get
		{
			return cardLibraryNum_;
		}
		set
		{
			cardLibraryNum_ = value;
		}
	}

	public static PhantomBattleDealEffectCtx Create()
	{
		return new PhantomBattleDealEffectCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDealEffectCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDealEffectCtx(PhantomBattleDealEffectCtx other)
		: this()
	{
		phantomBattleHandCardInfos_ = other.phantomBattleHandCardInfos_.Clone();
		cardLibraryNum_ = other.cardLibraryNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDealEffectCtx Clone()
	{
		return new PhantomBattleDealEffectCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleDealEffectCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleDealEffectCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantomBattleHandCardInfos_.Equals(other.phantomBattleHandCardInfos_))
		{
			return false;
		}
		if (CardLibraryNum != other.CardLibraryNum)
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
		num ^= ((object)phantomBattleHandCardInfos_).GetHashCode();
		if (CardLibraryNum != 0)
		{
			num ^= CardLibraryNum.GetHashCode();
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
		phantomBattleHandCardInfos_.WriteTo(ref output, _repeated_phantomBattleHandCardInfos_codec);
		if (CardLibraryNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CardLibraryNum);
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
		num += phantomBattleHandCardInfos_.CalculateSize(_repeated_phantomBattleHandCardInfos_codec);
		if (CardLibraryNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardLibraryNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleDealEffectCtx other)
	{
		if (other != null)
		{
			phantomBattleHandCardInfos_.Add((IEnumerable<PhantomBattleHandCardInfo>)other.phantomBattleHandCardInfos_);
			if (other.CardLibraryNum != 0)
			{
				CardLibraryNum = other.CardLibraryNum;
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
			case 10u:
				phantomBattleHandCardInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleHandCardInfos_codec);
				break;
			case 16u:
				CardLibraryNum = input.ReadInt32();
				break;
			}
		}
	}
}
