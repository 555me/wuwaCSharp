using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LevelGridPbData : IMessage<LevelGridPbData>, IMessage, IEquatable<LevelGridPbData>, IDeepCloneable<LevelGridPbData>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		EntityGridPbData = 2,
		PollutedGridPbData = 3
	}

	private UnknownFieldSet _unknownFields;

	public const int GridPlacementPbInfoFieldNumber = 1;

	private GridPlacementPbInfo gridPlacementPbInfo_;

	public const int EntityGridPbDataFieldNumber = 2;

	public const int PollutedGridPbDataFieldNumber = 3;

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
	public GridPlacementPbInfo GridPlacementPbInfo
	{
		get
		{
			return gridPlacementPbInfo_;
		}
		set
		{
			gridPlacementPbInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityGridPbData EntityGridPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.EntityGridPbData)
			{
				return null;
			}
			return (EntityGridPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.EntityGridPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PollutedGridPbData PollutedGridPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.PollutedGridPbData)
			{
				return null;
			}
			return (PollutedGridPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.PollutedGridPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static LevelGridPbData Create()
	{
		return new LevelGridPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelGridPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelGridPbData(LevelGridPbData other)
		: this()
	{
		gridPlacementPbInfo_ = ((other.gridPlacementPbInfo_ != null) ? other.gridPlacementPbInfo_.Clone() : null);
		switch (other.DataCase)
		{
		case DataOneofCase.EntityGridPbData:
			EntityGridPbData = other.EntityGridPbData.Clone();
			break;
		case DataOneofCase.PollutedGridPbData:
			PollutedGridPbData = other.PollutedGridPbData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelGridPbData Clone()
	{
		return new LevelGridPbData(this);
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
		return Equals(other as LevelGridPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LevelGridPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(GridPlacementPbInfo, other.GridPlacementPbInfo))
		{
			return false;
		}
		if (!object.Equals(EntityGridPbData, other.EntityGridPbData))
		{
			return false;
		}
		if (!object.Equals(PollutedGridPbData, other.PollutedGridPbData))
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
		if (gridPlacementPbInfo_ != null)
		{
			num ^= GridPlacementPbInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.EntityGridPbData)
		{
			num ^= EntityGridPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.PollutedGridPbData)
		{
			num ^= PollutedGridPbData.GetHashCode();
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
		if (gridPlacementPbInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)GridPlacementPbInfo);
		}
		if (dataCase_ == DataOneofCase.EntityGridPbData)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)EntityGridPbData);
		}
		if (dataCase_ == DataOneofCase.PollutedGridPbData)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)PollutedGridPbData);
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
		if (gridPlacementPbInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GridPlacementPbInfo);
		}
		if (dataCase_ == DataOneofCase.EntityGridPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityGridPbData);
		}
		if (dataCase_ == DataOneofCase.PollutedGridPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PollutedGridPbData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LevelGridPbData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.gridPlacementPbInfo_ != null)
		{
			if (gridPlacementPbInfo_ == null)
			{
				GridPlacementPbInfo = new GridPlacementPbInfo();
			}
			GridPlacementPbInfo.MergeFrom(other.GridPlacementPbInfo);
		}
		switch (other.DataCase)
		{
		case DataOneofCase.EntityGridPbData:
			if (EntityGridPbData == null)
			{
				EntityGridPbData = new EntityGridPbData();
			}
			EntityGridPbData.MergeFrom(other.EntityGridPbData);
			break;
		case DataOneofCase.PollutedGridPbData:
			if (PollutedGridPbData == null)
			{
				PollutedGridPbData = new PollutedGridPbData();
			}
			PollutedGridPbData.MergeFrom(other.PollutedGridPbData);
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
				if (gridPlacementPbInfo_ == null)
				{
					GridPlacementPbInfo = new GridPlacementPbInfo();
				}
				input.ReadMessage((IMessage)(object)GridPlacementPbInfo);
				break;
			case 18u:
			{
				EntityGridPbData entityGridPbData = new EntityGridPbData();
				if (dataCase_ == DataOneofCase.EntityGridPbData)
				{
					entityGridPbData.MergeFrom(EntityGridPbData);
				}
				input.ReadMessage((IMessage)(object)entityGridPbData);
				EntityGridPbData = entityGridPbData;
				break;
			}
			case 26u:
			{
				PollutedGridPbData pollutedGridPbData = new PollutedGridPbData();
				if (dataCase_ == DataOneofCase.PollutedGridPbData)
				{
					pollutedGridPbData.MergeFrom(PollutedGridPbData);
				}
				input.ReadMessage((IMessage)(object)pollutedGridPbData);
				PollutedGridPbData = pollutedGridPbData;
				break;
			}
			}
		}
	}
}
