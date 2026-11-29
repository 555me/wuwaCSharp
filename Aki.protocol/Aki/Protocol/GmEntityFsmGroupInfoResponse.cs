using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GmEntityFsmGroupInfoResponse)]
public sealed class GmEntityFsmGroupInfoResponse : IMessage<GmEntityFsmGroupInfoResponse>, IMessage, IEquatable<GmEntityFsmGroupInfoResponse>, IDeepCloneable<GmEntityFsmGroupInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 9;

	private long entityId_;

	public const int GmEntityFsmMachineInfosFieldNumber = 12;

	private static readonly FieldCodec<GmEntityFsmMachineInfo> _repeated_gmEntityFsmMachineInfos_codec = FieldCodec.ForMessage<GmEntityFsmMachineInfo>(98u, GmEntityFsmMachineInfo.Parser);

	private readonly RepeatedField<GmEntityFsmMachineInfo> gmEntityFsmMachineInfos_ = new RepeatedField<GmEntityFsmMachineInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GmEntityFsmMachineInfo> GmEntityFsmMachineInfos => gmEntityFsmMachineInfos_;

	public static GmEntityFsmGroupInfoResponse Create()
	{
		return new GmEntityFsmGroupInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmEntityFsmGroupInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmEntityFsmGroupInfoResponse(GmEntityFsmGroupInfoResponse other)
		: this()
	{
		entityId_ = other.entityId_;
		gmEntityFsmMachineInfos_ = other.gmEntityFsmMachineInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmEntityFsmGroupInfoResponse Clone()
	{
		return new GmEntityFsmGroupInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GmEntityFsmGroupInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GmEntityFsmGroupInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (!gmEntityFsmMachineInfos_.Equals(other.gmEntityFsmMachineInfos_))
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		num ^= ((object)gmEntityFsmMachineInfos_).GetHashCode();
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
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(EntityId);
		}
		gmEntityFsmMachineInfos_.WriteTo(ref output, _repeated_gmEntityFsmMachineInfos_codec);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		num += gmEntityFsmMachineInfos_.CalculateSize(_repeated_gmEntityFsmMachineInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GmEntityFsmGroupInfoResponse other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			gmEntityFsmMachineInfos_.Add((IEnumerable<GmEntityFsmMachineInfo>)other.gmEntityFsmMachineInfos_);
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
			case 72u:
				EntityId = input.ReadInt64();
				break;
			case 98u:
				gmEntityFsmMachineInfos_.AddEntriesFrom(ref input, _repeated_gmEntityFsmMachineInfos_codec);
				break;
			}
		}
	}
}
