using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KurotatoInstInfo : IMessage<KurotatoInstInfo>, IMessage, IEquatable<KurotatoInstInfo>, IDeepCloneable<KurotatoInstInfo>, IBufferMessage
{
	private static readonly MessageParser<KurotatoInstInfo> _parser = new MessageParser<KurotatoInstInfo>((Func<KurotatoInstInfo>)(() => new KurotatoInstInfo()));

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int CurWaveFieldNumber = 2;

	private int curWave_;

	public const int RoleIdFieldNumber = 3;

	private int roleId_;

	public const int RoleLevelFieldNumber = 4;

	private int roleLevel_;

	public const int RoleExpFieldNumber = 5;

	private int roleExp_;

	public const int ItemPanelPbDataFieldNumber = 6;

	private KurotatoItemPanelPbData itemPanelPbData_;

	public const int WeaponPanelPbDataFieldNumber = 7;

	private KurotatoWeaponPanelPbData weaponPanelPbData_;

	public const int PropertyMapFieldNumber = 8;

	private static readonly Codec<int, int> _map_propertyMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 66u);

	private readonly MapField<int, int> propertyMap_ = new MapField<int, int>();

	public const int SaveTimestampFieldNumber = 9;

	private long saveTimestamp_;

	public const int WaveTypeFieldNumber = 10;

	private int waveType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KurotatoInstInfo> Parser => _parser;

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
	public int CurWave
	{
		get
		{
			return curWave_;
		}
		set
		{
			curWave_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleLevel
	{
		get
		{
			return roleLevel_;
		}
		set
		{
			roleLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleExp
	{
		get
		{
			return roleExp_;
		}
		set
		{
			roleExp_ = value;
		}
	}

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
	public MapField<int, int> PropertyMap => propertyMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SaveTimestamp
	{
		get
		{
			return saveTimestamp_;
		}
		set
		{
			saveTimestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WaveType
	{
		get
		{
			return waveType_;
		}
		set
		{
			waveType_ = value;
		}
	}

	public static KurotatoInstInfo Create()
	{
		return new KurotatoInstInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoInstInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoInstInfo(KurotatoInstInfo other)
		: this()
	{
		levelId_ = other.levelId_;
		curWave_ = other.curWave_;
		roleId_ = other.roleId_;
		roleLevel_ = other.roleLevel_;
		roleExp_ = other.roleExp_;
		itemPanelPbData_ = ((other.itemPanelPbData_ != null) ? other.itemPanelPbData_.Clone() : null);
		weaponPanelPbData_ = ((other.weaponPanelPbData_ != null) ? other.weaponPanelPbData_.Clone() : null);
		propertyMap_ = other.propertyMap_.Clone();
		saveTimestamp_ = other.saveTimestamp_;
		waveType_ = other.waveType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoInstInfo Clone()
	{
		return new KurotatoInstInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoInstInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoInstInfo other)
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
		if (CurWave != other.CurWave)
		{
			return false;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (RoleLevel != other.RoleLevel)
		{
			return false;
		}
		if (RoleExp != other.RoleExp)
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
		if (!PropertyMap.Equals(other.PropertyMap))
		{
			return false;
		}
		if (SaveTimestamp != other.SaveTimestamp)
		{
			return false;
		}
		if (WaveType != other.WaveType)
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
		if (CurWave != 0)
		{
			num ^= CurWave.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (RoleLevel != 0)
		{
			num ^= RoleLevel.GetHashCode();
		}
		if (RoleExp != 0)
		{
			num ^= RoleExp.GetHashCode();
		}
		if (itemPanelPbData_ != null)
		{
			num ^= ItemPanelPbData.GetHashCode();
		}
		if (weaponPanelPbData_ != null)
		{
			num ^= WeaponPanelPbData.GetHashCode();
		}
		num ^= ((object)PropertyMap).GetHashCode();
		if (SaveTimestamp != 0L)
		{
			num ^= SaveTimestamp.GetHashCode();
		}
		if (WaveType != 0)
		{
			num ^= WaveType.GetHashCode();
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
		if (CurWave != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurWave);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RoleId);
		}
		if (RoleLevel != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoleLevel);
		}
		if (RoleExp != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(RoleExp);
		}
		if (itemPanelPbData_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)ItemPanelPbData);
		}
		if (weaponPanelPbData_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)WeaponPanelPbData);
		}
		propertyMap_.WriteTo(ref output, _map_propertyMap_codec);
		if (SaveTimestamp != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(SaveTimestamp);
		}
		if (WaveType != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(WaveType);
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
		if (CurWave != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurWave);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (RoleLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleLevel);
		}
		if (RoleExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleExp);
		}
		if (itemPanelPbData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ItemPanelPbData);
		}
		if (weaponPanelPbData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)WeaponPanelPbData);
		}
		num += propertyMap_.CalculateSize(_map_propertyMap_codec);
		if (SaveTimestamp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SaveTimestamp);
		}
		if (WaveType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoInstInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.LevelId != 0)
		{
			LevelId = other.LevelId;
		}
		if (other.CurWave != 0)
		{
			CurWave = other.CurWave;
		}
		if (other.RoleId != 0)
		{
			RoleId = other.RoleId;
		}
		if (other.RoleLevel != 0)
		{
			RoleLevel = other.RoleLevel;
		}
		if (other.RoleExp != 0)
		{
			RoleExp = other.RoleExp;
		}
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
		propertyMap_.MergeFrom((IDictionary<int, int>)other.propertyMap_);
		if (other.SaveTimestamp != 0L)
		{
			SaveTimestamp = other.SaveTimestamp;
		}
		if (other.WaveType != 0)
		{
			WaveType = other.WaveType;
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
			case 16u:
				CurWave = input.ReadInt32();
				break;
			case 24u:
				RoleId = input.ReadInt32();
				break;
			case 32u:
				RoleLevel = input.ReadInt32();
				break;
			case 40u:
				RoleExp = input.ReadInt32();
				break;
			case 50u:
				if (itemPanelPbData_ == null)
				{
					ItemPanelPbData = new KurotatoItemPanelPbData();
				}
				input.ReadMessage((IMessage)(object)ItemPanelPbData);
				break;
			case 58u:
				if (weaponPanelPbData_ == null)
				{
					WeaponPanelPbData = new KurotatoWeaponPanelPbData();
				}
				input.ReadMessage((IMessage)(object)WeaponPanelPbData);
				break;
			case 66u:
				propertyMap_.AddEntriesFrom(ref input, _map_propertyMap_codec);
				break;
			case 72u:
				SaveTimestamp = input.ReadInt64();
				break;
			case 80u:
				WaveType = input.ReadInt32();
				break;
			}
		}
	}
}
