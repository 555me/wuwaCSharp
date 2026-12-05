using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrackMoonTargetUpdateNotify)]
public sealed class TrackMoonTargetUpdateNotify : IMessage<TrackMoonTargetUpdateNotify>, IMessage, IEquatable<TrackMoonTargetUpdateNotify>, IDeepCloneable<TrackMoonTargetUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TrackMoonTargetsFieldNumber = 12;

	private static readonly FieldCodec<TrackMoonTarget> _repeated_trackMoonTargets_codec = FieldCodec.ForMessage<TrackMoonTarget>(98u, TrackMoonTarget.Parser);

	private readonly RepeatedField<TrackMoonTarget> trackMoonTargets_ = new RepeatedField<TrackMoonTarget>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrackMoonTarget> TrackMoonTargets => trackMoonTargets_;

	public static TrackMoonTargetUpdateNotify Create()
	{
		return new TrackMoonTargetUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonTargetUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonTargetUpdateNotify(TrackMoonTargetUpdateNotify other)
		: this()
	{
		trackMoonTargets_ = other.trackMoonTargets_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonTargetUpdateNotify Clone()
	{
		return new TrackMoonTargetUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackMoonTargetUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackMoonTargetUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!trackMoonTargets_.Equals(other.trackMoonTargets_))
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
		num ^= ((object)trackMoonTargets_).GetHashCode();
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
		trackMoonTargets_.WriteTo(ref output, _repeated_trackMoonTargets_codec);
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
		num += trackMoonTargets_.CalculateSize(_repeated_trackMoonTargets_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrackMoonTargetUpdateNotify other)
	{
		if (other != null)
		{
			trackMoonTargets_.Add((IEnumerable<TrackMoonTarget>)other.trackMoonTargets_);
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				trackMoonTargets_.AddEntriesFrom(ref input, _repeated_trackMoonTargets_codec);
			}
		}
	}
}
