using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GatherActivityInfo : IMessage<GatherActivityInfo>, IMessage, IEquatable<GatherActivityInfo>, IDeepCloneable<GatherActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GatherTaskDoneInfoFieldNumber = 1;

	private static readonly FieldCodec<GatherTaskDoneInfo> _repeated_gatherTaskDoneInfo_codec = FieldCodec.ForMessage<GatherTaskDoneInfo>(10u, Aki.Protocol.GatherTaskDoneInfo.Parser);

	private readonly RepeatedField<GatherTaskDoneInfo> gatherTaskDoneInfo_ = new RepeatedField<GatherTaskDoneInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GatherTaskDoneInfo> GatherTaskDoneInfo => gatherTaskDoneInfo_;

	public static GatherActivityInfo Create()
	{
		return new GatherActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GatherActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GatherActivityInfo(GatherActivityInfo other)
		: this()
	{
		gatherTaskDoneInfo_ = other.gatherTaskDoneInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GatherActivityInfo Clone()
	{
		return new GatherActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GatherActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GatherActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!gatherTaskDoneInfo_.Equals(other.gatherTaskDoneInfo_))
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
		num ^= ((object)gatherTaskDoneInfo_).GetHashCode();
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
		gatherTaskDoneInfo_.WriteTo(ref output, _repeated_gatherTaskDoneInfo_codec);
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
		num += gatherTaskDoneInfo_.CalculateSize(_repeated_gatherTaskDoneInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GatherActivityInfo other)
	{
		if (other != null)
		{
			gatherTaskDoneInfo_.Add((IEnumerable<GatherTaskDoneInfo>)other.gatherTaskDoneInfo_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				gatherTaskDoneInfo_.AddEntriesFrom(ref input, _repeated_gatherTaskDoneInfo_codec);
			}
		}
	}
}
