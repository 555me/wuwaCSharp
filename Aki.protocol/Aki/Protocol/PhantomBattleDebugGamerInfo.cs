using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleDebugGamerInfo : IMessage<PhantomBattleDebugGamerInfo>, IMessage, IEquatable<PhantomBattleDebugGamerInfo>, IDeepCloneable<PhantomBattleDebugGamerInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleDebugGamerInfo> _parser = new MessageParser<PhantomBattleDebugGamerInfo>((Func<PhantomBattleDebugGamerInfo>)(() => new PhantomBattleDebugGamerInfo()));

	private UnknownFieldSet _unknownFields;

	public const int GamerIndexFieldNumber = 1;

	private int gamerIndex_;

	public const int PhantomBattleDebugFighterInfosFieldNumber = 2;

	private static readonly FieldCodec<PhantomBattleDebugFighterInfo> _repeated_phantomBattleDebugFighterInfos_codec = FieldCodec.ForMessage<PhantomBattleDebugFighterInfo>(18u, PhantomBattleDebugFighterInfo.Parser);

	private readonly RepeatedField<PhantomBattleDebugFighterInfo> phantomBattleDebugFighterInfos_ = new RepeatedField<PhantomBattleDebugFighterInfo>();

	public const int PhantomBattleHandCardInfosFieldNumber = 3;

	private static readonly FieldCodec<PhantomBattleHandCardInfo> _repeated_phantomBattleHandCardInfos_codec = FieldCodec.ForMessage<PhantomBattleHandCardInfo>(26u, PhantomBattleHandCardInfo.Parser);

	private readonly RepeatedField<PhantomBattleHandCardInfo> phantomBattleHandCardInfos_ = new RepeatedField<PhantomBattleHandCardInfo>();

	public const int LibraryCardInfosFieldNumber = 4;

	private static readonly FieldCodec<PhantomBattleHandCardInfo> _repeated_libraryCardInfos_codec = FieldCodec.ForMessage<PhantomBattleHandCardInfo>(34u, PhantomBattleHandCardInfo.Parser);

	private readonly RepeatedField<PhantomBattleHandCardInfo> libraryCardInfos_ = new RepeatedField<PhantomBattleHandCardInfo>();

	public const int PhantomBattleHandDebugCardInfosFieldNumber = 5;

	private static readonly FieldCodec<PhantomBattleDebugCardInfo> _repeated_phantomBattleHandDebugCardInfos_codec = FieldCodec.ForMessage<PhantomBattleDebugCardInfo>(42u, PhantomBattleDebugCardInfo.Parser);

	private readonly RepeatedField<PhantomBattleDebugCardInfo> phantomBattleHandDebugCardInfos_ = new RepeatedField<PhantomBattleDebugCardInfo>();

	public const int LibraryDebugCardInfosFieldNumber = 6;

	private static readonly FieldCodec<PhantomBattleDebugCardInfo> _repeated_libraryDebugCardInfos_codec = FieldCodec.ForMessage<PhantomBattleDebugCardInfo>(50u, PhantomBattleDebugCardInfo.Parser);

	private readonly RepeatedField<PhantomBattleDebugCardInfo> libraryDebugCardInfos_ = new RepeatedField<PhantomBattleDebugCardInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleDebugGamerInfo> Parser => _parser;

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
	public RepeatedField<PhantomBattleDebugFighterInfo> PhantomBattleDebugFighterInfos => phantomBattleDebugFighterInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleHandCardInfo> PhantomBattleHandCardInfos => phantomBattleHandCardInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleHandCardInfo> LibraryCardInfos => libraryCardInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleDebugCardInfo> PhantomBattleHandDebugCardInfos => phantomBattleHandDebugCardInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleDebugCardInfo> LibraryDebugCardInfos => libraryDebugCardInfos_;

	public static PhantomBattleDebugGamerInfo Create()
	{
		return new PhantomBattleDebugGamerInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDebugGamerInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDebugGamerInfo(PhantomBattleDebugGamerInfo other)
		: this()
	{
		gamerIndex_ = other.gamerIndex_;
		phantomBattleDebugFighterInfos_ = other.phantomBattleDebugFighterInfos_.Clone();
		phantomBattleHandCardInfos_ = other.phantomBattleHandCardInfos_.Clone();
		libraryCardInfos_ = other.libraryCardInfos_.Clone();
		phantomBattleHandDebugCardInfos_ = other.phantomBattleHandDebugCardInfos_.Clone();
		libraryDebugCardInfos_ = other.libraryDebugCardInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDebugGamerInfo Clone()
	{
		return new PhantomBattleDebugGamerInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleDebugGamerInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleDebugGamerInfo other)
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
		if (!phantomBattleDebugFighterInfos_.Equals(other.phantomBattleDebugFighterInfos_))
		{
			return false;
		}
		if (!phantomBattleHandCardInfos_.Equals(other.phantomBattleHandCardInfos_))
		{
			return false;
		}
		if (!libraryCardInfos_.Equals(other.libraryCardInfos_))
		{
			return false;
		}
		if (!phantomBattleHandDebugCardInfos_.Equals(other.phantomBattleHandDebugCardInfos_))
		{
			return false;
		}
		if (!libraryDebugCardInfos_.Equals(other.libraryDebugCardInfos_))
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
		num ^= ((object)phantomBattleDebugFighterInfos_).GetHashCode();
		num ^= ((object)phantomBattleHandCardInfos_).GetHashCode();
		num ^= ((object)libraryCardInfos_).GetHashCode();
		num ^= ((object)phantomBattleHandDebugCardInfos_).GetHashCode();
		num ^= ((object)libraryDebugCardInfos_).GetHashCode();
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
		phantomBattleDebugFighterInfos_.WriteTo(ref output, _repeated_phantomBattleDebugFighterInfos_codec);
		phantomBattleHandCardInfos_.WriteTo(ref output, _repeated_phantomBattleHandCardInfos_codec);
		libraryCardInfos_.WriteTo(ref output, _repeated_libraryCardInfos_codec);
		phantomBattleHandDebugCardInfos_.WriteTo(ref output, _repeated_phantomBattleHandDebugCardInfos_codec);
		libraryDebugCardInfos_.WriteTo(ref output, _repeated_libraryDebugCardInfos_codec);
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
		num += phantomBattleDebugFighterInfos_.CalculateSize(_repeated_phantomBattleDebugFighterInfos_codec);
		num += phantomBattleHandCardInfos_.CalculateSize(_repeated_phantomBattleHandCardInfos_codec);
		num += libraryCardInfos_.CalculateSize(_repeated_libraryCardInfos_codec);
		num += phantomBattleHandDebugCardInfos_.CalculateSize(_repeated_phantomBattleHandDebugCardInfos_codec);
		num += libraryDebugCardInfos_.CalculateSize(_repeated_libraryDebugCardInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleDebugGamerInfo other)
	{
		if (other != null)
		{
			if (other.GamerIndex != 0)
			{
				GamerIndex = other.GamerIndex;
			}
			phantomBattleDebugFighterInfos_.Add((IEnumerable<PhantomBattleDebugFighterInfo>)other.phantomBattleDebugFighterInfos_);
			phantomBattleHandCardInfos_.Add((IEnumerable<PhantomBattleHandCardInfo>)other.phantomBattleHandCardInfos_);
			libraryCardInfos_.Add((IEnumerable<PhantomBattleHandCardInfo>)other.libraryCardInfos_);
			phantomBattleHandDebugCardInfos_.Add((IEnumerable<PhantomBattleDebugCardInfo>)other.phantomBattleHandDebugCardInfos_);
			libraryDebugCardInfos_.Add((IEnumerable<PhantomBattleDebugCardInfo>)other.libraryDebugCardInfos_);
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
				phantomBattleDebugFighterInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleDebugFighterInfos_codec);
				break;
			case 26u:
				phantomBattleHandCardInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleHandCardInfos_codec);
				break;
			case 34u:
				libraryCardInfos_.AddEntriesFrom(ref input, _repeated_libraryCardInfos_codec);
				break;
			case 42u:
				phantomBattleHandDebugCardInfos_.AddEntriesFrom(ref input, _repeated_phantomBattleHandDebugCardInfos_codec);
				break;
			case 50u:
				libraryDebugCardInfos_.AddEntriesFrom(ref input, _repeated_libraryDebugCardInfos_codec);
				break;
			}
		}
	}
}
