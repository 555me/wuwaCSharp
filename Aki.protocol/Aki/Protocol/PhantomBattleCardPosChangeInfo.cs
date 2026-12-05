using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleCardPosChangeInfo : IMessage<PhantomBattleCardPosChangeInfo>, IMessage, IEquatable<PhantomBattleCardPosChangeInfo>, IDeepCloneable<PhantomBattleCardPosChangeInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleCardPosChangeInfo> _parser = new MessageParser<PhantomBattleCardPosChangeInfo>((Func<PhantomBattleCardPosChangeInfo>)(() => new PhantomBattleCardPosChangeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int FighterUidFieldNumber = 1;

	private int fighterUid_;

	public const int AfterPosFieldNumber = 3;

	private int afterPos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleCardPosChangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FighterUid
	{
		get
		{
			return fighterUid_;
		}
		set
		{
			fighterUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AfterPos
	{
		get
		{
			return afterPos_;
		}
		set
		{
			afterPos_ = value;
		}
	}

	public static PhantomBattleCardPosChangeInfo Create()
	{
		return new PhantomBattleCardPosChangeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardPosChangeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardPosChangeInfo(PhantomBattleCardPosChangeInfo other)
		: this()
	{
		fighterUid_ = other.fighterUid_;
		afterPos_ = other.afterPos_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardPosChangeInfo Clone()
	{
		return new PhantomBattleCardPosChangeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardPosChangeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardPosChangeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FighterUid != other.FighterUid)
		{
			return false;
		}
		if (AfterPos != other.AfterPos)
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
		if (FighterUid != 0)
		{
			num ^= FighterUid.GetHashCode();
		}
		if (AfterPos != 0)
		{
			num ^= AfterPos.GetHashCode();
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
		if (FighterUid != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FighterUid);
		}
		if (AfterPos != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(AfterPos);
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
		if (FighterUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FighterUid);
		}
		if (AfterPos != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AfterPos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCardPosChangeInfo other)
	{
		if (other != null)
		{
			if (other.FighterUid != 0)
			{
				FighterUid = other.FighterUid;
			}
			if (other.AfterPos != 0)
			{
				AfterPos = other.AfterPos;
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
				FighterUid = input.ReadInt32();
				break;
			case 24u:
				AfterPos = input.ReadInt32();
				break;
			}
		}
	}
}
