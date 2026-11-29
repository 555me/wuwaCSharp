using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleDebugFighterInfo : IMessage<PhantomBattleDebugFighterInfo>, IMessage, IEquatable<PhantomBattleDebugFighterInfo>, IDeepCloneable<PhantomBattleDebugFighterInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleDebugFighterInfo> _parser = new MessageParser<PhantomBattleDebugFighterInfo>((Func<PhantomBattleDebugFighterInfo>)(() => new PhantomBattleDebugFighterInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleCardFighterInfoCtxFieldNumber = 1;

	private PhantomBattleCardFighterInfoCtx phantomBattleCardFighterInfoCtx_;

	public const int PhantomBattleBuffInfosFieldNumber = 2;

	private static readonly FieldCodec<PhantomBattleDebugBuffInfo> _repeated_phantomBattleBuffInfos_codec = FieldCodec.ForMessage<PhantomBattleDebugBuffInfo>(18u, PhantomBattleDebugBuffInfo.Parser);

	private readonly RepeatedField<PhantomBattleDebugBuffInfo> phantomBattleBuffInfos_ = new RepeatedField<PhantomBattleDebugBuffInfo>();

	public const int FightPowerFieldNumber = 3;

	private int fightPower_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleDebugFighterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardFighterInfoCtx PhantomBattleCardFighterInfoCtx
	{
		get
		{
			return phantomBattleCardFighterInfoCtx_;
		}
		set
		{
			phantomBattleCardFighterInfoCtx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleDebugBuffInfo> PhantomBattleBuffInfos => phantomBattleBuffInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FightPower
	{
		get
		{
			return fightPower_;
		}
		set
		{
			fightPower_ = value;
		}
	}

	public static PhantomBattleDebugFighterInfo Create()
	{
		return new PhantomBattleDebugFighterInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDebugFighterInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDebugFighterInfo(PhantomBattleDebugFighterInfo other)
		: this()
	{
		phantomBattleCardFighterInfoCtx_ = ((other.phantomBattleCardFighterInfoCtx_ != null) ? other.phantomBattleCardFighterInfoCtx_.Clone() : null);
		phantomBattleBuffInfos_ = other.phantomBattleBuffInfos_.Clone();
		fightPower_ = other.fightPower_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDebugFighterInfo Clone()
	{
		return new PhantomBattleDebugFighterInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleDebugFighterInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleDebugFighterInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PhantomBattleCardFighterInfoCtx, other.PhantomBattleCardFighterInfoCtx))
		{
			return false;
		}
		if (!phantomBattleBuffInfos_.Equals(other.phantomBattleBuffInfos_))
		{
			return false;
		}
		if (FightPower != other.FightPower)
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
		if (phantomBattleCardFighterInfoCtx_ != null)
		{
			num ^= PhantomBattleCardFighterInfoCtx.GetHashCode();
		}
		num ^= ((object)phantomBattleBuffInfos_).GetHashCode();
		if (FightPower != 0)
		{
			num ^= FightPower.GetHashCode();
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
		if (phantomBattleCardFighterInfoCtx_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)PhantomBattleCardFighterInfoCtx);
		}
		phantomBattleBuffInfos_.WriteTo(ref output, _repeated_phantomBattleBuffInfos_codec);
		if (FightPower != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(FightPower);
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
		if (phantomBattleCardFighterInfoCtx_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleCardFighterInfoCtx);
		}
		num += phantomBattleBuffInfos_.CalculateSize(_repeated_phantomBattleBuffInfos_codec);
		if (FightPower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FightPower);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleDebugFighterInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.phantomBattleCardFighterInfoCtx_ != null)
		{
			if (phantomBattleCardFighterInfoCtx_ == null)
			{
				PhantomBattleCardFighterInfoCtx = new PhantomBattleCardFighterInfoCtx();
			}
			PhantomBattleCardFighterInfoCtx.MergeFrom(other.PhantomBattleCardFighterInfoCtx);
		}
		phantomBattleBuffInfos_.Add((IEnumerable<PhantomBattleDebugBuffInfo>)other.phantomBattleBuffInfos_);
		if (other.FightPower != 0)
		{
			FightPower = other.FightPower;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				if (phantomBattleCardFighterInfoCtx_ == null)
				{
					PhantomBattleCardFighterInfoCtx = new PhantomBattleCardFighterInfoCtx();
				}
				input.ReadMessage((IMessage)(object)PhantomBattleCardFighterInfoCtx);
				break;
			case 18u:
				phantomBattleBuffInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleBuffInfos_codec);
				break;
			case 24u:
				FightPower = input.ReadInt32();
				break;
			}
		}
	}
}
