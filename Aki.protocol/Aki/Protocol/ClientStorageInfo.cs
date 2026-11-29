using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ClientStorageInfo : IMessage<ClientStorageInfo>, IMessage, IEquatable<ClientStorageInfo>, IDeepCloneable<ClientStorageInfo>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		MapMapData = 3,
		MapListData = 4,
		MapData = 5,
		ListData = 6,
		SetData = 7,
		BoolData = 8,
		IntData = 9,
		LongData = 10,
		StringData = 11
	}

	private static readonly MessageParser<ClientStorageInfo> _parser = new MessageParser<ClientStorageInfo>((Func<ClientStorageInfo>)(() => new ClientStorageInfo()));

	private UnknownFieldSet _unknownFields;

	public const int SystemIdFieldNumber = 1;

	private int systemId_;

	public const int MapMapDataFieldNumber = 3;

	public const int MapListDataFieldNumber = 4;

	public const int MapDataFieldNumber = 5;

	public const int ListDataFieldNumber = 6;

	public const int SetDataFieldNumber = 7;

	public const int BoolDataFieldNumber = 8;

	public const int IntDataFieldNumber = 9;

	public const int LongDataFieldNumber = 10;

	public const int StringDataFieldNumber = 11;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ClientStorageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SystemId
	{
		get
		{
			return systemId_;
		}
		set
		{
			systemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientStorageMapMapData MapMapData
	{
		get
		{
			if (dataCase_ != DataOneofCase.MapMapData)
			{
				return null;
			}
			return (ClientStorageMapMapData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MapMapData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientStorageMapListData MapListData
	{
		get
		{
			if (dataCase_ != DataOneofCase.MapListData)
			{
				return null;
			}
			return (ClientStorageMapListData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MapListData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientStorageMapData MapData
	{
		get
		{
			if (dataCase_ != DataOneofCase.MapData)
			{
				return null;
			}
			return (ClientStorageMapData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MapData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientStorageListData ListData
	{
		get
		{
			if (dataCase_ != DataOneofCase.ListData)
			{
				return null;
			}
			return (ClientStorageListData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ListData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientStorageSetData SetData
	{
		get
		{
			if (dataCase_ != DataOneofCase.SetData)
			{
				return null;
			}
			return (ClientStorageSetData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SetData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientStorageBoolData BoolData
	{
		get
		{
			if (dataCase_ != DataOneofCase.BoolData)
			{
				return null;
			}
			return (ClientStorageBoolData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.BoolData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientStorageIntData IntData
	{
		get
		{
			if (dataCase_ != DataOneofCase.IntData)
			{
				return null;
			}
			return (ClientStorageIntData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.IntData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientStorageLongData LongData
	{
		get
		{
			if (dataCase_ != DataOneofCase.LongData)
			{
				return null;
			}
			return (ClientStorageLongData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.LongData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientStorageStringData StringData
	{
		get
		{
			if (dataCase_ != DataOneofCase.StringData)
			{
				return null;
			}
			return (ClientStorageStringData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.StringData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static ClientStorageInfo Create()
	{
		return new ClientStorageInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientStorageInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientStorageInfo(ClientStorageInfo other)
		: this()
	{
		systemId_ = other.systemId_;
		switch (other.DataCase)
		{
		case DataOneofCase.MapMapData:
			MapMapData = other.MapMapData.Clone();
			break;
		case DataOneofCase.MapListData:
			MapListData = other.MapListData.Clone();
			break;
		case DataOneofCase.MapData:
			MapData = other.MapData.Clone();
			break;
		case DataOneofCase.ListData:
			ListData = other.ListData.Clone();
			break;
		case DataOneofCase.SetData:
			SetData = other.SetData.Clone();
			break;
		case DataOneofCase.BoolData:
			BoolData = other.BoolData.Clone();
			break;
		case DataOneofCase.IntData:
			IntData = other.IntData.Clone();
			break;
		case DataOneofCase.LongData:
			LongData = other.LongData.Clone();
			break;
		case DataOneofCase.StringData:
			StringData = other.StringData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientStorageInfo Clone()
	{
		return new ClientStorageInfo(this);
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
		return Equals(other as ClientStorageInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ClientStorageInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SystemId != other.SystemId)
		{
			return false;
		}
		if (!object.Equals(MapMapData, other.MapMapData))
		{
			return false;
		}
		if (!object.Equals(MapListData, other.MapListData))
		{
			return false;
		}
		if (!object.Equals(MapData, other.MapData))
		{
			return false;
		}
		if (!object.Equals(ListData, other.ListData))
		{
			return false;
		}
		if (!object.Equals(SetData, other.SetData))
		{
			return false;
		}
		if (!object.Equals(BoolData, other.BoolData))
		{
			return false;
		}
		if (!object.Equals(IntData, other.IntData))
		{
			return false;
		}
		if (!object.Equals(LongData, other.LongData))
		{
			return false;
		}
		if (!object.Equals(StringData, other.StringData))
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
		if (SystemId != 0)
		{
			num ^= SystemId.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MapMapData)
		{
			num ^= MapMapData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MapListData)
		{
			num ^= MapListData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MapData)
		{
			num ^= MapData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ListData)
		{
			num ^= ListData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SetData)
		{
			num ^= SetData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.BoolData)
		{
			num ^= BoolData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.IntData)
		{
			num ^= IntData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.LongData)
		{
			num ^= LongData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.StringData)
		{
			num ^= StringData.GetHashCode();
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
		if (SystemId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SystemId);
		}
		if (dataCase_ == DataOneofCase.MapMapData)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)MapMapData);
		}
		if (dataCase_ == DataOneofCase.MapListData)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)MapListData);
		}
		if (dataCase_ == DataOneofCase.MapData)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)MapData);
		}
		if (dataCase_ == DataOneofCase.ListData)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)ListData);
		}
		if (dataCase_ == DataOneofCase.SetData)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)SetData);
		}
		if (dataCase_ == DataOneofCase.BoolData)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)BoolData);
		}
		if (dataCase_ == DataOneofCase.IntData)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)IntData);
		}
		if (dataCase_ == DataOneofCase.LongData)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)LongData);
		}
		if (dataCase_ == DataOneofCase.StringData)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)StringData);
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
		if (SystemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SystemId);
		}
		if (dataCase_ == DataOneofCase.MapMapData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MapMapData);
		}
		if (dataCase_ == DataOneofCase.MapListData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MapListData);
		}
		if (dataCase_ == DataOneofCase.MapData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MapData);
		}
		if (dataCase_ == DataOneofCase.ListData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ListData);
		}
		if (dataCase_ == DataOneofCase.SetData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SetData);
		}
		if (dataCase_ == DataOneofCase.BoolData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BoolData);
		}
		if (dataCase_ == DataOneofCase.IntData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)IntData);
		}
		if (dataCase_ == DataOneofCase.LongData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LongData);
		}
		if (dataCase_ == DataOneofCase.StringData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StringData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ClientStorageInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SystemId != 0)
		{
			SystemId = other.SystemId;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.MapMapData:
			if (MapMapData == null)
			{
				MapMapData = new ClientStorageMapMapData();
			}
			MapMapData.MergeFrom(other.MapMapData);
			break;
		case DataOneofCase.MapListData:
			if (MapListData == null)
			{
				MapListData = new ClientStorageMapListData();
			}
			MapListData.MergeFrom(other.MapListData);
			break;
		case DataOneofCase.MapData:
			if (MapData == null)
			{
				MapData = new ClientStorageMapData();
			}
			MapData.MergeFrom(other.MapData);
			break;
		case DataOneofCase.ListData:
			if (ListData == null)
			{
				ListData = new ClientStorageListData();
			}
			ListData.MergeFrom(other.ListData);
			break;
		case DataOneofCase.SetData:
			if (SetData == null)
			{
				SetData = new ClientStorageSetData();
			}
			SetData.MergeFrom(other.SetData);
			break;
		case DataOneofCase.BoolData:
			if (BoolData == null)
			{
				BoolData = new ClientStorageBoolData();
			}
			BoolData.MergeFrom(other.BoolData);
			break;
		case DataOneofCase.IntData:
			if (IntData == null)
			{
				IntData = new ClientStorageIntData();
			}
			IntData.MergeFrom(other.IntData);
			break;
		case DataOneofCase.LongData:
			if (LongData == null)
			{
				LongData = new ClientStorageLongData();
			}
			LongData.MergeFrom(other.LongData);
			break;
		case DataOneofCase.StringData:
			if (StringData == null)
			{
				StringData = new ClientStorageStringData();
			}
			StringData.MergeFrom(other.StringData);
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
				SystemId = input.ReadInt32();
				break;
			case 26u:
			{
				ClientStorageMapMapData clientStorageMapMapData = new ClientStorageMapMapData();
				if (dataCase_ == DataOneofCase.MapMapData)
				{
					clientStorageMapMapData.MergeFrom(MapMapData);
				}
				input.ReadMessage((IMessage)(object)clientStorageMapMapData);
				MapMapData = clientStorageMapMapData;
				break;
			}
			case 34u:
			{
				ClientStorageMapListData clientStorageMapListData = new ClientStorageMapListData();
				if (dataCase_ == DataOneofCase.MapListData)
				{
					clientStorageMapListData.MergeFrom(MapListData);
				}
				input.ReadMessage((IMessage)(object)clientStorageMapListData);
				MapListData = clientStorageMapListData;
				break;
			}
			case 42u:
			{
				ClientStorageMapData clientStorageMapData = new ClientStorageMapData();
				if (dataCase_ == DataOneofCase.MapData)
				{
					clientStorageMapData.MergeFrom(MapData);
				}
				input.ReadMessage((IMessage)(object)clientStorageMapData);
				MapData = clientStorageMapData;
				break;
			}
			case 50u:
			{
				ClientStorageListData clientStorageListData = new ClientStorageListData();
				if (dataCase_ == DataOneofCase.ListData)
				{
					clientStorageListData.MergeFrom(ListData);
				}
				input.ReadMessage((IMessage)(object)clientStorageListData);
				ListData = clientStorageListData;
				break;
			}
			case 58u:
			{
				ClientStorageSetData clientStorageSetData = new ClientStorageSetData();
				if (dataCase_ == DataOneofCase.SetData)
				{
					clientStorageSetData.MergeFrom(SetData);
				}
				input.ReadMessage((IMessage)(object)clientStorageSetData);
				SetData = clientStorageSetData;
				break;
			}
			case 66u:
			{
				ClientStorageBoolData clientStorageBoolData = new ClientStorageBoolData();
				if (dataCase_ == DataOneofCase.BoolData)
				{
					clientStorageBoolData.MergeFrom(BoolData);
				}
				input.ReadMessage((IMessage)(object)clientStorageBoolData);
				BoolData = clientStorageBoolData;
				break;
			}
			case 74u:
			{
				ClientStorageIntData clientStorageIntData = new ClientStorageIntData();
				if (dataCase_ == DataOneofCase.IntData)
				{
					clientStorageIntData.MergeFrom(IntData);
				}
				input.ReadMessage((IMessage)(object)clientStorageIntData);
				IntData = clientStorageIntData;
				break;
			}
			case 82u:
			{
				ClientStorageLongData clientStorageLongData = new ClientStorageLongData();
				if (dataCase_ == DataOneofCase.LongData)
				{
					clientStorageLongData.MergeFrom(LongData);
				}
				input.ReadMessage((IMessage)(object)clientStorageLongData);
				LongData = clientStorageLongData;
				break;
			}
			case 90u:
			{
				ClientStorageStringData clientStorageStringData = new ClientStorageStringData();
				if (dataCase_ == DataOneofCase.StringData)
				{
					clientStorageStringData.MergeFrom(StringData);
				}
				input.ReadMessage((IMessage)(object)clientStorageStringData);
				StringData = clientStorageStringData;
				break;
			}
			}
		}
	}
}
