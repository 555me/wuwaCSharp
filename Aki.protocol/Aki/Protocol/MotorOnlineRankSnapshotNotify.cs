using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorOnlineRankSnapshotNotify)]
public sealed class MotorOnlineRankSnapshotNotify : IMessage<MotorOnlineRankSnapshotNotify>, IMessage, IEquatable<MotorOnlineRankSnapshotNotify>, IDeepCloneable<MotorOnlineRankSnapshotNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 15;

	private int instId_;

	public const int SnapShotVersionFieldNumber = 7;

	private int snapShotVersion_;

	public const int MotorOnlinePlayerInfoListFieldNumber = 8;

	private static readonly FieldCodec<MotorOnlineRankPlayerInfo> _repeated_motorOnlinePlayerInfoList_codec = FieldCodec.ForMessage<MotorOnlineRankPlayerInfo>(66u, MotorOnlineRankPlayerInfo.Parser);

	private readonly RepeatedField<MotorOnlineRankPlayerInfo> motorOnlinePlayerInfoList_ = new RepeatedField<MotorOnlineRankPlayerInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SnapShotVersion
	{
		get
		{
			return snapShotVersion_;
		}
		set
		{
			snapShotVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorOnlineRankPlayerInfo> MotorOnlinePlayerInfoList => motorOnlinePlayerInfoList_;

	public static MotorOnlineRankSnapshotNotify Create()
	{
		return new MotorOnlineRankSnapshotNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOnlineRankSnapshotNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOnlineRankSnapshotNotify(MotorOnlineRankSnapshotNotify other)
		: this()
	{
		instId_ = other.instId_;
		snapShotVersion_ = other.snapShotVersion_;
		motorOnlinePlayerInfoList_ = other.motorOnlinePlayerInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOnlineRankSnapshotNotify Clone()
	{
		return new MotorOnlineRankSnapshotNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorOnlineRankSnapshotNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorOnlineRankSnapshotNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (SnapShotVersion != other.SnapShotVersion)
		{
			return false;
		}
		if (!motorOnlinePlayerInfoList_.Equals(other.motorOnlinePlayerInfoList_))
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (SnapShotVersion != 0)
		{
			num ^= SnapShotVersion.GetHashCode();
		}
		num ^= ((object)motorOnlinePlayerInfoList_).GetHashCode();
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
		if (SnapShotVersion != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(SnapShotVersion);
		}
		motorOnlinePlayerInfoList_.WriteTo(ref output, _repeated_motorOnlinePlayerInfoList_codec);
		if (InstId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(InstId);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (SnapShotVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SnapShotVersion);
		}
		num += motorOnlinePlayerInfoList_.CalculateSize(_repeated_motorOnlinePlayerInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorOnlineRankSnapshotNotify other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.SnapShotVersion != 0)
			{
				SnapShotVersion = other.SnapShotVersion;
			}
			motorOnlinePlayerInfoList_.Add((IEnumerable<MotorOnlineRankPlayerInfo>)other.motorOnlinePlayerInfoList_);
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
			case 56u:
				SnapShotVersion = input.ReadInt32();
				break;
			case 66u:
				motorOnlinePlayerInfoList_.AddEntriesFrom(ref input, _repeated_motorOnlinePlayerInfoList_codec);
				break;
			case 120u:
				InstId = input.ReadInt32();
				break;
			}
		}
	}
}
