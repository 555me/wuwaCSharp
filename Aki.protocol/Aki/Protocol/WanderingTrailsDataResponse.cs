using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WanderingTrailsDataResponse)]
public sealed class WanderingTrailsDataResponse : IMessage<WanderingTrailsDataResponse>, IMessage, IEquatable<WanderingTrailsDataResponse>, IDeepCloneable<WanderingTrailsDataResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int ZonesFieldNumber = 11;

	private static readonly FieldCodec<WanderingTrailsZoneInfo> _repeated_zones_codec = FieldCodec.ForMessage<WanderingTrailsZoneInfo>(90u, WanderingTrailsZoneInfo.Parser);

	private readonly RepeatedField<WanderingTrailsZoneInfo> zones_ = new RepeatedField<WanderingTrailsZoneInfo>();

	public const int BranchesFieldNumber = 10;

	private static readonly FieldCodec<WanderingTrailsBranchInfo> _repeated_branches_codec = FieldCodec.ForMessage<WanderingTrailsBranchInfo>(82u, WanderingTrailsBranchInfo.Parser);

	private readonly RepeatedField<WanderingTrailsBranchInfo> branches_ = new RepeatedField<WanderingTrailsBranchInfo>();

	public const int FunFactsFieldNumber = 2;

	private static readonly FieldCodec<WanderingTrailsFunFactInfo> _repeated_funFacts_codec = FieldCodec.ForMessage<WanderingTrailsFunFactInfo>(18u, WanderingTrailsFunFactInfo.Parser);

	private readonly RepeatedField<WanderingTrailsFunFactInfo> funFacts_ = new RepeatedField<WanderingTrailsFunFactInfo>();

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
	public RepeatedField<WanderingTrailsZoneInfo> Zones => zones_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WanderingTrailsBranchInfo> Branches => branches_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WanderingTrailsFunFactInfo> FunFacts => funFacts_;

	public static WanderingTrailsDataResponse Create()
	{
		return new WanderingTrailsDataResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsDataResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsDataResponse(WanderingTrailsDataResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		zones_ = other.zones_.Clone();
		branches_ = other.branches_.Clone();
		funFacts_ = other.funFacts_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsDataResponse Clone()
	{
		return new WanderingTrailsDataResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WanderingTrailsDataResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WanderingTrailsDataResponse other)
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
		if (!zones_.Equals(other.zones_))
		{
			return false;
		}
		if (!branches_.Equals(other.branches_))
		{
			return false;
		}
		if (!funFacts_.Equals(other.funFacts_))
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
		num ^= ((object)zones_).GetHashCode();
		num ^= ((object)branches_).GetHashCode();
		num ^= ((object)funFacts_).GetHashCode();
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
		funFacts_.WriteTo(ref output, _repeated_funFacts_codec);
		branches_.WriteTo(ref output, _repeated_branches_codec);
		zones_.WriteTo(ref output, _repeated_zones_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ErrorCode);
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
		num += zones_.CalculateSize(_repeated_zones_codec);
		num += branches_.CalculateSize(_repeated_branches_codec);
		num += funFacts_.CalculateSize(_repeated_funFacts_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WanderingTrailsDataResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			zones_.Add((IEnumerable<WanderingTrailsZoneInfo>)other.zones_);
			branches_.Add((IEnumerable<WanderingTrailsBranchInfo>)other.branches_);
			funFacts_.Add((IEnumerable<WanderingTrailsFunFactInfo>)other.funFacts_);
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
			case 18u:
				funFacts_.AddEntriesFrom(ref input, _repeated_funFacts_codec);
				break;
			case 82u:
				branches_.AddEntriesFrom(ref input, _repeated_branches_codec);
				break;
			case 90u:
				zones_.AddEntriesFrom(ref input, _repeated_zones_codec);
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
