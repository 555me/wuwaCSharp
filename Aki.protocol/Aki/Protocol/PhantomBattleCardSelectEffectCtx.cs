using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleCardSelectEffectCtx : IMessage<PhantomBattleCardSelectEffectCtx>, IMessage, IEquatable<PhantomBattleCardSelectEffectCtx>, IDeepCloneable<PhantomBattleCardSelectEffectCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleHandCardInfosFieldNumber = 1;

	private static readonly FieldCodec<PhantomBattleHandCardInfo> _repeated_phantomBattleHandCardInfos_codec = FieldCodec.ForMessage<PhantomBattleHandCardInfo>(10u, PhantomBattleHandCardInfo.Parser);

	private readonly RepeatedField<PhantomBattleHandCardInfo> phantomBattleHandCardInfos_ = new RepeatedField<PhantomBattleHandCardInfo>();

	public const int SelectCountFieldNumber = 2;

	private int selectCount_;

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
	public int SelectCount
	{
		get
		{
			return selectCount_;
		}
		set
		{
			selectCount_ = value;
		}
	}

	public static PhantomBattleCardSelectEffectCtx Create()
	{
		return new PhantomBattleCardSelectEffectCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSelectEffectCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSelectEffectCtx(PhantomBattleCardSelectEffectCtx other)
		: this()
	{
		phantomBattleHandCardInfos_ = other.phantomBattleHandCardInfos_.Clone();
		selectCount_ = other.selectCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSelectEffectCtx Clone()
	{
		return new PhantomBattleCardSelectEffectCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardSelectEffectCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardSelectEffectCtx other)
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
		if (SelectCount != other.SelectCount)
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
		if (SelectCount != 0)
		{
			num ^= SelectCount.GetHashCode();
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
		if (SelectCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SelectCount);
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
		if (SelectCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCardSelectEffectCtx other)
	{
		if (other != null)
		{
			phantomBattleHandCardInfos_.Add((IEnumerable<PhantomBattleHandCardInfo>)other.phantomBattleHandCardInfos_);
			if (other.SelectCount != 0)
			{
				SelectCount = other.SelectCount;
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
				SelectCount = input.ReadInt32();
				break;
			}
		}
	}
}
