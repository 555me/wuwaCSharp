using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KcpConvResponse)]
public sealed class KcpConvResponse : IMessage<KcpConvResponse>, IMessage, IEquatable<KcpConvResponse>, IDeepCloneable<KcpConvResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 1;

	private ErrorCode code_;

	public const int ConvFieldNumber = 2;

	private uint conv_;

	public const int CrcCheckFieldNumber = 3;

	private int crcCheck_;

	public const int KcpMtuFieldNumber = 4;

	private int kcpMtu_;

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
	public uint Conv
	{
		get
		{
			return conv_;
		}
		set
		{
			conv_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CrcCheck
	{
		get
		{
			return crcCheck_;
		}
		set
		{
			crcCheck_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KcpMtu
	{
		get
		{
			return kcpMtu_;
		}
		set
		{
			kcpMtu_ = value;
		}
	}

	public static KcpConvResponse Create()
	{
		return new KcpConvResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KcpConvResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KcpConvResponse(KcpConvResponse other)
		: this()
	{
		code_ = other.code_;
		conv_ = other.conv_;
		crcCheck_ = other.crcCheck_;
		kcpMtu_ = other.kcpMtu_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KcpConvResponse Clone()
	{
		return new KcpConvResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KcpConvResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KcpConvResponse other)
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
		if (Conv != other.Conv)
		{
			return false;
		}
		if (CrcCheck != other.CrcCheck)
		{
			return false;
		}
		if (KcpMtu != other.KcpMtu)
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
		if (Conv != 0)
		{
			num ^= Conv.GetHashCode();
		}
		if (CrcCheck != 0)
		{
			num ^= CrcCheck.GetHashCode();
		}
		if (KcpMtu != 0)
		{
			num ^= KcpMtu.GetHashCode();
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
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Code);
		}
		if (Conv != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteUInt32(Conv);
		}
		if (CrcCheck != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CrcCheck);
		}
		if (KcpMtu != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(KcpMtu);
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
		if (Conv != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Conv);
		}
		if (CrcCheck != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CrcCheck);
		}
		if (KcpMtu != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KcpMtu);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KcpConvResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.Conv != 0)
			{
				Conv = other.Conv;
			}
			if (other.CrcCheck != 0)
			{
				CrcCheck = other.CrcCheck;
			}
			if (other.KcpMtu != 0)
			{
				KcpMtu = other.KcpMtu;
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
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 16u:
				Conv = input.ReadUInt32();
				break;
			case 24u:
				CrcCheck = input.ReadInt32();
				break;
			case 32u:
				KcpMtu = input.ReadInt32();
				break;
			}
		}
	}
}
