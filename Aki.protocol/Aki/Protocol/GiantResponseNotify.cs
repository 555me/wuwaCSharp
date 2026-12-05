using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GiantResponseNotify)]
public sealed class GiantResponseNotify : IMessage<GiantResponseNotify>, IMessage, IEquatable<GiantResponseNotify>, IDeepCloneable<GiantResponseNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GiantIdleTypeFieldNumber = 6;

	private GiantIdleNetType giantIdleType_;

	public const int GiantResponseInfosFieldNumber = 15;

	private static readonly FieldCodec<GiantResponsePb> _repeated_giantResponseInfos_codec = FieldCodec.ForMessage<GiantResponsePb>(122u, GiantResponsePb.Parser);

	private readonly RepeatedField<GiantResponsePb> giantResponseInfos_ = new RepeatedField<GiantResponsePb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantIdleNetType GiantIdleType
	{
		get
		{
			return giantIdleType_;
		}
		set
		{
			giantIdleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GiantResponsePb> GiantResponseInfos => giantResponseInfos_;

	public static GiantResponseNotify Create()
	{
		return new GiantResponseNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantResponseNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantResponseNotify(GiantResponseNotify other)
		: this()
	{
		giantIdleType_ = other.giantIdleType_;
		giantResponseInfos_ = other.giantResponseInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantResponseNotify Clone()
	{
		return new GiantResponseNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GiantResponseNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GiantResponseNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GiantIdleType != other.GiantIdleType)
		{
			return false;
		}
		if (!giantResponseInfos_.Equals(other.giantResponseInfos_))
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
		if (GiantIdleType != GiantIdleNetType.Common)
		{
			num ^= GiantIdleType.GetHashCode();
		}
		num ^= ((object)giantResponseInfos_).GetHashCode();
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
		if (GiantIdleType != GiantIdleNetType.Common)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)GiantIdleType);
		}
		giantResponseInfos_.WriteTo(ref output, _repeated_giantResponseInfos_codec);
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
		if (GiantIdleType != GiantIdleNetType.Common)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GiantIdleType);
		}
		num += giantResponseInfos_.CalculateSize(_repeated_giantResponseInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GiantResponseNotify other)
	{
		if (other != null)
		{
			if (other.GiantIdleType != GiantIdleNetType.Common)
			{
				GiantIdleType = other.GiantIdleType;
			}
			giantResponseInfos_.Add((IEnumerable<GiantResponsePb>)other.giantResponseInfos_);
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
			case 48u:
				GiantIdleType = (GiantIdleNetType)input.ReadEnum();
				break;
			case 122u:
				giantResponseInfos_.AddEntriesFrom(ref input, _repeated_giantResponseInfos_codec);
				break;
			}
		}
	}
}
