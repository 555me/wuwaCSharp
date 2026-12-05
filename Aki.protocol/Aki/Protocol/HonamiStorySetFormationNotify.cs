using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStorySetFormationNotify)]
public sealed class HonamiStorySetFormationNotify : IMessage<HonamiStorySetFormationNotify>, IMessage, IEquatable<HonamiStorySetFormationNotify>, IDeepCloneable<HonamiStorySetFormationNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EquipRackFieldNumber = 11;

	private HonamiStoryBagInfo equipRack_;

	public const int HonamiStoryRackInfosFieldNumber = 15;

	private static readonly FieldCodec<HonamiStoryRackInfo> _repeated_honamiStoryRackInfos_codec = FieldCodec.ForMessage<HonamiStoryRackInfo>(122u, HonamiStoryRackInfo.Parser);

	private readonly RepeatedField<HonamiStoryRackInfo> honamiStoryRackInfos_ = new RepeatedField<HonamiStoryRackInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagInfo EquipRack
	{
		get
		{
			return equipRack_;
		}
		set
		{
			equipRack_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HonamiStoryRackInfo> HonamiStoryRackInfos => honamiStoryRackInfos_;

	public static HonamiStorySetFormationNotify Create()
	{
		return new HonamiStorySetFormationNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStorySetFormationNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStorySetFormationNotify(HonamiStorySetFormationNotify other)
		: this()
	{
		equipRack_ = ((other.equipRack_ != null) ? other.equipRack_.Clone() : null);
		honamiStoryRackInfos_ = other.honamiStoryRackInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStorySetFormationNotify Clone()
	{
		return new HonamiStorySetFormationNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStorySetFormationNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStorySetFormationNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(EquipRack, other.EquipRack))
		{
			return false;
		}
		if (!honamiStoryRackInfos_.Equals(other.honamiStoryRackInfos_))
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
		if (equipRack_ != null)
		{
			num ^= EquipRack.GetHashCode();
		}
		num ^= ((object)honamiStoryRackInfos_).GetHashCode();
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
		if (equipRack_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)EquipRack);
		}
		honamiStoryRackInfos_.WriteTo(ref output, _repeated_honamiStoryRackInfos_codec);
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
		if (equipRack_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EquipRack);
		}
		num += honamiStoryRackInfos_.CalculateSize(_repeated_honamiStoryRackInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStorySetFormationNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.equipRack_ != null)
		{
			if (equipRack_ == null)
			{
				EquipRack = new HonamiStoryBagInfo();
			}
			EquipRack.MergeFrom(other.EquipRack);
		}
		honamiStoryRackInfos_.Add((IEnumerable<HonamiStoryRackInfo>)other.honamiStoryRackInfos_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 90u:
				if (equipRack_ == null)
				{
					EquipRack = new HonamiStoryBagInfo();
				}
				input.ReadMessage((IMessage)(object)EquipRack);
				break;
			case 122u:
				honamiStoryRackInfos_.AddEntriesFrom(ref input, _repeated_honamiStoryRackInfos_codec);
				break;
			}
		}
	}
}
