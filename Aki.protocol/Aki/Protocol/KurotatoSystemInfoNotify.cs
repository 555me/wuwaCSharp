using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KurotatoSystemInfoNotify)]
public sealed class KurotatoSystemInfoNotify : IMessage<KurotatoSystemInfoNotify>, IMessage, IEquatable<KurotatoSystemInfoNotify>, IDeepCloneable<KurotatoSystemInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int VariableKeyNamesFieldNumber = 6;

	private static readonly Codec<string, string> _map_variableKeyNames_codec = new Codec<string, string>(FieldCodec.ForString(10u, ""), FieldCodec.ForString(18u, ""), 50u);

	private readonly MapField<string, string> variableKeyNames_ = new MapField<string, string>();

	public const int ItemPanelPbDataFieldNumber = 9;

	private KurotatoItemPanelPbData itemPanelPbData_;

	public const int WeaponPanelPbDataFieldNumber = 8;

	private KurotatoWeaponPanelPbData weaponPanelPbData_;

	public const int PropertyValuesFieldNumber = 13;

	private static readonly Codec<int, int> _map_propertyValues_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 106u);

	private readonly MapField<int, int> propertyValues_ = new MapField<int, int>();

	public const int LockedPropertyValuesFieldNumber = 2;

	private static readonly Codec<int, int> _map_lockedPropertyValues_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<int, int> lockedPropertyValues_ = new MapField<int, int>();

	public const int CharacterIdFieldNumber = 15;

	private int characterId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, string> VariableKeyNames => variableKeyNames_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoItemPanelPbData ItemPanelPbData
	{
		get
		{
			return itemPanelPbData_;
		}
		set
		{
			itemPanelPbData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoWeaponPanelPbData WeaponPanelPbData
	{
		get
		{
			return weaponPanelPbData_;
		}
		set
		{
			weaponPanelPbData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> PropertyValues => propertyValues_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> LockedPropertyValues => lockedPropertyValues_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CharacterId
	{
		get
		{
			return characterId_;
		}
		set
		{
			characterId_ = value;
		}
	}

	public static KurotatoSystemInfoNotify Create()
	{
		return new KurotatoSystemInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoSystemInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoSystemInfoNotify(KurotatoSystemInfoNotify other)
		: this()
	{
		levelId_ = other.levelId_;
		variableKeyNames_ = other.variableKeyNames_.Clone();
		itemPanelPbData_ = ((other.itemPanelPbData_ != null) ? other.itemPanelPbData_.Clone() : null);
		weaponPanelPbData_ = ((other.weaponPanelPbData_ != null) ? other.weaponPanelPbData_.Clone() : null);
		propertyValues_ = other.propertyValues_.Clone();
		lockedPropertyValues_ = other.lockedPropertyValues_.Clone();
		characterId_ = other.characterId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoSystemInfoNotify Clone()
	{
		return new KurotatoSystemInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoSystemInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoSystemInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (!VariableKeyNames.Equals(other.VariableKeyNames))
		{
			return false;
		}
		if (!object.Equals(ItemPanelPbData, other.ItemPanelPbData))
		{
			return false;
		}
		if (!object.Equals(WeaponPanelPbData, other.WeaponPanelPbData))
		{
			return false;
		}
		if (!PropertyValues.Equals(other.PropertyValues))
		{
			return false;
		}
		if (!LockedPropertyValues.Equals(other.LockedPropertyValues))
		{
			return false;
		}
		if (CharacterId != other.CharacterId)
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		num ^= ((object)VariableKeyNames).GetHashCode();
		if (itemPanelPbData_ != null)
		{
			num ^= ItemPanelPbData.GetHashCode();
		}
		if (weaponPanelPbData_ != null)
		{
			num ^= WeaponPanelPbData.GetHashCode();
		}
		num ^= ((object)PropertyValues).GetHashCode();
		num ^= ((object)LockedPropertyValues).GetHashCode();
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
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
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelId);
		}
		lockedPropertyValues_.WriteTo(ref output, _map_lockedPropertyValues_codec);
		variableKeyNames_.WriteTo(ref output, _map_variableKeyNames_codec);
		if (weaponPanelPbData_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)WeaponPanelPbData);
		}
		if (itemPanelPbData_ != null)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)ItemPanelPbData);
		}
		propertyValues_.WriteTo(ref output, _map_propertyValues_codec);
		if (CharacterId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(CharacterId);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		num += variableKeyNames_.CalculateSize(_map_variableKeyNames_codec);
		if (itemPanelPbData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ItemPanelPbData);
		}
		if (weaponPanelPbData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)WeaponPanelPbData);
		}
		num += propertyValues_.CalculateSize(_map_propertyValues_codec);
		num += lockedPropertyValues_.CalculateSize(_map_lockedPropertyValues_codec);
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoSystemInfoNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.LevelId != 0)
		{
			LevelId = other.LevelId;
		}
		variableKeyNames_.MergeFrom((IDictionary<string, string>)other.variableKeyNames_);
		if (other.itemPanelPbData_ != null)
		{
			if (itemPanelPbData_ == null)
			{
				ItemPanelPbData = new KurotatoItemPanelPbData();
			}
			ItemPanelPbData.MergeFrom(other.ItemPanelPbData);
		}
		if (other.weaponPanelPbData_ != null)
		{
			if (weaponPanelPbData_ == null)
			{
				WeaponPanelPbData = new KurotatoWeaponPanelPbData();
			}
			WeaponPanelPbData.MergeFrom(other.WeaponPanelPbData);
		}
		propertyValues_.MergeFrom((IDictionary<int, int>)other.propertyValues_);
		lockedPropertyValues_.MergeFrom((IDictionary<int, int>)other.lockedPropertyValues_);
		if (other.CharacterId != 0)
		{
			CharacterId = other.CharacterId;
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
				LevelId = input.ReadInt32();
				break;
			case 18u:
				lockedPropertyValues_.AddEntriesFrom(ref input, _map_lockedPropertyValues_codec);
				break;
			case 50u:
				variableKeyNames_.AddEntriesFrom(ref input, _map_variableKeyNames_codec);
				break;
			case 66u:
				if (weaponPanelPbData_ == null)
				{
					WeaponPanelPbData = new KurotatoWeaponPanelPbData();
				}
				input.ReadMessage((IMessage)(object)WeaponPanelPbData);
				break;
			case 74u:
				if (itemPanelPbData_ == null)
				{
					ItemPanelPbData = new KurotatoItemPanelPbData();
				}
				input.ReadMessage((IMessage)(object)ItemPanelPbData);
				break;
			case 106u:
				propertyValues_.AddEntriesFrom(ref input, _map_propertyValues_codec);
				break;
			case 120u:
				CharacterId = input.ReadInt32();
				break;
			}
		}
	}
}
