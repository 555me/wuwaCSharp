using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WanderingTrailsZoneUpdateNotify)]
public sealed class WanderingTrailsZoneUpdateNotify : IMessage<WanderingTrailsZoneUpdateNotify>, IMessage, IEquatable<WanderingTrailsZoneUpdateNotify>, IDeepCloneable<WanderingTrailsZoneUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ZonesFieldNumber = 10;

	private static readonly FieldCodec<WanderingTrailsZoneInfo> _repeated_zones_codec = FieldCodec.ForMessage<WanderingTrailsZoneInfo>(82u, WanderingTrailsZoneInfo.Parser);

	private readonly RepeatedField<WanderingTrailsZoneInfo> zones_ = new RepeatedField<WanderingTrailsZoneInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WanderingTrailsZoneInfo> Zones => zones_;

	public static WanderingTrailsZoneUpdateNotify Create()
	{
		return new WanderingTrailsZoneUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsZoneUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsZoneUpdateNotify(WanderingTrailsZoneUpdateNotify other)
		: this()
	{
		zones_ = other.zones_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsZoneUpdateNotify Clone()
	{
		return new WanderingTrailsZoneUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WanderingTrailsZoneUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WanderingTrailsZoneUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!zones_.Equals(other.zones_))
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
		num ^= ((object)zones_).GetHashCode();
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
		zones_.WriteTo(ref output, _repeated_zones_codec);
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
		num += zones_.CalculateSize(_repeated_zones_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WanderingTrailsZoneUpdateNotify other)
	{
		if (other != null)
		{
			zones_.Add((IEnumerable<WanderingTrailsZoneInfo>)other.zones_);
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
			if (num != 82)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				zones_.AddEntriesFrom(ref input, _repeated_zones_codec);
			}
		}
	}
}
