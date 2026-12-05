using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryTalentInfoUpdateNotify)]
public sealed class HonamiStoryTalentInfoUpdateNotify : IMessage<HonamiStoryTalentInfoUpdateNotify>, IMessage, IEquatable<HonamiStoryTalentInfoUpdateNotify>, IDeepCloneable<HonamiStoryTalentInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryTalentInfosFieldNumber = 10;

	private static readonly FieldCodec<HonamiStoryTalentInfo> _repeated_honamiStoryTalentInfos_codec = FieldCodec.ForMessage<HonamiStoryTalentInfo>(82u, HonamiStoryTalentInfo.Parser);

	private readonly RepeatedField<HonamiStoryTalentInfo> honamiStoryTalentInfos_ = new RepeatedField<HonamiStoryTalentInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryTalentInfo> HonamiStoryTalentInfos => honamiStoryTalentInfos_;

	public static HonamiStoryTalentInfoUpdateNotify Create()
	{
		return new HonamiStoryTalentInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryTalentInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryTalentInfoUpdateNotify(HonamiStoryTalentInfoUpdateNotify other)
		: this()
	{
		honamiStoryTalentInfos_ = other.honamiStoryTalentInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryTalentInfoUpdateNotify Clone()
	{
		return new HonamiStoryTalentInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryTalentInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryTalentInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!honamiStoryTalentInfos_.Equals(other.honamiStoryTalentInfos_))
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
		num ^= ((object)honamiStoryTalentInfos_).GetHashCode();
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
		honamiStoryTalentInfos_.WriteTo(ref output, _repeated_honamiStoryTalentInfos_codec);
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
		num += honamiStoryTalentInfos_.CalculateSize(_repeated_honamiStoryTalentInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryTalentInfoUpdateNotify other)
	{
		if (other != null)
		{
			honamiStoryTalentInfos_.Add((IEnumerable<HonamiStoryTalentInfo>)other.honamiStoryTalentInfos_);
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
				honamiStoryTalentInfos_.AddEntriesFrom(ref input, _repeated_honamiStoryTalentInfos_codec);
			}
		}
	}
}
