using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RecallMapMarkInfoNotify)]
public sealed class RecallMapMarkInfoNotify : IMessage<RecallMapMarkInfoNotify>, IMessage, IEquatable<RecallMapMarkInfoNotify>, IDeepCloneable<RecallMapMarkInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MapMarkShowInfosFieldNumber = 9;

	private static readonly FieldCodec<MapMarkShowInfo> _repeated_mapMarkShowInfos_codec = FieldCodec.ForMessage<MapMarkShowInfo>(74u, MapMarkShowInfo.Parser);

	private readonly RepeatedField<MapMarkShowInfo> mapMarkShowInfos_ = new RepeatedField<MapMarkShowInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MapMarkShowInfo> MapMarkShowInfos => mapMarkShowInfos_;

	public static RecallMapMarkInfoNotify Create()
	{
		return new RecallMapMarkInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallMapMarkInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallMapMarkInfoNotify(RecallMapMarkInfoNotify other)
		: this()
	{
		mapMarkShowInfos_ = other.mapMarkShowInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallMapMarkInfoNotify Clone()
	{
		return new RecallMapMarkInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecallMapMarkInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecallMapMarkInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!mapMarkShowInfos_.Equals(other.mapMarkShowInfos_))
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
		num ^= ((object)mapMarkShowInfos_).GetHashCode();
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
		mapMarkShowInfos_.WriteTo(ref output, _repeated_mapMarkShowInfos_codec);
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
		num += mapMarkShowInfos_.CalculateSize(_repeated_mapMarkShowInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RecallMapMarkInfoNotify other)
	{
		if (other != null)
		{
			mapMarkShowInfos_.Add((IEnumerable<MapMarkShowInfo>)other.mapMarkShowInfos_);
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
			if (num != 74)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				mapMarkShowInfos_.AddEntriesFrom(ref input, _repeated_mapMarkShowInfos_codec);
			}
		}
	}
}
