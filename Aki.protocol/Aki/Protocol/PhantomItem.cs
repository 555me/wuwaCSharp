using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomItem : IMessage<PhantomItem>, IMessage, IEquatable<PhantomItem>, IDeepCloneable<PhantomItem>, IBufferMessage
{
	private static readonly MessageParser<PhantomItem> _parser = new MessageParser<PhantomItem>((Func<PhantomItem>)(() => new PhantomItem()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int IncrIdFieldNumber = 2;

	private int incrId_;

	public const int FuncValueFieldNumber = 3;

	private int funcValue_;

	public const int PhantomLevelFieldNumber = 4;

	private int phantomLevel_;

	public const int PhantomExpFieldNumber = 5;

	private int phantomExp_;

	public const int PhantomMainPropFieldNumber = 6;

	private static readonly FieldCodec<PhantomPropInfo> _repeated_phantomMainProp_codec = FieldCodec.ForMessage<PhantomPropInfo>(50u, PhantomPropInfo.Parser);

	private readonly RepeatedField<PhantomPropInfo> phantomMainProp_ = new RepeatedField<PhantomPropInfo>();

	public const int PhantomSubPropFieldNumber = 7;

	private static readonly FieldCodec<PhantomPropInfo> _repeated_phantomSubProp_codec = FieldCodec.ForMessage<PhantomPropInfo>(58u, PhantomPropInfo.Parser);

	private readonly RepeatedField<PhantomPropInfo> phantomSubProp_ = new RepeatedField<PhantomPropInfo>();

	public const int FetterGroupIdFieldNumber = 8;

	private int fetterGroupId_;

	public const int SkinIdFieldNumber = 9;

	private int skinId_;

	public const int UnAckSubPropFieldNumber = 10;

	private static readonly FieldCodec<PhantomPropInfo> _repeated_unAckSubProp_codec = FieldCodec.ForMessage<PhantomPropInfo>(82u, PhantomPropInfo.Parser);

	private readonly RepeatedField<PhantomPropInfo> unAckSubProp_ = new RepeatedField<PhantomPropInfo>();

	public const int LockPropIndexFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_lockPropIndex_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> lockPropIndex_ = new RepeatedField<int>();

	public const int StackCountFieldNumber = 12;

	private int stackCount_;

	public const int AddTimeFieldNumber = 13;

	private long addTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncrId
	{
		get
		{
			return incrId_;
		}
		set
		{
			incrId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FuncValue
	{
		get
		{
			return funcValue_;
		}
		set
		{
			funcValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomLevel
	{
		get
		{
			return phantomLevel_;
		}
		set
		{
			phantomLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomExp
	{
		get
		{
			return phantomExp_;
		}
		set
		{
			phantomExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomPropInfo> PhantomMainProp => phantomMainProp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomPropInfo> PhantomSubProp => phantomSubProp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FetterGroupId
	{
		get
		{
			return fetterGroupId_;
		}
		set
		{
			fetterGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkinId
	{
		get
		{
			return skinId_;
		}
		set
		{
			skinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomPropInfo> UnAckSubProp => unAckSubProp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LockPropIndex => lockPropIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StackCount
	{
		get
		{
			return stackCount_;
		}
		set
		{
			stackCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AddTime
	{
		get
		{
			return addTime_;
		}
		set
		{
			addTime_ = value;
		}
	}

	public static PhantomItem Create()
	{
		return new PhantomItem();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomItem(PhantomItem other)
		: this()
	{
		id_ = other.id_;
		incrId_ = other.incrId_;
		funcValue_ = other.funcValue_;
		phantomLevel_ = other.phantomLevel_;
		phantomExp_ = other.phantomExp_;
		phantomMainProp_ = other.phantomMainProp_.Clone();
		phantomSubProp_ = other.phantomSubProp_.Clone();
		fetterGroupId_ = other.fetterGroupId_;
		skinId_ = other.skinId_;
		unAckSubProp_ = other.unAckSubProp_.Clone();
		lockPropIndex_ = other.lockPropIndex_.Clone();
		stackCount_ = other.stackCount_;
		addTime_ = other.addTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomItem Clone()
	{
		return new PhantomItem(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (IncrId != other.IncrId)
		{
			return false;
		}
		if (FuncValue != other.FuncValue)
		{
			return false;
		}
		if (PhantomLevel != other.PhantomLevel)
		{
			return false;
		}
		if (PhantomExp != other.PhantomExp)
		{
			return false;
		}
		if (!phantomMainProp_.Equals(other.phantomMainProp_))
		{
			return false;
		}
		if (!phantomSubProp_.Equals(other.phantomSubProp_))
		{
			return false;
		}
		if (FetterGroupId != other.FetterGroupId)
		{
			return false;
		}
		if (SkinId != other.SkinId)
		{
			return false;
		}
		if (!unAckSubProp_.Equals(other.unAckSubProp_))
		{
			return false;
		}
		if (!lockPropIndex_.Equals(other.lockPropIndex_))
		{
			return false;
		}
		if (StackCount != other.StackCount)
		{
			return false;
		}
		if (AddTime != other.AddTime)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (IncrId != 0)
		{
			num ^= IncrId.GetHashCode();
		}
		if (FuncValue != 0)
		{
			num ^= FuncValue.GetHashCode();
		}
		if (PhantomLevel != 0)
		{
			num ^= PhantomLevel.GetHashCode();
		}
		if (PhantomExp != 0)
		{
			num ^= PhantomExp.GetHashCode();
		}
		num ^= ((object)phantomMainProp_).GetHashCode();
		num ^= ((object)phantomSubProp_).GetHashCode();
		if (FetterGroupId != 0)
		{
			num ^= FetterGroupId.GetHashCode();
		}
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		num ^= ((object)unAckSubProp_).GetHashCode();
		num ^= ((object)lockPropIndex_).GetHashCode();
		if (StackCount != 0)
		{
			num ^= StackCount.GetHashCode();
		}
		if (AddTime != 0L)
		{
			num ^= AddTime.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (IncrId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(IncrId);
		}
		if (FuncValue != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(FuncValue);
		}
		if (PhantomLevel != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(PhantomLevel);
		}
		if (PhantomExp != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(PhantomExp);
		}
		phantomMainProp_.WriteTo(ref output, _repeated_phantomMainProp_codec);
		phantomSubProp_.WriteTo(ref output, _repeated_phantomSubProp_codec);
		if (FetterGroupId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(FetterGroupId);
		}
		if (SkinId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(SkinId);
		}
		unAckSubProp_.WriteTo(ref output, _repeated_unAckSubProp_codec);
		lockPropIndex_.WriteTo(ref output, _repeated_lockPropIndex_codec);
		if (StackCount != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(StackCount);
		}
		if (AddTime != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(AddTime);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (IncrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncrId);
		}
		if (FuncValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FuncValue);
		}
		if (PhantomLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomLevel);
		}
		if (PhantomExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomExp);
		}
		num += phantomMainProp_.CalculateSize(_repeated_phantomMainProp_codec);
		num += phantomSubProp_.CalculateSize(_repeated_phantomSubProp_codec);
		if (FetterGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FetterGroupId);
		}
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		num += unAckSubProp_.CalculateSize(_repeated_unAckSubProp_codec);
		num += lockPropIndex_.CalculateSize(_repeated_lockPropIndex_codec);
		if (StackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StackCount);
		}
		if (AddTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AddTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomItem other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.IncrId != 0)
			{
				IncrId = other.IncrId;
			}
			if (other.FuncValue != 0)
			{
				FuncValue = other.FuncValue;
			}
			if (other.PhantomLevel != 0)
			{
				PhantomLevel = other.PhantomLevel;
			}
			if (other.PhantomExp != 0)
			{
				PhantomExp = other.PhantomExp;
			}
			phantomMainProp_.Add((IEnumerable<PhantomPropInfo>)other.phantomMainProp_);
			phantomSubProp_.Add((IEnumerable<PhantomPropInfo>)other.phantomSubProp_);
			if (other.FetterGroupId != 0)
			{
				FetterGroupId = other.FetterGroupId;
			}
			if (other.SkinId != 0)
			{
				SkinId = other.SkinId;
			}
			unAckSubProp_.Add((IEnumerable<PhantomPropInfo>)other.unAckSubProp_);
			lockPropIndex_.Add((IEnumerable<int>)other.lockPropIndex_);
			if (other.StackCount != 0)
			{
				StackCount = other.StackCount;
			}
			if (other.AddTime != 0L)
			{
				AddTime = other.AddTime;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				IncrId = input.ReadInt32();
				break;
			case 24u:
				FuncValue = input.ReadInt32();
				break;
			case 32u:
				PhantomLevel = input.ReadInt32();
				break;
			case 40u:
				PhantomExp = input.ReadInt32();
				break;
			case 50u:
				phantomMainProp_.AddEntriesFrom(ref input, _repeated_phantomMainProp_codec);
				break;
			case 58u:
				phantomSubProp_.AddEntriesFrom(ref input, _repeated_phantomSubProp_codec);
				break;
			case 64u:
				FetterGroupId = input.ReadInt32();
				break;
			case 72u:
				SkinId = input.ReadInt32();
				break;
			case 82u:
				unAckSubProp_.AddEntriesFrom(ref input, _repeated_unAckSubProp_codec);
				break;
			case 88u:
			case 90u:
				lockPropIndex_.AddEntriesFrom(ref input, _repeated_lockPropIndex_codec);
				break;
			case 96u:
				StackCount = input.ReadInt32();
				break;
			case 104u:
				AddTime = input.ReadInt64();
				break;
			}
		}
	}
}
