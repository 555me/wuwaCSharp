using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SubmitItemInfoNotify)]
public sealed class SubmitItemInfoNotify : IMessage<SubmitItemInfoNotify>, IMessage, IEquatable<SubmitItemInfoNotify>, IDeepCloneable<SubmitItemInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GatherTaskSubmitInfosFieldNumber = 10;

	private static readonly FieldCodec<GatherTaskSubmitInfo> _repeated_gatherTaskSubmitInfos_codec = FieldCodec.ForMessage<GatherTaskSubmitInfo>(82u, GatherTaskSubmitInfo.Parser);

	private readonly RepeatedField<GatherTaskSubmitInfo> gatherTaskSubmitInfos_ = new RepeatedField<GatherTaskSubmitInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GatherTaskSubmitInfo> GatherTaskSubmitInfos => gatherTaskSubmitInfos_;

	public static SubmitItemInfoNotify Create()
	{
		return new SubmitItemInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SubmitItemInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SubmitItemInfoNotify(SubmitItemInfoNotify other)
		: this()
	{
		gatherTaskSubmitInfos_ = other.gatherTaskSubmitInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SubmitItemInfoNotify Clone()
	{
		return new SubmitItemInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SubmitItemInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SubmitItemInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!gatherTaskSubmitInfos_.Equals(other.gatherTaskSubmitInfos_))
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
		num ^= ((object)gatherTaskSubmitInfos_).GetHashCode();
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
		gatherTaskSubmitInfos_.WriteTo(ref output, _repeated_gatherTaskSubmitInfos_codec);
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
		num += gatherTaskSubmitInfos_.CalculateSize(_repeated_gatherTaskSubmitInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SubmitItemInfoNotify other)
	{
		if (other != null)
		{
			gatherTaskSubmitInfos_.Add((IEnumerable<GatherTaskSubmitInfo>)other.gatherTaskSubmitInfos_);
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
				gatherTaskSubmitInfos_.AddEntriesFrom(ref input, _repeated_gatherTaskSubmitInfos_codec);
			}
		}
	}
}
