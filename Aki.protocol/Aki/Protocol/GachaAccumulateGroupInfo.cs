using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GachaAccumulateGroupInfo : IMessage<GachaAccumulateGroupInfo>, IMessage, IEquatable<GachaAccumulateGroupInfo>, IDeepCloneable<GachaAccumulateGroupInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GroupIdFieldNumber = 1;

	private int groupId_;

	public const int CurGachaNumFieldNumber = 2;

	private int curGachaNum_;

	public const int GachaAccumulateRewardInfosFieldNumber = 3;

	private static readonly FieldCodec<GachaAccumulateRewardInfo> _repeated_gachaAccumulateRewardInfos_codec = FieldCodec.ForMessage<GachaAccumulateRewardInfo>(26u, GachaAccumulateRewardInfo.Parser);

	private readonly RepeatedField<GachaAccumulateRewardInfo> gachaAccumulateRewardInfos_ = new RepeatedField<GachaAccumulateRewardInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GroupId
	{
		get
		{
			return groupId_;
		}
		set
		{
			groupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurGachaNum
	{
		get
		{
			return curGachaNum_;
		}
		set
		{
			curGachaNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GachaAccumulateRewardInfo> GachaAccumulateRewardInfos => gachaAccumulateRewardInfos_;

	public static GachaAccumulateGroupInfo Create()
	{
		return new GachaAccumulateGroupInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaAccumulateGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaAccumulateGroupInfo(GachaAccumulateGroupInfo other)
		: this()
	{
		groupId_ = other.groupId_;
		curGachaNum_ = other.curGachaNum_;
		gachaAccumulateRewardInfos_ = other.gachaAccumulateRewardInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaAccumulateGroupInfo Clone()
	{
		return new GachaAccumulateGroupInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GachaAccumulateGroupInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GachaAccumulateGroupInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GroupId != other.GroupId)
		{
			return false;
		}
		if (CurGachaNum != other.CurGachaNum)
		{
			return false;
		}
		if (!gachaAccumulateRewardInfos_.Equals(other.gachaAccumulateRewardInfos_))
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (CurGachaNum != 0)
		{
			num ^= CurGachaNum.GetHashCode();
		}
		num ^= ((object)gachaAccumulateRewardInfos_).GetHashCode();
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
		if (GroupId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(GroupId);
		}
		if (CurGachaNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurGachaNum);
		}
		gachaAccumulateRewardInfos_.WriteTo(ref output, _repeated_gachaAccumulateRewardInfos_codec);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (CurGachaNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurGachaNum);
		}
		num += gachaAccumulateRewardInfos_.CalculateSize(_repeated_gachaAccumulateRewardInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GachaAccumulateGroupInfo other)
	{
		if (other != null)
		{
			if (other.GroupId != 0)
			{
				GroupId = other.GroupId;
			}
			if (other.CurGachaNum != 0)
			{
				CurGachaNum = other.CurGachaNum;
			}
			gachaAccumulateRewardInfos_.Add((IEnumerable<GachaAccumulateRewardInfo>)other.gachaAccumulateRewardInfos_);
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
				GroupId = input.ReadInt32();
				break;
			case 16u:
				CurGachaNum = input.ReadInt32();
				break;
			case 26u:
				gachaAccumulateRewardInfos_.AddEntriesFrom(ref input, _repeated_gachaAccumulateRewardInfos_codec);
				break;
			}
		}
	}
}
