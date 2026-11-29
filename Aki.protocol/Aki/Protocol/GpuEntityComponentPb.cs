using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GpuEntityComponentPb : IMessage<GpuEntityComponentPb>, IMessage, IEquatable<GpuEntityComponentPb>, IDeepCloneable<GpuEntityComponentPb>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		GpuMonsterEntityPbData = 2,
		GpuRolePbEntityData = 3
	}

	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int configId_;

	public const int GpuMonsterEntityPbDataFieldNumber = 2;

	public const int GpuRolePbEntityDataFieldNumber = 3;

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
	public GpuMonsterEntityPbData GpuMonsterEntityPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.GpuMonsterEntityPbData)
			{
				return null;
			}
			return (GpuMonsterEntityPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.GpuMonsterEntityPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GpuRoleEntityPbData GpuRolePbEntityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.GpuRolePbEntityData)
			{
				return null;
			}
			return (GpuRoleEntityPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.GpuRolePbEntityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static GpuEntityComponentPb Create()
	{
		return new GpuEntityComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GpuEntityComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GpuEntityComponentPb(GpuEntityComponentPb other)
		: this()
	{
		configId_ = other.configId_;
		switch (other.DataCase)
		{
		case DataOneofCase.GpuMonsterEntityPbData:
			GpuMonsterEntityPbData = other.GpuMonsterEntityPbData.Clone();
			break;
		case DataOneofCase.GpuRolePbEntityData:
			GpuRolePbEntityData = other.GpuRolePbEntityData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GpuEntityComponentPb Clone()
	{
		return new GpuEntityComponentPb(this);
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
		return Equals(other as GpuEntityComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GpuEntityComponentPb other)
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
		if (!object.Equals(GpuMonsterEntityPbData, other.GpuMonsterEntityPbData))
		{
			return false;
		}
		if (!object.Equals(GpuRolePbEntityData, other.GpuRolePbEntityData))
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
		if (dataCase_ == DataOneofCase.GpuMonsterEntityPbData)
		{
			num ^= GpuMonsterEntityPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.GpuRolePbEntityData)
		{
			num ^= GpuRolePbEntityData.GetHashCode();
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
		if (dataCase_ == DataOneofCase.GpuMonsterEntityPbData)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)GpuMonsterEntityPbData);
		}
		if (dataCase_ == DataOneofCase.GpuRolePbEntityData)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)GpuRolePbEntityData);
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
		if (dataCase_ == DataOneofCase.GpuMonsterEntityPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GpuMonsterEntityPbData);
		}
		if (dataCase_ == DataOneofCase.GpuRolePbEntityData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GpuRolePbEntityData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GpuEntityComponentPb other)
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
		case DataOneofCase.GpuMonsterEntityPbData:
			if (GpuMonsterEntityPbData == null)
			{
				GpuMonsterEntityPbData = new GpuMonsterEntityPbData();
			}
			GpuMonsterEntityPbData.MergeFrom(other.GpuMonsterEntityPbData);
			break;
		case DataOneofCase.GpuRolePbEntityData:
			if (GpuRolePbEntityData == null)
			{
				GpuRolePbEntityData = new GpuRoleEntityPbData();
			}
			GpuRolePbEntityData.MergeFrom(other.GpuRolePbEntityData);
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
				GpuMonsterEntityPbData gpuMonsterEntityPbData = new GpuMonsterEntityPbData();
				if (dataCase_ == DataOneofCase.GpuMonsterEntityPbData)
				{
					gpuMonsterEntityPbData.MergeFrom(GpuMonsterEntityPbData);
				}
				input.ReadMessage((IMessage)(object)gpuMonsterEntityPbData);
				GpuMonsterEntityPbData = gpuMonsterEntityPbData;
				break;
			}
			case 26u:
			{
				GpuRoleEntityPbData gpuRoleEntityPbData = new GpuRoleEntityPbData();
				if (dataCase_ == DataOneofCase.GpuRolePbEntityData)
				{
					gpuRoleEntityPbData.MergeFrom(GpuRolePbEntityData);
				}
				input.ReadMessage((IMessage)(object)gpuRoleEntityPbData);
				GpuRolePbEntityData = gpuRoleEntityPbData;
				break;
			}
			}
		}
	}
}
