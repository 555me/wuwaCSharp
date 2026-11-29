using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueResGainData : IMessage<RogueResGainData>, IMessage, IEquatable<RogueResGainData>, IDeepCloneable<RogueResGainData>, IBufferMessage
{
	public enum DataOneofCase
	{
		None,
		RogueResToken,
		RogueResShopToken,
		RogueResRoleBuff,
		RogueResPhantom,
		RogueResMiracleCreation,
		RogueResRole,
		RogueResEvent,
		RogueResComplex
	}

	private static readonly MessageParser<RogueResGainData> _parser = new MessageParser<RogueResGainData>((Func<RogueResGainData>)(() => new RogueResGainData()));

	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 1000;

	private int incId_;

	public const int RogueResDataTypeFieldNumber = 1001;

	private RogueResDataType rogueResDataType_;

	public const int RogueResTokenFieldNumber = 1;

	public const int RogueResShopTokenFieldNumber = 2;

	public const int RogueResRoleBuffFieldNumber = 3;

	public const int RogueResPhantomFieldNumber = 4;

	public const int RogueResMiracleCreationFieldNumber = 5;

	public const int RogueResRoleFieldNumber = 6;

	public const int RogueResEventFieldNumber = 7;

	public const int RogueResComplexFieldNumber = 8;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueResGainData> Parser => _parser;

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
	public RogueResDataType RogueResDataType
	{
		get
		{
			return rogueResDataType_;
		}
		set
		{
			rogueResDataType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResToken RogueResToken
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueResToken)
			{
				return null;
			}
			return (RogueResToken)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueResToken : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResShopToken RogueResShopToken
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueResShopToken)
			{
				return null;
			}
			return (RogueResShopToken)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueResShopToken : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResRoleBuff RogueResRoleBuff
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueResRoleBuff)
			{
				return null;
			}
			return (RogueResRoleBuff)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueResRoleBuff : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResPhantom RogueResPhantom
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueResPhantom)
			{
				return null;
			}
			return (RogueResPhantom)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueResPhantom : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResMiracleCreation RogueResMiracleCreation
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueResMiracleCreation)
			{
				return null;
			}
			return (RogueResMiracleCreation)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueResMiracleCreation : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResRole RogueResRole
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueResRole)
			{
				return null;
			}
			return (RogueResRole)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueResRole : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResEvent RogueResEvent
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueResEvent)
			{
				return null;
			}
			return (RogueResEvent)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueResEvent : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResComplex RogueResComplex
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueResComplex)
			{
				return null;
			}
			return (RogueResComplex)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueResComplex : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static RogueResGainData Create()
	{
		return new RogueResGainData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGainData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGainData(RogueResGainData other)
		: this()
	{
		incId_ = other.incId_;
		rogueResDataType_ = other.rogueResDataType_;
		switch (other.DataCase)
		{
		case DataOneofCase.RogueResToken:
			RogueResToken = other.RogueResToken.Clone();
			break;
		case DataOneofCase.RogueResShopToken:
			RogueResShopToken = other.RogueResShopToken.Clone();
			break;
		case DataOneofCase.RogueResRoleBuff:
			RogueResRoleBuff = other.RogueResRoleBuff.Clone();
			break;
		case DataOneofCase.RogueResPhantom:
			RogueResPhantom = other.RogueResPhantom.Clone();
			break;
		case DataOneofCase.RogueResMiracleCreation:
			RogueResMiracleCreation = other.RogueResMiracleCreation.Clone();
			break;
		case DataOneofCase.RogueResRole:
			RogueResRole = other.RogueResRole.Clone();
			break;
		case DataOneofCase.RogueResEvent:
			RogueResEvent = other.RogueResEvent.Clone();
			break;
		case DataOneofCase.RogueResComplex:
			RogueResComplex = other.RogueResComplex.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGainData Clone()
	{
		return new RogueResGainData(this);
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
		return Equals(other as RogueResGainData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResGainData other)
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
		if (RogueResDataType != other.RogueResDataType)
		{
			return false;
		}
		if (!object.Equals(RogueResToken, other.RogueResToken))
		{
			return false;
		}
		if (!object.Equals(RogueResShopToken, other.RogueResShopToken))
		{
			return false;
		}
		if (!object.Equals(RogueResRoleBuff, other.RogueResRoleBuff))
		{
			return false;
		}
		if (!object.Equals(RogueResPhantom, other.RogueResPhantom))
		{
			return false;
		}
		if (!object.Equals(RogueResMiracleCreation, other.RogueResMiracleCreation))
		{
			return false;
		}
		if (!object.Equals(RogueResRole, other.RogueResRole))
		{
			return false;
		}
		if (!object.Equals(RogueResEvent, other.RogueResEvent))
		{
			return false;
		}
		if (!object.Equals(RogueResComplex, other.RogueResComplex))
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
		if (RogueResDataType != RogueResDataType.NoGain)
		{
			num ^= RogueResDataType.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueResToken)
		{
			num ^= RogueResToken.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueResShopToken)
		{
			num ^= RogueResShopToken.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueResRoleBuff)
		{
			num ^= RogueResRoleBuff.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueResPhantom)
		{
			num ^= RogueResPhantom.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueResMiracleCreation)
		{
			num ^= RogueResMiracleCreation.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueResRole)
		{
			num ^= RogueResRole.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueResEvent)
		{
			num ^= RogueResEvent.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueResComplex)
		{
			num ^= RogueResComplex.GetHashCode();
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
		if (dataCase_ == DataOneofCase.RogueResToken)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RogueResToken);
		}
		if (dataCase_ == DataOneofCase.RogueResShopToken)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)RogueResShopToken);
		}
		if (dataCase_ == DataOneofCase.RogueResRoleBuff)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)RogueResRoleBuff);
		}
		if (dataCase_ == DataOneofCase.RogueResPhantom)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)RogueResPhantom);
		}
		if (dataCase_ == DataOneofCase.RogueResMiracleCreation)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)RogueResMiracleCreation);
		}
		if (dataCase_ == DataOneofCase.RogueResRole)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)RogueResRole);
		}
		if (dataCase_ == DataOneofCase.RogueResEvent)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)RogueResEvent);
		}
		if (dataCase_ == DataOneofCase.RogueResComplex)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)RogueResComplex);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)192, (byte)62);
			output.WriteInt32(IncId);
		}
		if (RogueResDataType != RogueResDataType.NoGain)
		{
			output.WriteRawTag((byte)200, (byte)62);
			output.WriteEnum((int)RogueResDataType);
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
		if (RogueResDataType != RogueResDataType.NoGain)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)RogueResDataType);
		}
		if (dataCase_ == DataOneofCase.RogueResToken)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResToken);
		}
		if (dataCase_ == DataOneofCase.RogueResShopToken)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResShopToken);
		}
		if (dataCase_ == DataOneofCase.RogueResRoleBuff)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResRoleBuff);
		}
		if (dataCase_ == DataOneofCase.RogueResPhantom)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResPhantom);
		}
		if (dataCase_ == DataOneofCase.RogueResMiracleCreation)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResMiracleCreation);
		}
		if (dataCase_ == DataOneofCase.RogueResRole)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResRole);
		}
		if (dataCase_ == DataOneofCase.RogueResEvent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResEvent);
		}
		if (dataCase_ == DataOneofCase.RogueResComplex)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResComplex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResGainData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IncId != 0)
		{
			IncId = other.IncId;
		}
		if (other.RogueResDataType != RogueResDataType.NoGain)
		{
			RogueResDataType = other.RogueResDataType;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.RogueResToken:
			if (RogueResToken == null)
			{
				RogueResToken = new RogueResToken();
			}
			RogueResToken.MergeFrom(other.RogueResToken);
			break;
		case DataOneofCase.RogueResShopToken:
			if (RogueResShopToken == null)
			{
				RogueResShopToken = new RogueResShopToken();
			}
			RogueResShopToken.MergeFrom(other.RogueResShopToken);
			break;
		case DataOneofCase.RogueResRoleBuff:
			if (RogueResRoleBuff == null)
			{
				RogueResRoleBuff = new RogueResRoleBuff();
			}
			RogueResRoleBuff.MergeFrom(other.RogueResRoleBuff);
			break;
		case DataOneofCase.RogueResPhantom:
			if (RogueResPhantom == null)
			{
				RogueResPhantom = new RogueResPhantom();
			}
			RogueResPhantom.MergeFrom(other.RogueResPhantom);
			break;
		case DataOneofCase.RogueResMiracleCreation:
			if (RogueResMiracleCreation == null)
			{
				RogueResMiracleCreation = new RogueResMiracleCreation();
			}
			RogueResMiracleCreation.MergeFrom(other.RogueResMiracleCreation);
			break;
		case DataOneofCase.RogueResRole:
			if (RogueResRole == null)
			{
				RogueResRole = new RogueResRole();
			}
			RogueResRole.MergeFrom(other.RogueResRole);
			break;
		case DataOneofCase.RogueResEvent:
			if (RogueResEvent == null)
			{
				RogueResEvent = new RogueResEvent();
			}
			RogueResEvent.MergeFrom(other.RogueResEvent);
			break;
		case DataOneofCase.RogueResComplex:
			if (RogueResComplex == null)
			{
				RogueResComplex = new RogueResComplex();
			}
			RogueResComplex.MergeFrom(other.RogueResComplex);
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
				RogueResToken rogueResToken = new RogueResToken();
				if (dataCase_ == DataOneofCase.RogueResToken)
				{
					rogueResToken.MergeFrom(RogueResToken);
				}
				input.ReadMessage((IMessage)(object)rogueResToken);
				RogueResToken = rogueResToken;
				break;
			}
			case 18u:
			{
				RogueResShopToken rogueResShopToken = new RogueResShopToken();
				if (dataCase_ == DataOneofCase.RogueResShopToken)
				{
					rogueResShopToken.MergeFrom(RogueResShopToken);
				}
				input.ReadMessage((IMessage)(object)rogueResShopToken);
				RogueResShopToken = rogueResShopToken;
				break;
			}
			case 26u:
			{
				RogueResRoleBuff rogueResRoleBuff = new RogueResRoleBuff();
				if (dataCase_ == DataOneofCase.RogueResRoleBuff)
				{
					rogueResRoleBuff.MergeFrom(RogueResRoleBuff);
				}
				input.ReadMessage((IMessage)(object)rogueResRoleBuff);
				RogueResRoleBuff = rogueResRoleBuff;
				break;
			}
			case 34u:
			{
				RogueResPhantom rogueResPhantom = new RogueResPhantom();
				if (dataCase_ == DataOneofCase.RogueResPhantom)
				{
					rogueResPhantom.MergeFrom(RogueResPhantom);
				}
				input.ReadMessage((IMessage)(object)rogueResPhantom);
				RogueResPhantom = rogueResPhantom;
				break;
			}
			case 42u:
			{
				RogueResMiracleCreation rogueResMiracleCreation = new RogueResMiracleCreation();
				if (dataCase_ == DataOneofCase.RogueResMiracleCreation)
				{
					rogueResMiracleCreation.MergeFrom(RogueResMiracleCreation);
				}
				input.ReadMessage((IMessage)(object)rogueResMiracleCreation);
				RogueResMiracleCreation = rogueResMiracleCreation;
				break;
			}
			case 50u:
			{
				RogueResRole rogueResRole = new RogueResRole();
				if (dataCase_ == DataOneofCase.RogueResRole)
				{
					rogueResRole.MergeFrom(RogueResRole);
				}
				input.ReadMessage((IMessage)(object)rogueResRole);
				RogueResRole = rogueResRole;
				break;
			}
			case 58u:
			{
				RogueResEvent rogueResEvent = new RogueResEvent();
				if (dataCase_ == DataOneofCase.RogueResEvent)
				{
					rogueResEvent.MergeFrom(RogueResEvent);
				}
				input.ReadMessage((IMessage)(object)rogueResEvent);
				RogueResEvent = rogueResEvent;
				break;
			}
			case 66u:
			{
				RogueResComplex rogueResComplex = new RogueResComplex();
				if (dataCase_ == DataOneofCase.RogueResComplex)
				{
					rogueResComplex.MergeFrom(RogueResComplex);
				}
				input.ReadMessage((IMessage)(object)rogueResComplex);
				RogueResComplex = rogueResComplex;
				break;
			}
			case 8000u:
				IncId = input.ReadInt32();
				break;
			case 8008u:
				RogueResDataType = (RogueResDataType)input.ReadEnum();
				break;
			}
		}
	}
}
