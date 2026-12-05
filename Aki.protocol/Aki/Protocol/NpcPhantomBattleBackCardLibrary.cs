using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcPhantomBattleBackCardLibrary : IMessage<NpcPhantomBattleBackCardLibrary>, IMessage, IEquatable<NpcPhantomBattleBackCardLibrary>, IDeepCloneable<NpcPhantomBattleBackCardLibrary>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HandCardNumFieldNumber = 1;

	private int handCardNum_;

	public const int HandCardIndexFieldNumber = 2;

	private int handCardIndex_;

	public const int CurCardLibraryNumFieldNumber = 3;

	private int curCardLibraryNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HandCardNum
	{
		get
		{
			return handCardNum_;
		}
		set
		{
			handCardNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HandCardIndex
	{
		get
		{
			return handCardIndex_;
		}
		set
		{
			handCardIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurCardLibraryNum
	{
		get
		{
			return curCardLibraryNum_;
		}
		set
		{
			curCardLibraryNum_ = value;
		}
	}

	public static NpcPhantomBattleBackCardLibrary Create()
	{
		return new NpcPhantomBattleBackCardLibrary();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleBackCardLibrary()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleBackCardLibrary(NpcPhantomBattleBackCardLibrary other)
		: this()
	{
		handCardNum_ = other.handCardNum_;
		handCardIndex_ = other.handCardIndex_;
		curCardLibraryNum_ = other.curCardLibraryNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleBackCardLibrary Clone()
	{
		return new NpcPhantomBattleBackCardLibrary(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcPhantomBattleBackCardLibrary);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcPhantomBattleBackCardLibrary other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HandCardNum != other.HandCardNum)
		{
			return false;
		}
		if (HandCardIndex != other.HandCardIndex)
		{
			return false;
		}
		if (CurCardLibraryNum != other.CurCardLibraryNum)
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
		if (HandCardNum != 0)
		{
			num ^= HandCardNum.GetHashCode();
		}
		if (HandCardIndex != 0)
		{
			num ^= HandCardIndex.GetHashCode();
		}
		if (CurCardLibraryNum != 0)
		{
			num ^= CurCardLibraryNum.GetHashCode();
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
		if (HandCardNum != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(HandCardNum);
		}
		if (HandCardIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(HandCardIndex);
		}
		if (CurCardLibraryNum != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CurCardLibraryNum);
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
		if (HandCardNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandCardNum);
		}
		if (HandCardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandCardIndex);
		}
		if (CurCardLibraryNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurCardLibraryNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NpcPhantomBattleBackCardLibrary other)
	{
		if (other != null)
		{
			if (other.HandCardNum != 0)
			{
				HandCardNum = other.HandCardNum;
			}
			if (other.HandCardIndex != 0)
			{
				HandCardIndex = other.HandCardIndex;
			}
			if (other.CurCardLibraryNum != 0)
			{
				CurCardLibraryNum = other.CurCardLibraryNum;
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
				HandCardNum = input.ReadInt32();
				break;
			case 16u:
				HandCardIndex = input.ReadInt32();
				break;
			case 24u:
				CurCardLibraryNum = input.ReadInt32();
				break;
			}
		}
	}
}
