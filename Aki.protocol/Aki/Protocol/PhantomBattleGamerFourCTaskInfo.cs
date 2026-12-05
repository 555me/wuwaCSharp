using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleGamerFourCTaskInfo : IMessage<PhantomBattleGamerFourCTaskInfo>, IMessage, IEquatable<PhantomBattleGamerFourCTaskInfo>, IDeepCloneable<PhantomBattleGamerFourCTaskInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleGamerFourCTaskInfo> _parser = new MessageParser<PhantomBattleGamerFourCTaskInfo>((Func<PhantomBattleGamerFourCTaskInfo>)(() => new PhantomBattleGamerFourCTaskInfo()));

	private UnknownFieldSet _unknownFields;

	public const int GamerIndexFieldNumber = 1;

	private int gamerIndex_;

	public const int PhantomBattleFourTaskInfosFieldNumber = 2;

	private static readonly FieldCodec<PhantomBattleFourTaskInfo> _repeated_phantomBattleFourTaskInfos_codec = FieldCodec.ForMessage<PhantomBattleFourTaskInfo>(18u, PhantomBattleFourTaskInfo.Parser);

	private readonly RepeatedField<PhantomBattleFourTaskInfo> phantomBattleFourTaskInfos_ = new RepeatedField<PhantomBattleFourTaskInfo>();

	public const int IsFinishFieldNumber = 3;

	private bool isFinish_;

	public const int CardConfIdFieldNumber = 4;

	private int cardConfId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleGamerFourCTaskInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GamerIndex
	{
		get
		{
			return gamerIndex_;
		}
		set
		{
			gamerIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleFourTaskInfo> PhantomBattleFourTaskInfos => phantomBattleFourTaskInfos_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardConfId
	{
		get
		{
			return cardConfId_;
		}
		set
		{
			cardConfId_ = value;
		}
	}

	public static PhantomBattleGamerFourCTaskInfo Create()
	{
		return new PhantomBattleGamerFourCTaskInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleGamerFourCTaskInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleGamerFourCTaskInfo(PhantomBattleGamerFourCTaskInfo other)
		: this()
	{
		gamerIndex_ = other.gamerIndex_;
		phantomBattleFourTaskInfos_ = other.phantomBattleFourTaskInfos_.Clone();
		isFinish_ = other.isFinish_;
		cardConfId_ = other.cardConfId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleGamerFourCTaskInfo Clone()
	{
		return new PhantomBattleGamerFourCTaskInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleGamerFourCTaskInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleGamerFourCTaskInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GamerIndex != other.GamerIndex)
		{
			return false;
		}
		if (!phantomBattleFourTaskInfos_.Equals(other.phantomBattleFourTaskInfos_))
		{
			return false;
		}
		if (IsFinish != other.IsFinish)
		{
			return false;
		}
		if (CardConfId != other.CardConfId)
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
		if (GamerIndex != 0)
		{
			num ^= GamerIndex.GetHashCode();
		}
		num ^= ((object)phantomBattleFourTaskInfos_).GetHashCode();
		if (IsFinish)
		{
			num ^= IsFinish.GetHashCode();
		}
		if (CardConfId != 0)
		{
			num ^= CardConfId.GetHashCode();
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
		if (GamerIndex != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(GamerIndex);
		}
		phantomBattleFourTaskInfos_.WriteTo(ref output, _repeated_phantomBattleFourTaskInfos_codec);
		if (IsFinish)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsFinish);
		}
		if (CardConfId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CardConfId);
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
		if (GamerIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GamerIndex);
		}
		num += phantomBattleFourTaskInfos_.CalculateSize(_repeated_phantomBattleFourTaskInfos_codec);
		if (IsFinish)
		{
			num += 2;
		}
		if (CardConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardConfId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleGamerFourCTaskInfo other)
	{
		if (other != null)
		{
			if (other.GamerIndex != 0)
			{
				GamerIndex = other.GamerIndex;
			}
			phantomBattleFourTaskInfos_.Add((IEnumerable<PhantomBattleFourTaskInfo>)other.phantomBattleFourTaskInfos_);
			if (other.IsFinish)
			{
				IsFinish = other.IsFinish;
			}
			if (other.CardConfId != 0)
			{
				CardConfId = other.CardConfId;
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
				GamerIndex = input.ReadInt32();
				break;
			case 18u:
				phantomBattleFourTaskInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleFourTaskInfos_codec);
				break;
			case 24u:
				IsFinish = input.ReadBool();
				break;
			case 32u:
				CardConfId = input.ReadInt32();
				break;
			}
		}
	}
}
