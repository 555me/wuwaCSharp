using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcPhantomBattleCardAttrInfo : IMessage<NpcPhantomBattleCardAttrInfo>, IMessage, IEquatable<NpcPhantomBattleCardAttrInfo>, IDeepCloneable<NpcPhantomBattleCardAttrInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CardFighterUIdFieldNumber = 1;

	private int cardFighterUId_;

	public const int BattleStatusFieldNumber = 2;

	private static readonly Codec<int, int> _map_battleStatus_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<int, int> battleStatus_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardFighterUId
	{
		get
		{
			return cardFighterUId_;
		}
		set
		{
			cardFighterUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> BattleStatus => battleStatus_;

	public static NpcPhantomBattleCardAttrInfo Create()
	{
		return new NpcPhantomBattleCardAttrInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardAttrInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardAttrInfo(NpcPhantomBattleCardAttrInfo other)
		: this()
	{
		cardFighterUId_ = other.cardFighterUId_;
		battleStatus_ = other.battleStatus_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardAttrInfo Clone()
	{
		return new NpcPhantomBattleCardAttrInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcPhantomBattleCardAttrInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcPhantomBattleCardAttrInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CardFighterUId != other.CardFighterUId)
		{
			return false;
		}
		if (!BattleStatus.Equals(other.BattleStatus))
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
		if (CardFighterUId != 0)
		{
			num ^= CardFighterUId.GetHashCode();
		}
		num ^= ((object)BattleStatus).GetHashCode();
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
		if (CardFighterUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CardFighterUId);
		}
		battleStatus_.WriteTo(ref output, _map_battleStatus_codec);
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
		if (CardFighterUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardFighterUId);
		}
		num += battleStatus_.CalculateSize(_map_battleStatus_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NpcPhantomBattleCardAttrInfo other)
	{
		if (other != null)
		{
			if (other.CardFighterUId != 0)
			{
				CardFighterUId = other.CardFighterUId;
			}
			battleStatus_.MergeFrom((IDictionary<int, int>)other.battleStatus_);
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
				CardFighterUId = input.ReadInt32();
				break;
			case 18u:
				battleStatus_.AddEntriesFrom(ref input, _map_battleStatus_codec);
				break;
			}
		}
	}
}
