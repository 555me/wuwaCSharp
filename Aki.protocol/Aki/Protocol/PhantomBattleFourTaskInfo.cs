using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleFourTaskInfo : IMessage<PhantomBattleFourTaskInfo>, IMessage, IEquatable<PhantomBattleFourTaskInfo>, IDeepCloneable<PhantomBattleFourTaskInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleFourTaskInfo> _parser = new MessageParser<PhantomBattleFourTaskInfo>((Func<PhantomBattleFourTaskInfo>)(() => new PhantomBattleFourTaskInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ConditionIdFieldNumber = 1;

	private int conditionId_;

	public const int CurProgressFieldNumber = 2;

	private int curProgress_;

	public const int TargetProgressFieldNumber = 3;

	private int targetProgress_;

	public const int IsFinishFieldNumber = 4;

	private bool isFinish_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleFourTaskInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConditionId
	{
		get
		{
			return conditionId_;
		}
		set
		{
			conditionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurProgress
	{
		get
		{
			return curProgress_;
		}
		set
		{
			curProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetProgress
	{
		get
		{
			return targetProgress_;
		}
		set
		{
			targetProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFinish
	{
		get
		{
			return isFinish_;
		}
		set
		{
			isFinish_ = value;
		}
	}

	public static PhantomBattleFourTaskInfo Create()
	{
		return new PhantomBattleFourTaskInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFourTaskInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFourTaskInfo(PhantomBattleFourTaskInfo other)
		: this()
	{
		conditionId_ = other.conditionId_;
		curProgress_ = other.curProgress_;
		targetProgress_ = other.targetProgress_;
		isFinish_ = other.isFinish_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFourTaskInfo Clone()
	{
		return new PhantomBattleFourTaskInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleFourTaskInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleFourTaskInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConditionId != other.ConditionId)
		{
			return false;
		}
		if (CurProgress != other.CurProgress)
		{
			return false;
		}
		if (TargetProgress != other.TargetProgress)
		{
			return false;
		}
		if (IsFinish != other.IsFinish)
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
		if (ConditionId != 0)
		{
			num ^= ConditionId.GetHashCode();
		}
		if (CurProgress != 0)
		{
			num ^= CurProgress.GetHashCode();
		}
		if (TargetProgress != 0)
		{
			num ^= TargetProgress.GetHashCode();
		}
		if (IsFinish)
		{
			num ^= IsFinish.GetHashCode();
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
		if (ConditionId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConditionId);
		}
		if (CurProgress != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurProgress);
		}
		if (TargetProgress != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TargetProgress);
		}
		if (IsFinish)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsFinish);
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
		if (ConditionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConditionId);
		}
		if (CurProgress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurProgress);
		}
		if (TargetProgress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetProgress);
		}
		if (IsFinish)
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
	public void MergeFrom(PhantomBattleFourTaskInfo other)
	{
		if (other != null)
		{
			if (other.ConditionId != 0)
			{
				ConditionId = other.ConditionId;
			}
			if (other.CurProgress != 0)
			{
				CurProgress = other.CurProgress;
			}
			if (other.TargetProgress != 0)
			{
				TargetProgress = other.TargetProgress;
			}
			if (other.IsFinish)
			{
				IsFinish = other.IsFinish;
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
			case 8u:
				ConditionId = input.ReadInt32();
				break;
			case 16u:
				CurProgress = input.ReadInt32();
				break;
			case 24u:
				TargetProgress = input.ReadInt32();
				break;
			case 32u:
				IsFinish = input.ReadBool();
				break;
			}
		}
	}
}
