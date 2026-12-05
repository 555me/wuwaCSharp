using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DangoBrawlItemGiveCoinNotify)]
public sealed class DangoBrawlItemGiveCoinNotify : IMessage<DangoBrawlItemGiveCoinNotify>, IMessage, IEquatable<DangoBrawlItemGiveCoinNotify>, IDeepCloneable<DangoBrawlItemGiveCoinNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InfosFieldNumber = 2;

	private static readonly FieldCodec<DangoBrawlItemGiveCoinInfo> _repeated_infos_codec = FieldCodec.ForMessage<DangoBrawlItemGiveCoinInfo>(18u, DangoBrawlItemGiveCoinInfo.Parser);

	private readonly RepeatedField<DangoBrawlItemGiveCoinInfo> infos_ = new RepeatedField<DangoBrawlItemGiveCoinInfo>();

	public const int CoinFieldNumber = 14;

	private int coin_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DangoBrawlItemGiveCoinInfo> Infos => infos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Coin
	{
		get
		{
			return coin_;
		}
		set
		{
			coin_ = value;
		}
	}

	public static DangoBrawlItemGiveCoinNotify Create()
	{
		return new DangoBrawlItemGiveCoinNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlItemGiveCoinNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlItemGiveCoinNotify(DangoBrawlItemGiveCoinNotify other)
		: this()
	{
		infos_ = other.infos_.Clone();
		coin_ = other.coin_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlItemGiveCoinNotify Clone()
	{
		return new DangoBrawlItemGiveCoinNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlItemGiveCoinNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlItemGiveCoinNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!infos_.Equals(other.infos_))
		{
			return false;
		}
		if (Coin != other.Coin)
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
		num ^= ((object)infos_).GetHashCode();
		if (Coin != 0)
		{
			num ^= Coin.GetHashCode();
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
		infos_.WriteTo(ref output, _repeated_infos_codec);
		if (Coin != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(Coin);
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
		num += infos_.CalculateSize(_repeated_infos_codec);
		if (Coin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Coin);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlItemGiveCoinNotify other)
	{
		if (other != null)
		{
			infos_.Add((IEnumerable<DangoBrawlItemGiveCoinInfo>)other.infos_);
			if (other.Coin != 0)
			{
				Coin = other.Coin;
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
			case 18u:
				infos_.AddEntriesFrom(ref input, _repeated_infos_codec);
				break;
			case 112u:
				Coin = input.ReadInt32();
				break;
			}
		}
	}
}
