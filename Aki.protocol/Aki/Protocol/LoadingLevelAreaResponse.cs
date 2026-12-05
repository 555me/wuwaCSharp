using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LoadingLevelAreaResponse)]
public sealed class LoadingLevelAreaResponse : IMessage<LoadingLevelAreaResponse>, IMessage, IEquatable<LoadingLevelAreaResponse>, IDeepCloneable<LoadingLevelAreaResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LimitConfigsFieldNumber = 2;

	private static readonly FieldCodec<LoadingAreaConfig> _repeated_limitConfigs_codec = FieldCodec.ForMessage<LoadingAreaConfig>(18u, LoadingAreaConfig.Parser);

	private readonly RepeatedField<LoadingAreaConfig> limitConfigs_ = new RepeatedField<LoadingAreaConfig>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LoadingAreaConfig> LimitConfigs => limitConfigs_;

	public static LoadingLevelAreaResponse Create()
	{
		return new LoadingLevelAreaResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadingLevelAreaResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadingLevelAreaResponse(LoadingLevelAreaResponse other)
		: this()
	{
		limitConfigs_ = other.limitConfigs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoadingLevelAreaResponse Clone()
	{
		return new LoadingLevelAreaResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LoadingLevelAreaResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LoadingLevelAreaResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!limitConfigs_.Equals(other.limitConfigs_))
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
		num ^= ((object)limitConfigs_).GetHashCode();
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
		limitConfigs_.WriteTo(ref output, _repeated_limitConfigs_codec);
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
		num += limitConfigs_.CalculateSize(_repeated_limitConfigs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LoadingLevelAreaResponse other)
	{
		if (other != null)
		{
			limitConfigs_.Add((IEnumerable<LoadingAreaConfig>)other.limitConfigs_);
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
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				limitConfigs_.AddEntriesFrom(ref input, _repeated_limitConfigs_codec);
			}
		}
	}
}
