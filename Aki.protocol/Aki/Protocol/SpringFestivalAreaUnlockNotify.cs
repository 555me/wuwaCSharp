using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SpringFestivalAreaUnlockNotify)]
public sealed class SpringFestivalAreaUnlockNotify : IMessage<SpringFestivalAreaUnlockNotify>, IMessage, IEquatable<SpringFestivalAreaUnlockNotify>, IDeepCloneable<SpringFestivalAreaUnlockNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 9;

	private int activityId_;

	public const int AreaInfosFieldNumber = 8;

	private static readonly FieldCodec<AreaInfo> _repeated_areaInfos_codec = FieldCodec.ForMessage<AreaInfo>(66u, AreaInfo.Parser);

	private readonly RepeatedField<AreaInfo> areaInfos_ = new RepeatedField<AreaInfo>();

	public const int IsFullLoadFieldNumber = 5;

	private bool isFullLoad_;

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
	public RepeatedField<AreaInfo> AreaInfos => areaInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFullLoad
	{
		get
		{
			return isFullLoad_;
		}
		set
		{
			isFullLoad_ = value;
		}
	}

	public static SpringFestivalAreaUnlockNotify Create()
	{
		return new SpringFestivalAreaUnlockNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalAreaUnlockNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalAreaUnlockNotify(SpringFestivalAreaUnlockNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		areaInfos_ = other.areaInfos_.Clone();
		isFullLoad_ = other.isFullLoad_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalAreaUnlockNotify Clone()
	{
		return new SpringFestivalAreaUnlockNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SpringFestivalAreaUnlockNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SpringFestivalAreaUnlockNotify other)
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
		if (!areaInfos_.Equals(other.areaInfos_))
		{
			return false;
		}
		if (IsFullLoad != other.IsFullLoad)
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
		num ^= ((object)areaInfos_).GetHashCode();
		if (IsFullLoad)
		{
			num ^= IsFullLoad.GetHashCode();
		}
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
		if (IsFullLoad)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsFullLoad);
		}
		areaInfos_.WriteTo(ref output, _repeated_areaInfos_codec);
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ActivityId);
		}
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
		num += areaInfos_.CalculateSize(_repeated_areaInfos_codec);
		if (IsFullLoad)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SpringFestivalAreaUnlockNotify other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			areaInfos_.Add((IEnumerable<AreaInfo>)other.areaInfos_);
			if (other.IsFullLoad)
			{
				IsFullLoad = other.IsFullLoad;
			}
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
			case 40u:
				IsFullLoad = input.ReadBool();
				break;
			case 66u:
				areaInfos_.AddEntriesFrom(ref input, _repeated_areaInfos_codec);
				break;
			case 72u:
				ActivityId = input.ReadInt32();
				break;
			}
		}
	}
}
