using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Ai;

[NetMessage(EMessageId.AiBlackboardCdNotify)]
public sealed class AiBlackboardCdNotify : IMessage<AiBlackboardCdNotify>, IMessage, IEquatable<AiBlackboardCdNotify>, IDeepCloneable<AiBlackboardCdNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AiBlackboardCdDelFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_aiBlackboardCdDel_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> aiBlackboardCdDel_ = new RepeatedField<int>();

	public const int AiBlackboardCdModifyFieldNumber = 12;

	private static readonly FieldCodec<Int2Long> _repeated_aiBlackboardCdModify_codec = FieldCodec.ForMessage<Int2Long>(98u, Int2Long.Parser);

	private readonly RepeatedField<Int2Long> aiBlackboardCdModify_ = new RepeatedField<Int2Long>();

	public const int AiBlackboardCdCompleteFieldNumber = 6;

	private static readonly FieldCodec<Int2Bool> _repeated_aiBlackboardCdComplete_codec = FieldCodec.ForMessage<Int2Bool>(50u, Int2Bool.Parser);

	private readonly RepeatedField<Int2Bool> aiBlackboardCdComplete_ = new RepeatedField<Int2Bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AiBlackboardCdDel => aiBlackboardCdDel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Int2Long> AiBlackboardCdModify => aiBlackboardCdModify_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Int2Bool> AiBlackboardCdComplete => aiBlackboardCdComplete_;

	public static AiBlackboardCdNotify Create()
	{
		return new AiBlackboardCdNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiBlackboardCdNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiBlackboardCdNotify(AiBlackboardCdNotify other)
		: this()
	{
		aiBlackboardCdDel_ = other.aiBlackboardCdDel_.Clone();
		aiBlackboardCdModify_ = other.aiBlackboardCdModify_.Clone();
		aiBlackboardCdComplete_ = other.aiBlackboardCdComplete_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiBlackboardCdNotify Clone()
	{
		return new AiBlackboardCdNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AiBlackboardCdNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AiBlackboardCdNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!aiBlackboardCdDel_.Equals(other.aiBlackboardCdDel_))
		{
			return false;
		}
		if (!aiBlackboardCdModify_.Equals(other.aiBlackboardCdModify_))
		{
			return false;
		}
		if (!aiBlackboardCdComplete_.Equals(other.aiBlackboardCdComplete_))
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
		num ^= ((object)aiBlackboardCdDel_).GetHashCode();
		num ^= ((object)aiBlackboardCdModify_).GetHashCode();
		num ^= ((object)aiBlackboardCdComplete_).GetHashCode();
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
		aiBlackboardCdComplete_.WriteTo(ref output, _repeated_aiBlackboardCdComplete_codec);
		aiBlackboardCdModify_.WriteTo(ref output, _repeated_aiBlackboardCdModify_codec);
		aiBlackboardCdDel_.WriteTo(ref output, _repeated_aiBlackboardCdDel_codec);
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
		num += aiBlackboardCdDel_.CalculateSize(_repeated_aiBlackboardCdDel_codec);
		num += aiBlackboardCdModify_.CalculateSize(_repeated_aiBlackboardCdModify_codec);
		num += aiBlackboardCdComplete_.CalculateSize(_repeated_aiBlackboardCdComplete_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AiBlackboardCdNotify other)
	{
		if (other != null)
		{
			aiBlackboardCdDel_.Add((IEnumerable<int>)other.aiBlackboardCdDel_);
			aiBlackboardCdModify_.Add((IEnumerable<Int2Long>)other.aiBlackboardCdModify_);
			aiBlackboardCdComplete_.Add((IEnumerable<Int2Bool>)other.aiBlackboardCdComplete_);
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
			case 50u:
				aiBlackboardCdComplete_.AddEntriesFrom(ref input, _repeated_aiBlackboardCdComplete_codec);
				break;
			case 98u:
				aiBlackboardCdModify_.AddEntriesFrom(ref input, _repeated_aiBlackboardCdModify_codec);
				break;
			case 112u:
			case 114u:
				aiBlackboardCdDel_.AddEntriesFrom(ref input, _repeated_aiBlackboardCdDel_codec);
				break;
			}
		}
	}
}
