using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleCardSelectResponse)]
public sealed class PhantomBattleCardSelectResponse : IMessage<PhantomBattleCardSelectResponse>, IMessage, IEquatable<PhantomBattleCardSelectResponse>, IDeepCloneable<PhantomBattleCardSelectResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorFieldNumber = 3;

	private ErrorCode error_;

	public const int PhantomBattleHandCardInfosFieldNumber = 7;

	private static readonly FieldCodec<PhantomBattleHandCardInfo> _repeated_phantomBattleHandCardInfos_codec = FieldCodec.ForMessage<PhantomBattleHandCardInfo>(58u, PhantomBattleHandCardInfo.Parser);

	private readonly RepeatedField<PhantomBattleHandCardInfo> phantomBattleHandCardInfos_ = new RepeatedField<PhantomBattleHandCardInfo>();

	public const int CurCardLibraryNumFieldNumber = 13;

	private int curCardLibraryNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Error
	{
		get
		{
			return error_;
		}
		set
		{
			error_ = value;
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

	public static PhantomBattleCardSelectResponse Create()
	{
		return new PhantomBattleCardSelectResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSelectResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSelectResponse(PhantomBattleCardSelectResponse other)
		: this()
	{
		error_ = other.error_;
		phantomBattleHandCardInfos_ = other.phantomBattleHandCardInfos_.Clone();
		curCardLibraryNum_ = other.curCardLibraryNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSelectResponse Clone()
	{
		return new PhantomBattleCardSelectResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardSelectResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardSelectResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Error != other.Error)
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
		if (Error != ErrorCode.Success)
		{
			num ^= Error.GetHashCode();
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
		if (Error != ErrorCode.Success)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)Error);
		}
		phantomBattleHandCardInfos_.WriteTo(ref output, _repeated_phantomBattleHandCardInfos_codec);
		if (CurCardLibraryNum != 0)
		{
			output.WriteRawTag((byte)104);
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
		if (Error != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Error);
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
	public void MergeFrom(PhantomBattleCardSelectResponse other)
	{
		if (other != null)
		{
			if (other.Error != ErrorCode.Success)
			{
				Error = other.Error;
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
			case 24u:
				Error = (ErrorCode)input.ReadEnum();
				break;
			case 58u:
				phantomBattleHandCardInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleHandCardInfos_codec);
				break;
			case 104u:
				CurCardLibraryNum = input.ReadInt32();
				break;
			}
		}
	}
}
