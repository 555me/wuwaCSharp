using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleMotionListNotify)]
public sealed class RoleMotionListNotify : IMessage<RoleMotionListNotify>, IMessage, IEquatable<RoleMotionListNotify>, IDeepCloneable<RoleMotionListNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MotionListFieldNumber = 12;

	private static readonly FieldCodec<RoleMotion> _repeated_motionList_codec = FieldCodec.ForMessage<RoleMotion>(98u, RoleMotion.Parser);

	private readonly RepeatedField<RoleMotion> motionList_ = new RepeatedField<RoleMotion>();

	public const int RoleConditionInfoMapFieldNumber = 7;

	private static readonly Codec<int, ConditionInfo> _map_roleConditionInfoMap_codec = new Codec<int, ConditionInfo>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<ConditionInfo>(18u, ConditionInfo.Parser), 58u);

	private readonly MapField<int, ConditionInfo> roleConditionInfoMap_ = new MapField<int, ConditionInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleMotion> MotionList => motionList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, ConditionInfo> RoleConditionInfoMap => roleConditionInfoMap_;

	public static RoleMotionListNotify Create()
	{
		return new RoleMotionListNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleMotionListNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleMotionListNotify(RoleMotionListNotify other)
		: this()
	{
		motionList_ = other.motionList_.Clone();
		roleConditionInfoMap_ = other.roleConditionInfoMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleMotionListNotify Clone()
	{
		return new RoleMotionListNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleMotionListNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleMotionListNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!motionList_.Equals(other.motionList_))
		{
			return false;
		}
		if (!RoleConditionInfoMap.Equals(other.RoleConditionInfoMap))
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
		num ^= ((object)motionList_).GetHashCode();
		num ^= ((object)RoleConditionInfoMap).GetHashCode();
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
		roleConditionInfoMap_.WriteTo(ref output, _map_roleConditionInfoMap_codec);
		motionList_.WriteTo(ref output, _repeated_motionList_codec);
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
		num += motionList_.CalculateSize(_repeated_motionList_codec);
		num += roleConditionInfoMap_.CalculateSize(_map_roleConditionInfoMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleMotionListNotify other)
	{
		if (other != null)
		{
			motionList_.Add((IEnumerable<RoleMotion>)other.motionList_);
			roleConditionInfoMap_.MergeFrom((IDictionary<int, ConditionInfo>)other.roleConditionInfoMap_);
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
			case 58u:
				roleConditionInfoMap_.AddEntriesFrom(ref input, _map_roleConditionInfoMap_codec);
				break;
			case 98u:
				motionList_.AddEntriesFrom(ref input, _repeated_motionList_codec);
				break;
			}
		}
	}
}
