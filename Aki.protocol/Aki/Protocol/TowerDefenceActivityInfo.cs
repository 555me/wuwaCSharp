using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TowerDefenceActivityInfo : IMessage<TowerDefenceActivityInfo>, IMessage, IEquatable<TowerDefenceActivityInfo>, IDeepCloneable<TowerDefenceActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstanceInfosFieldNumber = 1;

	private static readonly FieldCodec<TowerDefenceInstanceInfo> _repeated_instanceInfos_codec = FieldCodec.ForMessage<TowerDefenceInstanceInfo>(10u, TowerDefenceInstanceInfo.Parser);

	private readonly RepeatedField<TowerDefenceInstanceInfo> instanceInfos_ = new RepeatedField<TowerDefenceInstanceInfo>();

	public const int RewardedScoreIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_rewardedScoreIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> rewardedScoreIds_ = new RepeatedField<int>();

	public const int TotalScoreFieldNumber = 3;

	private int totalScore_;

	public const int ShowNameFieldNumber = 4;

	private bool showName_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TowerDefenceInstanceInfo> InstanceInfos => instanceInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardedScoreIds => rewardedScoreIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalScore
	{
		get
		{
			return totalScore_;
		}
		set
		{
			totalScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ShowName
	{
		get
		{
			return showName_;
		}
		set
		{
			showName_ = value;
		}
	}

	public static TowerDefenceActivityInfo Create()
	{
		return new TowerDefenceActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceActivityInfo(TowerDefenceActivityInfo other)
		: this()
	{
		instanceInfos_ = other.instanceInfos_.Clone();
		rewardedScoreIds_ = other.rewardedScoreIds_.Clone();
		totalScore_ = other.totalScore_;
		showName_ = other.showName_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceActivityInfo Clone()
	{
		return new TowerDefenceActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerDefenceActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerDefenceActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!instanceInfos_.Equals(other.instanceInfos_))
		{
			return false;
		}
		if (!rewardedScoreIds_.Equals(other.rewardedScoreIds_))
		{
			return false;
		}
		if (TotalScore != other.TotalScore)
		{
			return false;
		}
		if (ShowName != other.ShowName)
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
		num ^= ((object)instanceInfos_).GetHashCode();
		num ^= ((object)rewardedScoreIds_).GetHashCode();
		if (TotalScore != 0)
		{
			num ^= TotalScore.GetHashCode();
		}
		if (ShowName)
		{
			num ^= ShowName.GetHashCode();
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
		instanceInfos_.WriteTo(ref output, _repeated_instanceInfos_codec);
		rewardedScoreIds_.WriteTo(ref output, _repeated_rewardedScoreIds_codec);
		if (TotalScore != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TotalScore);
		}
		if (ShowName)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(ShowName);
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
		num += instanceInfos_.CalculateSize(_repeated_instanceInfos_codec);
		num += rewardedScoreIds_.CalculateSize(_repeated_rewardedScoreIds_codec);
		if (TotalScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalScore);
		}
		if (ShowName)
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
	public void MergeFrom(TowerDefenceActivityInfo other)
	{
		if (other != null)
		{
			instanceInfos_.Add((IEnumerable<TowerDefenceInstanceInfo>)other.instanceInfos_);
			rewardedScoreIds_.Add((IEnumerable<int>)other.rewardedScoreIds_);
			if (other.TotalScore != 0)
			{
				TotalScore = other.TotalScore;
			}
			if (other.ShowName)
			{
				ShowName = other.ShowName;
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
			case 10u:
				instanceInfos_.AddEntriesFrom(ref input, _repeated_instanceInfos_codec);
				break;
			case 16u:
			case 18u:
				rewardedScoreIds_.AddEntriesFrom(ref input, _repeated_rewardedScoreIds_codec);
				break;
			case 24u:
				TotalScore = input.ReadInt32();
				break;
			case 32u:
				ShowName = input.ReadBool();
				break;
			}
		}
	}
}
