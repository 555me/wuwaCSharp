using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InstLevelPlayStateRsp : IMessage<InstLevelPlayStateRsp>, IMessage, IEquatable<InstLevelPlayStateRsp>, IDeepCloneable<InstLevelPlayStateRsp>, IBufferMessage
{
	private static readonly MessageParser<InstLevelPlayStateRsp> _parser = new MessageParser<InstLevelPlayStateRsp>((Func<InstLevelPlayStateRsp>)(() => new InstLevelPlayStateRsp()));

	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 1;

	private int instId_;

	public const int LevelPlayStateDictFieldNumber = 2;

	private static readonly Codec<int, int> _map_levelPlayStateDict_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<int, int> levelPlayStateDict_ = new MapField<int, int>();

	public const int CompleteNumberDictFieldNumber = 3;

	private static readonly Codec<int, int> _map_completeNumberDict_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<int, int> completeNumberDict_ = new MapField<int, int>();

	public const int HideDictFieldNumber = 4;

	private static readonly Codec<int, bool> _map_hideDict_codec = new Codec<int, bool>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForBool(16u, false), 34u);

	private readonly MapField<int, bool> hideDict_ = new MapField<int, bool>();

	public const int HideGroupInfoDictFieldNumber = 5;

	private static readonly Codec<int, string> _map_hideGroupInfoDict_codec = new Codec<int, string>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForString(18u, ""), 42u);

	private readonly MapField<int, string> hideGroupInfoDict_ = new MapField<int, string>();

	public const int IsUnlockDictFieldNumber = 6;

	private static readonly Codec<int, bool> _map_isUnlockDict_codec = new Codec<int, bool>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForBool(16u, false), 50u);

	private readonly MapField<int, bool> isUnlockDict_ = new MapField<int, bool>();

	public const int GainRewardInfoDictFieldNumber = 7;

	private static readonly Codec<int, LevelPlayGainRewardInfo> _map_gainRewardInfoDict_codec = new Codec<int, LevelPlayGainRewardInfo>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<LevelPlayGainRewardInfo>(18u, LevelPlayGainRewardInfo.Parser), 58u);

	private readonly MapField<int, LevelPlayGainRewardInfo> gainRewardInfoDict_ = new MapField<int, LevelPlayGainRewardInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<InstLevelPlayStateRsp> Parser => _parser;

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
	public MapField<int, int> LevelPlayStateDict => levelPlayStateDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> CompleteNumberDict => completeNumberDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, bool> HideDict => hideDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, string> HideGroupInfoDict => hideGroupInfoDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, bool> IsUnlockDict => isUnlockDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, LevelPlayGainRewardInfo> GainRewardInfoDict => gainRewardInfoDict_;

	public static InstLevelPlayStateRsp Create()
	{
		return new InstLevelPlayStateRsp();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstLevelPlayStateRsp()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstLevelPlayStateRsp(InstLevelPlayStateRsp other)
		: this()
	{
		instId_ = other.instId_;
		levelPlayStateDict_ = other.levelPlayStateDict_.Clone();
		completeNumberDict_ = other.completeNumberDict_.Clone();
		hideDict_ = other.hideDict_.Clone();
		hideGroupInfoDict_ = other.hideGroupInfoDict_.Clone();
		isUnlockDict_ = other.isUnlockDict_.Clone();
		gainRewardInfoDict_ = other.gainRewardInfoDict_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstLevelPlayStateRsp Clone()
	{
		return new InstLevelPlayStateRsp(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InstLevelPlayStateRsp);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InstLevelPlayStateRsp other)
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
		if (!LevelPlayStateDict.Equals(other.LevelPlayStateDict))
		{
			return false;
		}
		if (!CompleteNumberDict.Equals(other.CompleteNumberDict))
		{
			return false;
		}
		if (!HideDict.Equals(other.HideDict))
		{
			return false;
		}
		if (!HideGroupInfoDict.Equals(other.HideGroupInfoDict))
		{
			return false;
		}
		if (!IsUnlockDict.Equals(other.IsUnlockDict))
		{
			return false;
		}
		if (!GainRewardInfoDict.Equals(other.GainRewardInfoDict))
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
		num ^= ((object)LevelPlayStateDict).GetHashCode();
		num ^= ((object)CompleteNumberDict).GetHashCode();
		num ^= ((object)HideDict).GetHashCode();
		num ^= ((object)HideGroupInfoDict).GetHashCode();
		num ^= ((object)IsUnlockDict).GetHashCode();
		num ^= ((object)GainRewardInfoDict).GetHashCode();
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(InstId);
		}
		levelPlayStateDict_.WriteTo(ref output, _map_levelPlayStateDict_codec);
		completeNumberDict_.WriteTo(ref output, _map_completeNumberDict_codec);
		hideDict_.WriteTo(ref output, _map_hideDict_codec);
		hideGroupInfoDict_.WriteTo(ref output, _map_hideGroupInfoDict_codec);
		isUnlockDict_.WriteTo(ref output, _map_isUnlockDict_codec);
		gainRewardInfoDict_.WriteTo(ref output, _map_gainRewardInfoDict_codec);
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
		num += levelPlayStateDict_.CalculateSize(_map_levelPlayStateDict_codec);
		num += completeNumberDict_.CalculateSize(_map_completeNumberDict_codec);
		num += hideDict_.CalculateSize(_map_hideDict_codec);
		num += hideGroupInfoDict_.CalculateSize(_map_hideGroupInfoDict_codec);
		num += isUnlockDict_.CalculateSize(_map_isUnlockDict_codec);
		num += gainRewardInfoDict_.CalculateSize(_map_gainRewardInfoDict_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InstLevelPlayStateRsp other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			levelPlayStateDict_.MergeFrom((IDictionary<int, int>)other.levelPlayStateDict_);
			completeNumberDict_.MergeFrom((IDictionary<int, int>)other.completeNumberDict_);
			hideDict_.MergeFrom((IDictionary<int, bool>)other.hideDict_);
			hideGroupInfoDict_.MergeFrom((IDictionary<int, string>)other.hideGroupInfoDict_);
			isUnlockDict_.MergeFrom((IDictionary<int, bool>)other.isUnlockDict_);
			gainRewardInfoDict_.MergeFrom((IDictionary<int, LevelPlayGainRewardInfo>)other.gainRewardInfoDict_);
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
				InstId = input.ReadInt32();
				break;
			case 18u:
				levelPlayStateDict_.AddEntriesFrom(ref input, _map_levelPlayStateDict_codec);
				break;
			case 26u:
				completeNumberDict_.AddEntriesFrom(ref input, _map_completeNumberDict_codec);
				break;
			case 34u:
				hideDict_.AddEntriesFrom(ref input, _map_hideDict_codec);
				break;
			case 42u:
				hideGroupInfoDict_.AddEntriesFrom(ref input, _map_hideGroupInfoDict_codec);
				break;
			case 50u:
				isUnlockDict_.AddEntriesFrom(ref input, _map_isUnlockDict_codec);
				break;
			case 58u:
				gainRewardInfoDict_.AddEntriesFrom(ref input, _map_gainRewardInfoDict_codec);
				break;
			}
		}
	}
}
