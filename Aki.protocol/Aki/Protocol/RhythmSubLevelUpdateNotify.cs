using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RhythmSubLevelUpdateNotify)]
public sealed class RhythmSubLevelUpdateNotify : IMessage<RhythmSubLevelUpdateNotify>, IMessage, IEquatable<RhythmSubLevelUpdateNotify>, IDeepCloneable<RhythmSubLevelUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UpdateSubLevelPbFieldNumber = 14;

	private static readonly FieldCodec<RhythmSubLevelPb> _repeated_updateSubLevelPb_codec = FieldCodec.ForMessage<RhythmSubLevelPb>(114u, RhythmSubLevelPb.Parser);

	private readonly RepeatedField<RhythmSubLevelPb> updateSubLevelPb_ = new RepeatedField<RhythmSubLevelPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RhythmSubLevelPb> UpdateSubLevelPb => updateSubLevelPb_;

	public static RhythmSubLevelUpdateNotify Create()
	{
		return new RhythmSubLevelUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmSubLevelUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmSubLevelUpdateNotify(RhythmSubLevelUpdateNotify other)
		: this()
	{
		updateSubLevelPb_ = other.updateSubLevelPb_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmSubLevelUpdateNotify Clone()
	{
		return new RhythmSubLevelUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RhythmSubLevelUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RhythmSubLevelUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!updateSubLevelPb_.Equals(other.updateSubLevelPb_))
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
		num ^= ((object)updateSubLevelPb_).GetHashCode();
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
		updateSubLevelPb_.WriteTo(ref output, _repeated_updateSubLevelPb_codec);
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
		num += updateSubLevelPb_.CalculateSize(_repeated_updateSubLevelPb_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RhythmSubLevelUpdateNotify other)
	{
		if (other != null)
		{
			updateSubLevelPb_.Add((IEnumerable<RhythmSubLevelPb>)other.updateSubLevelPb_);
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
			if (num != 114)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				updateSubLevelPb_.AddEntriesFrom(ref input, _repeated_updateSubLevelPb_codec);
			}
		}
	}
}
