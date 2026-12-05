using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhotoFightActivityPb : IMessage<PhotoFightActivityPb>, IMessage, IEquatable<PhotoFightActivityPb>, IDeepCloneable<PhotoFightActivityPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int PhotoFightLevelGroupInfoFieldNumber = 2;

	private static readonly FieldCodec<PhotoFightLevelGroupPb> _repeated_photoFightLevelGroupInfo_codec = FieldCodec.ForMessage<PhotoFightLevelGroupPb>(18u, PhotoFightLevelGroupPb.Parser);

	private readonly RepeatedField<PhotoFightLevelGroupPb> photoFightLevelGroupInfo_ = new RepeatedField<PhotoFightLevelGroupPb>();

	public const int TargetsFieldNumber = 4;

	private static readonly FieldCodec<PhotoFightTargetPb> _repeated_targets_codec = FieldCodec.ForMessage<PhotoFightTargetPb>(34u, PhotoFightTargetPb.Parser);

	private readonly RepeatedField<PhotoFightTargetPb> targets_ = new RepeatedField<PhotoFightTargetPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhotoFightLevelGroupPb> PhotoFightLevelGroupInfo => photoFightLevelGroupInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhotoFightTargetPb> Targets => targets_;

	public static PhotoFightActivityPb Create()
	{
		return new PhotoFightActivityPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoFightActivityPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoFightActivityPb(PhotoFightActivityPb other)
		: this()
	{
		activityId_ = other.activityId_;
		photoFightLevelGroupInfo_ = other.photoFightLevelGroupInfo_.Clone();
		targets_ = other.targets_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoFightActivityPb Clone()
	{
		return new PhotoFightActivityPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhotoFightActivityPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhotoFightActivityPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!photoFightLevelGroupInfo_.Equals(other.photoFightLevelGroupInfo_))
		{
			return false;
		}
		if (!targets_.Equals(other.targets_))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= ((object)photoFightLevelGroupInfo_).GetHashCode();
		num ^= ((object)targets_).GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ActivityId);
		}
		photoFightLevelGroupInfo_.WriteTo(ref output, _repeated_photoFightLevelGroupInfo_codec);
		targets_.WriteTo(ref output, _repeated_targets_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += photoFightLevelGroupInfo_.CalculateSize(_repeated_photoFightLevelGroupInfo_codec);
		num += targets_.CalculateSize(_repeated_targets_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhotoFightActivityPb other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			photoFightLevelGroupInfo_.Add((IEnumerable<PhotoFightLevelGroupPb>)other.photoFightLevelGroupInfo_);
			targets_.Add((IEnumerable<PhotoFightTargetPb>)other.targets_);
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
				ActivityId = input.ReadInt32();
				break;
			case 18u:
				photoFightLevelGroupInfo_.AddEntriesFrom(ref input, _repeated_photoFightLevelGroupInfo_codec);
				break;
			case 34u:
				targets_.AddEntriesFrom(ref input, _repeated_targets_codec);
				break;
			}
		}
	}
}
