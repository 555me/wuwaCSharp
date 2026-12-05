using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleHandCardInfo : IMessage<PhantomBattleHandCardInfo>, IMessage, IEquatable<PhantomBattleHandCardInfo>, IDeepCloneable<PhantomBattleHandCardInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleHandCardInfo> _parser = new MessageParser<PhantomBattleHandCardInfo>((Func<PhantomBattleHandCardInfo>)(() => new PhantomBattleHandCardInfo()));

	private UnknownFieldSet _unknownFields;

	public const int CardUidFieldNumber = 1;

	private int cardUid_;

	public const int CardConfIdFieldNumber = 2;

	private int cardConfId_;

	public const int CanUseFieldNumber = 3;

	private bool canUse_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleHandCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardUid
	{
		get
		{
			return cardUid_;
		}
		set
		{
			cardUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardConfId
	{
		get
		{
			return cardConfId_;
		}
		set
		{
			cardConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanUse
	{
		get
		{
			return canUse_;
		}
		set
		{
			canUse_ = value;
		}
	}

	public static PhantomBattleHandCardInfo Create()
	{
		return new PhantomBattleHandCardInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleHandCardInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleHandCardInfo(PhantomBattleHandCardInfo other)
		: this()
	{
		cardUid_ = other.cardUid_;
		cardConfId_ = other.cardConfId_;
		canUse_ = other.canUse_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleHandCardInfo Clone()
	{
		return new PhantomBattleHandCardInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleHandCardInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleHandCardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CardUid != other.CardUid)
		{
			return false;
		}
		if (CardConfId != other.CardConfId)
		{
			return false;
		}
		if (CanUse != other.CanUse)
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
		if (CardUid != 0)
		{
			num ^= CardUid.GetHashCode();
		}
		if (CardConfId != 0)
		{
			num ^= CardConfId.GetHashCode();
		}
		if (CanUse)
		{
			num ^= CanUse.GetHashCode();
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
		if (CardUid != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CardUid);
		}
		if (CardConfId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CardConfId);
		}
		if (CanUse)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(CanUse);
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
		if (CardUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardUid);
		}
		if (CardConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardConfId);
		}
		if (CanUse)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleHandCardInfo other)
	{
		if (other != null)
		{
			if (other.CardUid != 0)
			{
				CardUid = other.CardUid;
			}
			if (other.CardConfId != 0)
			{
				CardConfId = other.CardConfId;
			}
			if (other.CanUse)
			{
				CanUse = other.CanUse;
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
			case 8u:
				CardUid = input.ReadInt32();
				break;
			case 16u:
				CardConfId = input.ReadInt32();
				break;
			case 24u:
				CanUse = input.ReadBool();
				break;
			}
		}
	}
}
