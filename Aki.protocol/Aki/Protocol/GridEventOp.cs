using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GridEventOp : IMessage<GridEventOp>, IMessage, IEquatable<GridEventOp>, IDeepCloneable<GridEventOp>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		NoStep = 4,
		SpecialEffectInfo = 5,
		EventPlotInfo = 6
	}

	private UnknownFieldSet _unknownFields;

	public const int GridEventDataFieldNumber = 1;

	private GridEventData gridEventData_;

	public const int ClientStepStateFieldNumber = 3;

	private ClientStepState clientStepState_;

	public const int NoStepFieldNumber = 4;

	public const int SpecialEffectInfoFieldNumber = 5;

	public const int EventPlotInfoFieldNumber = 6;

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
	public GridEventData GridEventData
	{
		get
		{
			return gridEventData_;
		}
		set
		{
			gridEventData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientStepState ClientStepState
	{
		get
		{
			return clientStepState_;
		}
		set
		{
			clientStepState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NoStep
	{
		get
		{
			if (!HasNoStep)
			{
				return 0;
			}
			return (int)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = DataOneofCase.NoStep;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNoStep => dataCase_ == DataOneofCase.NoStep;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpecialEffectInfo SpecialEffectInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.SpecialEffectInfo)
			{
				return null;
			}
			return (SpecialEffectInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SpecialEffectInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EventPlotInfo EventPlotInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.EventPlotInfo)
			{
				return null;
			}
			return (EventPlotInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.EventPlotInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static GridEventOp Create()
	{
		return new GridEventOp();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridEventOp()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridEventOp(GridEventOp other)
		: this()
	{
		gridEventData_ = ((other.gridEventData_ != null) ? other.gridEventData_.Clone() : null);
		clientStepState_ = other.clientStepState_;
		switch (other.DataCase)
		{
		case DataOneofCase.NoStep:
			NoStep = other.NoStep;
			break;
		case DataOneofCase.SpecialEffectInfo:
			SpecialEffectInfo = other.SpecialEffectInfo.Clone();
			break;
		case DataOneofCase.EventPlotInfo:
			EventPlotInfo = other.EventPlotInfo.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridEventOp Clone()
	{
		return new GridEventOp(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNoStep()
	{
		if (HasNoStep)
		{
			ClearData();
		}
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
		return Equals(other as GridEventOp);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GridEventOp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(GridEventData, other.GridEventData))
		{
			return false;
		}
		if (ClientStepState != other.ClientStepState)
		{
			return false;
		}
		if (NoStep != other.NoStep)
		{
			return false;
		}
		if (!object.Equals(SpecialEffectInfo, other.SpecialEffectInfo))
		{
			return false;
		}
		if (!object.Equals(EventPlotInfo, other.EventPlotInfo))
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
		if (gridEventData_ != null)
		{
			num ^= GridEventData.GetHashCode();
		}
		if (ClientStepState != ClientStepState.NoStep)
		{
			num ^= ClientStepState.GetHashCode();
		}
		if (HasNoStep)
		{
			num ^= NoStep.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SpecialEffectInfo)
		{
			num ^= SpecialEffectInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.EventPlotInfo)
		{
			num ^= EventPlotInfo.GetHashCode();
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
		if (gridEventData_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)GridEventData);
		}
		if (ClientStepState != ClientStepState.NoStep)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ClientStepState);
		}
		if (HasNoStep)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(NoStep);
		}
		if (dataCase_ == DataOneofCase.SpecialEffectInfo)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)SpecialEffectInfo);
		}
		if (dataCase_ == DataOneofCase.EventPlotInfo)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)EventPlotInfo);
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
		if (gridEventData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GridEventData);
		}
		if (ClientStepState != ClientStepState.NoStep)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ClientStepState);
		}
		if (HasNoStep)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NoStep);
		}
		if (dataCase_ == DataOneofCase.SpecialEffectInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SpecialEffectInfo);
		}
		if (dataCase_ == DataOneofCase.EventPlotInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EventPlotInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GridEventOp other)
	{
		if (other == null)
		{
			return;
		}
		if (other.gridEventData_ != null)
		{
			if (gridEventData_ == null)
			{
				GridEventData = new GridEventData();
			}
			GridEventData.MergeFrom(other.GridEventData);
		}
		if (other.ClientStepState != ClientStepState.NoStep)
		{
			ClientStepState = other.ClientStepState;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.NoStep:
			NoStep = other.NoStep;
			break;
		case DataOneofCase.SpecialEffectInfo:
			if (SpecialEffectInfo == null)
			{
				SpecialEffectInfo = new SpecialEffectInfo();
			}
			SpecialEffectInfo.MergeFrom(other.SpecialEffectInfo);
			break;
		case DataOneofCase.EventPlotInfo:
			if (EventPlotInfo == null)
			{
				EventPlotInfo = new EventPlotInfo();
			}
			EventPlotInfo.MergeFrom(other.EventPlotInfo);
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
				if (gridEventData_ == null)
				{
					GridEventData = new GridEventData();
				}
				input.ReadMessage((IMessage)(object)GridEventData);
				break;
			case 24u:
				ClientStepState = (ClientStepState)input.ReadEnum();
				break;
			case 32u:
				NoStep = input.ReadInt32();
				break;
			case 42u:
			{
				SpecialEffectInfo specialEffectInfo = new SpecialEffectInfo();
				if (dataCase_ == DataOneofCase.SpecialEffectInfo)
				{
					specialEffectInfo.MergeFrom(SpecialEffectInfo);
				}
				input.ReadMessage((IMessage)(object)specialEffectInfo);
				SpecialEffectInfo = specialEffectInfo;
				break;
			}
			case 50u:
			{
				EventPlotInfo eventPlotInfo = new EventPlotInfo();
				if (dataCase_ == DataOneofCase.EventPlotInfo)
				{
					eventPlotInfo.MergeFrom(EventPlotInfo);
				}
				input.ReadMessage((IMessage)(object)eventPlotInfo);
				EventPlotInfo = eventPlotInfo;
				break;
			}
			}
		}
	}
}
