using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ThemeCelebration : IMessage<ThemeCelebration>, IMessage, IEquatable<ThemeCelebration>, IDeepCloneable<ThemeCelebration>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PersonalRewardIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_personalRewardIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> personalRewardIds_ = new RepeatedField<int>();

	public const int WorldRewardIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_worldRewardIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> worldRewardIds_ = new RepeatedField<int>();

	public const int SubActivityTimesFieldNumber = 3;

	private static readonly FieldCodec<SubActivityBeginTime> _repeated_subActivityTimes_codec = FieldCodec.ForMessage<SubActivityBeginTime>(26u, SubActivityBeginTime.Parser);

	private readonly RepeatedField<SubActivityBeginTime> subActivityTimes_ = new RepeatedField<SubActivityBeginTime>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PersonalRewardIds => personalRewardIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> WorldRewardIds => worldRewardIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SubActivityBeginTime> SubActivityTimes => subActivityTimes_;

	public static ThemeCelebration Create()
	{
		return new ThemeCelebration();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ThemeCelebration()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ThemeCelebration(ThemeCelebration other)
		: this()
	{
		personalRewardIds_ = other.personalRewardIds_.Clone();
		worldRewardIds_ = other.worldRewardIds_.Clone();
		subActivityTimes_ = other.subActivityTimes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ThemeCelebration Clone()
	{
		return new ThemeCelebration(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ThemeCelebration);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ThemeCelebration other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!personalRewardIds_.Equals(other.personalRewardIds_))
		{
			return false;
		}
		if (!worldRewardIds_.Equals(other.worldRewardIds_))
		{
			return false;
		}
		if (!subActivityTimes_.Equals(other.subActivityTimes_))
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
		num ^= ((object)personalRewardIds_).GetHashCode();
		num ^= ((object)worldRewardIds_).GetHashCode();
		num ^= ((object)subActivityTimes_).GetHashCode();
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
		personalRewardIds_.WriteTo(ref output, _repeated_personalRewardIds_codec);
		worldRewardIds_.WriteTo(ref output, _repeated_worldRewardIds_codec);
		subActivityTimes_.WriteTo(ref output, _repeated_subActivityTimes_codec);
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
		num += personalRewardIds_.CalculateSize(_repeated_personalRewardIds_codec);
		num += worldRewardIds_.CalculateSize(_repeated_worldRewardIds_codec);
		num += subActivityTimes_.CalculateSize(_repeated_subActivityTimes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ThemeCelebration other)
	{
		if (other != null)
		{
			personalRewardIds_.Add((IEnumerable<int>)other.personalRewardIds_);
			worldRewardIds_.Add((IEnumerable<int>)other.worldRewardIds_);
			subActivityTimes_.Add((IEnumerable<SubActivityBeginTime>)other.subActivityTimes_);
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
				personalRewardIds_.AddEntriesFrom(ref input, _repeated_personalRewardIds_codec);
				break;
			case 16u:
			case 18u:
				worldRewardIds_.AddEntriesFrom(ref input, _repeated_worldRewardIds_codec);
				break;
			case 26u:
				subActivityTimes_.AddEntriesFrom(ref input, _repeated_subActivityTimes_codec);
				break;
			}
		}
	}
}
