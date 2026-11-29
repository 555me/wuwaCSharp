using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FightBuffComponentPb : IMessage<FightBuffComponentPb>, IMessage, IEquatable<FightBuffComponentPb>, IDeepCloneable<FightBuffComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FightBuffInfosFieldNumber = 1;

	private static readonly FieldCodec<FightBuffInformation> _repeated_fightBuffInfos_codec = FieldCodec.ForMessage<FightBuffInformation>(10u, FightBuffInformation.Parser);

	private readonly RepeatedField<FightBuffInformation> fightBuffInfos_ = new RepeatedField<FightBuffInformation>();

	public const int ListBuffEffectCdFieldNumber = 2;

	private static readonly FieldCodec<BuffEffectCd> _repeated_listBuffEffectCd_codec = FieldCodec.ForMessage<BuffEffectCd>(18u, BuffEffectCd.Parser);

	private readonly RepeatedField<BuffEffectCd> listBuffEffectCd_ = new RepeatedField<BuffEffectCd>();

	public const int NeedClientApplyBuffIdsFieldNumber = 3;

	private static readonly FieldCodec<long> _repeated_needClientApplyBuffIds_codec = FieldCodec.ForInt64(26u);

	private readonly RepeatedField<long> needClientApplyBuffIds_ = new RepeatedField<long>();

	public const int NeedClientApplyBuffIdsMessageIdFieldNumber = 4;

	private long needClientApplyBuffIdsMessageId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FightBuffInformation> FightBuffInfos => fightBuffInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BuffEffectCd> ListBuffEffectCd => listBuffEffectCd_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> NeedClientApplyBuffIds => needClientApplyBuffIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NeedClientApplyBuffIdsMessageId
	{
		get
		{
			return needClientApplyBuffIdsMessageId_;
		}
		set
		{
			needClientApplyBuffIdsMessageId_ = value;
		}
	}

	public static FightBuffComponentPb Create()
	{
		return new FightBuffComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightBuffComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightBuffComponentPb(FightBuffComponentPb other)
		: this()
	{
		fightBuffInfos_ = other.fightBuffInfos_.Clone();
		listBuffEffectCd_ = other.listBuffEffectCd_.Clone();
		needClientApplyBuffIds_ = other.needClientApplyBuffIds_.Clone();
		needClientApplyBuffIdsMessageId_ = other.needClientApplyBuffIdsMessageId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightBuffComponentPb Clone()
	{
		return new FightBuffComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FightBuffComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FightBuffComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!fightBuffInfos_.Equals(other.fightBuffInfos_))
		{
			return false;
		}
		if (!listBuffEffectCd_.Equals(other.listBuffEffectCd_))
		{
			return false;
		}
		if (!needClientApplyBuffIds_.Equals(other.needClientApplyBuffIds_))
		{
			return false;
		}
		if (NeedClientApplyBuffIdsMessageId != other.NeedClientApplyBuffIdsMessageId)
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
		num ^= ((object)fightBuffInfos_).GetHashCode();
		num ^= ((object)listBuffEffectCd_).GetHashCode();
		num ^= ((object)needClientApplyBuffIds_).GetHashCode();
		if (NeedClientApplyBuffIdsMessageId != 0L)
		{
			num ^= NeedClientApplyBuffIdsMessageId.GetHashCode();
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
		fightBuffInfos_.WriteTo(ref output, _repeated_fightBuffInfos_codec);
		listBuffEffectCd_.WriteTo(ref output, _repeated_listBuffEffectCd_codec);
		needClientApplyBuffIds_.WriteTo(ref output, _repeated_needClientApplyBuffIds_codec);
		if (NeedClientApplyBuffIdsMessageId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(NeedClientApplyBuffIdsMessageId);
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
		num += fightBuffInfos_.CalculateSize(_repeated_fightBuffInfos_codec);
		num += listBuffEffectCd_.CalculateSize(_repeated_listBuffEffectCd_codec);
		num += needClientApplyBuffIds_.CalculateSize(_repeated_needClientApplyBuffIds_codec);
		if (NeedClientApplyBuffIdsMessageId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NeedClientApplyBuffIdsMessageId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FightBuffComponentPb other)
	{
		if (other != null)
		{
			fightBuffInfos_.Add((IEnumerable<FightBuffInformation>)other.fightBuffInfos_);
			listBuffEffectCd_.Add((IEnumerable<BuffEffectCd>)other.listBuffEffectCd_);
			needClientApplyBuffIds_.Add((IEnumerable<long>)other.needClientApplyBuffIds_);
			if (other.NeedClientApplyBuffIdsMessageId != 0L)
			{
				NeedClientApplyBuffIdsMessageId = other.NeedClientApplyBuffIdsMessageId;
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
				fightBuffInfos_.AddEntriesFrom(ref input, _repeated_fightBuffInfos_codec);
				break;
			case 18u:
				listBuffEffectCd_.AddEntriesFrom(ref input, _repeated_listBuffEffectCd_codec);
				break;
			case 24u:
			case 26u:
				needClientApplyBuffIds_.AddEntriesFrom(ref input, _repeated_needClientApplyBuffIds_codec);
				break;
			case 32u:
				NeedClientApplyBuffIdsMessageId = input.ReadInt64();
				break;
			}
		}
	}
}
