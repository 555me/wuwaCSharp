using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrackMoonUpdateInfo : IMessage<TrackMoonUpdateInfo>, IMessage, IEquatable<TrackMoonUpdateInfo>, IDeepCloneable<TrackMoonUpdateInfo>, IBufferMessage
{
	public enum DataOneofCase
	{
		None,
		EntrustInfo,
		EntrustRoleInfo,
		BuildingInfo
	}

	private UnknownFieldSet _unknownFields;

	public const int EntrustInfoFieldNumber = 1;

	public const int EntrustRoleInfoFieldNumber = 2;

	public const int BuildingInfoFieldNumber = 3;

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
	public EntrustInfo EntrustInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.EntrustInfo)
			{
				return null;
			}
			return (EntrustInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.EntrustInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntrustRoleInfo EntrustRoleInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.EntrustRoleInfo)
			{
				return null;
			}
			return (EntrustRoleInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.EntrustRoleInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuildingInfo BuildingInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.BuildingInfo)
			{
				return null;
			}
			return (BuildingInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.BuildingInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static TrackMoonUpdateInfo Create()
	{
		return new TrackMoonUpdateInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonUpdateInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonUpdateInfo(TrackMoonUpdateInfo other)
		: this()
	{
		switch (other.DataCase)
		{
		case DataOneofCase.EntrustInfo:
			EntrustInfo = other.EntrustInfo.Clone();
			break;
		case DataOneofCase.EntrustRoleInfo:
			EntrustRoleInfo = other.EntrustRoleInfo.Clone();
			break;
		case DataOneofCase.BuildingInfo:
			BuildingInfo = other.BuildingInfo.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonUpdateInfo Clone()
	{
		return new TrackMoonUpdateInfo(this);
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
		return Equals(other as TrackMoonUpdateInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackMoonUpdateInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(EntrustInfo, other.EntrustInfo))
		{
			return false;
		}
		if (!object.Equals(EntrustRoleInfo, other.EntrustRoleInfo))
		{
			return false;
		}
		if (!object.Equals(BuildingInfo, other.BuildingInfo))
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
		if (dataCase_ == DataOneofCase.EntrustInfo)
		{
			num ^= EntrustInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.EntrustRoleInfo)
		{
			num ^= EntrustRoleInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.BuildingInfo)
		{
			num ^= BuildingInfo.GetHashCode();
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
		if (dataCase_ == DataOneofCase.EntrustInfo)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)EntrustInfo);
		}
		if (dataCase_ == DataOneofCase.EntrustRoleInfo)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)EntrustRoleInfo);
		}
		if (dataCase_ == DataOneofCase.BuildingInfo)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)BuildingInfo);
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
		if (dataCase_ == DataOneofCase.EntrustInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntrustInfo);
		}
		if (dataCase_ == DataOneofCase.EntrustRoleInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntrustRoleInfo);
		}
		if (dataCase_ == DataOneofCase.BuildingInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuildingInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrackMoonUpdateInfo other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.EntrustInfo:
			if (EntrustInfo == null)
			{
				EntrustInfo = new EntrustInfo();
			}
			EntrustInfo.MergeFrom(other.EntrustInfo);
			break;
		case DataOneofCase.EntrustRoleInfo:
			if (EntrustRoleInfo == null)
			{
				EntrustRoleInfo = new EntrustRoleInfo();
			}
			EntrustRoleInfo.MergeFrom(other.EntrustRoleInfo);
			break;
		case DataOneofCase.BuildingInfo:
			if (BuildingInfo == null)
			{
				BuildingInfo = new BuildingInfo();
			}
			BuildingInfo.MergeFrom(other.BuildingInfo);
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
				EntrustInfo entrustInfo = new EntrustInfo();
				if (dataCase_ == DataOneofCase.EntrustInfo)
				{
					entrustInfo.MergeFrom(EntrustInfo);
				}
				input.ReadMessage((IMessage)(object)entrustInfo);
				EntrustInfo = entrustInfo;
				break;
			}
			case 18u:
			{
				EntrustRoleInfo entrustRoleInfo = new EntrustRoleInfo();
				if (dataCase_ == DataOneofCase.EntrustRoleInfo)
				{
					entrustRoleInfo.MergeFrom(EntrustRoleInfo);
				}
				input.ReadMessage((IMessage)(object)entrustRoleInfo);
				EntrustRoleInfo = entrustRoleInfo;
				break;
			}
			case 26u:
			{
				BuildingInfo buildingInfo = new BuildingInfo();
				if (dataCase_ == DataOneofCase.BuildingInfo)
				{
					buildingInfo.MergeFrom(BuildingInfo);
				}
				input.ReadMessage((IMessage)(object)buildingInfo);
				BuildingInfo = buildingInfo;
				break;
			}
			}
		}
	}
}
