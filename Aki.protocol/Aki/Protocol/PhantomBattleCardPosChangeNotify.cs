using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleCardPosChangeNotify)]
public sealed class PhantomBattleCardPosChangeNotify : IMessage<PhantomBattleCardPosChangeNotify>, IMessage, IEquatable<PhantomBattleCardPosChangeNotify>, IDeepCloneable<PhantomBattleCardPosChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GamerIndexFieldNumber = 8;

	private int gamerIndex_;

	public const int ChangeInfoFieldNumber = 1;

	private static readonly FieldCodec<PhantomBattleCardPosChangeInfo> _repeated_changeInfo_codec = FieldCodec.ForMessage<PhantomBattleCardPosChangeInfo>(10u, PhantomBattleCardPosChangeInfo.Parser);

	private readonly RepeatedField<PhantomBattleCardPosChangeInfo> changeInfo_ = new RepeatedField<PhantomBattleCardPosChangeInfo>();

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
	public RepeatedField<PhantomBattleCardPosChangeInfo> ChangeInfo => changeInfo_;

	public static PhantomBattleCardPosChangeNotify Create()
	{
		return new PhantomBattleCardPosChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardPosChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardPosChangeNotify(PhantomBattleCardPosChangeNotify other)
		: this()
	{
		gamerIndex_ = other.gamerIndex_;
		changeInfo_ = other.changeInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardPosChangeNotify Clone()
	{
		return new PhantomBattleCardPosChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardPosChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardPosChangeNotify other)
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
		if (!changeInfo_.Equals(other.changeInfo_))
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
		num ^= ((object)changeInfo_).GetHashCode();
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
		changeInfo_.WriteTo(ref output, _repeated_changeInfo_codec);
		if (GamerIndex != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(GamerIndex);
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
		num += changeInfo_.CalculateSize(_repeated_changeInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCardPosChangeNotify other)
	{
		if (other != null)
		{
			if (other.GamerIndex != 0)
			{
				GamerIndex = other.GamerIndex;
			}
			changeInfo_.Add((IEnumerable<PhantomBattleCardPosChangeInfo>)other.changeInfo_);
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
				changeInfo_.AddEntriesFrom(ref input, _repeated_changeInfo_codec);
				break;
			case 64u:
				GamerIndex = input.ReadInt32();
				break;
			}
		}
	}
}
