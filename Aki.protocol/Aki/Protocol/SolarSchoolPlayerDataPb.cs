using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolPlayerDataPb : IMessage<SolarSchoolPlayerDataPb>, IMessage, IEquatable<SolarSchoolPlayerDataPb>, IDeepCloneable<SolarSchoolPlayerDataPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AttrFieldNumber = 1;

	private static readonly FieldCodec<SolarSchoolAttrPb> _repeated_attr_codec = FieldCodec.ForMessage<SolarSchoolAttrPb>(10u, SolarSchoolAttrPb.Parser);

	private readonly RepeatedField<SolarSchoolAttrPb> attr_ = new RepeatedField<SolarSchoolAttrPb>();

	public const int InfluenceLevelsFieldNumber = 3;

	private static readonly FieldCodec<SolarSchoolInfluenceLevelPb> _repeated_influenceLevels_codec = FieldCodec.ForMessage<SolarSchoolInfluenceLevelPb>(26u, SolarSchoolInfluenceLevelPb.Parser);

	private readonly RepeatedField<SolarSchoolInfluenceLevelPb> influenceLevels_ = new RepeatedField<SolarSchoolInfluenceLevelPb>();

	public const int BehaviorFieldNumber = 4;

	private static readonly FieldCodec<SolarSchoolBehaviorCountPb> _repeated_behavior_codec = FieldCodec.ForMessage<SolarSchoolBehaviorCountPb>(34u, SolarSchoolBehaviorCountPb.Parser);

	private readonly RepeatedField<SolarSchoolBehaviorCountPb> behavior_ = new RepeatedField<SolarSchoolBehaviorCountPb>();

	public const int BuffFieldNumber = 5;

	private static readonly FieldCodec<SolarSchoolIdCountPb> _repeated_buff_codec = FieldCodec.ForMessage<SolarSchoolIdCountPb>(42u, SolarSchoolIdCountPb.Parser);

	private readonly RepeatedField<SolarSchoolIdCountPb> buff_ = new RepeatedField<SolarSchoolIdCountPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolAttrPb> Attr => attr_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolInfluenceLevelPb> InfluenceLevels => influenceLevels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolBehaviorCountPb> Behavior => behavior_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolIdCountPb> Buff => buff_;

	public static SolarSchoolPlayerDataPb Create()
	{
		return new SolarSchoolPlayerDataPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolPlayerDataPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolPlayerDataPb(SolarSchoolPlayerDataPb other)
		: this()
	{
		attr_ = other.attr_.Clone();
		influenceLevels_ = other.influenceLevels_.Clone();
		behavior_ = other.behavior_.Clone();
		buff_ = other.buff_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolPlayerDataPb Clone()
	{
		return new SolarSchoolPlayerDataPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolPlayerDataPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolPlayerDataPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!attr_.Equals(other.attr_))
		{
			return false;
		}
		if (!influenceLevels_.Equals(other.influenceLevels_))
		{
			return false;
		}
		if (!behavior_.Equals(other.behavior_))
		{
			return false;
		}
		if (!buff_.Equals(other.buff_))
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
		num ^= ((object)attr_).GetHashCode();
		num ^= ((object)influenceLevels_).GetHashCode();
		num ^= ((object)behavior_).GetHashCode();
		num ^= ((object)buff_).GetHashCode();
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
		attr_.WriteTo(ref output, _repeated_attr_codec);
		influenceLevels_.WriteTo(ref output, _repeated_influenceLevels_codec);
		behavior_.WriteTo(ref output, _repeated_behavior_codec);
		buff_.WriteTo(ref output, _repeated_buff_codec);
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
		num += attr_.CalculateSize(_repeated_attr_codec);
		num += influenceLevels_.CalculateSize(_repeated_influenceLevels_codec);
		num += behavior_.CalculateSize(_repeated_behavior_codec);
		num += buff_.CalculateSize(_repeated_buff_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolPlayerDataPb other)
	{
		if (other != null)
		{
			attr_.Add((IEnumerable<SolarSchoolAttrPb>)other.attr_);
			influenceLevels_.Add((IEnumerable<SolarSchoolInfluenceLevelPb>)other.influenceLevels_);
			behavior_.Add((IEnumerable<SolarSchoolBehaviorCountPb>)other.behavior_);
			buff_.Add((IEnumerable<SolarSchoolIdCountPb>)other.buff_);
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
				attr_.AddEntriesFrom(ref input, _repeated_attr_codec);
				break;
			case 26u:
				influenceLevels_.AddEntriesFrom(ref input, _repeated_influenceLevels_codec);
				break;
			case 34u:
				behavior_.AddEntriesFrom(ref input, _repeated_behavior_codec);
				break;
			case 42u:
				buff_.AddEntriesFrom(ref input, _repeated_buff_codec);
				break;
			}
		}
	}
}
