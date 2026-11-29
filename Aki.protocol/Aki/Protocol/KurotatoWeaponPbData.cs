using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KurotatoWeaponPbData : IMessage<KurotatoWeaponPbData>, IMessage, IEquatable<KurotatoWeaponPbData>, IDeepCloneable<KurotatoWeaponPbData>, IBufferMessage
{
	private static readonly MessageParser<KurotatoWeaponPbData> _parser = new MessageParser<KurotatoWeaponPbData>((Func<KurotatoWeaponPbData>)(() => new KurotatoWeaponPbData()));

	private UnknownFieldSet _unknownFields;

	public const int WeaponIdFieldNumber = 1;

	private int weaponId_;

	public const int IncIdFieldNumber = 2;

	private int incId_;

	public const int PreWaveDealtDamageFieldNumber = 3;

	private int preWaveDealtDamage_;

	public const int SellPriceFieldNumber = 4;

	private int sellPrice_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KurotatoWeaponPbData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponId
	{
		get
		{
			return weaponId_;
		}
		set
		{
			weaponId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PreWaveDealtDamage
	{
		get
		{
			return preWaveDealtDamage_;
		}
		set
		{
			preWaveDealtDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SellPrice
	{
		get
		{
			return sellPrice_;
		}
		set
		{
			sellPrice_ = value;
		}
	}

	public static KurotatoWeaponPbData Create()
	{
		return new KurotatoWeaponPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoWeaponPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoWeaponPbData(KurotatoWeaponPbData other)
		: this()
	{
		weaponId_ = other.weaponId_;
		incId_ = other.incId_;
		preWaveDealtDamage_ = other.preWaveDealtDamage_;
		sellPrice_ = other.sellPrice_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoWeaponPbData Clone()
	{
		return new KurotatoWeaponPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoWeaponPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoWeaponPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WeaponId != other.WeaponId)
		{
			return false;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (PreWaveDealtDamage != other.PreWaveDealtDamage)
		{
			return false;
		}
		if (SellPrice != other.SellPrice)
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
		if (WeaponId != 0)
		{
			num ^= WeaponId.GetHashCode();
		}
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (PreWaveDealtDamage != 0)
		{
			num ^= PreWaveDealtDamage.GetHashCode();
		}
		if (SellPrice != 0)
		{
			num ^= SellPrice.GetHashCode();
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
		if (WeaponId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WeaponId);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(IncId);
		}
		if (PreWaveDealtDamage != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PreWaveDealtDamage);
		}
		if (SellPrice != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(SellPrice);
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
		if (WeaponId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponId);
		}
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (PreWaveDealtDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreWaveDealtDamage);
		}
		if (SellPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SellPrice);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoWeaponPbData other)
	{
		if (other != null)
		{
			if (other.WeaponId != 0)
			{
				WeaponId = other.WeaponId;
			}
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			if (other.PreWaveDealtDamage != 0)
			{
				PreWaveDealtDamage = other.PreWaveDealtDamage;
			}
			if (other.SellPrice != 0)
			{
				SellPrice = other.SellPrice;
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
				WeaponId = input.ReadInt32();
				break;
			case 16u:
				IncId = input.ReadInt32();
				break;
			case 24u:
				PreWaveDealtDamage = input.ReadInt32();
				break;
			case 32u:
				SellPrice = input.ReadInt32();
				break;
			}
		}
	}
}
