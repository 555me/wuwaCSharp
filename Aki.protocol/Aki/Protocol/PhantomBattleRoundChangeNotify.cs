using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleRoundChangeNotify)]
public sealed class PhantomBattleRoundChangeNotify : IMessage<PhantomBattleRoundChangeNotify>, IMessage, IEquatable<PhantomBattleRoundChangeNotify>, IDeepCloneable<PhantomBattleRoundChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoundNumFieldNumber = 6;

	private int roundNum_;

	public const int PhantomBattleFighterInfoFieldNumber = 15;

	private static readonly FieldCodec<PhantomBattleFighterInfo> _repeated_phantomBattleFighterInfo_codec = FieldCodec.ForMessage<PhantomBattleFighterInfo>(122u, Aki.Protocol.PhantomBattleFighterInfo.Parser);

	private readonly RepeatedField<PhantomBattleFighterInfo> phantomBattleFighterInfo_ = new RepeatedField<PhantomBattleFighterInfo>();

	public const int SealInfosFieldNumber = 8;

	private static readonly FieldCodec<AreaSealInfo> _repeated_sealInfos_codec = FieldCodec.ForMessage<AreaSealInfo>(66u, AreaSealInfo.Parser);

	private readonly RepeatedField<AreaSealInfo> sealInfos_ = new RepeatedField<AreaSealInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundNum
	{
		get
		{
			return roundNum_;
		}
		set
		{
			roundNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleFighterInfo> PhantomBattleFighterInfo => phantomBattleFighterInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AreaSealInfo> SealInfos => sealInfos_;

	public static PhantomBattleRoundChangeNotify Create()
	{
		return new PhantomBattleRoundChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleRoundChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleRoundChangeNotify(PhantomBattleRoundChangeNotify other)
		: this()
	{
		roundNum_ = other.roundNum_;
		phantomBattleFighterInfo_ = other.phantomBattleFighterInfo_.Clone();
		sealInfos_ = other.sealInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleRoundChangeNotify Clone()
	{
		return new PhantomBattleRoundChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleRoundChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleRoundChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoundNum != other.RoundNum)
		{
			return false;
		}
		if (!phantomBattleFighterInfo_.Equals(other.phantomBattleFighterInfo_))
		{
			return false;
		}
		if (!sealInfos_.Equals(other.sealInfos_))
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
		if (RoundNum != 0)
		{
			num ^= RoundNum.GetHashCode();
		}
		num ^= ((object)phantomBattleFighterInfo_).GetHashCode();
		num ^= ((object)sealInfos_).GetHashCode();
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
		if (RoundNum != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(RoundNum);
		}
		sealInfos_.WriteTo(ref output, _repeated_sealInfos_codec);
		phantomBattleFighterInfo_.WriteTo(ref output, _repeated_phantomBattleFighterInfo_codec);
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
		if (RoundNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundNum);
		}
		num += phantomBattleFighterInfo_.CalculateSize(_repeated_phantomBattleFighterInfo_codec);
		num += sealInfos_.CalculateSize(_repeated_sealInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleRoundChangeNotify other)
	{
		if (other != null)
		{
			if (other.RoundNum != 0)
			{
				RoundNum = other.RoundNum;
			}
			phantomBattleFighterInfo_.Add((IEnumerable<PhantomBattleFighterInfo>)other.phantomBattleFighterInfo_);
			sealInfos_.Add((IEnumerable<AreaSealInfo>)other.sealInfos_);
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
			case 48u:
				RoundNum = input.ReadInt32();
				break;
			case 66u:
				sealInfos_.AddEntriesFrom(ref input, _repeated_sealInfos_codec);
				break;
			case 122u:
				phantomBattleFighterInfo_.AddEntriesFrom(ref input, _repeated_phantomBattleFighterInfo_codec);
				break;
			}
		}
	}
}
