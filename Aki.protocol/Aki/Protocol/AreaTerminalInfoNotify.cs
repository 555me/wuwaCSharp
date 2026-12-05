using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AreaTerminalInfoNotify)]
public sealed class AreaTerminalInfoNotify : IMessage<AreaTerminalInfoNotify>, IMessage, IEquatable<AreaTerminalInfoNotify>, IDeepCloneable<AreaTerminalInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PinIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_pinIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> pinIds_ = new RepeatedField<int>();

	public const int AreaTerminalFuncConditionInfosFieldNumber = 7;

	private static readonly FieldCodec<AreaTerminalFuncConditionInfo> _repeated_areaTerminalFuncConditionInfos_codec = FieldCodec.ForMessage<AreaTerminalFuncConditionInfo>(58u, AreaTerminalFuncConditionInfo.Parser);

	private readonly RepeatedField<AreaTerminalFuncConditionInfo> areaTerminalFuncConditionInfos_ = new RepeatedField<AreaTerminalFuncConditionInfo>();

	public const int AreaMapGroupFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_areaMapGroup_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> areaMapGroup_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PinIds => pinIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AreaTerminalFuncConditionInfo> AreaTerminalFuncConditionInfos => areaTerminalFuncConditionInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AreaMapGroup => areaMapGroup_;

	public static AreaTerminalInfoNotify Create()
	{
		return new AreaTerminalInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaTerminalInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaTerminalInfoNotify(AreaTerminalInfoNotify other)
		: this()
	{
		pinIds_ = other.pinIds_.Clone();
		areaTerminalFuncConditionInfos_ = other.areaTerminalFuncConditionInfos_.Clone();
		areaMapGroup_ = other.areaMapGroup_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaTerminalInfoNotify Clone()
	{
		return new AreaTerminalInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AreaTerminalInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AreaTerminalInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!pinIds_.Equals(other.pinIds_))
		{
			return false;
		}
		if (!areaTerminalFuncConditionInfos_.Equals(other.areaTerminalFuncConditionInfos_))
		{
			return false;
		}
		if (!areaMapGroup_.Equals(other.areaMapGroup_))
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
		num ^= ((object)pinIds_).GetHashCode();
		num ^= ((object)areaTerminalFuncConditionInfos_).GetHashCode();
		num ^= ((object)areaMapGroup_).GetHashCode();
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
		areaTerminalFuncConditionInfos_.WriteTo(ref output, _repeated_areaTerminalFuncConditionInfos_codec);
		pinIds_.WriteTo(ref output, _repeated_pinIds_codec);
		areaMapGroup_.WriteTo(ref output, _repeated_areaMapGroup_codec);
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
		num += pinIds_.CalculateSize(_repeated_pinIds_codec);
		num += areaTerminalFuncConditionInfos_.CalculateSize(_repeated_areaTerminalFuncConditionInfos_codec);
		num += areaMapGroup_.CalculateSize(_repeated_areaMapGroup_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AreaTerminalInfoNotify other)
	{
		if (other != null)
		{
			pinIds_.Add((IEnumerable<int>)other.pinIds_);
			areaTerminalFuncConditionInfos_.Add((IEnumerable<AreaTerminalFuncConditionInfo>)other.areaTerminalFuncConditionInfos_);
			areaMapGroup_.Add((IEnumerable<int>)other.areaMapGroup_);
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
			case 58u:
				areaTerminalFuncConditionInfos_.AddEntriesFrom(ref input, _repeated_areaTerminalFuncConditionInfos_codec);
				break;
			case 88u:
			case 90u:
				pinIds_.AddEntriesFrom(ref input, _repeated_pinIds_codec);
				break;
			case 120u:
			case 122u:
				areaMapGroup_.AddEntriesFrom(ref input, _repeated_areaMapGroup_codec);
				break;
			}
		}
	}
}
