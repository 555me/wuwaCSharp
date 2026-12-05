using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleTowerPhantomAddAttrsUpdateNotify)]
public sealed class RoleTowerPhantomAddAttrsUpdateNotify : IMessage<RoleTowerPhantomAddAttrsUpdateNotify>, IMessage, IEquatable<RoleTowerPhantomAddAttrsUpdateNotify>, IDeepCloneable<RoleTowerPhantomAddAttrsUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomAddAttrsFieldNumber = 15;

	private static readonly Codec<int, int> _map_phantomAddAttrs_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 122u);

	private readonly MapField<int, int> phantomAddAttrs_ = new MapField<int, int>();

	public const int PhantomAddAttrInfosFieldNumber = 5;

	private static readonly FieldCodec<RoleTowerPhantomAddAttr> _repeated_phantomAddAttrInfos_codec = FieldCodec.ForMessage<RoleTowerPhantomAddAttr>(42u, RoleTowerPhantomAddAttr.Parser);

	private readonly RepeatedField<RoleTowerPhantomAddAttr> phantomAddAttrInfos_ = new RepeatedField<RoleTowerPhantomAddAttr>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> PhantomAddAttrs => phantomAddAttrs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerPhantomAddAttr> PhantomAddAttrInfos => phantomAddAttrInfos_;

	public static RoleTowerPhantomAddAttrsUpdateNotify Create()
	{
		return new RoleTowerPhantomAddAttrsUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPhantomAddAttrsUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPhantomAddAttrsUpdateNotify(RoleTowerPhantomAddAttrsUpdateNotify other)
		: this()
	{
		phantomAddAttrs_ = other.phantomAddAttrs_.Clone();
		phantomAddAttrInfos_ = other.phantomAddAttrInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPhantomAddAttrsUpdateNotify Clone()
	{
		return new RoleTowerPhantomAddAttrsUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerPhantomAddAttrsUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerPhantomAddAttrsUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!PhantomAddAttrs.Equals(other.PhantomAddAttrs))
		{
			return false;
		}
		if (!phantomAddAttrInfos_.Equals(other.phantomAddAttrInfos_))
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
		num ^= ((object)PhantomAddAttrs).GetHashCode();
		num ^= ((object)phantomAddAttrInfos_).GetHashCode();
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
		phantomAddAttrInfos_.WriteTo(ref output, _repeated_phantomAddAttrInfos_codec);
		phantomAddAttrs_.WriteTo(ref output, _map_phantomAddAttrs_codec);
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
		num += phantomAddAttrs_.CalculateSize(_map_phantomAddAttrs_codec);
		num += phantomAddAttrInfos_.CalculateSize(_repeated_phantomAddAttrInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerPhantomAddAttrsUpdateNotify other)
	{
		if (other != null)
		{
			phantomAddAttrs_.MergeFrom((IDictionary<int, int>)other.phantomAddAttrs_);
			phantomAddAttrInfos_.Add((IEnumerable<RoleTowerPhantomAddAttr>)other.phantomAddAttrInfos_);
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
			case 42u:
				phantomAddAttrInfos_.AddEntriesFrom(ref input, _repeated_phantomAddAttrInfos_codec);
				break;
			case 122u:
				phantomAddAttrs_.AddEntriesFrom(ref input, _map_phantomAddAttrs_codec);
				break;
			}
		}
	}
}
