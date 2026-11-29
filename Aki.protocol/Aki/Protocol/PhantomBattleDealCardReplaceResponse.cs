using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleDealCardReplaceResponse)]
public sealed class PhantomBattleDealCardReplaceResponse : IMessage<PhantomBattleDealCardReplaceResponse>, IMessage, IEquatable<PhantomBattleDealCardReplaceResponse>, IDeepCloneable<PhantomBattleDealCardReplaceResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 4;

	private ErrorCode errorCode_;

	public const int PhantomBattleHandCardInfosFieldNumber = 15;

	private static readonly FieldCodec<PhantomBattleHandCardInfo> _repeated_phantomBattleHandCardInfos_codec = FieldCodec.ForMessage<PhantomBattleHandCardInfo>(122u, PhantomBattleHandCardInfo.Parser);

	private readonly RepeatedField<PhantomBattleHandCardInfo> phantomBattleHandCardInfos_ = new RepeatedField<PhantomBattleHandCardInfo>();

	public const int CurCardLibraryNumFieldNumber = 11;

	private int curCardLibraryNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleHandCardInfo> PhantomBattleHandCardInfos => phantomBattleHandCardInfos_;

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

	public static PhantomBattleDealCardReplaceResponse Create()
	{
		return new PhantomBattleDealCardReplaceResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDealCardReplaceResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDealCardReplaceResponse(PhantomBattleDealCardReplaceResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		phantomBattleHandCardInfos_ = other.phantomBattleHandCardInfos_.Clone();
		curCardLibraryNum_ = other.curCardLibraryNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDealCardReplaceResponse Clone()
	{
		return new PhantomBattleDealCardReplaceResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleDealCardReplaceResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleDealCardReplaceResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!phantomBattleHandCardInfos_.Equals(other.phantomBattleHandCardInfos_))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= ((object)phantomBattleHandCardInfos_).GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ErrorCode);
		}
		if (CurCardLibraryNum != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(CurCardLibraryNum);
		}
		phantomBattleHandCardInfos_.WriteTo(ref output, _repeated_phantomBattleHandCardInfos_codec);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		num += phantomBattleHandCardInfos_.CalculateSize(_repeated_phantomBattleHandCardInfos_codec);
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
	public void MergeFrom(PhantomBattleDealCardReplaceResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			phantomBattleHandCardInfos_.Add((IEnumerable<PhantomBattleHandCardInfo>)other.phantomBattleHandCardInfos_);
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
			case 32u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 88u:
				CurCardLibraryNum = input.ReadInt32();
				break;
			case 122u:
				phantomBattleHandCardInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleHandCardInfos_codec);
				break;
			}
		}
	}
}
