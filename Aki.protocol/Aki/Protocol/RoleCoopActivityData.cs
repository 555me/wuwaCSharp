using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleCoopActivityData : IMessage<RoleCoopActivityData>, IMessage, IEquatable<RoleCoopActivityData>, IDeepCloneable<RoleCoopActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CoopRoleInfosFieldNumber = 2;

	private static readonly FieldCodec<CoopRoleInfo> _repeated_coopRoleInfos_codec = FieldCodec.ForMessage<CoopRoleInfo>(18u, CoopRoleInfo.Parser);

	private readonly RepeatedField<CoopRoleInfo> coopRoleInfos_ = new RepeatedField<CoopRoleInfo>();

	public const int RewardGetListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_rewardGetList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> rewardGetList_ = new RepeatedField<int>();

	public const int CoopTaskCompleteInfosFieldNumber = 4;

	private static readonly FieldCodec<CoopTaskCompleteInfo> _repeated_coopTaskCompleteInfos_codec = FieldCodec.ForMessage<CoopTaskCompleteInfo>(34u, CoopTaskCompleteInfo.Parser);

	private readonly RepeatedField<CoopTaskCompleteInfo> coopTaskCompleteInfos_ = new RepeatedField<CoopTaskCompleteInfo>();

	public const int PreCompleteIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_preCompleteIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> preCompleteIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CoopRoleInfo> CoopRoleInfos => coopRoleInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardGetList => rewardGetList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CoopTaskCompleteInfo> CoopTaskCompleteInfos => coopTaskCompleteInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PreCompleteIds => preCompleteIds_;

	public static RoleCoopActivityData Create()
	{
		return new RoleCoopActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleCoopActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleCoopActivityData(RoleCoopActivityData other)
		: this()
	{
		coopRoleInfos_ = other.coopRoleInfos_.Clone();
		rewardGetList_ = other.rewardGetList_.Clone();
		coopTaskCompleteInfos_ = other.coopTaskCompleteInfos_.Clone();
		preCompleteIds_ = other.preCompleteIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleCoopActivityData Clone()
	{
		return new RoleCoopActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleCoopActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleCoopActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!coopRoleInfos_.Equals(other.coopRoleInfos_))
		{
			return false;
		}
		if (!rewardGetList_.Equals(other.rewardGetList_))
		{
			return false;
		}
		if (!coopTaskCompleteInfos_.Equals(other.coopTaskCompleteInfos_))
		{
			return false;
		}
		if (!preCompleteIds_.Equals(other.preCompleteIds_))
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
		num ^= ((object)coopRoleInfos_).GetHashCode();
		num ^= ((object)rewardGetList_).GetHashCode();
		num ^= ((object)coopTaskCompleteInfos_).GetHashCode();
		num ^= ((object)preCompleteIds_).GetHashCode();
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
		coopRoleInfos_.WriteTo(ref output, _repeated_coopRoleInfos_codec);
		rewardGetList_.WriteTo(ref output, _repeated_rewardGetList_codec);
		coopTaskCompleteInfos_.WriteTo(ref output, _repeated_coopTaskCompleteInfos_codec);
		preCompleteIds_.WriteTo(ref output, _repeated_preCompleteIds_codec);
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
		num += coopRoleInfos_.CalculateSize(_repeated_coopRoleInfos_codec);
		num += rewardGetList_.CalculateSize(_repeated_rewardGetList_codec);
		num += coopTaskCompleteInfos_.CalculateSize(_repeated_coopTaskCompleteInfos_codec);
		num += preCompleteIds_.CalculateSize(_repeated_preCompleteIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleCoopActivityData other)
	{
		if (other != null)
		{
			coopRoleInfos_.Add((IEnumerable<CoopRoleInfo>)other.coopRoleInfos_);
			rewardGetList_.Add((IEnumerable<int>)other.rewardGetList_);
			coopTaskCompleteInfos_.Add((IEnumerable<CoopTaskCompleteInfo>)other.coopTaskCompleteInfos_);
			preCompleteIds_.Add((IEnumerable<int>)other.preCompleteIds_);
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
			case 18u:
				coopRoleInfos_.AddEntriesFrom(ref input, _repeated_coopRoleInfos_codec);
				break;
			case 24u:
			case 26u:
				rewardGetList_.AddEntriesFrom(ref input, _repeated_rewardGetList_codec);
				break;
			case 34u:
				coopTaskCompleteInfos_.AddEntriesFrom(ref input, _repeated_coopTaskCompleteInfos_codec);
				break;
			case 40u:
			case 42u:
				preCompleteIds_.AddEntriesFrom(ref input, _repeated_preCompleteIds_codec);
				break;
			}
		}
	}
}
