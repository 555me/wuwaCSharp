using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleCopyCardEffectCtx : IMessage<PhantomBattleCopyCardEffectCtx>, IMessage, IEquatable<PhantomBattleCopyCardEffectCtx>, IDeepCloneable<PhantomBattleCopyCardEffectCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleFighterInfoFieldNumber = 1;

	private static readonly FieldCodec<PhantomBattleFighterInfo> _repeated_phantomBattleFighterInfo_codec = FieldCodec.ForMessage<PhantomBattleFighterInfo>(10u, Aki.Protocol.PhantomBattleFighterInfo.Parser);

	private readonly RepeatedField<PhantomBattleFighterInfo> phantomBattleFighterInfo_ = new RepeatedField<PhantomBattleFighterInfo>();

	public const int CampFieldNumber = 2;

	private PhantomBattleEffectCardCamp camp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleFighterInfo> PhantomBattleFighterInfo => phantomBattleFighterInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleEffectCardCamp Camp
	{
		get
		{
			return camp_;
		}
		set
		{
			camp_ = value;
		}
	}

	public static PhantomBattleCopyCardEffectCtx Create()
	{
		return new PhantomBattleCopyCardEffectCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCopyCardEffectCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCopyCardEffectCtx(PhantomBattleCopyCardEffectCtx other)
		: this()
	{
		phantomBattleFighterInfo_ = other.phantomBattleFighterInfo_.Clone();
		camp_ = other.camp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCopyCardEffectCtx Clone()
	{
		return new PhantomBattleCopyCardEffectCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCopyCardEffectCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCopyCardEffectCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantomBattleFighterInfo_.Equals(other.phantomBattleFighterInfo_))
		{
			return false;
		}
		if (Camp != other.Camp)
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
		num ^= ((object)phantomBattleFighterInfo_).GetHashCode();
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			num ^= Camp.GetHashCode();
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
		phantomBattleFighterInfo_.WriteTo(ref output, _repeated_phantomBattleFighterInfo_codec);
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Camp);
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
		num += phantomBattleFighterInfo_.CalculateSize(_repeated_phantomBattleFighterInfo_codec);
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Camp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCopyCardEffectCtx other)
	{
		if (other != null)
		{
			phantomBattleFighterInfo_.Add((IEnumerable<PhantomBattleFighterInfo>)other.phantomBattleFighterInfo_);
			if (other.Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
			{
				Camp = other.Camp;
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
				phantomBattleFighterInfo_.AddEntriesFrom(ref input, _repeated_phantomBattleFighterInfo_codec);
				break;
			case 16u:
				Camp = (PhantomBattleEffectCardCamp)input.ReadEnum();
				break;
			}
		}
	}
}
