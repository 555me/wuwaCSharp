using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ActivityComponentPb : IMessage<ActivityComponentPb>, IMessage, IEquatable<ActivityComponentPb>, IDeepCloneable<ActivityComponentPb>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		SurvivorsMonsterPbData = 2,
		SurvivorsWeaponPbData = 3,
		SurvivorsPlayerCharacterPbData = 4,
		SurvivorsGoldenCoinPbData = 5,
		PinballKSCRolePbData = 6,
		KurotatoCharacterEntityPbData = 7,
		KurotatoDropEntityPbData = 8,
		KurotatoWeaponEntityPbData = 9,
		KurotatoMonsterEntityPbData = 10,
		KurotatoStructureEntityPbData = 11
	}

	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int configId_;

	public const int SurvivorsMonsterPbDataFieldNumber = 2;

	public const int SurvivorsWeaponPbDataFieldNumber = 3;

	public const int SurvivorsPlayerCharacterPbDataFieldNumber = 4;

	public const int SurvivorsGoldenCoinPbDataFieldNumber = 5;

	public const int PinballKSCRolePbDataFieldNumber = 6;

	public const int KurotatoCharacterEntityPbDataFieldNumber = 7;

	public const int KurotatoDropEntityPbDataFieldNumber = 8;

	public const int KurotatoWeaponEntityPbDataFieldNumber = 9;

	public const int KurotatoMonsterEntityPbDataFieldNumber = 10;

	public const int KurotatoStructureEntityPbDataFieldNumber = 11;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsMonsterPbData SurvivorsMonsterPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.SurvivorsMonsterPbData)
			{
				return null;
			}
			return (SurvivorsMonsterPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SurvivorsMonsterPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsWeaponPbData SurvivorsWeaponPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.SurvivorsWeaponPbData)
			{
				return null;
			}
			return (SurvivorsWeaponPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SurvivorsWeaponPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsPlayerCharacterPbData SurvivorsPlayerCharacterPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.SurvivorsPlayerCharacterPbData)
			{
				return null;
			}
			return (SurvivorsPlayerCharacterPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SurvivorsPlayerCharacterPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsGoldenCoinPbData SurvivorsGoldenCoinPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.SurvivorsGoldenCoinPbData)
			{
				return null;
			}
			return (SurvivorsGoldenCoinPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SurvivorsGoldenCoinPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballKSCRolePbData PinballKSCRolePbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.PinballKSCRolePbData)
			{
				return null;
			}
			return (PinballKSCRolePbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.PinballKSCRolePbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoCharacterEntityPbData KurotatoCharacterEntityPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.KurotatoCharacterEntityPbData)
			{
				return null;
			}
			return (KurotatoCharacterEntityPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.KurotatoCharacterEntityPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoDropEntityPbData KurotatoDropEntityPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.KurotatoDropEntityPbData)
			{
				return null;
			}
			return (KurotatoDropEntityPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.KurotatoDropEntityPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoWeaponEntityPbData KurotatoWeaponEntityPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.KurotatoWeaponEntityPbData)
			{
				return null;
			}
			return (KurotatoWeaponEntityPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.KurotatoWeaponEntityPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoMonsterEntityPbData KurotatoMonsterEntityPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.KurotatoMonsterEntityPbData)
			{
				return null;
			}
			return (KurotatoMonsterEntityPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.KurotatoMonsterEntityPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoStructureEntityPbData KurotatoStructureEntityPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.KurotatoStructureEntityPbData)
			{
				return null;
			}
			return (KurotatoStructureEntityPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.KurotatoStructureEntityPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static ActivityComponentPb Create()
	{
		return new ActivityComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityComponentPb(ActivityComponentPb other)
		: this()
	{
		configId_ = other.configId_;
		switch (other.DataCase)
		{
		case DataOneofCase.SurvivorsMonsterPbData:
			SurvivorsMonsterPbData = other.SurvivorsMonsterPbData.Clone();
			break;
		case DataOneofCase.SurvivorsWeaponPbData:
			SurvivorsWeaponPbData = other.SurvivorsWeaponPbData.Clone();
			break;
		case DataOneofCase.SurvivorsPlayerCharacterPbData:
			SurvivorsPlayerCharacterPbData = other.SurvivorsPlayerCharacterPbData.Clone();
			break;
		case DataOneofCase.SurvivorsGoldenCoinPbData:
			SurvivorsGoldenCoinPbData = other.SurvivorsGoldenCoinPbData.Clone();
			break;
		case DataOneofCase.PinballKSCRolePbData:
			PinballKSCRolePbData = other.PinballKSCRolePbData.Clone();
			break;
		case DataOneofCase.KurotatoCharacterEntityPbData:
			KurotatoCharacterEntityPbData = other.KurotatoCharacterEntityPbData.Clone();
			break;
		case DataOneofCase.KurotatoDropEntityPbData:
			KurotatoDropEntityPbData = other.KurotatoDropEntityPbData.Clone();
			break;
		case DataOneofCase.KurotatoWeaponEntityPbData:
			KurotatoWeaponEntityPbData = other.KurotatoWeaponEntityPbData.Clone();
			break;
		case DataOneofCase.KurotatoMonsterEntityPbData:
			KurotatoMonsterEntityPbData = other.KurotatoMonsterEntityPbData.Clone();
			break;
		case DataOneofCase.KurotatoStructureEntityPbData:
			KurotatoStructureEntityPbData = other.KurotatoStructureEntityPbData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityComponentPb Clone()
	{
		return new ActivityComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ActivityComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (!object.Equals(SurvivorsMonsterPbData, other.SurvivorsMonsterPbData))
		{
			return false;
		}
		if (!object.Equals(SurvivorsWeaponPbData, other.SurvivorsWeaponPbData))
		{
			return false;
		}
		if (!object.Equals(SurvivorsPlayerCharacterPbData, other.SurvivorsPlayerCharacterPbData))
		{
			return false;
		}
		if (!object.Equals(SurvivorsGoldenCoinPbData, other.SurvivorsGoldenCoinPbData))
		{
			return false;
		}
		if (!object.Equals(PinballKSCRolePbData, other.PinballKSCRolePbData))
		{
			return false;
		}
		if (!object.Equals(KurotatoCharacterEntityPbData, other.KurotatoCharacterEntityPbData))
		{
			return false;
		}
		if (!object.Equals(KurotatoDropEntityPbData, other.KurotatoDropEntityPbData))
		{
			return false;
		}
		if (!object.Equals(KurotatoWeaponEntityPbData, other.KurotatoWeaponEntityPbData))
		{
			return false;
		}
		if (!object.Equals(KurotatoMonsterEntityPbData, other.KurotatoMonsterEntityPbData))
		{
			return false;
		}
		if (!object.Equals(KurotatoStructureEntityPbData, other.KurotatoStructureEntityPbData))
		{
			return false;
		}
		if (DataCase != other.DataCase)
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
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SurvivorsMonsterPbData)
		{
			num ^= SurvivorsMonsterPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SurvivorsWeaponPbData)
		{
			num ^= SurvivorsWeaponPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SurvivorsPlayerCharacterPbData)
		{
			num ^= SurvivorsPlayerCharacterPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SurvivorsGoldenCoinPbData)
		{
			num ^= SurvivorsGoldenCoinPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.PinballKSCRolePbData)
		{
			num ^= PinballKSCRolePbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.KurotatoCharacterEntityPbData)
		{
			num ^= KurotatoCharacterEntityPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.KurotatoDropEntityPbData)
		{
			num ^= KurotatoDropEntityPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.KurotatoWeaponEntityPbData)
		{
			num ^= KurotatoWeaponEntityPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.KurotatoMonsterEntityPbData)
		{
			num ^= KurotatoMonsterEntityPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.KurotatoStructureEntityPbData)
		{
			num ^= KurotatoStructureEntityPbData.GetHashCode();
		}
		num ^= (int)dataCase_;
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
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConfigId);
		}
		if (dataCase_ == DataOneofCase.SurvivorsMonsterPbData)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)SurvivorsMonsterPbData);
		}
		if (dataCase_ == DataOneofCase.SurvivorsWeaponPbData)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)SurvivorsWeaponPbData);
		}
		if (dataCase_ == DataOneofCase.SurvivorsPlayerCharacterPbData)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)SurvivorsPlayerCharacterPbData);
		}
		if (dataCase_ == DataOneofCase.SurvivorsGoldenCoinPbData)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)SurvivorsGoldenCoinPbData);
		}
		if (dataCase_ == DataOneofCase.PinballKSCRolePbData)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)PinballKSCRolePbData);
		}
		if (dataCase_ == DataOneofCase.KurotatoCharacterEntityPbData)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)KurotatoCharacterEntityPbData);
		}
		if (dataCase_ == DataOneofCase.KurotatoDropEntityPbData)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)KurotatoDropEntityPbData);
		}
		if (dataCase_ == DataOneofCase.KurotatoWeaponEntityPbData)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)KurotatoWeaponEntityPbData);
		}
		if (dataCase_ == DataOneofCase.KurotatoMonsterEntityPbData)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)KurotatoMonsterEntityPbData);
		}
		if (dataCase_ == DataOneofCase.KurotatoStructureEntityPbData)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)KurotatoStructureEntityPbData);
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
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (dataCase_ == DataOneofCase.SurvivorsMonsterPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsMonsterPbData);
		}
		if (dataCase_ == DataOneofCase.SurvivorsWeaponPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsWeaponPbData);
		}
		if (dataCase_ == DataOneofCase.SurvivorsPlayerCharacterPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsPlayerCharacterPbData);
		}
		if (dataCase_ == DataOneofCase.SurvivorsGoldenCoinPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsGoldenCoinPbData);
		}
		if (dataCase_ == DataOneofCase.PinballKSCRolePbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PinballKSCRolePbData);
		}
		if (dataCase_ == DataOneofCase.KurotatoCharacterEntityPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)KurotatoCharacterEntityPbData);
		}
		if (dataCase_ == DataOneofCase.KurotatoDropEntityPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)KurotatoDropEntityPbData);
		}
		if (dataCase_ == DataOneofCase.KurotatoWeaponEntityPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)KurotatoWeaponEntityPbData);
		}
		if (dataCase_ == DataOneofCase.KurotatoMonsterEntityPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)KurotatoMonsterEntityPbData);
		}
		if (dataCase_ == DataOneofCase.KurotatoStructureEntityPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)KurotatoStructureEntityPbData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ActivityComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ConfigId != 0)
		{
			ConfigId = other.ConfigId;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.SurvivorsMonsterPbData:
			if (SurvivorsMonsterPbData == null)
			{
				SurvivorsMonsterPbData = new SurvivorsMonsterPbData();
			}
			SurvivorsMonsterPbData.MergeFrom(other.SurvivorsMonsterPbData);
			break;
		case DataOneofCase.SurvivorsWeaponPbData:
			if (SurvivorsWeaponPbData == null)
			{
				SurvivorsWeaponPbData = new SurvivorsWeaponPbData();
			}
			SurvivorsWeaponPbData.MergeFrom(other.SurvivorsWeaponPbData);
			break;
		case DataOneofCase.SurvivorsPlayerCharacterPbData:
			if (SurvivorsPlayerCharacterPbData == null)
			{
				SurvivorsPlayerCharacterPbData = new SurvivorsPlayerCharacterPbData();
			}
			SurvivorsPlayerCharacterPbData.MergeFrom(other.SurvivorsPlayerCharacterPbData);
			break;
		case DataOneofCase.SurvivorsGoldenCoinPbData:
			if (SurvivorsGoldenCoinPbData == null)
			{
				SurvivorsGoldenCoinPbData = new SurvivorsGoldenCoinPbData();
			}
			SurvivorsGoldenCoinPbData.MergeFrom(other.SurvivorsGoldenCoinPbData);
			break;
		case DataOneofCase.PinballKSCRolePbData:
			if (PinballKSCRolePbData == null)
			{
				PinballKSCRolePbData = new PinballKSCRolePbData();
			}
			PinballKSCRolePbData.MergeFrom(other.PinballKSCRolePbData);
			break;
		case DataOneofCase.KurotatoCharacterEntityPbData:
			if (KurotatoCharacterEntityPbData == null)
			{
				KurotatoCharacterEntityPbData = new KurotatoCharacterEntityPbData();
			}
			KurotatoCharacterEntityPbData.MergeFrom(other.KurotatoCharacterEntityPbData);
			break;
		case DataOneofCase.KurotatoDropEntityPbData:
			if (KurotatoDropEntityPbData == null)
			{
				KurotatoDropEntityPbData = new KurotatoDropEntityPbData();
			}
			KurotatoDropEntityPbData.MergeFrom(other.KurotatoDropEntityPbData);
			break;
		case DataOneofCase.KurotatoWeaponEntityPbData:
			if (KurotatoWeaponEntityPbData == null)
			{
				KurotatoWeaponEntityPbData = new KurotatoWeaponEntityPbData();
			}
			KurotatoWeaponEntityPbData.MergeFrom(other.KurotatoWeaponEntityPbData);
			break;
		case DataOneofCase.KurotatoMonsterEntityPbData:
			if (KurotatoMonsterEntityPbData == null)
			{
				KurotatoMonsterEntityPbData = new KurotatoMonsterEntityPbData();
			}
			KurotatoMonsterEntityPbData.MergeFrom(other.KurotatoMonsterEntityPbData);
			break;
		case DataOneofCase.KurotatoStructureEntityPbData:
			if (KurotatoStructureEntityPbData == null)
			{
				KurotatoStructureEntityPbData = new KurotatoStructureEntityPbData();
			}
			KurotatoStructureEntityPbData.MergeFrom(other.KurotatoStructureEntityPbData);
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
				ConfigId = input.ReadInt32();
				break;
			case 18u:
			{
				SurvivorsMonsterPbData survivorsMonsterPbData = new SurvivorsMonsterPbData();
				if (dataCase_ == DataOneofCase.SurvivorsMonsterPbData)
				{
					survivorsMonsterPbData.MergeFrom(SurvivorsMonsterPbData);
				}
				input.ReadMessage((IMessage)(object)survivorsMonsterPbData);
				SurvivorsMonsterPbData = survivorsMonsterPbData;
				break;
			}
			case 26u:
			{
				SurvivorsWeaponPbData survivorsWeaponPbData = new SurvivorsWeaponPbData();
				if (dataCase_ == DataOneofCase.SurvivorsWeaponPbData)
				{
					survivorsWeaponPbData.MergeFrom(SurvivorsWeaponPbData);
				}
				input.ReadMessage((IMessage)(object)survivorsWeaponPbData);
				SurvivorsWeaponPbData = survivorsWeaponPbData;
				break;
			}
			case 34u:
			{
				SurvivorsPlayerCharacterPbData survivorsPlayerCharacterPbData = new SurvivorsPlayerCharacterPbData();
				if (dataCase_ == DataOneofCase.SurvivorsPlayerCharacterPbData)
				{
					survivorsPlayerCharacterPbData.MergeFrom(SurvivorsPlayerCharacterPbData);
				}
				input.ReadMessage((IMessage)(object)survivorsPlayerCharacterPbData);
				SurvivorsPlayerCharacterPbData = survivorsPlayerCharacterPbData;
				break;
			}
			case 42u:
			{
				SurvivorsGoldenCoinPbData survivorsGoldenCoinPbData = new SurvivorsGoldenCoinPbData();
				if (dataCase_ == DataOneofCase.SurvivorsGoldenCoinPbData)
				{
					survivorsGoldenCoinPbData.MergeFrom(SurvivorsGoldenCoinPbData);
				}
				input.ReadMessage((IMessage)(object)survivorsGoldenCoinPbData);
				SurvivorsGoldenCoinPbData = survivorsGoldenCoinPbData;
				break;
			}
			case 50u:
			{
				PinballKSCRolePbData pinballKSCRolePbData = new PinballKSCRolePbData();
				if (dataCase_ == DataOneofCase.PinballKSCRolePbData)
				{
					pinballKSCRolePbData.MergeFrom(PinballKSCRolePbData);
				}
				input.ReadMessage((IMessage)(object)pinballKSCRolePbData);
				PinballKSCRolePbData = pinballKSCRolePbData;
				break;
			}
			case 58u:
			{
				KurotatoCharacterEntityPbData kurotatoCharacterEntityPbData = new KurotatoCharacterEntityPbData();
				if (dataCase_ == DataOneofCase.KurotatoCharacterEntityPbData)
				{
					kurotatoCharacterEntityPbData.MergeFrom(KurotatoCharacterEntityPbData);
				}
				input.ReadMessage((IMessage)(object)kurotatoCharacterEntityPbData);
				KurotatoCharacterEntityPbData = kurotatoCharacterEntityPbData;
				break;
			}
			case 66u:
			{
				KurotatoDropEntityPbData kurotatoDropEntityPbData = new KurotatoDropEntityPbData();
				if (dataCase_ == DataOneofCase.KurotatoDropEntityPbData)
				{
					kurotatoDropEntityPbData.MergeFrom(KurotatoDropEntityPbData);
				}
				input.ReadMessage((IMessage)(object)kurotatoDropEntityPbData);
				KurotatoDropEntityPbData = kurotatoDropEntityPbData;
				break;
			}
			case 74u:
			{
				KurotatoWeaponEntityPbData kurotatoWeaponEntityPbData = new KurotatoWeaponEntityPbData();
				if (dataCase_ == DataOneofCase.KurotatoWeaponEntityPbData)
				{
					kurotatoWeaponEntityPbData.MergeFrom(KurotatoWeaponEntityPbData);
				}
				input.ReadMessage((IMessage)(object)kurotatoWeaponEntityPbData);
				KurotatoWeaponEntityPbData = kurotatoWeaponEntityPbData;
				break;
			}
			case 82u:
			{
				KurotatoMonsterEntityPbData kurotatoMonsterEntityPbData = new KurotatoMonsterEntityPbData();
				if (dataCase_ == DataOneofCase.KurotatoMonsterEntityPbData)
				{
					kurotatoMonsterEntityPbData.MergeFrom(KurotatoMonsterEntityPbData);
				}
				input.ReadMessage((IMessage)(object)kurotatoMonsterEntityPbData);
				KurotatoMonsterEntityPbData = kurotatoMonsterEntityPbData;
				break;
			}
			case 90u:
			{
				KurotatoStructureEntityPbData kurotatoStructureEntityPbData = new KurotatoStructureEntityPbData();
				if (dataCase_ == DataOneofCase.KurotatoStructureEntityPbData)
				{
					kurotatoStructureEntityPbData.MergeFrom(KurotatoStructureEntityPbData);
				}
				input.ReadMessage((IMessage)(object)kurotatoStructureEntityPbData);
				KurotatoStructureEntityPbData = kurotatoStructureEntityPbData;
				break;
			}
			}
		}
	}
}
