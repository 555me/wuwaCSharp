using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Ai;

[NetMessage(EMessageId.AiControlSwitchNotify)]
public sealed class AiControlSwitchNotify : IMessage<AiControlSwitchNotify>, IMessage, IEquatable<AiControlSwitchNotify>, IDeepCloneable<AiControlSwitchNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AiControlSwitchInfosFieldNumber = 15;

	private static readonly FieldCodec<AiControlSwitch> _repeated_aiControlSwitchInfos_codec = FieldCodec.ForMessage<AiControlSwitch>(122u, AiControlSwitch.Parser);

	private readonly RepeatedField<AiControlSwitch> aiControlSwitchInfos_ = new RepeatedField<AiControlSwitch>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AiControlSwitch> AiControlSwitchInfos => aiControlSwitchInfos_;

	public static AiControlSwitchNotify Create()
	{
		return new AiControlSwitchNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiControlSwitchNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiControlSwitchNotify(AiControlSwitchNotify other)
		: this()
	{
		aiControlSwitchInfos_ = other.aiControlSwitchInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiControlSwitchNotify Clone()
	{
		return new AiControlSwitchNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AiControlSwitchNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AiControlSwitchNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!aiControlSwitchInfos_.Equals(other.aiControlSwitchInfos_))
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
		num ^= ((object)aiControlSwitchInfos_).GetHashCode();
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
		aiControlSwitchInfos_.WriteTo(ref output, _repeated_aiControlSwitchInfos_codec);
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
		num += aiControlSwitchInfos_.CalculateSize(_repeated_aiControlSwitchInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AiControlSwitchNotify other)
	{
		if (other != null)
		{
			aiControlSwitchInfos_.Add((IEnumerable<AiControlSwitch>)other.aiControlSwitchInfos_);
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
			if (num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				aiControlSwitchInfos_.AddEntriesFrom(ref input, _repeated_aiControlSwitchInfos_codec);
			}
		}
	}
}
