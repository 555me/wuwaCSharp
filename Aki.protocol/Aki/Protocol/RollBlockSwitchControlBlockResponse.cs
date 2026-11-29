using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RollBlockSwitchControlBlockResponse)]
public sealed class RollBlockSwitchControlBlockResponse : IMessage<RollBlockSwitchControlBlockResponse>, IMessage, IEquatable<RollBlockSwitchControlBlockResponse>, IDeepCloneable<RollBlockSwitchControlBlockResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 11;

	private ErrorCode code_;

	public const int PreMainControlBlockEntityIdFieldNumber = 7;

	private long preMainControlBlockEntityId_;

	public const int CurMainControlBlockEntityIdFieldNumber = 3;

	private long curMainControlBlockEntityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PreMainControlBlockEntityId
	{
		get
		{
			return preMainControlBlockEntityId_;
		}
		set
		{
			preMainControlBlockEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CurMainControlBlockEntityId
	{
		get
		{
			return curMainControlBlockEntityId_;
		}
		set
		{
			curMainControlBlockEntityId_ = value;
		}
	}

	public static RollBlockSwitchControlBlockResponse Create()
	{
		return new RollBlockSwitchControlBlockResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockSwitchControlBlockResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockSwitchControlBlockResponse(RollBlockSwitchControlBlockResponse other)
		: this()
	{
		code_ = other.code_;
		preMainControlBlockEntityId_ = other.preMainControlBlockEntityId_;
		curMainControlBlockEntityId_ = other.curMainControlBlockEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockSwitchControlBlockResponse Clone()
	{
		return new RollBlockSwitchControlBlockResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RollBlockSwitchControlBlockResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RollBlockSwitchControlBlockResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (PreMainControlBlockEntityId != other.PreMainControlBlockEntityId)
		{
			return false;
		}
		if (CurMainControlBlockEntityId != other.CurMainControlBlockEntityId)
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		if (PreMainControlBlockEntityId != 0L)
		{
			num ^= PreMainControlBlockEntityId.GetHashCode();
		}
		if (CurMainControlBlockEntityId != 0L)
		{
			num ^= CurMainControlBlockEntityId.GetHashCode();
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
		if (CurMainControlBlockEntityId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(CurMainControlBlockEntityId);
		}
		if (PreMainControlBlockEntityId != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(PreMainControlBlockEntityId);
		}
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)Code);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (PreMainControlBlockEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PreMainControlBlockEntityId);
		}
		if (CurMainControlBlockEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurMainControlBlockEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RollBlockSwitchControlBlockResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.PreMainControlBlockEntityId != 0L)
			{
				PreMainControlBlockEntityId = other.PreMainControlBlockEntityId;
			}
			if (other.CurMainControlBlockEntityId != 0L)
			{
				CurMainControlBlockEntityId = other.CurMainControlBlockEntityId;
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
				CurMainControlBlockEntityId = input.ReadInt64();
				break;
			case 56u:
				PreMainControlBlockEntityId = input.ReadInt64();
				break;
			case 88u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
