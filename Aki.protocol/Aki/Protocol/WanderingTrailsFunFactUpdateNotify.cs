using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WanderingTrailsFunFactUpdateNotify)]
public sealed class WanderingTrailsFunFactUpdateNotify : IMessage<WanderingTrailsFunFactUpdateNotify>, IMessage, IEquatable<WanderingTrailsFunFactUpdateNotify>, IDeepCloneable<WanderingTrailsFunFactUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FunFactsFieldNumber = 8;

	private static readonly FieldCodec<WanderingTrailsFunFactInfo> _repeated_funFacts_codec = FieldCodec.ForMessage<WanderingTrailsFunFactInfo>(66u, WanderingTrailsFunFactInfo.Parser);

	private readonly RepeatedField<WanderingTrailsFunFactInfo> funFacts_ = new RepeatedField<WanderingTrailsFunFactInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WanderingTrailsFunFactInfo> FunFacts => funFacts_;

	public static WanderingTrailsFunFactUpdateNotify Create()
	{
		return new WanderingTrailsFunFactUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsFunFactUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsFunFactUpdateNotify(WanderingTrailsFunFactUpdateNotify other)
		: this()
	{
		funFacts_ = other.funFacts_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WanderingTrailsFunFactUpdateNotify Clone()
	{
		return new WanderingTrailsFunFactUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WanderingTrailsFunFactUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WanderingTrailsFunFactUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!funFacts_.Equals(other.funFacts_))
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
		num ^= ((object)funFacts_).GetHashCode();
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
		funFacts_.WriteTo(ref output, _repeated_funFacts_codec);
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
		num += funFacts_.CalculateSize(_repeated_funFacts_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WanderingTrailsFunFactUpdateNotify other)
	{
		if (other != null)
		{
			funFacts_.Add((IEnumerable<WanderingTrailsFunFactInfo>)other.funFacts_);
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
			if (num != 66)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				funFacts_.AddEntriesFrom(ref input, _repeated_funFacts_codec);
			}
		}
	}
}
