using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcPhantomBattleDealEffectCtx : IMessage<NpcPhantomBattleDealEffectCtx>, IMessage, IEquatable<NpcPhantomBattleDealEffectCtx>, IDeepCloneable<NpcPhantomBattleDealEffectCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurHandNumFieldNumber = 1;

	private int curHandNum_;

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
	public int CurHandNum
	{
		get
		{
			return curHandNum_;
		}
		set
		{
			curHandNum_ = value;
		}
	}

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

	public static NpcPhantomBattleDealEffectCtx Create()
	{
		return new NpcPhantomBattleDealEffectCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleDealEffectCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleDealEffectCtx(NpcPhantomBattleDealEffectCtx other)
		: this()
	{
		curHandNum_ = other.curHandNum_;
		cardLibraryNum_ = other.cardLibraryNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleDealEffectCtx Clone()
	{
		return new NpcPhantomBattleDealEffectCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcPhantomBattleDealEffectCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcPhantomBattleDealEffectCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurHandNum != other.CurHandNum)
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
		if (CurHandNum != 0)
		{
			num ^= CurHandNum.GetHashCode();
		}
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
		if (CurHandNum != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CurHandNum);
		}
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
		if (CurHandNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurHandNum);
		}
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
	public void MergeFrom(NpcPhantomBattleDealEffectCtx other)
	{
		if (other != null)
		{
			if (other.CurHandNum != 0)
			{
				CurHandNum = other.CurHandNum;
			}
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
			case 8u:
				CurHandNum = input.ReadInt32();
				break;
			case 16u:
				CardLibraryNum = input.ReadInt32();
				break;
			}
		}
	}
}
