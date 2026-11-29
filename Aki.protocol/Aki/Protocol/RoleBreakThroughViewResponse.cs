using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleBreakThroughViewResponse)]
public sealed class RoleBreakThroughViewResponse : IMessage<RoleBreakThroughViewResponse>, IMessage, IEquatable<RoleBreakThroughViewResponse>, IDeepCloneable<RoleBreakThroughViewResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 10;

	private ErrorCode code_;

	public const int LevelLimitFieldNumber = 13;

	private int levelLimit_;

	public const int UnLockSkillIdFieldNumber = 9;

	private int unLockSkillId_;

	public const int CostListFieldNumber = 11;

	private static readonly FieldCodec<ArrayIntInt> _repeated_costList_codec = FieldCodec.ForMessage<ArrayIntInt>(90u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> costList_ = new RepeatedField<ArrayIntInt>();

	public const int RewardListFieldNumber = 1;

	private static readonly FieldCodec<ArrayIntInt> _repeated_rewardList_codec = FieldCodec.ForMessage<ArrayIntInt>(10u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> rewardList_ = new RepeatedField<ArrayIntInt>();

	public const int FinalPropFieldNumber = 4;

	private static readonly FieldCodec<ArrayIntDouble> _repeated_finalProp_codec = FieldCodec.ForMessage<ArrayIntDouble>(34u, ArrayIntDouble.Parser);

	private readonly RepeatedField<ArrayIntDouble> finalProp_ = new RepeatedField<ArrayIntDouble>();

	public const int IsConditionFinishFieldNumber = 15;

	private bool isConditionFinish_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelLimit
	{
		get
		{
			return levelLimit_;
		}
		set
		{
			levelLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnLockSkillId
	{
		get
		{
			return unLockSkillId_;
		}
		set
		{
			unLockSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntInt> CostList => costList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntInt> RewardList => rewardList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntDouble> FinalProp => finalProp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsConditionFinish
	{
		get
		{
			return isConditionFinish_;
		}
		set
		{
			isConditionFinish_ = value;
		}
	}

	public static RoleBreakThroughViewResponse Create()
	{
		return new RoleBreakThroughViewResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleBreakThroughViewResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleBreakThroughViewResponse(RoleBreakThroughViewResponse other)
		: this()
	{
		code_ = other.code_;
		levelLimit_ = other.levelLimit_;
		unLockSkillId_ = other.unLockSkillId_;
		costList_ = other.costList_.Clone();
		rewardList_ = other.rewardList_.Clone();
		finalProp_ = other.finalProp_.Clone();
		isConditionFinish_ = other.isConditionFinish_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleBreakThroughViewResponse Clone()
	{
		return new RoleBreakThroughViewResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleBreakThroughViewResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleBreakThroughViewResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (LevelLimit != other.LevelLimit)
		{
			return false;
		}
		if (UnLockSkillId != other.UnLockSkillId)
		{
			return false;
		}
		if (!costList_.Equals(other.costList_))
		{
			return false;
		}
		if (!rewardList_.Equals(other.rewardList_))
		{
			return false;
		}
		if (!finalProp_.Equals(other.finalProp_))
		{
			return false;
		}
		if (IsConditionFinish != other.IsConditionFinish)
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		if (LevelLimit != 0)
		{
			num ^= LevelLimit.GetHashCode();
		}
		if (UnLockSkillId != 0)
		{
			num ^= UnLockSkillId.GetHashCode();
		}
		num ^= ((object)costList_).GetHashCode();
		num ^= ((object)rewardList_).GetHashCode();
		num ^= ((object)finalProp_).GetHashCode();
		if (IsConditionFinish)
		{
			num ^= IsConditionFinish.GetHashCode();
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
		rewardList_.WriteTo(ref output, _repeated_rewardList_codec);
		finalProp_.WriteTo(ref output, _repeated_finalProp_codec);
		if (UnLockSkillId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(UnLockSkillId);
		}
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)Code);
		}
		costList_.WriteTo(ref output, _repeated_costList_codec);
		if (LevelLimit != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(LevelLimit);
		}
		if (IsConditionFinish)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(IsConditionFinish);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (LevelLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelLimit);
		}
		if (UnLockSkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnLockSkillId);
		}
		num += costList_.CalculateSize(_repeated_costList_codec);
		num += rewardList_.CalculateSize(_repeated_rewardList_codec);
		num += finalProp_.CalculateSize(_repeated_finalProp_codec);
		if (IsConditionFinish)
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
	public void MergeFrom(RoleBreakThroughViewResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.LevelLimit != 0)
			{
				LevelLimit = other.LevelLimit;
			}
			if (other.UnLockSkillId != 0)
			{
				UnLockSkillId = other.UnLockSkillId;
			}
			costList_.Add((IEnumerable<ArrayIntInt>)other.costList_);
			rewardList_.Add((IEnumerable<ArrayIntInt>)other.rewardList_);
			finalProp_.Add((IEnumerable<ArrayIntDouble>)other.finalProp_);
			if (other.IsConditionFinish)
			{
				IsConditionFinish = other.IsConditionFinish;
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
				rewardList_.AddEntriesFrom(ref input, _repeated_rewardList_codec);
				break;
			case 34u:
				finalProp_.AddEntriesFrom(ref input, _repeated_finalProp_codec);
				break;
			case 72u:
				UnLockSkillId = input.ReadInt32();
				break;
			case 80u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 90u:
				costList_.AddEntriesFrom(ref input, _repeated_costList_codec);
				break;
			case 104u:
				LevelLimit = input.ReadInt32();
				break;
			case 120u:
				IsConditionFinish = input.ReadBool();
				break;
			}
		}
	}
}
