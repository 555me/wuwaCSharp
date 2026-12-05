using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SlashAndTowerLevelPlayNotify)]
public sealed class SlashAndTowerLevelPlayNotify : IMessage<SlashAndTowerLevelPlayNotify>, IMessage, IEquatable<SlashAndTowerLevelPlayNotify>, IDeepCloneable<SlashAndTowerLevelPlayNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SlashLevelPlayInfosFieldNumber = 14;

	private static readonly FieldCodec<SlashLevelPlayInfo> _repeated_slashLevelPlayInfos_codec = FieldCodec.ForMessage<SlashLevelPlayInfo>(114u, SlashLevelPlayInfo.Parser);

	private readonly RepeatedField<SlashLevelPlayInfo> slashLevelPlayInfos_ = new RepeatedField<SlashLevelPlayInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SlashLevelPlayInfo> SlashLevelPlayInfos => slashLevelPlayInfos_;

	public static SlashAndTowerLevelPlayNotify Create()
	{
		return new SlashAndTowerLevelPlayNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashAndTowerLevelPlayNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashAndTowerLevelPlayNotify(SlashAndTowerLevelPlayNotify other)
		: this()
	{
		slashLevelPlayInfos_ = other.slashLevelPlayInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashAndTowerLevelPlayNotify Clone()
	{
		return new SlashAndTowerLevelPlayNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SlashAndTowerLevelPlayNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SlashAndTowerLevelPlayNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!slashLevelPlayInfos_.Equals(other.slashLevelPlayInfos_))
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
		num ^= ((object)slashLevelPlayInfos_).GetHashCode();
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
		slashLevelPlayInfos_.WriteTo(ref output, _repeated_slashLevelPlayInfos_codec);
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
		num += slashLevelPlayInfos_.CalculateSize(_repeated_slashLevelPlayInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SlashAndTowerLevelPlayNotify other)
	{
		if (other != null)
		{
			slashLevelPlayInfos_.Add((IEnumerable<SlashLevelPlayInfo>)other.slashLevelPlayInfos_);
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
				slashLevelPlayInfos_.AddEntriesFrom(ref input, _repeated_slashLevelPlayInfos_codec);
			}
		}
	}
}
