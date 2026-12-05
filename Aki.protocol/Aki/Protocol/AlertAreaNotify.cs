using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AlertAreaNotify)]
public sealed class AlertAreaNotify : IMessage<AlertAreaNotify>, IMessage, IEquatable<AlertAreaNotify>, IDeepCloneable<AlertAreaNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AlertAreasFieldNumber = 12;

	private static readonly FieldCodec<AlertArea> _repeated_alertAreas_codec = FieldCodec.ForMessage<AlertArea>(98u, AlertArea.Parser);

	private readonly RepeatedField<AlertArea> alertAreas_ = new RepeatedField<AlertArea>();

	public const int RemoveAreaIdsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_removeAreaIds_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> removeAreaIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AlertArea> AlertAreas => alertAreas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RemoveAreaIds => removeAreaIds_;

	public static AlertAreaNotify Create()
	{
		return new AlertAreaNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AlertAreaNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AlertAreaNotify(AlertAreaNotify other)
		: this()
	{
		alertAreas_ = other.alertAreas_.Clone();
		removeAreaIds_ = other.removeAreaIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AlertAreaNotify Clone()
	{
		return new AlertAreaNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AlertAreaNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AlertAreaNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!alertAreas_.Equals(other.alertAreas_))
		{
			return false;
		}
		if (!removeAreaIds_.Equals(other.removeAreaIds_))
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
		num ^= ((object)alertAreas_).GetHashCode();
		num ^= ((object)removeAreaIds_).GetHashCode();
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
		alertAreas_.WriteTo(ref output, _repeated_alertAreas_codec);
		removeAreaIds_.WriteTo(ref output, _repeated_removeAreaIds_codec);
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
		num += alertAreas_.CalculateSize(_repeated_alertAreas_codec);
		num += removeAreaIds_.CalculateSize(_repeated_removeAreaIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AlertAreaNotify other)
	{
		if (other != null)
		{
			alertAreas_.Add((IEnumerable<AlertArea>)other.alertAreas_);
			removeAreaIds_.Add((IEnumerable<int>)other.removeAreaIds_);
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
			case 98u:
				alertAreas_.AddEntriesFrom(ref input, _repeated_alertAreas_codec);
				break;
			case 112u:
			case 114u:
				removeAreaIds_.AddEntriesFrom(ref input, _repeated_removeAreaIds_codec);
				break;
			}
		}
	}
}
