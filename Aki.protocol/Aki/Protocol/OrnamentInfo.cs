using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OrnamentInfo : IMessage<OrnamentInfo>, IMessage, IEquatable<OrnamentInfo>, IDeepCloneable<OrnamentInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockOrnamentIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_unlockOrnamentIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> unlockOrnamentIds_ = new RepeatedField<int>();

	public const int OrnamentDressInfosFieldNumber = 2;

	private static readonly FieldCodec<OrnamentDressInfo> _repeated_ornamentDressInfos_codec = FieldCodec.ForMessage<OrnamentDressInfo>(18u, OrnamentDressInfo.Parser);

	private readonly RepeatedField<OrnamentDressInfo> ornamentDressInfos_ = new RepeatedField<OrnamentDressInfo>();

	public const int RedPointOrnamentIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_redPointOrnamentIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> redPointOrnamentIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockOrnamentIds => unlockOrnamentIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OrnamentDressInfo> OrnamentDressInfos => ornamentDressInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RedPointOrnamentIds => redPointOrnamentIds_;

	public static OrnamentInfo Create()
	{
		return new OrnamentInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrnamentInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrnamentInfo(OrnamentInfo other)
		: this()
	{
		unlockOrnamentIds_ = other.unlockOrnamentIds_.Clone();
		ornamentDressInfos_ = other.ornamentDressInfos_.Clone();
		redPointOrnamentIds_ = other.redPointOrnamentIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrnamentInfo Clone()
	{
		return new OrnamentInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OrnamentInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OrnamentInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unlockOrnamentIds_.Equals(other.unlockOrnamentIds_))
		{
			return false;
		}
		if (!ornamentDressInfos_.Equals(other.ornamentDressInfos_))
		{
			return false;
		}
		if (!redPointOrnamentIds_.Equals(other.redPointOrnamentIds_))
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
		num ^= ((object)unlockOrnamentIds_).GetHashCode();
		num ^= ((object)ornamentDressInfos_).GetHashCode();
		num ^= ((object)redPointOrnamentIds_).GetHashCode();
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
		unlockOrnamentIds_.WriteTo(ref output, _repeated_unlockOrnamentIds_codec);
		ornamentDressInfos_.WriteTo(ref output, _repeated_ornamentDressInfos_codec);
		redPointOrnamentIds_.WriteTo(ref output, _repeated_redPointOrnamentIds_codec);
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
		num += unlockOrnamentIds_.CalculateSize(_repeated_unlockOrnamentIds_codec);
		num += ornamentDressInfos_.CalculateSize(_repeated_ornamentDressInfos_codec);
		num += redPointOrnamentIds_.CalculateSize(_repeated_redPointOrnamentIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OrnamentInfo other)
	{
		if (other != null)
		{
			unlockOrnamentIds_.Add((IEnumerable<int>)other.unlockOrnamentIds_);
			ornamentDressInfos_.Add((IEnumerable<OrnamentDressInfo>)other.ornamentDressInfos_);
			redPointOrnamentIds_.Add((IEnumerable<int>)other.redPointOrnamentIds_);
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
			case 8u:
			case 10u:
				unlockOrnamentIds_.AddEntriesFrom(ref input, _repeated_unlockOrnamentIds_codec);
				break;
			case 18u:
				ornamentDressInfos_.AddEntriesFrom(ref input, _repeated_ornamentDressInfos_codec);
				break;
			case 24u:
			case 26u:
				redPointOrnamentIds_.AddEntriesFrom(ref input, _repeated_redPointOrnamentIds_codec);
				break;
			}
		}
	}
}
