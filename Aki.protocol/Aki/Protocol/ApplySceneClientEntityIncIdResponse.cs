using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ApplySceneClientEntityIncIdResponse)]
public sealed class ApplySceneClientEntityIncIdResponse : IMessage<ApplySceneClientEntityIncIdResponse>, IMessage, IEquatable<ApplySceneClientEntityIncIdResponse>, IDeepCloneable<ApplySceneClientEntityIncIdResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 6;

	private ErrorCode errorCode_;

	public const int InstIdFieldNumber = 15;

	private int instId_;

	public const int ClientEntityInfoFieldNumber = 13;

	private static readonly FieldCodec<ClientEntityInfoPb> _repeated_clientEntityInfo_codec = FieldCodec.ForMessage<ClientEntityInfoPb>(106u, ClientEntityInfoPb.Parser);

	private readonly RepeatedField<ClientEntityInfoPb> clientEntityInfo_ = new RepeatedField<ClientEntityInfoPb>();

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
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ClientEntityInfoPb> ClientEntityInfo => clientEntityInfo_;

	public static ApplySceneClientEntityIncIdResponse Create()
	{
		return new ApplySceneClientEntityIncIdResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplySceneClientEntityIncIdResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplySceneClientEntityIncIdResponse(ApplySceneClientEntityIncIdResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		instId_ = other.instId_;
		clientEntityInfo_ = other.clientEntityInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ApplySceneClientEntityIncIdResponse Clone()
	{
		return new ApplySceneClientEntityIncIdResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ApplySceneClientEntityIncIdResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ApplySceneClientEntityIncIdResponse other)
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
		if (InstId != other.InstId)
		{
			return false;
		}
		if (!clientEntityInfo_.Equals(other.clientEntityInfo_))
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		num ^= ((object)clientEntityInfo_).GetHashCode();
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
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)ErrorCode);
		}
		clientEntityInfo_.WriteTo(ref output, _repeated_clientEntityInfo_codec);
		if (InstId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(InstId);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		num += clientEntityInfo_.CalculateSize(_repeated_clientEntityInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ApplySceneClientEntityIncIdResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			clientEntityInfo_.Add((IEnumerable<ClientEntityInfoPb>)other.clientEntityInfo_);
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
			case 48u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 106u:
				clientEntityInfo_.AddEntriesFrom(ref input, _repeated_clientEntityInfo_codec);
				break;
			case 120u:
				InstId = input.ReadInt32();
				break;
			}
		}
	}
}
