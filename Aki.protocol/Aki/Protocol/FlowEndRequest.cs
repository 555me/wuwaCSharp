using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlowEndRequest)]
public sealed class FlowEndRequest : IMessage<FlowEndRequest>, IMessage, IEquatable<FlowEndRequest>, IDeepCloneable<FlowEndRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FlowIncIdFieldNumber = 6;

	private long flowIncId_;

	public const int IsSkipFieldNumber = 3;

	private bool isSkip_;

	public const int OptionInfosFieldNumber = 14;

	private static readonly Codec<int, FlowOptionInfoList> _map_optionInfos_codec = new Codec<int, FlowOptionInfoList>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<FlowOptionInfoList>(18u, FlowOptionInfoList.Parser), 114u);

	private readonly MapField<int, FlowOptionInfoList> optionInfos_ = new MapField<int, FlowOptionInfoList>();

	public const int ClientErrorFieldNumber = 12;

	private bool clientError_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FlowIncId
	{
		get
		{
			return flowIncId_;
		}
		set
		{
			flowIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSkip
	{
		get
		{
			return isSkip_;
		}
		set
		{
			isSkip_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, FlowOptionInfoList> OptionInfos => optionInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ClientError
	{
		get
		{
			return clientError_;
		}
		set
		{
			clientError_ = value;
		}
	}

	public static FlowEndRequest Create()
	{
		return new FlowEndRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowEndRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowEndRequest(FlowEndRequest other)
		: this()
	{
		flowIncId_ = other.flowIncId_;
		isSkip_ = other.isSkip_;
		optionInfos_ = other.optionInfos_.Clone();
		clientError_ = other.clientError_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowEndRequest Clone()
	{
		return new FlowEndRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowEndRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowEndRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FlowIncId != other.FlowIncId)
		{
			return false;
		}
		if (IsSkip != other.IsSkip)
		{
			return false;
		}
		if (!OptionInfos.Equals(other.OptionInfos))
		{
			return false;
		}
		if (ClientError != other.ClientError)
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
		if (FlowIncId != 0L)
		{
			num ^= FlowIncId.GetHashCode();
		}
		if (IsSkip)
		{
			num ^= IsSkip.GetHashCode();
		}
		num ^= ((object)OptionInfos).GetHashCode();
		if (ClientError)
		{
			num ^= ClientError.GetHashCode();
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
		if (IsSkip)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsSkip);
		}
		if (FlowIncId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(FlowIncId);
		}
		if (ClientError)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(ClientError);
		}
		optionInfos_.WriteTo(ref output, _map_optionInfos_codec);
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
		if (FlowIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FlowIncId);
		}
		if (IsSkip)
		{
			num += 2;
		}
		num += optionInfos_.CalculateSize(_map_optionInfos_codec);
		if (ClientError)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlowEndRequest other)
	{
		if (other != null)
		{
			if (other.FlowIncId != 0L)
			{
				FlowIncId = other.FlowIncId;
			}
			if (other.IsSkip)
			{
				IsSkip = other.IsSkip;
			}
			optionInfos_.MergeFrom((IDictionary<int, FlowOptionInfoList>)other.optionInfos_);
			if (other.ClientError)
			{
				ClientError = other.ClientError;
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
				IsSkip = input.ReadBool();
				break;
			case 48u:
				FlowIncId = input.ReadInt64();
				break;
			case 96u:
				ClientError = input.ReadBool();
				break;
			case 114u:
				optionInfos_.AddEntriesFrom(ref input, _map_optionInfos_codec);
				break;
			}
		}
	}
}
