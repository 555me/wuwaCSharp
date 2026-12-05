using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleCardGroupDeleteResponse)]
public sealed class PhantomBattleCardGroupDeleteResponse : IMessage<PhantomBattleCardGroupDeleteResponse>, IMessage, IEquatable<PhantomBattleCardGroupDeleteResponse>, IDeepCloneable<PhantomBattleCardGroupDeleteResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 3;

	private ErrorCode errorCode_;

	public const int PhantomBattleCardGroupInfoFieldNumber = 13;

	private static readonly FieldCodec<PhantomBattleCardGroupInfo> _repeated_phantomBattleCardGroupInfo_codec = FieldCodec.ForMessage<PhantomBattleCardGroupInfo>(106u, Aki.Protocol.PhantomBattleCardGroupInfo.Parser);

	private readonly RepeatedField<PhantomBattleCardGroupInfo> phantomBattleCardGroupInfo_ = new RepeatedField<PhantomBattleCardGroupInfo>();

	public const int LastUseCardGroupIndexFieldNumber = 9;

	private int lastUseCardGroupIndex_;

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
	public RepeatedField<PhantomBattleCardGroupInfo> PhantomBattleCardGroupInfo => phantomBattleCardGroupInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastUseCardGroupIndex
	{
		get
		{
			return lastUseCardGroupIndex_;
		}
		set
		{
			lastUseCardGroupIndex_ = value;
		}
	}

	public static PhantomBattleCardGroupDeleteResponse Create()
	{
		return new PhantomBattleCardGroupDeleteResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardGroupDeleteResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardGroupDeleteResponse(PhantomBattleCardGroupDeleteResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		phantomBattleCardGroupInfo_ = other.phantomBattleCardGroupInfo_.Clone();
		lastUseCardGroupIndex_ = other.lastUseCardGroupIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardGroupDeleteResponse Clone()
	{
		return new PhantomBattleCardGroupDeleteResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardGroupDeleteResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardGroupDeleteResponse other)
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
		if (!phantomBattleCardGroupInfo_.Equals(other.phantomBattleCardGroupInfo_))
		{
			return false;
		}
		if (LastUseCardGroupIndex != other.LastUseCardGroupIndex)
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
		num ^= ((object)phantomBattleCardGroupInfo_).GetHashCode();
		if (LastUseCardGroupIndex != 0)
		{
			num ^= LastUseCardGroupIndex.GetHashCode();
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
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ErrorCode);
		}
		if (LastUseCardGroupIndex != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(LastUseCardGroupIndex);
		}
		phantomBattleCardGroupInfo_.WriteTo(ref output, _repeated_phantomBattleCardGroupInfo_codec);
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
		num += phantomBattleCardGroupInfo_.CalculateSize(_repeated_phantomBattleCardGroupInfo_codec);
		if (LastUseCardGroupIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastUseCardGroupIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCardGroupDeleteResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			phantomBattleCardGroupInfo_.Add((IEnumerable<PhantomBattleCardGroupInfo>)other.phantomBattleCardGroupInfo_);
			if (other.LastUseCardGroupIndex != 0)
			{
				LastUseCardGroupIndex = other.LastUseCardGroupIndex;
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
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 72u:
				LastUseCardGroupIndex = input.ReadInt32();
				break;
			case 106u:
				phantomBattleCardGroupInfo_.AddEntriesFrom(ref input, _repeated_phantomBattleCardGroupInfo_codec);
				break;
			}
		}
	}
}
