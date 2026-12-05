using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrackMoonRoleDataResponse)]
public sealed class TrackMoonRoleDataResponse : IMessage<TrackMoonRoleDataResponse>, IMessage, IEquatable<TrackMoonRoleDataResponse>, IDeepCloneable<TrackMoonRoleDataResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntrustRoleInfosFieldNumber = 7;

	private static readonly FieldCodec<EntrustRoleInfo> _repeated_entrustRoleInfos_codec = FieldCodec.ForMessage<EntrustRoleInfo>(58u, EntrustRoleInfo.Parser);

	private readonly RepeatedField<EntrustRoleInfo> entrustRoleInfos_ = new RepeatedField<EntrustRoleInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EntrustRoleInfo> EntrustRoleInfos => entrustRoleInfos_;

	public static TrackMoonRoleDataResponse Create()
	{
		return new TrackMoonRoleDataResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonRoleDataResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonRoleDataResponse(TrackMoonRoleDataResponse other)
		: this()
	{
		entrustRoleInfos_ = other.entrustRoleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonRoleDataResponse Clone()
	{
		return new TrackMoonRoleDataResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackMoonRoleDataResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackMoonRoleDataResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!entrustRoleInfos_.Equals(other.entrustRoleInfos_))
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
		num ^= ((object)entrustRoleInfos_).GetHashCode();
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
		entrustRoleInfos_.WriteTo(ref output, _repeated_entrustRoleInfos_codec);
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
		num += entrustRoleInfos_.CalculateSize(_repeated_entrustRoleInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrackMoonRoleDataResponse other)
	{
		if (other != null)
		{
			entrustRoleInfos_.Add((IEnumerable<EntrustRoleInfo>)other.entrustRoleInfos_);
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
			if (num != 58)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				entrustRoleInfos_.AddEntriesFrom(ref input, _repeated_entrustRoleInfos_codec);
			}
		}
	}
}
