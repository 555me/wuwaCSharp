using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomCollectActivity : IMessage<PhantomCollectActivity>, IMessage, IEquatable<PhantomCollectActivity>, IDeepCloneable<PhantomCollectActivity>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomCollectRewardsFieldNumber = 1;

	private static readonly FieldCodec<PhantomCollectReward> _repeated_phantomCollectRewards_codec = FieldCodec.ForMessage<PhantomCollectReward>(10u, PhantomCollectReward.Parser);

	private readonly RepeatedField<PhantomCollectReward> phantomCollectRewards_ = new RepeatedField<PhantomCollectReward>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomCollectReward> PhantomCollectRewards => phantomCollectRewards_;

	public static PhantomCollectActivity Create()
	{
		return new PhantomCollectActivity();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomCollectActivity()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomCollectActivity(PhantomCollectActivity other)
		: this()
	{
		phantomCollectRewards_ = other.phantomCollectRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomCollectActivity Clone()
	{
		return new PhantomCollectActivity(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomCollectActivity);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomCollectActivity other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantomCollectRewards_.Equals(other.phantomCollectRewards_))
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
		num ^= ((object)phantomCollectRewards_).GetHashCode();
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
		phantomCollectRewards_.WriteTo(ref output, _repeated_phantomCollectRewards_codec);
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
		num += phantomCollectRewards_.CalculateSize(_repeated_phantomCollectRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomCollectActivity other)
	{
		if (other != null)
		{
			phantomCollectRewards_.Add((IEnumerable<PhantomCollectReward>)other.phantomCollectRewards_);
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
				phantomCollectRewards_.AddEntriesFrom(ref input, _repeated_phantomCollectRewards_codec);
			}
		}
	}
}
