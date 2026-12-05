using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ResonantChainOptionalLimitResponse)]
public sealed class ResonantChainOptionalLimitResponse : IMessage<ResonantChainOptionalLimitResponse>, IMessage, IEquatable<ResonantChainOptionalLimitResponse>, IDeepCloneable<ResonantChainOptionalLimitResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LimitFieldNumber = 8;

	private int limit_;

	public const int InfosFieldNumber = 14;

	private static readonly FieldCodec<ResonantChainOptionalLimitInfo> _repeated_infos_codec = FieldCodec.ForMessage<ResonantChainOptionalLimitInfo>(114u, ResonantChainOptionalLimitInfo.Parser);

	private readonly RepeatedField<ResonantChainOptionalLimitInfo> infos_ = new RepeatedField<ResonantChainOptionalLimitInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Limit
	{
		get
		{
			return limit_;
		}
		set
		{
			limit_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ResonantChainOptionalLimitInfo> Infos => infos_;

	public static ResonantChainOptionalLimitResponse Create()
	{
		return new ResonantChainOptionalLimitResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResonantChainOptionalLimitResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResonantChainOptionalLimitResponse(ResonantChainOptionalLimitResponse other)
		: this()
	{
		limit_ = other.limit_;
		infos_ = other.infos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResonantChainOptionalLimitResponse Clone()
	{
		return new ResonantChainOptionalLimitResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ResonantChainOptionalLimitResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ResonantChainOptionalLimitResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Limit != other.Limit)
		{
			return false;
		}
		if (!infos_.Equals(other.infos_))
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
		if (Limit != 0)
		{
			num ^= Limit.GetHashCode();
		}
		num ^= ((object)infos_).GetHashCode();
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
		if (Limit != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(Limit);
		}
		infos_.WriteTo(ref output, _repeated_infos_codec);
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
		if (Limit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Limit);
		}
		num += infos_.CalculateSize(_repeated_infos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ResonantChainOptionalLimitResponse other)
	{
		if (other != null)
		{
			if (other.Limit != 0)
			{
				Limit = other.Limit;
			}
			infos_.Add((IEnumerable<ResonantChainOptionalLimitInfo>)other.infos_);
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
			case 64u:
				Limit = input.ReadInt32();
				break;
			case 114u:
				infos_.AddEntriesFrom(ref input, _repeated_infos_codec);
				break;
			}
		}
	}
}
