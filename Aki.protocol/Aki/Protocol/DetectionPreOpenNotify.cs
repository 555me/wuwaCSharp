using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DetectionPreOpenNotify)]
public sealed class DetectionPreOpenNotify : IMessage<DetectionPreOpenNotify>, IMessage, IEquatable<DetectionPreOpenNotify>, IDeepCloneable<DetectionPreOpenNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PreOpenDungeonDetectionsFieldNumber = 15;

	private static readonly FieldCodec<PreOpenDetections> _repeated_preOpenDungeonDetections_codec = FieldCodec.ForMessage<PreOpenDetections>(122u, PreOpenDetections.Parser);

	private readonly RepeatedField<PreOpenDetections> preOpenDungeonDetections_ = new RepeatedField<PreOpenDetections>();

	public const int PreOpenSilenceAreaDetectionsFieldNumber = 9;

	private static readonly FieldCodec<PreOpenDetections> _repeated_preOpenSilenceAreaDetections_codec = FieldCodec.ForMessage<PreOpenDetections>(74u, PreOpenDetections.Parser);

	private readonly RepeatedField<PreOpenDetections> preOpenSilenceAreaDetections_ = new RepeatedField<PreOpenDetections>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PreOpenDetections> PreOpenDungeonDetections => preOpenDungeonDetections_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PreOpenDetections> PreOpenSilenceAreaDetections => preOpenSilenceAreaDetections_;

	public static DetectionPreOpenNotify Create()
	{
		return new DetectionPreOpenNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionPreOpenNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionPreOpenNotify(DetectionPreOpenNotify other)
		: this()
	{
		preOpenDungeonDetections_ = other.preOpenDungeonDetections_.Clone();
		preOpenSilenceAreaDetections_ = other.preOpenSilenceAreaDetections_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionPreOpenNotify Clone()
	{
		return new DetectionPreOpenNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DetectionPreOpenNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DetectionPreOpenNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!preOpenDungeonDetections_.Equals(other.preOpenDungeonDetections_))
		{
			return false;
		}
		if (!preOpenSilenceAreaDetections_.Equals(other.preOpenSilenceAreaDetections_))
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
		num ^= ((object)preOpenDungeonDetections_).GetHashCode();
		num ^= ((object)preOpenSilenceAreaDetections_).GetHashCode();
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
		preOpenSilenceAreaDetections_.WriteTo(ref output, _repeated_preOpenSilenceAreaDetections_codec);
		preOpenDungeonDetections_.WriteTo(ref output, _repeated_preOpenDungeonDetections_codec);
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
		num += preOpenDungeonDetections_.CalculateSize(_repeated_preOpenDungeonDetections_codec);
		num += preOpenSilenceAreaDetections_.CalculateSize(_repeated_preOpenSilenceAreaDetections_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DetectionPreOpenNotify other)
	{
		if (other != null)
		{
			preOpenDungeonDetections_.Add((IEnumerable<PreOpenDetections>)other.preOpenDungeonDetections_);
			preOpenSilenceAreaDetections_.Add((IEnumerable<PreOpenDetections>)other.preOpenSilenceAreaDetections_);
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
			case 74u:
				preOpenSilenceAreaDetections_.AddEntriesFrom(ref input, _repeated_preOpenSilenceAreaDetections_codec);
				break;
			case 122u:
				preOpenDungeonDetections_.AddEntriesFrom(ref input, _repeated_preOpenDungeonDetections_codec);
				break;
			}
		}
	}
}
