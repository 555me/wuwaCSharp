using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SceneFishPointInfo : IMessage<SceneFishPointInfo>, IMessage, IEquatable<SceneFishPointInfo>, IDeepCloneable<SceneFishPointInfo>, IBufferMessage
{
	private static readonly MessageParser<SceneFishPointInfo> _parser = new MessageParser<SceneFishPointInfo>((Func<SceneFishPointInfo>)(() => new SceneFishPointInfo()));

	private UnknownFieldSet _unknownFields;

	public const int FishPointsFieldNumber = 1;

	private static readonly FieldCodec<OneFishPointInfo> _repeated_fishPoints_codec = FieldCodec.ForMessage<OneFishPointInfo>(10u, OneFishPointInfo.Parser);

	private readonly RepeatedField<OneFishPointInfo> fishPoints_ = new RepeatedField<OneFishPointInfo>();

	public const int TempFishPointsFieldNumber = 2;

	private static readonly FieldCodec<TempFishPointInfo> _repeated_tempFishPoints_codec = FieldCodec.ForMessage<TempFishPointInfo>(18u, TempFishPointInfo.Parser);

	private readonly RepeatedField<TempFishPointInfo> tempFishPoints_ = new RepeatedField<TempFishPointInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SceneFishPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OneFishPointInfo> FishPoints => fishPoints_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TempFishPointInfo> TempFishPoints => tempFishPoints_;

	public static SceneFishPointInfo Create()
	{
		return new SceneFishPointInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneFishPointInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneFishPointInfo(SceneFishPointInfo other)
		: this()
	{
		fishPoints_ = other.fishPoints_.Clone();
		tempFishPoints_ = other.tempFishPoints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneFishPointInfo Clone()
	{
		return new SceneFishPointInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneFishPointInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneFishPointInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!fishPoints_.Equals(other.fishPoints_))
		{
			return false;
		}
		if (!tempFishPoints_.Equals(other.tempFishPoints_))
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
		num ^= ((object)fishPoints_).GetHashCode();
		num ^= ((object)tempFishPoints_).GetHashCode();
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
		fishPoints_.WriteTo(ref output, _repeated_fishPoints_codec);
		tempFishPoints_.WriteTo(ref output, _repeated_tempFishPoints_codec);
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
		num += fishPoints_.CalculateSize(_repeated_fishPoints_codec);
		num += tempFishPoints_.CalculateSize(_repeated_tempFishPoints_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneFishPointInfo other)
	{
		if (other != null)
		{
			fishPoints_.Add((IEnumerable<OneFishPointInfo>)other.fishPoints_);
			tempFishPoints_.Add((IEnumerable<TempFishPointInfo>)other.tempFishPoints_);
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
			case 10u:
				fishPoints_.AddEntriesFrom(ref input, _repeated_fishPoints_codec);
				break;
			case 18u:
				tempFishPoints_.AddEntriesFrom(ref input, _repeated_tempFishPoints_codec);
				break;
			}
		}
	}
}
