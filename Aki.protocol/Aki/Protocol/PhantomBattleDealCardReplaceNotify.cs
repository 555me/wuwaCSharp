using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleDealCardReplaceNotify)]
public sealed class PhantomBattleDealCardReplaceNotify : IMessage<PhantomBattleDealCardReplaceNotify>, IMessage, IEquatable<PhantomBattleDealCardReplaceNotify>, IDeepCloneable<PhantomBattleDealCardReplaceNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleHandCardInfosFieldNumber = 13;

	private static readonly FieldCodec<PhantomBattleHandCardInfo> _repeated_phantomBattleHandCardInfos_codec = FieldCodec.ForMessage<PhantomBattleHandCardInfo>(106u, PhantomBattleHandCardInfo.Parser);

	private readonly RepeatedField<PhantomBattleHandCardInfo> phantomBattleHandCardInfos_ = new RepeatedField<PhantomBattleHandCardInfo>();

	public const int ReplaceNumFieldNumber = 12;

	private int replaceNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleHandCardInfo> PhantomBattleHandCardInfos => phantomBattleHandCardInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReplaceNum
	{
		get
		{
			return replaceNum_;
		}
		set
		{
			replaceNum_ = value;
		}
	}

	public static PhantomBattleDealCardReplaceNotify Create()
	{
		return new PhantomBattleDealCardReplaceNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDealCardReplaceNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDealCardReplaceNotify(PhantomBattleDealCardReplaceNotify other)
		: this()
	{
		phantomBattleHandCardInfos_ = other.phantomBattleHandCardInfos_.Clone();
		replaceNum_ = other.replaceNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDealCardReplaceNotify Clone()
	{
		return new PhantomBattleDealCardReplaceNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleDealCardReplaceNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleDealCardReplaceNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantomBattleHandCardInfos_.Equals(other.phantomBattleHandCardInfos_))
		{
			return false;
		}
		if (ReplaceNum != other.ReplaceNum)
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
		num ^= ((object)phantomBattleHandCardInfos_).GetHashCode();
		if (ReplaceNum != 0)
		{
			num ^= ReplaceNum.GetHashCode();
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
		if (ReplaceNum != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ReplaceNum);
		}
		phantomBattleHandCardInfos_.WriteTo(ref output, _repeated_phantomBattleHandCardInfos_codec);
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
		num += phantomBattleHandCardInfos_.CalculateSize(_repeated_phantomBattleHandCardInfos_codec);
		if (ReplaceNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplaceNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleDealCardReplaceNotify other)
	{
		if (other != null)
		{
			phantomBattleHandCardInfos_.Add((IEnumerable<PhantomBattleHandCardInfo>)other.phantomBattleHandCardInfos_);
			if (other.ReplaceNum != 0)
			{
				ReplaceNum = other.ReplaceNum;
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
			case 96u:
				ReplaceNum = input.ReadInt32();
				break;
			case 106u:
				phantomBattleHandCardInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleHandCardInfos_codec);
				break;
			}
		}
	}
}
