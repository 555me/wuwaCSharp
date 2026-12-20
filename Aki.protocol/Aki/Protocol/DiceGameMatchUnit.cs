using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchUnit : IMessage<DiceGameMatchUnit>, IMessage, IEquatable<DiceGameMatchUnit>, IDeepCloneable<DiceGameMatchUnit>, IBufferMessage
{
	public enum TypeInfoOneofCase
	{
		None = 0,
		PlayerInfo = 6,
		DiceInfo = 7,
		BadgeInfo = 8,
		WeatherInfo = 9
	}

	private static readonly MessageParser<DiceGameMatchUnit> _parser = new MessageParser<DiceGameMatchUnit>((Func<DiceGameMatchUnit>)(() => new DiceGameMatchUnit()));

	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 1;

	private int incId_;

	public const int TypeFieldNumber = 2;

	private DiceGameMatchUnitType type_;

	public const int ConfIdFieldNumber = 3;

	private int confId_;

	public const int OwnerIncIdFieldNumber = 4;

	private int ownerIncId_;

	public const int EffectsFieldNumber = 5;

	private static readonly FieldCodec<DiceGameMatchEffect> _repeated_effects_codec = FieldCodec.ForMessage<DiceGameMatchEffect>(42u, DiceGameMatchEffect.Parser);

	private readonly RepeatedField<DiceGameMatchEffect> effects_ = new RepeatedField<DiceGameMatchEffect>();

	public const int PlayerInfoFieldNumber = 6;

	public const int DiceInfoFieldNumber = 7;

	public const int BadgeInfoFieldNumber = 8;

	public const int WeatherInfoFieldNumber = 9;

	private object typeInfo_;

	private TypeInfoOneofCase typeInfoCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameMatchUnit> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public DiceGameMatchUnitType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfId
	{
		get
		{
			return confId_;
		}
		set
		{
			confId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OwnerIncId
	{
		get
		{
			return ownerIncId_;
		}
		set
		{
			ownerIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchEffect> Effects => effects_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGamePlayerUnitInfo PlayerInfo
	{
		get
		{
			if (typeInfoCase_ != TypeInfoOneofCase.PlayerInfo)
			{
				return null;
			}
			return (DiceGamePlayerUnitInfo)typeInfo_;
		}
		set
		{
			typeInfo_ = value;
			typeInfoCase_ = ((value != null) ? TypeInfoOneofCase.PlayerInfo : TypeInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameDiceUnitInfo DiceInfo
	{
		get
		{
			if (typeInfoCase_ != TypeInfoOneofCase.DiceInfo)
			{
				return null;
			}
			return (DiceGameDiceUnitInfo)typeInfo_;
		}
		set
		{
			typeInfo_ = value;
			typeInfoCase_ = ((value != null) ? TypeInfoOneofCase.DiceInfo : TypeInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameBadgeUnitInfo BadgeInfo
	{
		get
		{
			if (typeInfoCase_ != TypeInfoOneofCase.BadgeInfo)
			{
				return null;
			}
			return (DiceGameBadgeUnitInfo)typeInfo_;
		}
		set
		{
			typeInfo_ = value;
			typeInfoCase_ = ((value != null) ? TypeInfoOneofCase.BadgeInfo : TypeInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameWeatherUnitInfo WeatherInfo
	{
		get
		{
			if (typeInfoCase_ != TypeInfoOneofCase.WeatherInfo)
			{
				return null;
			}
			return (DiceGameWeatherUnitInfo)typeInfo_;
		}
		set
		{
			typeInfo_ = value;
			typeInfoCase_ = ((value != null) ? TypeInfoOneofCase.WeatherInfo : TypeInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TypeInfoOneofCase TypeInfoCase => typeInfoCase_;

	public static DiceGameMatchUnit Create()
	{
		return new DiceGameMatchUnit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchUnit()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchUnit(DiceGameMatchUnit other)
		: this()
	{
		incId_ = other.incId_;
		type_ = other.type_;
		confId_ = other.confId_;
		ownerIncId_ = other.ownerIncId_;
		effects_ = other.effects_.Clone();
		switch (other.TypeInfoCase)
		{
		case TypeInfoOneofCase.PlayerInfo:
			PlayerInfo = other.PlayerInfo.Clone();
			break;
		case TypeInfoOneofCase.DiceInfo:
			DiceInfo = other.DiceInfo.Clone();
			break;
		case TypeInfoOneofCase.BadgeInfo:
			BadgeInfo = other.BadgeInfo.Clone();
			break;
		case TypeInfoOneofCase.WeatherInfo:
			WeatherInfo = other.WeatherInfo.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchUnit Clone()
	{
		return new DiceGameMatchUnit(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTypeInfo()
	{
		typeInfoCase_ = TypeInfoOneofCase.None;
		typeInfo_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchUnit);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchUnit other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (ConfId != other.ConfId)
		{
			return false;
		}
		if (OwnerIncId != other.OwnerIncId)
		{
			return false;
		}
		if (!effects_.Equals(other.effects_))
		{
			return false;
		}
		if (!object.Equals(PlayerInfo, other.PlayerInfo))
		{
			return false;
		}
		if (!object.Equals(DiceInfo, other.DiceInfo))
		{
			return false;
		}
		if (!object.Equals(BadgeInfo, other.BadgeInfo))
		{
			return false;
		}
		if (!object.Equals(WeatherInfo, other.WeatherInfo))
		{
			return false;
		}
		if (TypeInfoCase != other.TypeInfoCase)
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (Type != DiceGameMatchUnitType.UnitPlayer)
		{
			num ^= Type.GetHashCode();
		}
		if (ConfId != 0)
		{
			num ^= ConfId.GetHashCode();
		}
		if (OwnerIncId != 0)
		{
			num ^= OwnerIncId.GetHashCode();
		}
		num ^= ((object)effects_).GetHashCode();
		if (typeInfoCase_ == TypeInfoOneofCase.PlayerInfo)
		{
			num ^= PlayerInfo.GetHashCode();
		}
		if (typeInfoCase_ == TypeInfoOneofCase.DiceInfo)
		{
			num ^= DiceInfo.GetHashCode();
		}
		if (typeInfoCase_ == TypeInfoOneofCase.BadgeInfo)
		{
			num ^= BadgeInfo.GetHashCode();
		}
		if (typeInfoCase_ == TypeInfoOneofCase.WeatherInfo)
		{
			num ^= WeatherInfo.GetHashCode();
		}
		num ^= (int)typeInfoCase_;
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
		if (IncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(IncId);
		}
		if (Type != DiceGameMatchUnitType.UnitPlayer)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (ConfId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ConfId);
		}
		if (OwnerIncId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(OwnerIncId);
		}
		effects_.WriteTo(ref output, _repeated_effects_codec);
		if (typeInfoCase_ == TypeInfoOneofCase.PlayerInfo)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)PlayerInfo);
		}
		if (typeInfoCase_ == TypeInfoOneofCase.DiceInfo)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)DiceInfo);
		}
		if (typeInfoCase_ == TypeInfoOneofCase.BadgeInfo)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)BadgeInfo);
		}
		if (typeInfoCase_ == TypeInfoOneofCase.WeatherInfo)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)WeatherInfo);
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
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (Type != DiceGameMatchUnitType.UnitPlayer)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (ConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfId);
		}
		if (OwnerIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OwnerIncId);
		}
		num += effects_.CalculateSize(_repeated_effects_codec);
		if (typeInfoCase_ == TypeInfoOneofCase.PlayerInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayerInfo);
		}
		if (typeInfoCase_ == TypeInfoOneofCase.DiceInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DiceInfo);
		}
		if (typeInfoCase_ == TypeInfoOneofCase.BadgeInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BadgeInfo);
		}
		if (typeInfoCase_ == TypeInfoOneofCase.WeatherInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)WeatherInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchUnit other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IncId != 0)
		{
			IncId = other.IncId;
		}
		if (other.Type != DiceGameMatchUnitType.UnitPlayer)
		{
			Type = other.Type;
		}
		if (other.ConfId != 0)
		{
			ConfId = other.ConfId;
		}
		if (other.OwnerIncId != 0)
		{
			OwnerIncId = other.OwnerIncId;
		}
		effects_.Add((IEnumerable<DiceGameMatchEffect>)other.effects_);
		switch (other.TypeInfoCase)
		{
		case TypeInfoOneofCase.PlayerInfo:
			if (PlayerInfo == null)
			{
				PlayerInfo = new DiceGamePlayerUnitInfo();
			}
			PlayerInfo.MergeFrom(other.PlayerInfo);
			break;
		case TypeInfoOneofCase.DiceInfo:
			if (DiceInfo == null)
			{
				DiceInfo = new DiceGameDiceUnitInfo();
			}
			DiceInfo.MergeFrom(other.DiceInfo);
			break;
		case TypeInfoOneofCase.BadgeInfo:
			if (BadgeInfo == null)
			{
				BadgeInfo = new DiceGameBadgeUnitInfo();
			}
			BadgeInfo.MergeFrom(other.BadgeInfo);
			break;
		case TypeInfoOneofCase.WeatherInfo:
			if (WeatherInfo == null)
			{
				WeatherInfo = new DiceGameWeatherUnitInfo();
			}
			WeatherInfo.MergeFrom(other.WeatherInfo);
			break;
		}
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
			case 8u:
				IncId = input.ReadInt32();
				break;
			case 16u:
				Type = (DiceGameMatchUnitType)input.ReadEnum();
				break;
			case 24u:
				ConfId = input.ReadInt32();
				break;
			case 32u:
				OwnerIncId = input.ReadInt32();
				break;
			case 42u:
				effects_.AddEntriesFrom(ref input, _repeated_effects_codec);
				break;
			case 50u:
			{
				DiceGamePlayerUnitInfo diceGamePlayerUnitInfo = new DiceGamePlayerUnitInfo();
				if (typeInfoCase_ == TypeInfoOneofCase.PlayerInfo)
				{
					diceGamePlayerUnitInfo.MergeFrom(PlayerInfo);
				}
				input.ReadMessage((IMessage)(object)diceGamePlayerUnitInfo);
				PlayerInfo = diceGamePlayerUnitInfo;
				break;
			}
			case 58u:
			{
				DiceGameDiceUnitInfo diceGameDiceUnitInfo = new DiceGameDiceUnitInfo();
				if (typeInfoCase_ == TypeInfoOneofCase.DiceInfo)
				{
					diceGameDiceUnitInfo.MergeFrom(DiceInfo);
				}
				input.ReadMessage((IMessage)(object)diceGameDiceUnitInfo);
				DiceInfo = diceGameDiceUnitInfo;
				break;
			}
			case 66u:
			{
				DiceGameBadgeUnitInfo diceGameBadgeUnitInfo = new DiceGameBadgeUnitInfo();
				if (typeInfoCase_ == TypeInfoOneofCase.BadgeInfo)
				{
					diceGameBadgeUnitInfo.MergeFrom(BadgeInfo);
				}
				input.ReadMessage((IMessage)(object)diceGameBadgeUnitInfo);
				BadgeInfo = diceGameBadgeUnitInfo;
				break;
			}
			case 74u:
			{
				DiceGameWeatherUnitInfo diceGameWeatherUnitInfo = new DiceGameWeatherUnitInfo();
				if (typeInfoCase_ == TypeInfoOneofCase.WeatherInfo)
				{
					diceGameWeatherUnitInfo.MergeFrom(WeatherInfo);
				}
				input.ReadMessage((IMessage)(object)diceGameWeatherUnitInfo);
				WeatherInfo = diceGameWeatherUnitInfo;
				break;
			}
			}
		}
	}
}
