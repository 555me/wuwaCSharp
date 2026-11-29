using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryAreaInfoUpdateNotify)]
public sealed class HonamiStoryAreaInfoUpdateNotify : IMessage<HonamiStoryAreaInfoUpdateNotify>, IMessage, IEquatable<HonamiStoryAreaInfoUpdateNotify>, IDeepCloneable<HonamiStoryAreaInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryAreaInfoFieldNumber = 15;

	private static readonly FieldCodec<HonamiStoryAreaInfo> _repeated_honamiStoryAreaInfo_codec = FieldCodec.ForMessage<HonamiStoryAreaInfo>(122u, Aki.Protocol.HonamiStoryAreaInfo.Parser);

	private readonly RepeatedField<HonamiStoryAreaInfo> honamiStoryAreaInfo_ = new RepeatedField<HonamiStoryAreaInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryAreaInfo> HonamiStoryAreaInfo => honamiStoryAreaInfo_;

	public static HonamiStoryAreaInfoUpdateNotify Create()
	{
		return new HonamiStoryAreaInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryAreaInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryAreaInfoUpdateNotify(HonamiStoryAreaInfoUpdateNotify other)
		: this()
	{
		honamiStoryAreaInfo_ = other.honamiStoryAreaInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryAreaInfoUpdateNotify Clone()
	{
		return new HonamiStoryAreaInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryAreaInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryAreaInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!honamiStoryAreaInfo_.Equals(other.honamiStoryAreaInfo_))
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
		num ^= ((object)honamiStoryAreaInfo_).GetHashCode();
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
		honamiStoryAreaInfo_.WriteTo(ref output, _repeated_honamiStoryAreaInfo_codec);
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
		num += honamiStoryAreaInfo_.CalculateSize(_repeated_honamiStoryAreaInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryAreaInfoUpdateNotify other)
	{
		if (other != null)
		{
			honamiStoryAreaInfo_.Add((IEnumerable<HonamiStoryAreaInfo>)other.honamiStoryAreaInfo_);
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
				honamiStoryAreaInfo_.AddEntriesFrom(ref input, _repeated_honamiStoryAreaInfo_codec);
			}
		}
	}
}
