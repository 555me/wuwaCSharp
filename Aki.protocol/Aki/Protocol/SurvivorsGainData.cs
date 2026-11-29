using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SurvivorsGainData : IMessage<SurvivorsGainData>, IMessage, IEquatable<SurvivorsGainData>, IDeepCloneable<SurvivorsGainData>, IBufferMessage
{
	public enum DataOneofCase
	{
		None,
		SurvivorsRole,
		SurvivorsWeapon,
		SurvivorsToken,
		SurvivorsRoleEvolve,
		SurvivorsRoleLv,
		SurvivorsWeaponEvolve,
		SurvivorsWeaponLv
	}

	private static readonly MessageParser<SurvivorsGainData> _parser = new MessageParser<SurvivorsGainData>((Func<SurvivorsGainData>)(() => new SurvivorsGainData()));

	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 1000;

	private int incId_;

	public const int ConfigIdFieldNumber = 1001;

	private int configId_;

	public const int SurvivorsRoleFieldNumber = 1;

	public const int SurvivorsWeaponFieldNumber = 2;

	public const int SurvivorsTokenFieldNumber = 3;

	public const int SurvivorsRoleEvolveFieldNumber = 4;

	public const int SurvivorsRoleLvFieldNumber = 5;

	public const int SurvivorsWeaponEvolveFieldNumber = 6;

	public const int SurvivorsWeaponLvFieldNumber = 7;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SurvivorsGainData> Parser => _parser;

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
	public SurvivorsRole SurvivorsRole
	{
		get
		{
			if (dataCase_ != DataOneofCase.SurvivorsRole)
			{
				return null;
			}
			return (SurvivorsRole)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SurvivorsRole : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsWeapon SurvivorsWeapon
	{
		get
		{
			if (dataCase_ != DataOneofCase.SurvivorsWeapon)
			{
				return null;
			}
			return (SurvivorsWeapon)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SurvivorsWeapon : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsToken SurvivorsToken
	{
		get
		{
			if (dataCase_ != DataOneofCase.SurvivorsToken)
			{
				return null;
			}
			return (SurvivorsToken)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SurvivorsToken : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsRoleEvolve SurvivorsRoleEvolve
	{
		get
		{
			if (dataCase_ != DataOneofCase.SurvivorsRoleEvolve)
			{
				return null;
			}
			return (SurvivorsRoleEvolve)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SurvivorsRoleEvolve : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsRoleLv SurvivorsRoleLv
	{
		get
		{
			if (dataCase_ != DataOneofCase.SurvivorsRoleLv)
			{
				return null;
			}
			return (SurvivorsRoleLv)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SurvivorsRoleLv : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsWeaponEvolve SurvivorsWeaponEvolve
	{
		get
		{
			if (dataCase_ != DataOneofCase.SurvivorsWeaponEvolve)
			{
				return null;
			}
			return (SurvivorsWeaponEvolve)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SurvivorsWeaponEvolve : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsWeaponLv SurvivorsWeaponLv
	{
		get
		{
			if (dataCase_ != DataOneofCase.SurvivorsWeaponLv)
			{
				return null;
			}
			return (SurvivorsWeaponLv)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SurvivorsWeaponLv : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static SurvivorsGainData Create()
	{
		return new SurvivorsGainData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsGainData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsGainData(SurvivorsGainData other)
		: this()
	{
		incId_ = other.incId_;
		configId_ = other.configId_;
		switch (other.DataCase)
		{
		case DataOneofCase.SurvivorsRole:
			SurvivorsRole = other.SurvivorsRole.Clone();
			break;
		case DataOneofCase.SurvivorsWeapon:
			SurvivorsWeapon = other.SurvivorsWeapon.Clone();
			break;
		case DataOneofCase.SurvivorsToken:
			SurvivorsToken = other.SurvivorsToken.Clone();
			break;
		case DataOneofCase.SurvivorsRoleEvolve:
			SurvivorsRoleEvolve = other.SurvivorsRoleEvolve.Clone();
			break;
		case DataOneofCase.SurvivorsRoleLv:
			SurvivorsRoleLv = other.SurvivorsRoleLv.Clone();
			break;
		case DataOneofCase.SurvivorsWeaponEvolve:
			SurvivorsWeaponEvolve = other.SurvivorsWeaponEvolve.Clone();
			break;
		case DataOneofCase.SurvivorsWeaponLv:
			SurvivorsWeaponLv = other.SurvivorsWeaponLv.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsGainData Clone()
	{
		return new SurvivorsGainData(this);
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
		return Equals(other as SurvivorsGainData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsGainData other)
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
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (!object.Equals(SurvivorsRole, other.SurvivorsRole))
		{
			return false;
		}
		if (!object.Equals(SurvivorsWeapon, other.SurvivorsWeapon))
		{
			return false;
		}
		if (!object.Equals(SurvivorsToken, other.SurvivorsToken))
		{
			return false;
		}
		if (!object.Equals(SurvivorsRoleEvolve, other.SurvivorsRoleEvolve))
		{
			return false;
		}
		if (!object.Equals(SurvivorsRoleLv, other.SurvivorsRoleLv))
		{
			return false;
		}
		if (!object.Equals(SurvivorsWeaponEvolve, other.SurvivorsWeaponEvolve))
		{
			return false;
		}
		if (!object.Equals(SurvivorsWeaponLv, other.SurvivorsWeaponLv))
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SurvivorsRole)
		{
			num ^= SurvivorsRole.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SurvivorsWeapon)
		{
			num ^= SurvivorsWeapon.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SurvivorsToken)
		{
			num ^= SurvivorsToken.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SurvivorsRoleEvolve)
		{
			num ^= SurvivorsRoleEvolve.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SurvivorsRoleLv)
		{
			num ^= SurvivorsRoleLv.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SurvivorsWeaponEvolve)
		{
			num ^= SurvivorsWeaponEvolve.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SurvivorsWeaponLv)
		{
			num ^= SurvivorsWeaponLv.GetHashCode();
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
		if (dataCase_ == DataOneofCase.SurvivorsRole)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)SurvivorsRole);
		}
		if (dataCase_ == DataOneofCase.SurvivorsWeapon)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)SurvivorsWeapon);
		}
		if (dataCase_ == DataOneofCase.SurvivorsToken)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)SurvivorsToken);
		}
		if (dataCase_ == DataOneofCase.SurvivorsRoleEvolve)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)SurvivorsRoleEvolve);
		}
		if (dataCase_ == DataOneofCase.SurvivorsRoleLv)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)SurvivorsRoleLv);
		}
		if (dataCase_ == DataOneofCase.SurvivorsWeaponEvolve)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)SurvivorsWeaponEvolve);
		}
		if (dataCase_ == DataOneofCase.SurvivorsWeaponLv)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)SurvivorsWeaponLv);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)192, (byte)62);
			output.WriteInt32(IncId);
		}
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)200, (byte)62);
			output.WriteInt32(ConfigId);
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
			num += 2 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (ConfigId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (dataCase_ == DataOneofCase.SurvivorsRole)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsRole);
		}
		if (dataCase_ == DataOneofCase.SurvivorsWeapon)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsWeapon);
		}
		if (dataCase_ == DataOneofCase.SurvivorsToken)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsToken);
		}
		if (dataCase_ == DataOneofCase.SurvivorsRoleEvolve)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsRoleEvolve);
		}
		if (dataCase_ == DataOneofCase.SurvivorsRoleLv)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsRoleLv);
		}
		if (dataCase_ == DataOneofCase.SurvivorsWeaponEvolve)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsWeaponEvolve);
		}
		if (dataCase_ == DataOneofCase.SurvivorsWeaponLv)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsWeaponLv);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsGainData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IncId != 0)
		{
			IncId = other.IncId;
		}
		if (other.ConfigId != 0)
		{
			ConfigId = other.ConfigId;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.SurvivorsRole:
			if (SurvivorsRole == null)
			{
				SurvivorsRole = new SurvivorsRole();
			}
			SurvivorsRole.MergeFrom(other.SurvivorsRole);
			break;
		case DataOneofCase.SurvivorsWeapon:
			if (SurvivorsWeapon == null)
			{
				SurvivorsWeapon = new SurvivorsWeapon();
			}
			SurvivorsWeapon.MergeFrom(other.SurvivorsWeapon);
			break;
		case DataOneofCase.SurvivorsToken:
			if (SurvivorsToken == null)
			{
				SurvivorsToken = new SurvivorsToken();
			}
			SurvivorsToken.MergeFrom(other.SurvivorsToken);
			break;
		case DataOneofCase.SurvivorsRoleEvolve:
			if (SurvivorsRoleEvolve == null)
			{
				SurvivorsRoleEvolve = new SurvivorsRoleEvolve();
			}
			SurvivorsRoleEvolve.MergeFrom(other.SurvivorsRoleEvolve);
			break;
		case DataOneofCase.SurvivorsRoleLv:
			if (SurvivorsRoleLv == null)
			{
				SurvivorsRoleLv = new SurvivorsRoleLv();
			}
			SurvivorsRoleLv.MergeFrom(other.SurvivorsRoleLv);
			break;
		case DataOneofCase.SurvivorsWeaponEvolve:
			if (SurvivorsWeaponEvolve == null)
			{
				SurvivorsWeaponEvolve = new SurvivorsWeaponEvolve();
			}
			SurvivorsWeaponEvolve.MergeFrom(other.SurvivorsWeaponEvolve);
			break;
		case DataOneofCase.SurvivorsWeaponLv:
			if (SurvivorsWeaponLv == null)
			{
				SurvivorsWeaponLv = new SurvivorsWeaponLv();
			}
			SurvivorsWeaponLv.MergeFrom(other.SurvivorsWeaponLv);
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
			case 10u:
			{
				SurvivorsRole survivorsRole = new SurvivorsRole();
				if (dataCase_ == DataOneofCase.SurvivorsRole)
				{
					survivorsRole.MergeFrom(SurvivorsRole);
				}
				input.ReadMessage((IMessage)(object)survivorsRole);
				SurvivorsRole = survivorsRole;
				break;
			}
			case 18u:
			{
				SurvivorsWeapon survivorsWeapon = new SurvivorsWeapon();
				if (dataCase_ == DataOneofCase.SurvivorsWeapon)
				{
					survivorsWeapon.MergeFrom(SurvivorsWeapon);
				}
				input.ReadMessage((IMessage)(object)survivorsWeapon);
				SurvivorsWeapon = survivorsWeapon;
				break;
			}
			case 26u:
			{
				SurvivorsToken survivorsToken = new SurvivorsToken();
				if (dataCase_ == DataOneofCase.SurvivorsToken)
				{
					survivorsToken.MergeFrom(SurvivorsToken);
				}
				input.ReadMessage((IMessage)(object)survivorsToken);
				SurvivorsToken = survivorsToken;
				break;
			}
			case 34u:
			{
				SurvivorsRoleEvolve survivorsRoleEvolve = new SurvivorsRoleEvolve();
				if (dataCase_ == DataOneofCase.SurvivorsRoleEvolve)
				{
					survivorsRoleEvolve.MergeFrom(SurvivorsRoleEvolve);
				}
				input.ReadMessage((IMessage)(object)survivorsRoleEvolve);
				SurvivorsRoleEvolve = survivorsRoleEvolve;
				break;
			}
			case 42u:
			{
				SurvivorsRoleLv survivorsRoleLv = new SurvivorsRoleLv();
				if (dataCase_ == DataOneofCase.SurvivorsRoleLv)
				{
					survivorsRoleLv.MergeFrom(SurvivorsRoleLv);
				}
				input.ReadMessage((IMessage)(object)survivorsRoleLv);
				SurvivorsRoleLv = survivorsRoleLv;
				break;
			}
			case 50u:
			{
				SurvivorsWeaponEvolve survivorsWeaponEvolve = new SurvivorsWeaponEvolve();
				if (dataCase_ == DataOneofCase.SurvivorsWeaponEvolve)
				{
					survivorsWeaponEvolve.MergeFrom(SurvivorsWeaponEvolve);
				}
				input.ReadMessage((IMessage)(object)survivorsWeaponEvolve);
				SurvivorsWeaponEvolve = survivorsWeaponEvolve;
				break;
			}
			case 58u:
			{
				SurvivorsWeaponLv survivorsWeaponLv = new SurvivorsWeaponLv();
				if (dataCase_ == DataOneofCase.SurvivorsWeaponLv)
				{
					survivorsWeaponLv.MergeFrom(SurvivorsWeaponLv);
				}
				input.ReadMessage((IMessage)(object)survivorsWeaponLv);
				SurvivorsWeaponLv = survivorsWeaponLv;
				break;
			}
			case 8000u:
				IncId = input.ReadInt32();
				break;
			case 8008u:
				ConfigId = input.ReadInt32();
				break;
			}
		}
	}
}
